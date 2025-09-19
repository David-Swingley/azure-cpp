using System;
    
namespace CPP.Data.Business.Generic
{
    public class SearchRequest
    {
        public string Query { get; set; }

        public string Filter { get; set; }
        
        public DateTime? StartDate { get; set; }
        
        public DateTime? EndDate { get; set; }
    }
}
