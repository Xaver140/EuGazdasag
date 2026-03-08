using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using EuGazdasag.Models;

namespace EuGazdasag.Services
{
    public class DataAnalyzer
    {
        public void Gdpadatok(List<EconomicData> data)
        {
            var maxGdp = data.OrderByDescending(x => x.GdpGrowth).First();
            var minGdp = data.OrderBy(x => x.GdpGrowth).First();

            var maxInfl = data.OrderByDescending(x => x.Inflation).First();
            var minInfl = data.OrderBy(x => x.Inflation).First();


            Console.WriteLine("\n\n------------------------------------");
            Console.WriteLine("GDP NÖVEKEDÉS SZÉLSŐÉRTÉKEK");
            Console.WriteLine("------------------------------------");
            Console.WriteLine("LEGNAGYOBB GDP NÖVEKEDÉS:");
            Console.WriteLine($"Ország: {maxGdp.CountryName}");
            Console.WriteLine($"Év: {maxGdp.Year.Year}");
            Console.WriteLine($"GDP növekedés: {maxGdp.GdpGrowth}%");
            Console.WriteLine();
            Console.WriteLine("LEGKISEBB GDP NÖVEKEDÉS:");
            Console.WriteLine($"Ország: {minGdp.CountryName}");
            Console.WriteLine($"Év: {minGdp.Year.Year}");
            Console.WriteLine($"GDP növekedés: {minGdp.GdpGrowth}%");
            Console.WriteLine();
            Console.WriteLine("------------------------------------");
            Console.WriteLine("INFLÁCIÓ SZÉLSŐÉRTÉKEK");
            Console.WriteLine("------------------------------------");
            Console.WriteLine("LEGNAGYOBB INFLÁCIÓ:");
            Console.WriteLine($"Ország: {maxInfl.CountryName}");
            Console.WriteLine($"Év: {maxInfl.Year.Year}");
            Console.WriteLine($"Infláció: {maxInfl.Inflation}%");
            Console.WriteLine();
            Console.WriteLine("LEGKISEBB INFLÁCIÓ:");
            Console.WriteLine($"Ország: {minInfl.CountryName}");
            Console.WriteLine($"Év: {minInfl.Year.Year}");
            Console.WriteLine($"Infláció: {minInfl.Inflation}%");
        }
        //-------------------------------------------------------------------------------------------------------------------------
        public AverageInflation[] AtlagInflacio(List<EconomicData> data)
        {
            var result = data.GroupBy(x => x.CountryName).Select(g => new AverageInflation
                {
                    CountryName = g.Key,
                    AverageInflationRate = g.Average(x => x.Inflation)
                })
                .OrderByDescending(x => x.AverageInflationRate)
                .ToArray();

            return result;
        }
        public void AtlagInflacioKiiras(AverageInflation[] avg)
        {
            Console.WriteLine("\n\n----------------------------------------");
            Console.WriteLine("ÁTLAGOS ÉVES INFLÁCIÓ (2019-2025)");
            Console.WriteLine("------------------------------------------");

            foreach (var item in avg)
            {
                Console.WriteLine($"{item.CountryName}: {item.AverageInflationRate:F2}%");
            }
        }
        //---------------------------------------------------------------------------------------------------------------------------
        public void AvgEUGdp(List<EconomicData> data)
        {
            var eves = data.GroupBy(x => x.Year.Year).OrderBy(x => x.Key);

            Console.WriteLine("\n\n---------------------------------------");
            Console.WriteLine("EU ÁTLAGOS GDP NÖVEKEDÉS ÉVENKÉNT");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Év\tGDP növekedés (%)");
            Console.WriteLine("---------------------------------------");

            foreach (var ev in eves)
            {
                double avg = ev.Average(x => x.GdpGrowth);
                Console.WriteLine($"{ev.Key}\t{avg:F2}");
            }
        }
        //-------------------------------------------------------------------------------------------------------------------------
        /*public void OrszagLekerdezes(AverageInflation[] avg)
        {
            Console.Write("\nKérjük, adja meg egy ország nevét: ");
            string orszag = Console.ReadLine().ToLower();

            var result = avg.FirstOrDefault(x => x.CountryName.ToLower() == orszag);

            if (result == null)
            {
                Console.WriteLine($"A(z) '{orszag}' ország nem található!");
            }
            else
            {
                Console.WriteLine($"Ország: {result.CountryName}");
                Console.WriteLine($"Átlagos infláció: {result.AverageInflationRate:F2}%");
            }
        }*/
    }
}
