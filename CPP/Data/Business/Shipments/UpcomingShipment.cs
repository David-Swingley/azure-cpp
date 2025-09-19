using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using CPP.Data.DB.Entities;
using CPP.Data.Business.CustomerLogins;
using System.Runtime.CompilerServices;

namespace CPP.Data.Business.Shipments {
    public class UpcomingShipment {
        public string Month { get; set; }
        public short? Year { get; set; }
        public string State { get; set; }
        public string Reason { get; set; }
        public string Description { get; set; }
    }
}
