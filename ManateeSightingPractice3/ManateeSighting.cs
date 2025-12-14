using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManateeSightingPractice3
{
    internal class ManateeSighting
    {
        private string[] _month = {
            "Jan", "Feb", "Mar", "Apr", "May","Jun",
            "Jul", "Aug", "Sep", "Oct", "Nov","Dec"
        };
        public string Location { get; set; }
        public string[] Dates { get; set; }
        public int[] Numbers { get; set; }
        public string PeakDate { get; private set; }
        public int PeakNumber { get; private set; }
        public string[] Month {  get; private set; }
        public double Average {  get; private set; }

        public ManateeSighting() { }
        public ManateeSighting(string location, string[] dates, int[] numbers)
        {
            Location = location;
            Dates = new string[dates.Length];
            Numbers = new int[numbers.Length];

            for (int i = 0; i < dates.Length; i++)
            {
                Dates[i] = dates[i];
                Numbers[i] = numbers[i];
            }
        }

        public void Compute()
        {
            (PeakDate, PeakNumber) = FindPeak();
            Month = GetMonths();
            Average = GetAverage();
        }

        private (string, int) FindPeak()
        {
            string peakDate = Dates[0];
            int peakNumber = Numbers[0];
            for (int i = 0; i < Dates.Length; i++)
            {
                if (peakNumber < Numbers[i])
                {
                    peakDate = Dates[i];
                    peakNumber = Numbers[i];
                }
            }
            return (peakDate, peakNumber);
        }
        private string[] GetMonths()
        {
            string[] month = new string[Dates.Length];
            for(int i=0; i<Dates.Length; i++)
            {
                string[] parts = Dates[i].Split('/');
                int mon = int.TryParse(parts[0], out int temp) ? temp: 1;
                month[i] = _month[mon-1];
            }
            return month;
        }
        private double GetAverage()
        {
            int sum = 0;
            foreach (int i in Numbers) { sum += i; }
            return (double)sum / Numbers.Length;
        }

        public override string ToString()
        {
            string str = "";
            str += $"Location : {Location}\n";
            for (int i=0; i < Dates.Length; i++)
            {
                str += $"{i + 1}: \t {Dates[i]} \t {Month[i]} \t {Numbers[i]}\n";
            }
            str += $"Average: {Average:F2} \nPeakDate: {PeakDate} \nPeakNumber: {PeakNumber}\n\n";
            return str;
        }
    }
}
