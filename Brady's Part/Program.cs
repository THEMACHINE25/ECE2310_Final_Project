using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brady_s_Part
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pool[] seven = new Pool[7];
            seven[0] = new Pool(1, 6,89);

            Console.WriteLine(seven[0].ToString());
        }
    }
}
