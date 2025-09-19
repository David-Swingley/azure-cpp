using System.Collections.Generic;

using Newtonsoft.Json;

namespace CPP.Data.Business.Pricing
{
    public class Pricing
    {
        public long PricingId { get; set; }

        public long CustomerId { get; set; }

        [JsonProperty(PropertyName = "fed1yr")]
        public decimal Fed1yr { get; set; }

        [JsonProperty(PropertyName = "cpp501yr")]
        public decimal Cpp501yr { get; set; }

        [JsonProperty(PropertyName = "cpp601yr")]
        public decimal Cpp601yr { get; set; }

        [JsonProperty(PropertyName = "cpp801yr")]
        public decimal Cpp801yr { get; set; }

        [JsonProperty(PropertyName = "fed2yr")]
        public decimal Fed2yr { get; set; }

        [JsonProperty(PropertyName = "cpp502yr")]
        public decimal Cpp502yr { get; set; }

        [JsonProperty(PropertyName = "cpp602yr")]
        public decimal Cpp602yr { get; set; }

        [JsonProperty(PropertyName = "cpp802yr")]
        public decimal Cpp802yr { get; set; }

        [JsonProperty(PropertyName = "fed3yr")]
        public decimal Fed3yr { get; set; }

        [JsonProperty(PropertyName = "cpp503yr")]
        public decimal Cpp503yr { get; set; }

        [JsonProperty(PropertyName = "cpp603yr")]
        public decimal Cpp603yr { get; set; }

        [JsonProperty(PropertyName = "cpp803yr")]
        public decimal Cpp803yr { get; set; }

        [JsonProperty(PropertyName = "preorder")]
        public decimal Preorder { get; set; }

        [JsonProperty(PropertyName = "newOrderShippingCost")]
        public decimal NewOrderShippingCost { get; set; }

        [JsonProperty(PropertyName = "replacementShippingCost")]
        public decimal ReplacementShippingCost { get; set; }

        [JsonProperty(PropertyName = "preOrderShippingCost")]
        public decimal PreOrderShippingCost { get; set; }

        [JsonProperty(PropertyName = "canadianShippingCost")]
        public decimal CanadianShippingCost { get; set; }

        [JsonProperty(PropertyName = "canadianRevisionCost")]
        public decimal CanadianRevisionCost { get; set; }

        [JsonProperty(PropertyName = "eComplianceSingle")]
        public decimal EComplianceSingle { get; set; }

        [JsonProperty(PropertyName = "eComplianceAllUS")]
        public decimal EComplianceAllUS { get; set; }

        [JsonProperty(PropertyName = "eComplianceAllCA")]
        public decimal EComplianceAllCA { get; set; }
        
        [JsonProperty(PropertyName = "replacement50")]
        public decimal Replacement50 { get; set; }

        public List<PricingItem> Items { get; set; } = new();
        
        public List<PricingHistory> PricingHistories { get; set; } = new();

        public Dictionary<string, List<PricingProratedTier>> ProratedPrices { get; set; } = new();
    }
}
