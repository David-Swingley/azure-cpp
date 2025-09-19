using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CPP.Data.Business.Uploads {
    public class AutoItemUpload {

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        [Display(Name = "Name", Description = "Sets the name for the auto item.", Prompt = "Unique auto item name")]
        public string Name { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(150)]
        [Display(Name = "Description", Description = "Sets the description for the auto item.", Prompt = "Description for auto item")]
        public string Description { get; set; }


        public long? CustomerId { get; set; }

        [MaxLength(2)]
        public string State { get; set; }

        public string ZipCodes { get; set; }


        [Required]
        [MinLength(1)]
        public string Items { get; set; }
    }

    public class AutoItemUploadValidated : AutoItemUpload {
        public Boolean IsValid { get; set; } = false;

        public string ValidationMessage { get; set; }
    }

    public class AutoItemUploadResult {
        public int RecordsAdded { get; set; } = 0;
    }
}
