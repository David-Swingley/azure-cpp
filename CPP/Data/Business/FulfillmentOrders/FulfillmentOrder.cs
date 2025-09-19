using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.CustomerLogins;
using CPP.Data.Business.Items;
using CPP.Data.Business.NetSuite;
using CPP.Data.Business.ShippedOrders;

using Newtonsoft.Json;

namespace CPP.Data.Business.FulfillmentOrders
{
    // Rename the properties very carefully
    public class FulfillmentOrder : INetSuiteOrder
    {
        [Required]
        public long FulfillmentOrderId { get; set; }

        [Required]
        public long LocationId { get; set; }

        [Required]
        public long CustomerId { get; set; }

        [Required]
        public int FulfillmentOrderType { get; set; }

        public DateTime RequestDate { get; set; }

        public string InvoiceNumber { get; set; }

        [Required]
        public string Name { get; set; }

        public string Attention { get; set; }

        [Required]
        public string Address1 { get; set; }

        public string Address2 { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        public string Zip { get; set; }

        public string Phone { get; set; }

        public string ShippingCarrier { get; set; }

        public string CustomCode { get; set; }

        [Obsolete("Use AddressGroup instead")]
        public string AddressBillingGroup { get; }

        public long? AddressGroupId { get; set; }

        public string PurchaseOrder { get; set; }

        public string SpecialInstructions { get; set; }

        public decimal? ShippingCost { get; set; }

        public bool IsRenewal { get; set; }

        public string CustomerMemo { get; set; }

        public string CustomerNotes { get; set; }

        public List<CustomerLogin> Emails { get; set; } = new();

        public List<FulfillmentItem> Items { get; set; } = new();

        public List<AddressGroup> AddressGroups { get; set; } = new();

        [JsonIgnore]
        public List<DB.Entities.FulfillmentOrderItem> InternalItems { get; set; } = new();

        [JsonIgnore]
        public DB.Entities.Customer Customer { get; set; }

        [JsonIgnore]
        public DB.Entities.Location Location { get; set; }

        [JsonIgnore]
        public DB.Entities.AddressGroup AddressGroup { get; set; }

        [JsonIgnore]
        public long? EntityId => FulfillmentOrderId;

        [JsonIgnore]
        public int OrderType => FulfillmentOrderType switch 
        {
            (int) FulfillmentOrders.FulfillmentOrderType.Renewal => ShippedOrderType.Renewal.ToInt(),
            (int) FulfillmentOrders.FulfillmentOrderType.eCompliance => ShippedOrderType.ECompliance.ToInt(),
            _ => throw new NotImplementedException()
        };
        
        [JsonIgnore]
        public bool IsInitial => false;

        [JsonIgnore]
        public ICollection<INetSuiteOrderItem> OrderItems => InternalItems.Cast<INetSuiteOrderItem>().ToList();
    }
}
