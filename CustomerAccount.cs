using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_EF05
{
    internal class CustomerAccount
    {
        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

        public int AccountNumber { get; set; }

        public Account Account { get; set; }

        public string OwnershipType { get; set; }

        public DateTime OwnershipStartDate { get; set; }

        public string AccountStatus { get; set; }
    }
}
