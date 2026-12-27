namespace CurrencyConverterApp.Forms
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLine1;
        private System.Windows.Forms.Label lblLine2;
        private System.Windows.Forms.Label lblLine3;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblLine1 = new System.Windows.Forms.Label();
            this.lblLine2 = new System.Windows.Forms.Label();
            this.lblLine3 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(800, 70);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblLine1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLine1.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblLine1.Location = new System.Drawing.Point(0, 70);
            this.lblLine1.Name = "lblLine1";
            this.lblLine1.Size = new System.Drawing.Size(800, 55);
            this.lblLine1.TabIndex = 1;
            this.lblLine1.Text = "مرحباً بك في نظام تحويل العملات";
            this.lblLine1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblLine2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLine2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblLine2.Location = new System.Drawing.Point(0, 125);
            this.lblLine2.Name = "lblLine2";
            this.lblLine2.Size = new System.Drawing.Size(800, 55);
            this.lblLine2.TabIndex = 2;
            this.lblLine2.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            this.lblLine2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblLine3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLine3.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblLine3.Location = new System.Drawing.Point(0, 180);
            this.lblLine3.Name = "lblLine3";
            this.lblLine3.Size = new System.Drawing.Size(800, 55);
            this.lblLine3.TabIndex = 3;
            this.lblLine3.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            this.lblLine3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.Controls.Add(this.lblLine3);
            this.Controls.Add(this.lblLine2);
            this.Controls.Add(this.lblLine1);
            this.Controls.Add(this.lblTitle);
            this.Name = "HomeForm";
            this.ResumeLayout(false);
        }
    }
}
