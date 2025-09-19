using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Generic {
    public class EmailGroup {
        public long LocationId { get; set; }
        public long CustomerId { get; set; }

        public List<EmailGroupItem> Emails { get; set; } = new List<EmailGroupItem>();

    }

    public class EmailGroupItem {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool SendNotification { get; set; } = false;
    }
}
