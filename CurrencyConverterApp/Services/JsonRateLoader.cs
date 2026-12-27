using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CurrencyConverterApp.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CurrencyConverterApp.Services
{
    public class JsonRateLoader : IRateLoader
    {
        public DailyRates LoadFromFile(string path)
        {
            string text;
            try { text = File.ReadAllText(path); }
            catch (Exception ex) { throw new InvalidRateFileException("تعذر قراءة الملف", ex); }

            try { return Parse(text); }
            catch (InvalidRateFileException) { throw; }
            catch (Exception ex)
            {
                throw new InvalidRateFileException("محتوى الملف غير صالح (" + ex.Message + ")", ex);
            }
        }

        private DailyRates Parse(string text)
        {
            JObject root;
            using (var sr = new StringReader(text))
            using (var reader = new JsonTextReader(sr)
            {
                DateParseHandling = DateParseHandling.None,
                FloatParseHandling = FloatParseHandling.Decimal
            })
            {
                root = JObject.Load(reader);
            }

            string dateText = (string)root["date"];
            DateTime date;
            if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out date))
                throw new InvalidRateFileException("التاريخ مفقود أو بصيغة غير صحيحة (المطلوب yyyy-MM-dd)");

            string baseCur = (string)root["base"];
            if (!string.Equals(baseCur, "USD", StringComparison.OrdinalIgnoreCase))
                throw new InvalidRateFileException("العملة المرجعية يجب أن تكون USD");

            var ratesObj = root["rates"] as JObject;
            if (ratesObj == null || !ratesObj.HasValues)
                throw new InvalidRateFileException("لا توجد أسعار في الملف");

            var rates = new Dictionary<string, decimal>();
            foreach (JProperty prop in ratesObj.Properties())
            {
                if (prop.Value.Type != JTokenType.Float && prop.Value.Type != JTokenType.Integer)
                    throw new InvalidRateFileException("سعر غير رقمي للعملة " + prop.Name);

                decimal value = prop.Value.Value<decimal>();
                if (value <= 0)
                    throw new InvalidRateFileException("السعر يجب أن يكون موجباً للعملة " + prop.Name);

                rates[prop.Name.Trim().ToUpperInvariant()] = value;
            }

            decimal usd;
            if (!rates.TryGetValue("USD", out usd) || usd != 1m)
                throw new InvalidRateFileException("يجب أن يحتوي الملف على USD بسعر 1");

            return new DailyRates(date, "USD", rates);
        }
    }
}
