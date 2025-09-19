using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.Shipments
{
    public class Shipment
    {
        [Required]
        public long ShipmentId { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(100)]
        [Display(Name = "Name", Description = "Sets the name for the shipment.", Prompt = "Unique shipment name")]
        public string Name { get; set; }

        [MaxLength(255)]
        [Display(Name = "Description", Description = "Shipment description.", Prompt = "Informative description for the shipment")]
        public string Description { get; set; }

        public string ItemGroupIDs { get; set; }

        public string ItemIDs { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? LastRunDate { get; set; }

        [MaxLength(50)]
        public string QtrState { get; set; }

        [MaxLength(10)]
        public string QtrMonth { get; set; }

        public short? QtrYear { get; set; }

        [MaxLength(255)]
        public string QtrReason { get; set; }

        public string QtrDescription { get; set; }

        [Required]
        [Display(Name = "Display on Homepage")]
        public bool ShowOnHomepage { get; set; }

        public bool EmailSent { get; set; }

        public DateTime? EmailDate { get; set; }

        public string EmailTemplate { get; set; }

        public string EmailSentTo { get; set; }

        public string EmailSentToFailed { get; set; }

        public bool EmailRequested { get; set; }

        public string ComplianceCode { get; set; }

        public int ItemGroupCount =>
            !string.IsNullOrWhiteSpace(ItemGroupIDs)
                ? ItemGroupIDs.Split('|', StringSplitOptions.RemoveEmptyEntries).Length
                : 0;

        public int ItemCount =>
            !string.IsNullOrWhiteSpace(ItemIDs)
                ? ItemIDs.Split('|', StringSplitOptions.RemoveEmptyEntries).Length
                : 0;

        public IReadOnlyList<string> EmailSentToList =>
            !string.IsNullOrWhiteSpace(EmailSentTo)
                ? EmailSentTo.Split(',', StringSplitOptions.RemoveEmptyEntries)
                : Array.Empty<string>();

        public IReadOnlyList<string> EmailSentToFailedList =>
            !string.IsNullOrWhiteSpace(EmailSentToFailed)
                ? EmailSentToFailed.Split(',', StringSplitOptions.RemoveEmptyEntries)
                : Array.Empty<string>();
    }
}
