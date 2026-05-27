using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZukeBAL
{
    public class ZukeServiceData
    {
        public int PKID { get; set; }
        //HEADER DATA MUST BE PROVIDED 
        public string UserLogin { get; set; }
        public string UserPassword { get; set; }
        public string ServiceProviderLogin { get; set; }
        public string Verb { get; set; }
        public bool IsNewLogin { get; set; }

        //RESPONSE DATA
        public string ErrorMessage { get; set; }
        public string RequestStatus { get; set; }

        //BODY DATA
        public List<string> ListServices { get; set; }
        public string UserCountry { get; set; }
        public string UserLocality { get; set; }
        public string UserAdminArea { get; set; }

        public string UserRequestedService { get; set; }
        public List<ServiceProvider> ServiceProviders { get; set; }

        public List<ServiceOrder> ServiceOrders { get; set; }

        public PaymentInfo PaymentInfo { get; set; }

        public string SelectedCountryCode { get; set; }

        public List<string> Countries { get; set; }
        public List<string> CountryCodes { get; set; }
        public List<string> CountryStates { get; set; }




    }
}
