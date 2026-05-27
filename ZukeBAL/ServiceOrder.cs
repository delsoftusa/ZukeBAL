using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZukeBAL
{
    public class ServiceOrder
    {
        public long PKID { get; set; }

        public string ServiceProviderLogin { get; set; }

        public string ServiceRequesterLogin { get; set; }

        public string Services { get; set; }

        public DateTime? ServiceRequestedDateTime { get; set; }

        public bool IsServiceAcceptedByProvider { get; set; }

        public DateTime? ServiceAcceptanceDateTime { get; set; }

        public bool IsServiceCompletedByProvider { get; set; }

        public DateTime? ServiceCompletionDateTime { get; set; }

        public int ServiceRequesterRating { get; set; }

        public string ServiceRequesterComment { get; set; }

        public string ServiceProviderComment { get; set; }

        public int ServiceStatus { get; set; }
        public string RequesterAddress { get; set; }

        public string RequesterName { get; set; }
        public string ProviderPhone { get; set; }
        public string OrderRetrievedFor { get; set; }

        public string OfferRateType { get; set; }
        public decimal? OfferQuote { get; set; }
        public string OfferCondition { get; set; }
        public string DeclineReason { get; set; }
        public string UserType { get; set; }

    }

}
