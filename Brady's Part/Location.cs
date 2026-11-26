using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brady_s_Part
{
    internal class Location
    {
        private double x;
        private double y;

        public Location()
        { x = 0;
            y = 0;
        }

        public Location(double a, double b)
        {
            x = a;
            y = b;
        }

        public double X
        {
            get { return x; }
            set { x = value; }
        }
        public double Y
        {
            get { return y; }
            set { y = value; }
        }
    }
}
