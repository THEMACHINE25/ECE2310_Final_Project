using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brady_s_Part
{
    internal class Temperature
    {
        private double temp;

        public Temperature()
        { temp = 0; }

        public Temperature(double a)
        {
             temp = a; 
        }

        public double Temp
        {
            get { return temp; }
            set { temp = value; }
        }




    }
}
