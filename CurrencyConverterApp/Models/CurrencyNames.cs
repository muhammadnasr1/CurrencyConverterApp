using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public static class CurrencyNames
    {
        private static readonly Dictionary<string, string> _names = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        public static string Get(string code)
        {
            string name;
            return _names.TryGetValue(code, out name) ? name : code;
        }
    }
}
