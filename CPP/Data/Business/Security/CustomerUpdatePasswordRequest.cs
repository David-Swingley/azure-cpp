using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Security {
    public class CustomerUpdatePasswordRequest {
        public string Email { get; set; }
        public string Password { get; set; }
        public string NewPassword { get; set; }
        public string NewPasswordConfirm { get; set; }
    }
}
