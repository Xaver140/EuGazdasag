using EuGazdasag.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace EuGazdasag.Services
{
    public class CsvReader
    {
        public List<EconomicData> adatlista = new List<EconomicData>();
        public void Olvas(string filepath)
        {
            try
            {
                using (StreamReader sr = new StreamReader(filepath))
                {
                    sr.ReadLine();
                    while(!sr.EndOfStream)
                    {
                        
                        try
                        {
                            string sor = sr.ReadLine();
                            if (string.IsNullOrEmpty(sor))
                                continue;
                            string[] felbont = sor.Split(';');
                            int year = int.Parse(felbont[0]);
                            if (year < 2019 || year > 2025)
                                continue;
                            string orszag = felbont[1];

                            double gdp = double.Parse(felbont[2].Replace("%", "").Replace(",", "."), CultureInfo.InvariantCulture);
                            double inflation = double.Parse(felbont[3].Replace("%", "").Replace(",", "."), CultureInfo.InvariantCulture);

                            EconomicData adat = new EconomicData
                            {
                                CountryName = orszag,
                                Year = new DateTime(year, 12, 31),
                                GdpGrowth = gdp,
                                Inflation = inflation,
                            };
                            adatlista.Add(adat);
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
                Console.WriteLine($"Sikeresen beolvasva: {adatlista.Count} rekord");
            }
            catch
            {
                Console.WriteLine("Hiba a beolvasáskor");
            }
        }
    }
}
