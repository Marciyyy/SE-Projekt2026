
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Linq;
using System.Threading.Tasks;

namespace SoftwareEngineering_v1
{
    public class Adress_Class
    {
        private String housnr;
        private String street;
        private String city;
        private String country;

        public Adress_Class(String housnrInput, string streetInput, string cityInput, string countryInput)
        {
            this.housnr = housnrInput;
            this.street = streetInput;
            this.city = cityInput;
            this.country = countryInput;
        }

        public String getHousnr()
        {
            return this.housnr;
        }

        public String getStreet()
        {
            return this.street;
        }

        public String getCity()
        {
            return this.city;
        }

        public String getCountry()
        {
            return this.country;
        }
    }
}


