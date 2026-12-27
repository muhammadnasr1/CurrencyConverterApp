using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class RateArchive
    {
        private readonly SortedList<DateTime, DailyRates> _days = new SortedList<DateTime, DailyRates>();

        public int Count { get { return _days.Count; } }
        public bool IsEmpty { get { return _days.Count == 0; } }
        public IList<DateTime> Dates { get { return _days.Keys; } }

        public DailyRates Latest
        {
            get { return _days.Count == 0 ? null : _days.Values[_days.Count - 1]; }
        }

        public void AddOrReplace(DailyRates day) { _days[day.Date] = day; }

        public bool TryGet(DateTime date, out DailyRates day) { return _days.TryGetValue(date.Date, out day); }

        public void Clear() { _days.Clear(); }

        public List<string> AllCodes()
        {
            return _days.Values.SelectMany(d => d.Codes).Distinct().OrderBy(c => c).ToList();
        }

        public List<RatePoint> GetSeries(string code, DateTime from, DateTime to)
        {
            var result = new List<RatePoint>();
            foreach (var kv in _days)
            {
                if (kv.Key < from.Date || kv.Key > to.Date) continue;
                decimal rate;
                if (kv.Value.TryGetRate(code, out rate))
                    result.Add(new RatePoint(kv.Key, rate));
            }
            return result;
        }
    }
}
