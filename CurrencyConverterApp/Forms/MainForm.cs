using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form, INavigator
    {
        private readonly List<Button> navButtons = new List<Button>();
        private BaseScreenForm current;
        private bool collapsed;

        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            navButtons.AddRange(new[] { btnHome, btnPrices, btnConvert, btnFav, btnHistory });
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            if (AppState.StartupErrors.Count > 0)
                UiTheme.Show("تعذر تحميل بعض الملفات:\n" + string.Join("\n", AppState.StartupErrors), MessageBoxIcon.Warning);
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            collapsed = !collapsed;
            sidebar.Width = collapsed ? 50 : 220;
            btnToggle.Text = collapsed ? "☰" : "☰  القائمة";
            btnHome.Visible = btnPrices.Visible = btnConvert.Visible =
                btnFav.Visible = btnHistory.Visible = btnLogout.Visible = !collapsed;
        }

        private void Highlight(Button active)
        {
            foreach (var b in navButtons) b.BackColor = UiTheme.Dark;
            if (active != null) active.BackColor = UiTheme.Active;
        }

        private void ShowScreen(BaseScreenForm screen, Button activeButton)
        {
            if (current != null)
            {
                contentPanel.Controls.Remove(current);
                current.Dispose();
            }
            current = screen;
            screen.TopLevel = false;
            screen.FormBorderStyle = FormBorderStyle.None;
            screen.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(screen);
            screen.Show();
            screen.RefreshData();
            Highlight(activeButton);
        }

        private void ShowHome() { ShowScreen(new HomeForm(), btnHome); }
        private void ShowPrices() { ShowScreen(new PricesForm(), btnPrices); }
        private void ShowFavorites() { ShowScreen(new FavoritesForm(this), btnFav); }
        private void ShowHistory() { ShowScreen(new HistoryForm(), btnHistory); }

        public void ShowConverter(string from, string to)
        {
            ShowScreen(new ConvertForm(from, to), btnConvert);
        }

        private void btnHome_Click(object sender, EventArgs e) { ShowHome(); }
        private void btnPrices_Click(object sender, EventArgs e) { ShowPrices(); }
        private void btnConvert_Click(object sender, EventArgs e) { ShowConverter(null, null); }
        private void btnFav_Click(object sender, EventArgs e) { ShowFavorites(); }
        private void btnHistory_Click(object sender, EventArgs e) { ShowHistory(); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (!UiTheme.Confirm("هل تريد تسجيل الخروج؟ سيتم مسح المفضلة المؤقتة.")) return;
            LoggedOut = true;
            Close();
        }
    }
}
