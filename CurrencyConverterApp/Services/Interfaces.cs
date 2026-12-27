using System;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public interface IRateLoader
    {
        DailyRates LoadFromFile(string path);
    }

    public interface ICurrencyConverter
    {
        decimal GetUnitRate(string from, string to, DailyRates rates);
        decimal Calculate(decimal amount, string from, string to, DailyRates rates);
    }

    public interface INavigator
    {
        void ShowConverter(string from, string to);
    }

    public class InvalidRateFileException : Exception
    {
        public InvalidRateFileException(string message) : base(message) { }
        public InvalidRateFileException(string message, Exception inner) : base(message, inner) { }
    }
}
