using System;
using System.Collections.Generic;

namespace CPP.Data.DB.Entities
{
    public partial class Pricing
    {
        public Pricing()
        {
            #region Generated Constructor
            #endregion
        }

        #region Generated Properties
        public long PricingId { get; set; }

        public long CustomerId { get; set; }

        public decimal Fed1yr { get; set; }

        public decimal Cpp501yr { get; set; }

        public decimal Cpp601yr { get; set; }

        public decimal Fed2yr { get; set; }

        public decimal Cpp502yr { get; set; }

        public decimal Cpp602yr { get; set; }

        public decimal Fed3yr { get; set; }

        public decimal Cpp503yr { get; set; }

        public decimal Cpp603yr { get; set; }

        public decimal NewOrderShippingCost { get; set; }

        public decimal ReplacementShippingCost { get; set; }

        public decimal Preorder { get; set; }

        public decimal PreOrderShippingCost { get; set; }

        public decimal Cpp801yr { get; set; }

        public decimal Cpp802yr { get; set; }

        public decimal Cpp803yr { get; set; }

        public decimal CanadianShippingCost { get; set; }

        public decimal EComplianceSingle { get; set; }

        public decimal EComplianceAllUS { get; set; }

        public decimal EComplianceAllCA { get; set; }

        public decimal Replacement50 { get; set; }

        public decimal CanadianRevisionCost { get; set; }

        #endregion

        #region Generated Relationships
        public virtual Customer Customer { get; set; }

        #endregion

    }
}
