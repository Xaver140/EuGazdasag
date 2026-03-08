using EuGazdasag.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EuGazdasag.Services
{
    public class DatabaseService
    {
        private string connection = "server=localhost;database=eugazdasag;user=root;password=;";

        public void Adatbazis(List<EconomicData> data)
        {
            try
            {
                using(MySqlConnection conn = new MySqlConnection(connection))
                {
                    conn.Open();

                    string drop = "DROP TABLE IF EXISTS EconomicData";

                    using (MySqlCommand cmd = new MySqlCommand(drop, conn))
                        cmd.ExecuteNonQuery();
                    string create = @"CREATE TABLE EconomicData(Id INT AUTO_INCREMENT PRIMARY KEY, CountryName VARCHAR(100), Year INT,GdpGrowth DOUBLE, Inflation DOUBLE)";


                    using (MySqlCommand cmd = new MySqlCommand(create, conn))
                        cmd.ExecuteNonQuery();

                    int szamlalo = 0;

                    //Nagyon utálom az sql-t
                    //Táblába írás
                    foreach(var item in data)
                    {
                        string insert = @"INSERT INTO EconomicData (CountryName, `Year`, GdpGrowth, Inflation) VALUES (@country,@year,@gdp,@inflation);";
                        
                        using (MySqlCommand cmd = new MySqlCommand(insert, conn))
                        {
                            cmd.Parameters.AddWithValue("@country", item.CountryName);
                            cmd.Parameters.AddWithValue("@year", item.Year.Year);
                            cmd.Parameters.AddWithValue("@gdp", Convert.ToDouble( item.GdpGrowth));
                            cmd.Parameters.AddWithValue("@inflation",Convert.ToDouble( item.Inflation));
                            cmd.ExecuteNonQuery();
                            szamlalo++;
                        }
                    }
                    Console.WriteLine($"Az adatbázisba betöltöttem: {szamlalo} sort");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Adatbázis hiba: " + ex.Message);
            }
        }
    }
}
