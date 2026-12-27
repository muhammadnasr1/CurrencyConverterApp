using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoryForm : BaseScreenForm
    {
        public HistoryForm()
        {
            InitializeComponent();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            DrawChart(true);
        }

        public override void RefreshData()
        {
            var codes = AppState.Archive.AllCodes().Where(c => c != "USD").ToList();
            cmbCurrency.DataSource = codes;
            int ils = cmbCurrency.FindStringExact("ILS");
            if (ils >= 0) cmbCurrency.SelectedIndex = ils;

            var dates = AppState.Archive.Dates;
            if (dates.Count > 0)
            {
                dtFrom.Value = dates[0];
                dtTo.Value = dates[dates.Count - 1];
            }
            DrawChart(false);
        }

        private void DrawChart(bool showMessages)
        {
            chart.Series.Clear();
            lblStats.Text = "";

            if (cmbCurrency.SelectedItem == null)
            {
                if (showMessages) UiTheme.Show("لا توجد عملات متاحة. استورد ملفات الأسعار أولاً.", MessageBoxIcon.Warning);
                return;
            }

            DateTime from = dtFrom.Value.Date, to = dtTo.Value.Date;
            if (from > to)
            {
                if (showMessages) UiTheme.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية أو مساوياً له.", MessageBoxIcon.Warning);
                return;
            }

            string code = (string)cmbCurrency.SelectedItem;
            var points = AppState.Archive.GetSeries(code, from, to);
            if (points.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات ضمن الفترة المحددة.";
                if (showMessages) UiTheme.Show("لا توجد بيانات ضمن الفترة المحددة.", MessageBoxIcon.Information);
                return;
            }

            var series = new Series("rate")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                Color = UiTheme.Primary,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                XValueType = ChartValueType.Date
            };
            foreach (var p in points) series.Points.AddXY(p.Date, (double)p.Rate);
            chart.Series.Add(series);

            chart.ChartAreas[0].AxisY.Title = "عدد وحدات " + code + " لكل دولار";
            chart.ChartAreas[0].AxisX.Interval = points.Count <= 15 ? 1 : 0;

            var st = HistoryStats.From(points);
            lblStats.Text = "عدد الأيام: " + st.Days +
                "     أدنى: " + st.Min.ToString("F4", CultureInfo.InvariantCulture) +
                "     أعلى: " + st.Max.ToString("F4", CultureInfo.InvariantCulture) +
                "     المتوسط: " + st.Average.ToString("F4", CultureInfo.InvariantCulture);
        }
    }
}
