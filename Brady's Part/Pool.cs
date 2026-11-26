using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Brady_s_Part
{
    internal class Pool
    {
        private Location location;
        private Temperature temperature;

        public Pool()
        {
            location = new Location();
            temperature = new Temperature();
        }

        public Pool(double x, double y, double temp)
        {
            location = new Location(x, y);
            temperature = new Temperature(temp); 
        }


        public Location Location
        {
            get { return location; }
            set { location = value; }
        }

        public Temperature Temperature
        {
            get { return temperature; }
            set { temperature = value; }
        }

        public override string ToString()
        {
            return "The pool's location is " + location.X +"," +location.Y+ " and it's temperature is " + temperature.Temp;
        }


    }
}
