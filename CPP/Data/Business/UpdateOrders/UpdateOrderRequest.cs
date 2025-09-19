using System.Collections.Generic;

using Microsoft.AspNetCore.JsonPatch;

namespace CPP.Data.Business.UpdateOrders
{
    public class UpdateOrderRequest
    {
        public long LocationId { get; set; }

        public JsonPatchDocument EditPatch { get; set; }

        public List<UpdateOrderRequestItem> Items { get; set; } = new();

        public bool NoBill { get; set; }
    }
}
