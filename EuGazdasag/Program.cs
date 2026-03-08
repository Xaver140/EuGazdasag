using EuGazdasag.Models;
using EuGazdasag.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EuGazdasag
{
    internal class Program
    {

        static void Main(string[] args)
        {

            /*Amiben kellett a segítség:
                                        - Adatbázis kiírás és összekötés
                                        - AverageInflation
                                        - Beolvasás a fölösleges és hibás karakter miatt 
             */

            CsvReader reader = new CsvReader();
            reader.Olvas("eu_economic_data.csv");
            List<EconomicData> data = reader.adatlista;

            DatabaseService db = new DatabaseService();
            db.Adatbazis(data);

            DataAnalyzer analyzer = new DataAnalyzer();
            analyzer.Gdpadatok(data);
            var avg = analyzer.AtlagInflacio(data);
            analyzer.AtlagInflacioKiiras(avg);

            analyzer.AvgEUGdp(data);

            //analyzer.OrszagLekerdezes(avg);

            Console.WriteLine("\nProgram vége.");
            Console.ReadKey();
        }
    }
}
