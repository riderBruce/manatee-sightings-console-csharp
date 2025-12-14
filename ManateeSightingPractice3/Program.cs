using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManateeSightingPractice3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String[] locations = { "New West", "North Van", "Coquitlam" };
            String[,] dates =
            {
                { "01/02/25", "05/06/25", "07/23/24"  },
                { "01/02/25", "05/06/25", "07/23/24"  },
                { "02/02/25", "03/06/25", "07/23/24"  },
            };
            int[,] numbers =
            {
                 { 5, 8, 7 },
                 { 10, 6, 7 },
                 { 5, 5, 7 }
            };

            SightingManager manager = new SightingManager();
            manager.BuildArray(locations, dates, numbers);
            manager.Compute();

            Console.WriteLine(manager);
            Console.ReadKey();
        }


    }
}
