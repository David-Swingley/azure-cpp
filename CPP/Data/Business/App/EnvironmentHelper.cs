using System;

namespace CPP.Data.Business.App
{
    public static class EnvironmentHelper
    {
        private const string MaintenanceModeVariableName = "MAINTENANCE_MODE";

        public static bool IsMaintenanceMode() =>
            Convert.ToBoolean(Environment.GetEnvironmentVariable(MaintenanceModeVariableName));
    }
}
