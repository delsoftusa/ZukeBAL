using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZukeBAL
{
    public class ZukeLogin
    {
        public int PKID { get; set; }

        public bool IsNewLogin { get; set; }
        public string Login { get; set; }

        public string Password { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string PostCode { get; set; }

        public string Country { get; set; }

        public string Email { get; set; }
        public string LicenseNumber { get; set; }
        public byte[] UserImage { get; set; }

        public string Locality { get; set; }
        public string AdminArea { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string Phone { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime LastUpdate { get; set; }

        public DateTime LastLogin { get; set; }

        public short UserType { get; set; }
        public string ErrorMessage { get; set; }
        public string RequestStatus { get; set; }
        public string Verb { get; set; }

        public Int64 TotalRating { get; set; }
        public Int64 TotalPeopleRated { get; set; }
        public bool IsActive { get; set; }
    }
}
