using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CPP.API.Helper {
    internal class CPPProblemDetails : ProblemDetails {
        public string StackTrace { get; set; }
        public string TraceId { get; set; }
    }
}
