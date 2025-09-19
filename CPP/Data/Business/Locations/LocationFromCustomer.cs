using System;
using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.Locations
{
    public class LocationFromCustomer
    {
        [Required]
        public long LocationId { get; set; }

        [Required]
        public long CustomerId { get; set; }

        public string Name { get; set; }

        public string Attention { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Zip { get; set; }

        public string Phone { get; set; }

        public byte? PlanYear { get; set; } = 1;

        public DateTime DesiredShipDate { get; set; }

        public byte EnglishQuantity { get; set; }

        public string EnglishProduct { get; set; }

        public byte SpanishQuantity { get; set; }

        public string SpanishProduct { get; set; }

        public string SpecialInstructions { get; set; }

        public bool HasInitialAddress { get; set; }

        public string NameExtra { get; set; }

        public string AttentionExtra { get; set; }

        public string Address1Extra { get; set; }

        public string Address2Extra { get; set; }

        public string CityExtra { get; set; }

        public string StateExtra { get; set; }

        public string ZipExtra { get; set; }
    }
}
