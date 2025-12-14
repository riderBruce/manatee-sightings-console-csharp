using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManateeSightingPractice3
{
    internal class SightingManager
    {
        ManateeSighting[] Sightings { get; set; }
        ManateeSighting Top = new ManateeSighting();

        public SightingManager() { }
        public void BuildArray(string[] locations, string[,] dates, int[,] numbers)
        {
            Sightings = new ManateeSighting[dates.GetLength(0)];

            for (int i = 0; i < dates.GetLength(0); i++)
            {
                string _location = locations[i];
                string[] _dates = new string[dates.GetLength(1)];
                int[] _numbers = new int[dates.GetLength(1)];
                for (int j = 0; j < dates.GetLength(1); j++)
                {
                    _dates[j] = dates[i, j];
                    _numbers[j] = numbers[i, j];
                }
                ManateeSighting sighting = new ManateeSighting(_location, _dates, _numbers);
                sighting.Compute();
                Sightings[i] = sighting;
            }
        }
        public void Compute()
        {
            Top = GetTop();
        }
        private ManateeSighting GetTop()
        {
            int index = 0;
            double highest = 0;
            for (int i = 0; i < Sightings.Length; i++)
            {
                if (highest < Sightings[i].Average)
                {
                    highest = Sightings[i].Average;
                    index = i;
                }
            }
            return Sightings[index];
        }
        public override string ToString()
        {
            string str = "";
            foreach (var s in Sightings) { str += s.ToString(); }
            str += $"Highest Place: {Top.Location}\n";
            return str;
        }
    }
}
