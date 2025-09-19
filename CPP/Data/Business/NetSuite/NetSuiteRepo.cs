using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Downloads;
using CPP.Data.Business.MultiOrder;
using CPP.Data.Business.ShippedOrders;
using CPP.Data.NetSuite;

using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.NetSuite
{
    public class NetSuiteRepo
    {
        private const int StoreFilesInDays = 60;

        private readonly DbContextOptions<DB.CPPContext> _options;
        private readonly NetSuiteMapper _netSuiteMapper;
        private readonly IDownloadService _downloadService;

        public NetSuiteRepo(
            DbContextOptions<DB.CPPContext> options,
            NetSuiteMapper netSuiteMapper,
            IDownloadService downloadService)
        {
            _options = options;
            _netSuiteMapper = netSuiteMapper;
            _downloadService = downloadService;
        }

        public async Task ResetNeedsOrderExportRecordsAsync(
            SourceSystem sourceSystem,
            IList<NetSuiteOrderExportImport> orders)
        {
            await using var db = new DB.CPPContext(_options);

            var ids = orders.Select(o => o.ShippedOrderId).Distinct().ToList();
            if (ids.Count == 0)
            {
                return;
            }

            const int chunkSize = 1000;

            if (sourceSystem == SourceSystem.Multi)
            {
                foreach (var idsChunk in ids.Chunk(chunkSize))
                {
                    await db.Database.ExecuteSqlRawAsync($@"
                        UPDATE [dbo].[MultiOrder.Location]
                        SET
                            NeedsExport = 0
                        WHERE
                            LocationId in ({string.Join(",", idsChunk)})
                    ");
                }
            }
            else
            {
                foreach (var idsChunk in ids.Chunk(chunkSize))
                {
                    await db.Database.ExecuteSqlRawAsync($@"
                        UPDATE [dbo].[ShippedOrder]
                        SET
                            NeedsExport = 0
                        WHERE
                            ShippedOrderId in ({string.Join(",", idsChunk)})
                    ");
                }
            }
        }

        public async Task<IList<NetSuiteOrderExportImport>> GetOrderDataAsync(
            SourceSystem sourceSystem,
            params ShippedOrderType[] orderTypes)
        {
            if (sourceSystem == SourceSystem.Multi)
            {
                return await GetMultiOrderDataAsync();
            }

            return await GetCPPOrderDataAsync(orderTypes);
        }

        private async Task<IList<NetSuiteOrderExportImport>> GetMultiOrderDataAsync()
        {
            await using var db = new DB.CPPContext(_options);

            var results = await db.MultiOrderLocations
                .Include(x => x.MultiOrderOrder)
                .Include(x => x.MultiOrderLocationItems)
                .Where(x => x.NeedsExport)
                .Where(x => x.MultiOrderOrder.Status == MultiOrderStatus.Shipped.ToByte())
                .OrderBy(x => x.LocationId)
                .ToListAsync();

            return await _netSuiteMapper.MapNetSuite(results);
        }

        public async Task<IList<NetSuiteOrderExportImport>> GetCPPOrderDataAsync(
            params ShippedOrderType[] orderTypes)
        {
            await using var db = new DB.CPPContext(_options);

            var query = db.ShippedOrders
                .Include(x => x.ShippedOrderItems)
                .Include(x => x.Location)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Pricings)
                .Include(x => x.AddressGroup)
                .Where(x => x.NeedsExport);

            if (orderTypes.Length > 0)
            {
                var orderTypesInts = orderTypes.Select(t => t.ToInt());

                query = query.Where(x => orderTypesInts.Contains(x.OrderType));
            }

            var results = await query
                .OrderBy(x => x.ShippedOrderId)
                    .ThenBy(x => x.LocationId)
                .Cast<INetSuiteOrder>()
                .ToListAsync();

            return await _netSuiteMapper.MapNetSuite<NetSuiteOrderExportImport>(results);
        }

        public async Task<IList<NetSuiteOrderExportImport>> GetMultiOrderOrderDataByIdAsync(long id)
        {
            await using var db = new DB.CPPContext(_options);

            var order = await db.MultiOrderOrders
                .Include(x => x.MultiOrderLocations)
                    .ThenInclude(x => x.MultiOrderLocationItems.OrderBy(i => i.Item))
                .Where(x => x.OrderId == id)
                .FirstOrDefaultAsync();
            if (order == null)
            {
                return null;
            }

            return await _netSuiteMapper.Map(order.MultiOrderLocations.ToList());
        }

        public async Task<NetSuiteExportFile> GetExportFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return default;
            }

            await using var db = new DB.CPPContext(_options);

            DB.Entities.NetSuiteExportFileLog fileLog =
                await db.NetSuiteExportFileLogs.FirstOrDefaultAsync(l => l.FileName == fileName);
            if (fileLog == null)
            {
                return default;
            }

            return new NetSuiteExportFile
            {
                FileName = fileLog.FileName,
                LocationsCount = fileLog.LocationsCount,
                Created = fileLog.Created
            };
        }

        public async Task<bool> LogExportFile(NetSuiteExportFile file)
        {
            if (file == null)
            {
                return false;
            }

            await using var db = new DB.CPPContext(_options);

            DB.Entities.NetSuiteExportFileLog fileLog = new()
            {
                FileName = file.FileName,
                LocationsCount = file.LocationsCount,
                Created = file.Created
            };
            db.NetSuiteExportFileLogs.Add(fileLog);

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CleanUpExportFiles()
        {
            await using var db = new DB.CPPContext(_options);

            var now = DateTime.Now;
            List<string> files = new();
            DirectoryInfo filesDirectory = new(_downloadService.DownloadConfig.Path);

            foreach (FileInfo fileInfo in filesDirectory.GetFiles())
            {
                if (fileInfo.CreationTime < now.AddDays(-StoreFilesInDays))
                {
                    fileInfo.Delete();

                    continue;
                }

                files.Add(fileInfo.Name);
            }

            // remove extra records
            var fileLogs = await db.NetSuiteExportFileLogs.ToListAsync();
            foreach (DB.Entities.NetSuiteExportFileLog fileLog in fileLogs)
            {
                if (!files.Contains(fileLog.FileName, StringComparer.OrdinalIgnoreCase))
                {
                    db.NetSuiteExportFileLogs.Remove(fileLog);
                }
            }

            await db.SaveChangesAsync();

            return true;
        }
    }
}
