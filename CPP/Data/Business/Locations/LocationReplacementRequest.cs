using Microsoft.AspNetCore.JsonPatch;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Locations {
    public class LocationReplacementRequest {

        public long LocationId { get; set; } = 0;

        public JsonPatchDocument EditPatch { get; set; }

        public List<LocationReplacementRequestItem> Items { get; set; } = new List<LocationReplacementRequestItem>();

        public bool NoBill { get; set; } = false;
    }

    public class LocationReplacementRequestItem {
        public int ItemId { get; set; }
        public short Quantity { get; set; } = 0;
    }

}
