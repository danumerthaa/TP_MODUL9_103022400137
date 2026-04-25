using System.Text.Json;

using System;
using System.IO;
using System.Text.Json;

namespace TP_MODUL9_103022400137
{
    
    public class CovidConfig
    {
        public string satuan_suhu { get; set; }
        public int batas_hari_demam { get; set; }
        public string pesan_ditolak { get; set; }
        public string pesan_diterima { get; set; }

        public CovidConfig() { }

        public CovidConfig(string satuan_suhu, int batas_hari_demam, string pesan_ditolak, string pesan_diterima)
        {
            this.satuan_suhu = satuan_suhu;
            this.batas_hari_demam = batas_hari_demam;
            this.pesan_ditolak = pesan_ditolak;
            this.pesan_diterima = pesan_diterima;
        }

       
        public void UbahSatuan()
        {
            if (satuan_suhu == "celcius")
            {
                satuan_suhu = "fahrenheit";
            }
            else if (satuan_suhu == "fahrenheit")
            {
                satuan_suhu = "celcius";
            }
        }
    }

    
    public class ConfigManager
    {
        public CovidConfig config;
        private const string filePath = "covid_config.json";

        public ConfigManager()
        {
            try
            {
                ReadConfigFile();
            }
            catch (Exception)
            {
                
                SetDefault();
                WriteNewConfigFile();
            }
        }

        private void ReadConfigFile()
        {
            string jsonString = File.ReadAllText(filePath);
            config = JsonSerializer.Deserialize<CovidConfig>(jsonString);
        }

        private void SetDefault()
        {
            config = new CovidConfig(
                "celcius",
                14,
                "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                "Anda dipersilahkan untuk masuk ke dalam gedung ini"
            );
        }

        private void WriteNewConfigFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                WriteIndented = true
            };
            string jsonString = JsonSerializer.Serialize(config, options);
            File.WriteAllText(filePath, jsonString);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ConfigManager configManager = new ConfigManager();

           
            Console.WriteLine("--- PENGECEKAN PERTAMA ---");
            JalankanPengecekan(configManager.config);

          
            Console.WriteLine("\n--- MENGUBAH SATUAN SUHU ---");
            configManager.config.UbahSatuan();

           
            JalankanPengecekan(configManager.config);
        }

        static void JalankanPengecekan(CovidConfig config)
        {
           
            Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai {config.satuan_suhu}: ");
            double suhu = Convert.ToDouble(Console.ReadLine());

           
            Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
            int hari = Convert.ToInt32(Console.ReadLine());

            
            bool statusSuhu = false;
            if (config.satuan_suhu == "celcius")
            {
                if (suhu >= 36.5 && suhu <= 37.5)
                    statusSuhu = true;
            }
            else if (config.satuan_suhu == "fahrenheit")
            {
                if (suhu >= 97.7 && suhu <= 99.5)
                    statusSuhu = true;
            }

           
            bool statusHari = hari < config.batas_hari_demam;

           
            if (statusSuhu && statusHari)
            {
                Console.WriteLine(config.pesan_diterima);
            }
            else
            {
                Console.WriteLine(config.pesan_ditolak);
            }
        }
    }
}
