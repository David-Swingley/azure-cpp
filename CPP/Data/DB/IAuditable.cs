using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.DB {
    public interface IAuditable {
        public long CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public long ModifiedBy { get; set; }

        public DateTime ModifiedDate { get; set; }
    }
}
