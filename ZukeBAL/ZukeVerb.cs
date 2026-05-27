using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZukeBAL
{
    public class ZukeVerb
    {
        public static readonly string VERIFY_USER_LOGIN = "VERIFY_USER_LOGIN";
        public static readonly string CREATE_USER_LOGIN = "CREATE_USER_LOGIN";
        public static readonly string UPDATE_USER_LOGIN = "UPDATE_USER_LOGIN";
        public static readonly string GET_SERVICE_LIST = "GET_SERVICE_LIST";
        public static readonly string ADD_SERVICEPROVIDERS_SERVICES = "ADD_SERVICEPROVIDERS_SERVICES";
        public static readonly string FIND_REQUESTED_SERVICE_PROVIDERS = "FIND_REQUESTED_SERVICE_PROVIDERS";
        public static readonly string SEND_SERVICE_REQUEST = "SEND_SERVICE_REQUEST";
        public static readonly string GET_PROVIDER_SERVICE_ORDERS = "GET_PROVIDER_SERVICE_ORDERS";
        public static readonly string GET_PROVIDER_SELECTED_SERVICE_ORDER = "GET_PROVIDER_SELECTED_SERVICE_ORDER";
        public static readonly string GET_USER_SELECTED_SERVICE_ORDER = "GET_USER_SELECTED_SERVICE_ORDER";
        public static readonly string GET_USER_SERVICE_ORDERS = "GET_USER_SERVICE_ORDERS";
        public static readonly string UPDATE_SERVICE_ORDER = "UPDATE_SERVICE_ORDER";
        public static readonly string GET_SERVICEPROVIDERS_SERVICES = "GET_SERVICEPROVIDERS_SERVICES";

        public static readonly string CREATE_UPDATE_PAYMENT_INFO = "CREATE_UPDATE_PAYMENT_INFO";
        public static readonly string GET_PAYMENT_INFO = "GET_PAYMENT_INFO";

        public static readonly string GET_COUNTRY_CODES = "GET_COUNTRY_CODES";
        public static readonly string GET_STATES = "GET_STATES";
    }
}
