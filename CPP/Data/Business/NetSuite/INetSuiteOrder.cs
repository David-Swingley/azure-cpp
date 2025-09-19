using System;
using System.Collections.Generic;

using CPP.Data.DB.Entities;

namespace CPP.Data.Business.NetSuite
{
    public interface INetSuiteOrder
    {
        long? EntityId { get; }
        
        int OrderType { get; }
        
        bool IsInitial { get; }

        string Name { get; }

        string Attention { get; }

        string Address1 { get; }

        string Address2 { get; }

        string City { get; }

        string State { get; }

        string Zip { get; }

        string Phone { get; }

        public string InvoiceNumber { get; }

        public string ShippingCarrier { get; }

        public string CustomCode { get; }

        [Obsolete("Use AddressGroup instead")]
        public string AddressBillingGroup { get; }

        public string PurchaseOrder { get; }

        public decimal? ShippingCost { get; }

        bool IsRenewal { get; }

        Customer Customer { get; }

        Location Location { get; }

        AddressGroup AddressGroup { get; }

        ICollection<INetSuiteOrderItem> OrderItems { get; }
    }
}