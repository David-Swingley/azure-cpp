using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CPP.Data.Business.Uploads;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.AddressGroups
{
    public class AddressGroupRepo
    {
        private readonly DbContextOptions<DB.CPPContext> _options;

        public AddressGroupRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public async Task<List<AddressGroup>> ListByCustomerIdAsync(long customerId)
        {
            await using DB.CPPContext db = new(_options);

            return await db.AddressGroups
                .Where(ag => ag.CustomerId == customerId)
                .OrderBy(ag => ag.Name)
                .Select(ag => AddressGroupMapper.Map(ag))
                .ToListAsync();
        }

        public async Task<AddressGroup> GetByIdAsync(long id)
        {
            await using DB.CPPContext db = new(_options);

            return await db.AddressGroups
                .Where(ag => ag.AddressGroupId == id)
                .Select(ag => AddressGroupMapper.Map(ag))
                .FirstOrDefaultAsync();
        }

        public async Task<AddressGroup> Add(AddressGroup addressGroup)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.AddressGroup ag = new()
            {
                CustomerId = addressGroup.CustomerId,
                Name = addressGroup.Name,
                BillToEmail = addressGroup.BillToEmail,
                BillToEmailCC1 = addressGroup.BillToEmailCC1,
                BillToEmailCC2 = addressGroup.BillToEmailCC2,
                BillToEmailCC3 = addressGroup.BillToEmailCC3,
                BillToEmailCC4 = addressGroup.BillToEmailCC4,
                BillToEmailCC5 = addressGroup.BillToEmailCC5,
            };

            db.Update(ag);
            await db.SaveChangesAsync();

            addressGroup.AddressGroupId = ag.AddressGroupId;

            return addressGroup;
        }

        public async Task<bool> Update(long id, JsonPatchDocument patch)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.AddressGroup addressGroup =
                await db.AddressGroups.FirstOrDefaultAsync(ag => ag.AddressGroupId == id);
            if (addressGroup == null)
            {
                return false;
            }

            db.Update(addressGroup);
            patch.ApplyTo(addressGroup);

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Delete(long id)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.AddressGroup addressGroup =
                await db.AddressGroups.FirstOrDefaultAsync(ag => ag.AddressGroupId == id);
            if (addressGroup == null)
            {
                return false;
            }

            db.Remove(addressGroup);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> MigrateAddressGroups()
        {
            await using DB.CPPContext db = new(_options);
            await using DB.CPPContext db1 = new(_options);

            await foreach (DB.Entities.Location location in db1.Locations
                               .Where(l => l.AddressGroupId == null &&
                                           !string.IsNullOrEmpty(l.AddressBillingGroup))
                               .AsAsyncEnumerable())
            {
                DB.Entities.AddressGroup addressGroup = await db.AddressGroups
                    .FirstOrDefaultAsync(ag => ag.Name == location.AddressBillingGroup &&
                                               ag.CustomerId == location.CustomerId);
                if (addressGroup == null)
                {
                    addressGroup = new()
                    {
                        CustomerId = location.CustomerId,
                        Name = location.AddressBillingGroup,
                    };

                    await db.AddAsync(addressGroup);
                    await db.SaveChangesAsync();
                }

                location.AddressGroupId = addressGroup.AddressGroupId;
                location.AddressGroup = null; // to avoid tracking issue

                db.Update(location);
                await db.SaveChangesAsync();
            }

            return true;
        }

        public async Task<AddressGroupEmailsUploadResult> ProcessEmailsFromUpload(
            List<AddressGroupEmailsUploadValidated> records)
        {
            await using DB.CPPContext db = new(_options);

            AddressGroupEmailsUploadResult result = new();

            List<DB.Entities.AddressGroup> addressGroups = new();

            foreach (AddressGroupEmailsUploadValidated record in records)
            {
                DB.Entities.AddressGroup addressGroup = await db.AddressGroups
                    .FirstOrDefaultAsync(ag => ag.Name == record.AddressGroup &&
                                               ag.CustomerId == record.CPPCustId);
                if (addressGroup == null)
                {
                    addressGroup = new()
                    {
                        CustomerId = record.CPPCustId,
                        Name = record.AddressGroup,
                    };

                    result.RecordsAdded++;
                }
                else
                {
                    result.RecordsUpdated++;
                }

                addressGroup.BillToEmail = record.BillToEmail;
                addressGroup.BillToEmailCC1 = record.EmailCC1;
                addressGroup.BillToEmailCC2 = record.EmailCC2;
                addressGroup.BillToEmailCC3 = record.EmailCC3;
                addressGroup.BillToEmailCC4 = record.EmailCC4;
                addressGroup.BillToEmailCC5 = record.EmailCC5;

                addressGroups.Add(addressGroup);
            }

            db.UpdateRange(addressGroups);
            await db.SaveChangesAsync();

            return result;
        }
    }
}
