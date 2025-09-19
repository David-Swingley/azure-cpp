using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Security {
    public class WebUpdatePasswordRequest {
        public string Username { get; set; }
        public string Password { get; set; }
        public string NewPasswordOne { get; set; }
        public string NewPasswordTwo { get; set; }
    }
}
