using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using CPP.Data.DB.Entities;

namespace CPP.Data.Business.Locations {
    public class ItemCountFromCustomer {
        public int ItemId { get; set; }
        public short Quantity { get; set; } = 0;

    }
}
