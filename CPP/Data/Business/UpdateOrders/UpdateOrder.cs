using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using CPP.Data.Business.AddressGroups;
using CPP.Data.Business.CustomerLogins;
using CPP.Data.Business.Items;

using Newtonsoft.Json;

namespace CPP.Data.Business.UpdateOrders
{
    public class UpdateOrder
    {
        [Required]
        public long UpdateOrderId { get; set; }

        [Required]
        public long LocationId { get; set; }

        [Required]
        public long CustomerId { get; set; }

        public DateTime RequestDate { get; set; }

        public string InvoiceNumber { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(150)]
        [Display(Name = "Name", Description = "Sets the name for the location.", Prompt = "Unique location name")]
        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string ShippingCarrier { get; set; }

        public string CustomCode { get; set; }

        public long? AddressGroupId { get; set; }

        public string PurchaseOrder { get; set; }

        public string SpecialInstructions { get; set; }

        public bool HasInitialAddress { get; set; }

        public decimal? ShippingCost { get; set; }

        public bool? DoNotBill { get; set; }

        public string CustomerMemo { get; set; }

        public string CustomerNotes { get; set; }

        public List<CustomerLogin> Emails { get; set; } = new();

        public List<FulfillmentItem> Items { get; set; }

        public List<AddressGroup> AddressGroups { get; set; } = new();

        [JsonIgnore]
        public List<DB.Entities.UpdateOrderItem> InternalItems { get; set; } = new();

        [JsonIgnore]
        public DB.Entities.Customer Customer { get; set; }
    }
}
