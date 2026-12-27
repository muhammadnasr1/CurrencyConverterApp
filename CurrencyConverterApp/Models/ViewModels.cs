using System;
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverterApp.Models
{
    public class RateRow
    {
        public string Code { get; private set; }
        public string CurrencyName { get; private set; }
        public decimal Rate { get; private set; }

        public RateRow(string code, string name, decimal rate)
        {
            Code = code;
            CurrencyName = name;
            Rate = rate;
        }
    }

    public class RatePoint
    {
        public DateTime Date { get; private set; }
        public decimal Rate { get; private set; }

        public RatePoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }
    }

    public class HistoryStats
    {
        public int Days { get; private set; }
        public decimal Min { get; private set; }
        public decimal Max { get; private set; }
        public decimal Average { get; private set; }

        public static HistoryStats From(List<RatePoint> points)
        {
            var values = points.Select(p => p.Rate).ToList();
            return new HistoryStats
            {
                Days = values.Count,
                Min = values.Min(),
                Max = values.Max(),
                Average = values.Average()
            };
        }
    }
}
