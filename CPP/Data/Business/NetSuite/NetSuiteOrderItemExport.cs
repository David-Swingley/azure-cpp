using System;
using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.NetSuite
{
    public class NetSuiteOrderItemExport
    {
        [Required]
        [Range(1,999)]
        public int Qty { get; set; }
        
        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        public string Item { get; set; }
        
        [Required]
        [MinLength(1)]
        [MaxLength(255)]
        public string Desc { get; set; }
        
        public decimal Price { get; set; }
        public NetSuiteOrderExport Order { get; set; }
    }
}
