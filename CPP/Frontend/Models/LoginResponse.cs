using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CPP.Frontend.Models {
    public class LoginResponse {
        public string Status { get; set; }
        public string CustomerName { get; set; }
        public long CustomerId { get; set; }
        public long UserId { get; set; }
        public string Name { get; set; }
        public byte LoginType { get; set; }
        public string Key { get; set; }
        public string IntranetKey { get; set; }
        public string TelecommuteStates { get; set; }
        public string TelecommuteProvinces { get; set; }
        public bool UsesEmployeeEmails { get; set; }
    }
}
