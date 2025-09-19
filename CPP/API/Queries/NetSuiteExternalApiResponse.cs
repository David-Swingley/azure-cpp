using System.Collections.Generic;

namespace CPP.API.Queries;

public class NetSuiteExternalApiResponse
{
    public IList<NetSuiteExternalApiRecordStatus> Status { get; set; } = new List<NetSuiteExternalApiRecordStatus>();
}