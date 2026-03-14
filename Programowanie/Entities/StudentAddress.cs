using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programowanie.Entities
{
    public class StudentAddress
    {
        public StudentAddress(string city, string street, string homeNr)
        {
            City = city;
            Street = street;
            HomeNr = homeNr;
        }

        public string City { get;set; }

        public string Street { get; set; }

        public string HomeNr { get; set; }
    }
}
