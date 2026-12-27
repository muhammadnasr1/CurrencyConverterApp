using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class ConvertForm : BaseScreenForm
    {
        private readonly string _initialFrom, _initialTo;
        private DailyRates _latest;
        private bool _loading;

        public ConvertForm() : this(null, null)
        {
        }

        public ConvertForm(string initialFrom, string initialTo)
        {
            _initialFrom = initialFrom;
            _initialTo = initialTo;
            InitializeComponent();
        }

        public override void RefreshData()
        {
            _latest = AppState.Archive.Latest;
            _loading = true;

            if (_latest == null)
            {
                lblDate.Text = "لا توجد أسعار. استورد الملفات من شاشة أسعار العملات.";
                cmbFrom.DataSource = null;
                cmbTo.DataSource = null;
                _loading = false;
                return;
            }

            lblDate.Text = "أحدث تاريخ للأسعار: " + _latest.Date.ToString(UiTheme.DateFormat, CultureInfo.InvariantCulture);

            var codes = _latest.Codes.ToList();
            cmbFrom.DataSource = codes.ToList();
            cmbTo.DataSource = codes.ToList();

            SelectCode(cmbFrom, _initialFrom ?? "USD");
            SelectCode(cmbTo, _initialTo ?? (codes.Contains("ILS") ? "ILS" : codes.Last()));

            _loading = false;
            TryCalculate(false);
        }

        private void SelectCode(ComboBox combo, string code)
        {
            int i = combo.FindStringExact(code);
            if (i >= 0) combo.SelectedIndex = i;
        }

        private void OnInputChanged(object sender, EventArgs e)
        {
            if (!_loading) TryCalculate(false);
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedIndex < 0 || cmbTo.SelectedIndex < 0) return;
            _loading = true;
            int tmp = cmbFrom.SelectedIndex;
            cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
            cmbTo.SelectedIndex = tmp;
            _loading = false;
            TryCalculate(false);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            TryCalculate(true);
        }

        private void btnFav_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            bool added = AppState.Favorites.Add((string)cmbFrom.SelectedItem, (string)cmbTo.SelectedItem);
            UiTheme.Show(added ? "تمت إضافة الزوج إلى المفضلة." : "هذا الزوج موجود مسبقاً في المفضلة.",
                         added ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private static bool TryParseAmount(string text, out decimal value)
        {
            text = (text ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
                                    CultureInfo.InvariantCulture, out value) && value >= 0;
        }

        private bool TryCalculate(bool showErrors)
        {
            txtResult.Text = "";
            lblRate.Text = "";

            if (_latest == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                if (showErrors) UiTheme.Show("لا توجد أسعار متاحة للتحويل.", MessageBoxIcon.Warning);
                return false;
            }

            decimal amount;
            if (!TryParseAmount(txtAmount.Text, out amount))
            {
                if (showErrors) UiTheme.Show("أدخل مبلغاً رقمياً صحيحاً غير سالب.", MessageBoxIcon.Warning);
                return false;
            }

            string from = (string)cmbFrom.SelectedItem;
            string to = (string)cmbTo.SelectedItem;
            try
            {
                decimal result = AppState.Converter.Calculate(amount, from, to, _latest);
                decimal unit = AppState.Converter.GetUnitRate(from, to, _latest);
                txtResult.Text = result.ToString("F4", CultureInfo.InvariantCulture) + " " + to;
                lblRate.Text = "1 " + from + " = " + unit.ToString("F6", CultureInfo.InvariantCulture) + " " + to;
                return true;
            }
            catch (Exception ex)
            {
                if (showErrors) UiTheme.Show("تعذر الحساب: " + ex.Message, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
