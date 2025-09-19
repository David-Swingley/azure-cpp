using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.Locations
{
    public class LocationInitialAddress
    {
        [Required]
        public long LocationInitialAddressId { get; set; }

        [Required]
        public long LocationId { get; set; }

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
    }
}
