namespace CurrencyConverterApp.Forms
{
    partial class HistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.Label lblCur;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Button btnDraw;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.Label lblStats;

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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCur = new System.Windows.Forms.Label();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.btnDraw = new System.Windows.Forms.Button();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblStats = new System.Windows.Forms.Label();
            this.pnlBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1573, 70);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "التحليل التاريخي مقابل الدولار";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlBar
            // 
            this.pnlBar.Controls.Add(this.lblCur);
            this.pnlBar.Controls.Add(this.cmbCurrency);
            this.pnlBar.Controls.Add(this.lblFromDate);
            this.pnlBar.Controls.Add(this.dtFrom);
            this.pnlBar.Controls.Add(this.lblToDate);
            this.pnlBar.Controls.Add(this.dtTo);
            this.pnlBar.Controls.Add(this.btnDraw);
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar.Location = new System.Drawing.Point(0, 70);
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.Padding = new System.Windows.Forms.Padding(15, 8, 15, 0);
            this.pnlBar.Size = new System.Drawing.Size(1573, 92);
            this.pnlBar.TabIndex = 1;
            // 
            // lblCur
            // 
            this.lblCur.AutoSize = true;
            this.lblCur.Location = new System.Drawing.Point(1491, 17);
            this.lblCur.Margin = new System.Windows.Forms.Padding(6, 9, 6, 0);
            this.lblCur.Name = "lblCur";
            this.lblCur.Size = new System.Drawing.Size(46, 19);
            this.lblCur.TabIndex = 0;
            this.lblCur.Text = "العملة";
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.Location = new System.Drawing.Point(1382, 11);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(100, 27);
            this.cmbCurrency.TabIndex = 1;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Location = new System.Drawing.Point(1314, 17);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(6, 9, 6, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(59, 19);
            this.lblFromDate.TabIndex = 2;
            this.lblFromDate.Text = "من تاريخ";
            // 
            // dtFrom
            // 
            this.dtFrom.CustomFormat = "yyyy-MM-dd";
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtFrom.Location = new System.Drawing.Point(1175, 11);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.RightToLeftLayout = true;
            this.dtFrom.Size = new System.Drawing.Size(130, 26);
            this.dtFrom.TabIndex = 3;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Location = new System.Drawing.Point(1103, 17);
            this.lblToDate.Margin = new System.Windows.Forms.Padding(6, 9, 6, 0);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(63, 19);
            this.lblToDate.TabIndex = 4;
            this.lblToDate.Text = "إلى تاريخ";
            // 
            // dtTo
            // 
            this.dtTo.CustomFormat = "yyyy-MM-dd";
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtTo.Location = new System.Drawing.Point(964, 11);
            this.dtTo.Name = "dtTo";
            this.dtTo.RightToLeftLayout = true;
            this.dtTo.Size = new System.Drawing.Size(130, 26);
            this.dtTo.TabIndex = 5;
            // 
            // btnDraw
            // 
            this.btnDraw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(150)))));
            this.btnDraw.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDraw.FlatAppearance.BorderSize = 0;
            this.btnDraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDraw.ForeColor = System.Drawing.Color.White;
            this.btnDraw.Location = new System.Drawing.Point(838, 11);
            this.btnDraw.Name = "btnDraw";
            this.btnDraw.Size = new System.Drawing.Size(120, 38);
            this.btnDraw.TabIndex = 6;
            this.btnDraw.Text = "عرض الرسم";
            this.btnDraw.UseVisualStyleBackColor = false;
            this.btnDraw.Click += new System.EventHandler(this.btnDraw_Click);
            // 
            // chart
            // 
            chartArea1.AxisX.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Days;
            chartArea1.AxisX.LabelStyle.Format = "MM-dd";
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisX.Title = "التاريخ";
            chartArea1.AxisY.IsStartedFromZero = false;
            chartArea1.AxisY.LabelStyle.Format = "0.0000";
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.Name = "main";
            this.chart.ChartAreas.Add(chartArea1);
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Location = new System.Drawing.Point(0, 162);
            this.chart.Name = "chart";
            this.chart.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chart.Size = new System.Drawing.Size(1573, 556);
            this.chart.TabIndex = 2;
            // 
            // lblStats
            // 
            this.lblStats.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStats.Location = new System.Drawing.Point(0, 718);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(1573, 40);
            this.lblStats.TabIndex = 3;
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // HistoryForm
            // 
            this.ClientSize = new System.Drawing.Size(1573, 758);
            this.Controls.Add(this.chart);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.pnlBar);
            this.Controls.Add(this.lblTitle);
            this.Name = "HistoryForm";
            this.pnlBar.ResumeLayout(false);
            this.pnlBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
