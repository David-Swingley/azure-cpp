using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.PDFShipments {
    public class PDFShipment {
        [Required]

        public long PDFShipmentId { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(100)]
        [Display(Name = "Name", Description = "Sets the name for the pdf update.", Prompt = "Unique pdf update name")]

        public string Name { get; set; }

        [MaxLength(255)]
        [Display(Name = "Description", Description = "PDF update description.", Prompt = "Informative description for the pdf update")]

        public string Description { get; set; }

        public DateTime? CreatedDate { get; set; }

        public bool EmailSent { get; set; } = false;

        public string EmailTemplate { get; set; }

        public string State { get; set; }
    }
}
