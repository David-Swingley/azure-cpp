namespace CPP.Data.Business.Tasks
{
    public static class TaskMapper
    {
        public static ScheduledTask Map(DB.Entities.ScheduledTask task) =>
            new()
            {
                ScheduledTaskId = task.ScheduledTaskId,
                Name = task.Name,
                Description = task.Description,
                APIMethod = task.APIMethod,
                Interval = task.Interval,
                Active = task.Active,
                Status = task.Status,
                LastExecutionTimestamp = task.LastExecutionTimestamp,
                LastErrorMessage = task.LastErrorMessage,
                InDev = task.InDev,
            };
    }
}
