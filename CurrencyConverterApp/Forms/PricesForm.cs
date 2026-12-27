using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class PricesForm : BaseScreenForm
    {
        public PricesForm()
        {
            InitializeComponent();
            UiTheme.StyleGrid(grid);
        }

        private void CmbDates_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is DateTime)
                e.Value = ((DateTime)e.ListItem).ToString(UiTheme.DateFormat, CultureInfo.InvariantCulture);
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSelectedDate();
        }

        public override void RefreshData()
        {
            object previous = cmbDates.SelectedItem;
            var dates = AppState.Archive.Dates.OrderByDescending(d => d).ToList();
            cmbDates.DataSource = dates;

            if (dates.Count == 0) { ShowSelectedDate(); return; }
            if (previous is DateTime && dates.Contains((DateTime)previous))
                cmbDates.SelectedItem = previous;
            else
                cmbDates.SelectedIndex = 0;
            ShowSelectedDate();
        }

        private void ShowSelectedDate()
        {
            DailyRates rates;
            if (!(cmbDates.SelectedItem is DateTime) ||
                !AppState.Archive.TryGet((DateTime)cmbDates.SelectedItem, out rates))
            {
                grid.DataSource = null;
                lblStatus.Text = "لا توجد أسعار لعرضها. استخدم زر استيراد JSON.";
                return;
            }

            var rows = new List<RateRow>();
            foreach (string code in rates.Codes)
                rows.Add(new RateRow(code, CurrencyNames.Get(code), rates.GetRate(code)));

            grid.DataSource = rows;
            lblStatus.Text = "عدد العملات: " + rows.Count + "      تاريخ البيانات: " +
                             rates.Date.ToString(UiTheme.DateFormat, CultureInfo.InvariantCulture);
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog
            {
                Title = "اختر ملفات الأسعار",
                Filter = "JSON files (*.json)|*.json",
                Multiselect = true
            })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var errors = new List<string>();
                int ok = AppState.Import(dlg.FileNames, errors);
                RefreshData();

                string msg = "تم استيراد " + ok + " ملف بنجاح.";
                if (errors.Count > 0)
                    msg += "\n\nتعذر استيراد:\n" + string.Join("\n", errors);
                UiTheme.Show(msg, errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
        }
    }
}
