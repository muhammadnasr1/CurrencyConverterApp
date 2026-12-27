using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public class DailyRates
    {
        private readonly Dictionary<string, decimal> _rates;

        public DateTime Date { get; private set; }
        public string BaseCurrency { get; private set; }

        public DailyRates(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            Date = date.Date;
            BaseCurrency = baseCurrency;
            _rates = new Dictionary<string, decimal>(rates, StringComparer.OrdinalIgnoreCase);
        }

        public int Count { get { return _rates.Count; } }
        public IEnumerable<string> Codes { get { return _rates.Keys; } }

        public bool TryGetRate(string code, out decimal rate)
        {
            return _rates.TryGetValue(code, out rate);
        }

        public decimal GetRate(string code)
        {
            decimal r;
            if (!_rates.TryGetValue(code, out r))
                throw new KeyNotFoundException("العملة غير موجودة: " + code);
            return r;
        }
    }
}
