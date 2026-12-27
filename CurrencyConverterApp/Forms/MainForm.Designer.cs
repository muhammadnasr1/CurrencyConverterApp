namespace CurrencyConverterApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Button btnToggle;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnPrices;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnFav;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.contentPanel = new System.Windows.Forms.Panel();
            this.sidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnFav = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnPrices = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnToggle = new System.Windows.Forms.Button();
            this.sidebar.SuspendLayout();
            this.SuspendLayout();

            this.contentPanel.BackColor = System.Drawing.Color.White;
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(830, 640);
            this.contentPanel.TabIndex = 0;

            this.sidebar.BackColor = System.Drawing.Color.FromArgb(26, 58, 92);
            this.sidebar.Controls.Add(this.btnLogout);
            this.sidebar.Controls.Add(this.btnHistory);
            this.sidebar.Controls.Add(this.btnFav);
            this.sidebar.Controls.Add(this.btnConvert);
            this.sidebar.Controls.Add(this.btnPrices);
            this.sidebar.Controls.Add(this.btnHome);
            this.sidebar.Controls.Add(this.btnToggle);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.sidebar.Location = new System.Drawing.Point(830, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(220, 640);
            this.sidebar.TabIndex = 1;

            this.btnToggle.BackColor = System.Drawing.Color.FromArgb(26, 58, 92);
            this.btnToggle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggle.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnToggle.FlatAppearance.BorderSize = 0;
            this.btnToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnToggle.ForeColor = System.Drawing.Color.White;
            this.btnToggle.Location = new System.Drawing.Point(0, 0);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(220, 52);
            this.btnToggle.TabIndex = 0;
            this.btnToggle.Text = "☰  القائمة";
            this.btnToggle.UseVisualStyleBackColor = false;
            this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);

            this.btnHome.BackColor = System.Drawing.Color.FromArgb(26, 58, 92);
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(0, 52);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(220, 52);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "الرئيسية";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);

            this.btnPrices.BackColor = System.Drawing.Color.FromArgb(26, 58, 92);
            this.btnPrices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrices.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPrices.FlatAppearance.BorderSize = 0;
            this.btnPrices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrices.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnPrices.ForeColor = System.Drawing.Color.White;
            this.btnPrices.Location = new System.Drawing.Point(0, 104);
            this.btnPrices.Name = "btnPrices";
            this.btnPrices.Size = new System.Drawing.Size(220, 52);
            this.btnPrices.TabIndex = 2;
            this.btnPrices.Text = "أسعار العملات";
            this.btnPrices.UseVisualStyleBackColor = false;
            this.btnPrices.Click += new System.EventHandler(this.btnPrices_Click);

            this.btnConvert.BackColor = System.Drawing.Color.FromArgb(26, 58, 92);
            this.btnConvert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConvert.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(0, 156);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(220, 52);
            this.btnConvert.TabIndex = 3;
            this.btnConvert.Text = "تحويل العملات";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);

            this.btnFav.BackColor = System.Drawing.Color.FromArgb(26, 58, 92);
            this.btnFav.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFav.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFav.FlatAppearance.BorderSize = 0;
            this.btnFav.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFav.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnFav.ForeColor = System.Drawing.Color.White;
            this.btnFav.Location = new System.Drawing.Point(0, 208);
            this.btnFav.Name = "btnFav";
            this.btnFav.Size = new System.Drawing.Size(220, 52);
            this.btnFav.TabIndex = 4;
            this.btnFav.Text = "المفضلة";
            this.btnFav.UseVisualStyleBackColor = false;
            this.btnFav.Click += new System.EventHandler(this.btnFav_Click);

            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(26, 58, 92);
            this.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.Location = new System.Drawing.Point(0, 260);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(220, 52);
            this.btnHistory.TabIndex = 5;
            this.btnHistory.Text = "التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);

            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(26, 58, 92);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 312);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(220, 52);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.ClientSize = new System.Drawing.Size(1050, 640);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.sidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
