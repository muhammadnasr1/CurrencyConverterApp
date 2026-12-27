using System;
using System.Collections.Generic;
using System.IO;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public static class AppState
    {
        public static RateArchive Archive { get; private set; } = new RateArchive();
        public static FavoritesService Favorites { get; private set; } = new FavoritesService();
        public static IRateLoader Loader { get; } = new JsonRateLoader();
        public static ICurrencyConverter Converter { get; } = new CurrencyConverter();
        public static List<string> StartupErrors { get; } = new List<string>();

        public static string DataFolder
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"); }
        }

        public static void StartSession()
        {
            Archive = new RateArchive();
            Favorites = new FavoritesService();
            StartupErrors.Clear();

            if (!Directory.Exists(DataFolder))
            {
                StartupErrors.Add("مجلد Data غير موجود بجانب البرنامج");
                return;
            }

            string[] jsonFiles = Directory.GetFiles(DataFolder, "*.json");
            Array.Sort(jsonFiles);
            Import(jsonFiles, StartupErrors);
        }

        public static void EndSession()
        {
            Favorites.Clear();
            Archive.Clear();
        }

        public static int Import(IEnumerable<string> paths, List<string> errors)
        {
            int ok = 0;
            foreach (string p in paths)
            {
                try
                {
                    Archive.AddOrReplace(Loader.LoadFromFile(p));
                    ok++;
                }
                catch (InvalidRateFileException ex)
                {
                    errors.Add(Path.GetFileName(p) + " : " + ex.Message);
                }
            }
            return ok;
        }
    }
}
