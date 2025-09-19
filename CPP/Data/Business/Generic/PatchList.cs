using Microsoft.AspNetCore.JsonPatch;
using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Generic {
    public class PatchList {
        public long Id { get; set; }

        public JsonPatchDocument Patch { get; set; }
    }
}
