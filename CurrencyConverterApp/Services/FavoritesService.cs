using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    public class FavoritesService
    {
        private readonly List<Tuple<string, string>> _pairs = new List<Tuple<string, string>>();

        public IReadOnlyList<Tuple<string, string>> Pairs { get { return _pairs; } }

        public bool Add(string from, string to)
        {
            var pair = Tuple.Create(from, to);
            if (_pairs.Contains(pair)) return false;
            _pairs.Add(pair);
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index >= 0 && index < _pairs.Count) _pairs.RemoveAt(index);
        }

        public void Clear() { _pairs.Clear(); }
    }
}
