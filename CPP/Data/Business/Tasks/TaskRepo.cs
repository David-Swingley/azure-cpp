using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.Customers;
using CPP.Data.Business.Locations;
using CPP.Data.Business.Logs;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.Shipments;
using CPP.Data.Business.Tracking;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CPP.Data.Business.Tasks
{
    public class TaskRepo
    {
        private readonly IServiceProvider _serviceProvider;

        private readonly DbContextOptions<DB.CPPContext> _options;
        private readonly IPDFService _pfdService;
        private readonly IEmailService _emailService;
        private readonly ITrackingService _trackingService;
        private readonly NetSuiteMapper _netSuiteMapper;

        private readonly ILogger<TaskRepo> _logger;

        public TaskRepo(
            IServiceProvider serviceProvider,
            DbContextOptions<DB.CPPContext> options,
            IPDFService pdfService,
            IEmailService emailService,
            ITrackingService trackingService,
            ILogger<TaskRepo> logger,
            NetSuiteMapper netSuiteMapper)
        {
            _serviceProvider = serviceProvider;
            _options = options;
            _pfdService = pdfService;
            _emailService = emailService;
            _trackingService = trackingService;
            _logger = logger;
            _netSuiteMapper = netSuiteMapper;
        }

        // Status
        // 0 = Sleeping
        // 1 = Running
        // 2 = Error

        public async Task<List<ScheduledTask>> ListTasksAsync()
        {
            await using DB.CPPContext db = new(_options);

            return await db.ScheduledTasks
                .Select(t => TaskMapper.Map(t))
                .ToListAsync();
        }

        public async Task<ScheduledTask> GetByIdAsync(long id)
        {
            await using DB.CPPContext db = new(_options);

            return await db.ScheduledTasks
                .Where(t => t.ScheduledTaskId == id)
                .Select(t => TaskMapper.Map(t))
                .FirstOrDefaultAsync();
        }

        public async Task<ScheduledTask> Add(ScheduledTask task)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.ScheduledTask t = new()
            {
                Name = task.Name,
                Description = task.Description,
                APIMethod = task.APIMethod,
                Interval = task.Interval,
                Active = task.Active,
                Status = task.Status,
                InDev = task.InDev,
            };

            db.Update(t);
            await db.SaveChangesAsync();

            task.ScheduledTaskId = t.ScheduledTaskId;
            return task;
        }

        public async Task<bool> Update(long id, JsonPatchDocument patch)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.ScheduledTask task =
                await db.ScheduledTasks.FirstOrDefaultAsync(t => t.ScheduledTaskId == id);
            if (task == null)
            {
                return false;
            }

            db.Update(task);
            patch.ApplyTo(task);

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Delete(long id)
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.ScheduledTask task =
                await db.ScheduledTasks.FirstOrDefaultAsync(t => t.ScheduledTaskId == id);
            if (task == null)
            {
                return false;
            }

            db.Remove(task);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<List<ScheduledTask>> GetTasks(bool inDev = false) {
            using var _db = new DB.CPPContext(_options);

            var list = await _db.ScheduledTasks
                                .Where(x => x.Active == true && x.Status == 0  && x.InDev == inDev)
                                .Select(s => new ScheduledTask {
                                    ScheduledTaskId = s.ScheduledTaskId,
                                    Interval = s.Interval,
                                    LastExecutionTimestamp = s.LastExecutionTimestamp,
                                    APIMethod = s.APIMethod
                                }).ToListAsync();

            var listToRun = new List<ScheduledTask>();

            var now = DateTime.Now;

            foreach(ScheduledTask st in list) {
                if(now >= st.LastExecutionTimestamp.GetValueOrDefault().AddMinutes(st.Interval)) {
                    ScheduledTask task = new ScheduledTask {
                        APIMethod = st.APIMethod
                    };

                    listToRun.Add(task);
                }
            }

            return listToRun;
        }


        public async Task<bool> RunTask(string name)
        {
            return name switch
            {
                "RenewalReminders" => await RenewalReminders(),
                "SendTrackingInfo" => await SendTrackingInfo(),
                "SendTrackingInfoMulti" => await SendTrackingInfoMulti(),
                "SendMultipleUploads" => await SendMultipleUploads(),
                "ClearSessions" => await ClearSessions(),
                "DeliveryExceptions" => await DeliveryExceptions(),
                "ResetDemoAccount" => await ResetDemoAccount(),
                nameof(SendShipmentEmails) => await SendShipmentEmails(),
                nameof(SendToAfterShip) => await SendToAfterShip(),
                nameof(SendFailedTrackings) => await SendFailedTrackings(),
                nameof(CleanUpEmailLog) => await CleanUpEmailLog(),
                nameof(CleanUpNotificationHistory) => await CleanUpNotificationHistory(),
                nameof(RemoveCustomItems) => await RemoveCustomItems(),
                nameof(InitEComplianceLocations) => await InitEComplianceLocations(),
                nameof(CleanUpNetSuiteExportFiles) => await CleanUpNetSuiteExportFiles(),
                nameof(MigrateAddressGroups) => await MigrateAddressGroups(),
                _ => true,
            };
        }

        private async Task StartTask(DB.CPPContext database, DB.Entities.ScheduledTask task) {
            _logger.LogDebug($"{nameof(TaskRepo)} is starting {task.APIMethod}");
            
            task.Status = 1;

            database.Update(task);
            _ = await database.SaveChangesAsync();
        }

        private async Task EndTask(DB.CPPContext database, DB.Entities.ScheduledTask task) {
            _logger.LogDebug($"{nameof(TaskRepo)} is ending {task.APIMethod}");
            
            task.LastExecutionTimestamp = DateTime.Now;
            task.Status = 0;
            task.LastErrorMessage = "OK";

            database.Update(task);
            _ = await database.SaveChangesAsync();
        }

        private async Task CaptureTaskError(DB.CPPContext database, DB.Entities.ScheduledTask task, Exception ex) {
            _logger.LogError(ex, $"{nameof(TaskRepo)} error - {task.APIMethod} - {ex.Message}");

            task.Status = 2;
            task.LastExecutionTimestamp = DateTime.Now;

            var message = ex.ToString();
            task.LastErrorMessage = message.Substring(0, Math.Min(message.Length, 1000));

            database.Update(task);
            _ = await database.SaveChangesAsync();

            EmailMessage em = new() {
                Type = EmailType.AdminJobError,
                To = _emailService.EmailConfig.ErrorEmail,
                Subject = "Error in CPP Scheduled Task: " + task.APIMethod,
                Message = message,
                Priority = MailPriority.High,
            };

            await _emailService.SendEmailAsync(em);
        }


        //TASKS

        private async Task<bool> DeliveryExceptions() {
            using var _db = new DB.CPPContext(_options);

            var task = await _db.ScheduledTasks
                                .Where(x => x.APIMethod == "DeliveryExceptions")
                                .FirstOrDefaultAsync();

            await StartTask(_db, task);

            try {
                var r = new Returns(_options, _emailService);
                var result = await r.ProcessDeliveryExceptions();


                await EndTask(_db, task);
            }
            catch (Exception ex) {
                await CaptureTaskError(_db, task, ex);
            }

            return true;
        }


        public async Task<bool> RenewalReminders()
        {
            using var _db = new DB.CPPContext(_options);

            var task = await _db.ScheduledTasks
                                .Where(x => x.APIMethod == "RenewalReminders")
                                .FirstOrDefaultAsync();

            await StartTask(_db, task);

            try {
                var customerRepo = _serviceProvider.GetRequiredService<CustomerRepo>();

                var rr = new RenewalReminders(_options, _emailService, _pfdService, customerRepo, _netSuiteMapper);
                var result = await rr.ProcessRenewals();

                await EndTask(_db, task);

            }
            catch (Exception ex) {
                await CaptureTaskError(_db, task, ex);
            }

            return true;
        }



        public async Task<bool> SendTrackingInfo() {
            using var _db = new DB.CPPContext(_options);

            var task = await _db.ScheduledTasks
                                .Where(x => x.APIMethod == "SendTrackingInfo")
                                .FirstOrDefaultAsync();

            await StartTask(_db, task);

            try {

                var tu = new TrackingUpdates(_options, _emailService);
                var result = await tu.ProcessTrackingUpdates("shipments");

                await EndTask(_db, task);

            }
            catch (Exception ex) {
                await CaptureTaskError(_db, task, ex);
            }


            return true;
        }

        public async Task<bool> SendTrackingInfoMulti() {
            using var _db = new DB.CPPContext(_options);

            var task = await _db.ScheduledTasks
                                .Where(x => x.APIMethod == "SendTrackingInfoMulti")
                                .FirstOrDefaultAsync();

            await StartTask(_db, task);

            try {

                var tu = new TrackingUpdates(_options, _emailService);
                var result = await tu.ProcessTrackingUpdatesMulti();

                await EndTask(_db, task);

            }
            catch (Exception ex) {
                await CaptureTaskError(_db, task, ex);
            }


            return true;
        }

        public async Task<bool> SendMultipleUploads() {
            using var _db = new DB.CPPContext(_options);

            var task = await _db.ScheduledTasks
                                .Where(x => x.APIMethod == "SendMultipleUploads")
                                .FirstOrDefaultAsync();

            await StartTask(_db, task);

            try {

                var tu = new TrackingUpdates(_options, _emailService);
                var result = await tu.ProcessTrackingUpdates("orders");

                await EndTask(_db, task);

            }
            catch (Exception ex) {
                await CaptureTaskError(_db, task, ex);
            }


            return true;
        }


        public async Task<bool> ClearSessions() {
            using var _db = new DB.CPPContext(_options);

            var task = await _db.ScheduledTasks
                                .Where(x => x.APIMethod == "ClearSessions")
                                .FirstOrDefaultAsync();

            await StartTask(_db, task);

            try {

                var sm = new SessionsManagement(_options, _emailService);
                var result = await sm.ClearSessions();

                await EndTask(_db, task);

            }
            catch (Exception ex) {
                await CaptureTaskError(_db, task, ex);
            }


            return true;
        }

        public async Task<bool> ResetDemoAccount() {
            using var _db = new DB.CPPContext(_options);

            var task = await _db.ScheduledTasks
                                .Where(x => x.APIMethod == "ResetDemoAccount")
                                .FirstOrDefaultAsync();

            await StartTask(_db, task);

            try {

                var da = new DemoAccount(_options, _emailService);
                var result = await da.Reset();

                await EndTask(_db, task);

            }
            catch (Exception ex) {
                await CaptureTaskError(_db, task, ex);
            }


            return true;
        }


        private async Task<bool> SendShipmentEmails()
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.ScheduledTask task = await db.ScheduledTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.APIMethod == nameof(SendShipmentEmails));

            await StartTask(db, task);

            try
            {
                var shipmentRepo = _serviceProvider.GetRequiredService<ShipmentRepo>();
                var result = await shipmentRepo.SendEmail(_emailService);

                await EndTask(db, task);
            }
            catch (Exception e)
            {
                await CaptureTaskError(db, task, e);
            }

            return true;
        }

        private async Task<bool> SendToAfterShip()
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.ScheduledTask task = await db.ScheduledTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.APIMethod == nameof(SendToAfterShip));

            await StartTask(db, task);

            try
            {
                TrackingActions actions = new(_options, _trackingService);
                var result = actions.SendOrders();

                await EndTask(db, task);
            }
            catch (Exception e)
            {
                await CaptureTaskError(db, task, e);
            }

            return true;
        }

        private async Task<bool> SendFailedTrackings()
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.ScheduledTask task = await db.ScheduledTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.APIMethod == nameof(SendFailedTrackings));

            await StartTask(db, task);

            try
            {
                var updates = new TrackingUpdates(_options, _emailService);
                var result = await updates.SendTrackingReport(TrackingStatus.CannotBeDelivered);

                await EndTask(db, task);
            }
            catch (Exception e)
            {
                await CaptureTaskError(db, task, e);
            }

            return true;
        }

        private async Task<bool> CleanUpEmailLog()
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.ScheduledTask task = await db.ScheduledTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.APIMethod == nameof(CleanUpEmailLog));

            await StartTask(db, task);

            try
            {
                var emailLogRepo = _serviceProvider.GetRequiredService<EmailLogRepo>();
                await emailLogRepo.CleanUp();

                await EndTask(db, task);
            }
            catch (Exception e)
            {
                await CaptureTaskError(db, task, e);
            }

            return true;
        }

        private async Task<bool> CleanUpNotificationHistory()
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.ScheduledTask task = await db.ScheduledTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.APIMethod == nameof(CleanUpNotificationHistory));

            await StartTask(db, task);

            try
            {
                var notificationHistoryRepo = _serviceProvider.GetRequiredService<NotificationHistoryRepo>();
                await notificationHistoryRepo.CleanUp();

                await EndTask(db, task);
            }
            catch (Exception e)
            {
                await CaptureTaskError(db, task, e);
            }

            return true;
        }

        private async Task<bool> RemoveCustomItems()
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.ScheduledTask task = await db.ScheduledTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.APIMethod == nameof(RemoveCustomItems));

            await StartTask(db, task);

            try
            {
                CustomItemsActions actions = new(_options);
                await actions.RemoveCustomItems();

                await EndTask(db, task);
            }
            catch (Exception e)
            {
                await CaptureTaskError(db, task, e);
            }

            return true;
        }

        private async Task<bool> InitEComplianceLocations()
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.ScheduledTask task = await db.ScheduledTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.APIMethod == nameof(InitEComplianceLocations));

            await StartTask(db, task);

            try
            {
                var locationRepo = _serviceProvider.GetRequiredService<LocationRepo>();
                await locationRepo.InitEComplianceLocations();

                await EndTask(db, task);
            }
            catch (Exception e)
            {
                await CaptureTaskError(db, task, e);
            }

            return true;
        }

        private async Task<bool> CleanUpNetSuiteExportFiles()
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.ScheduledTask task = await db.ScheduledTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.APIMethod == nameof(CleanUpNetSuiteExportFiles));

            await StartTask(db, task);

            try
            {
                var netSuiteRepo = _serviceProvider.GetRequiredService<NetSuiteRepo>();
                await netSuiteRepo.CleanUpExportFiles();

                await EndTask(db, task);
            }
            catch (Exception e)
            {
                await CaptureTaskError(db, task, e);
            }

            return true;
        }

        private async Task<bool> MigrateAddressGroups()
        {
            await using DB.CPPContext db = new(_options);

            DB.Entities.ScheduledTask task = await db.ScheduledTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.APIMethod == nameof(MigrateAddressGroups));

            await StartTask(db, task);

            try
            {
                var addressGroupRepo = _serviceProvider.GetRequiredService<AddressGroupRepo>();
                await addressGroupRepo.MigrateAddressGroups();

                await EndTask(db, task);
            }
            catch (Exception e)
            {
                await CaptureTaskError(db, task, e);
            }

            return true;
        }
    }
}
