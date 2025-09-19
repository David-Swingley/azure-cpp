using System;
using System.Collections.Generic;
using System.Text;

namespace CPP.Data.Business.Billing {
    public class InvoiceDataTemplate {
        public Header Header { get; set; } = new Header();
        public BillTo BillTo { get; set; } = new BillTo();

        public List<InvoiceItem> Products { get; set; } = new List<InvoiceItem>();
        public Totals Totals { get; set; } = new Totals();
    }

    public class Header {
        public bool IsInvoice { get; set; } = false;
        public string Number { get; set; }
        public string SpecialInstructions { get; set; }
        public int Term { get; set; } = 30;
    }

    public class BillTo {
        public string Name { get; set; }
        public string Attention { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }

    public class Totals {
        public decimal Subtotal { get; set; } = 0.00m;
        public decimal Shipping { get; set; } = 0.00m;
        public decimal SalesTax { get; set; } = 0.00m;
        public decimal Total { get; set; } = 0.00m;
    }

    public class InvoiceItem {
        public int Quantity { get; set; } = 0;
        public string ItemNumber { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; } = 0.00m;
        public decimal Total { get; set; } = 0.00m;
    }
}
