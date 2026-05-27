using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZukeBAL
{
    public class PaymentInfo
    {
        public long PKID { get; set; }

        public string Login { get; set; }

        public string NameOnCard { get; set; }

        public string CardNumber { get; set; }

        public string CardType { get; set; }

        public string ExpiryMonth { get; set; }

        public string ExpiryYear { get; set; }

        public string CVV { get; set; }

        public bool IsActive { get; set; }

        public DateTime LastUpdate { get; set; }

        public string Comment { get; set; }

    }

}
