using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CPP.Data.Business.Uploads {
    public class ReturnsUpload {

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        public string OrderNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateShipped { get; set; }

        [Required]
        [MinLength(1)]
        public string Email { get; set; }

        [Required]
        [MinLength(1)]
        public string TrackingNumber { get; set; }

        public string Company { get; set; }
        public string Attention { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Exception { get; set; }

    }

    public class ReturnsUploadValidated : ReturnsUpload {
        public Boolean IsValid { get; set; } = false;

        public string ValidationMessage { get; set; }
    }

    public class ReturnsUploadResult {
        public int RecordsAdded { get; set; } = 0;
    }
}
