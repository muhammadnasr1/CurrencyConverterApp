using System;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class CurrencyConverter : ICurrencyConverter
    {
        public decimal GetUnitRate(string from, string to, DailyRates rates)
        {
            decimal rateFrom, rateTo;
            if (!rates.TryGetRate(from, out rateFrom))
                throw new ArgumentException("العملة المصدر غير متوفرة: " + from);
            if (!rates.TryGetRate(to, out rateTo))
                throw new ArgumentException("العملة الهدف غير متوفرة: " + to);
            return rateTo / rateFrom;
        }

        public decimal Calculate(decimal amount, string from, string to, DailyRates rates)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException("amount", "المبلغ لا يمكن أن يكون سالباً");
            return amount * GetUnitRate(from, to, rates);
        }
    }
}
