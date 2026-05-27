using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZukeBAL
{
    public class ServiceOrderStatus
    {
        //SERVICE STATUS: 0= NEW, 1=OFFERED BY SERVICE PROVIDER, 2 = ACCEPTED BY REQUESTER, 3 = COMPLETED, 4 = RATED, 5 = DECLINED
        public static readonly string NEW = "NEW";
        public static readonly string QUOTED_BY_PROVIDER = "QUOTED_BY_PROVIDER";
        public static readonly string ACCEPTED_BY_REQUESTER = "ACCEPTED_BY_REQUESTER";
        public static readonly string COMPLETED_BY_PROVIDER = "COMPLETED_BY_PROVIDER";
        public static readonly string RATED_BY_REQUESTER = "RATED_BY_REQUESTER";
        public static readonly string DECLINED_BY_REQUESTER = "DECLINED_BY_REQUESTER";
        public static readonly string DECLINED_BY_PROVIDER = "DECLINED_BY_PROVIDER";
        public static readonly string ORDER_CLOSED = "ORDER_CLOSED";

        public static string GetServiceOrderStatus(int intCode)
        {
            string OrderStatus = string.Empty;

            switch(intCode)
            {
                case 0:
                    {
                        OrderStatus = NEW;
                        break;
                    }
                case 1:
                    {
                        OrderStatus = QUOTED_BY_PROVIDER;
                        break;
                    }
                case 2:
                    {
                        OrderStatus = ACCEPTED_BY_REQUESTER;
                        break;
                    }
                case 3:
                    {
                        OrderStatus = COMPLETED_BY_PROVIDER;
                        break;
                    }
                case 4:
                    {
                        OrderStatus = RATED_BY_REQUESTER;
                        break;
                    }
                case 5:
                    {
                        OrderStatus = DECLINED_BY_REQUESTER;
                        break;
                    }
                case 6:
                    {
                        OrderStatus = DECLINED_BY_PROVIDER;
                        break;
                    }
                case 7:
                    {
                        OrderStatus = ORDER_CLOSED;
                        break;
                    }
            }
            return OrderStatus;
        }

    }
}
