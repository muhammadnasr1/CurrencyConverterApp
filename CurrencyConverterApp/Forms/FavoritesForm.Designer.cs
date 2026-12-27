namespace CurrencyConverterApp.Forms
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel pnlBar;
        private System.Windows.Forms.Button btnUse;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
        private System.Windows.Forms.Label lblHint;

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
            this.pnlBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnUse = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(800, 70);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "التحويلات المفضلة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlBar.Controls.Add(this.btnUse);
            this.pnlBar.Controls.Add(this.btnDelete);
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar.Location = new System.Drawing.Point(0, 70);
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.Padding = new System.Windows.Forms.Padding(15, 10, 15, 5);
            this.pnlBar.Size = new System.Drawing.Size(800, 58);
            this.pnlBar.TabIndex = 1;
            this.pnlBar.WrapContents = false;

            this.btnUse.BackColor = System.Drawing.Color.FromArgb(37, 99, 150);
            this.btnUse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUse.FlatAppearance.BorderSize = 0;
            this.btnUse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUse.ForeColor = System.Drawing.Color.White;
            this.btnUse.Name = "btnUse";
            this.btnUse.Size = new System.Drawing.Size(160, 38);
            this.btnUse.TabIndex = 0;
            this.btnUse.Text = "استخدام الزوج";
            this.btnUse.UseVisualStyleBackColor = false;
            this.btnUse.Click += new System.EventHandler(this.btnUse_Click);

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(37, 99, 150);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(160, 38);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "حذف المحدد";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFrom,
            this.colTo});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(0, 128);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(800, 392);
            this.grid.TabIndex = 2;
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Grid_CellDoubleClick);

            this.colFrom.HeaderText = "من عملة";
            this.colFrom.Name = "colFrom";

            this.colTo.HeaderText = "إلى عملة";
            this.colTo.Name = "colTo";

            this.lblHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHint.Location = new System.Drawing.Point(0, 520);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(800, 40);
            this.lblHint.TabIndex = 3;
            this.lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.pnlBar);
            this.Controls.Add(this.lblTitle);
            this.Name = "FavoritesForm";
            this.pnlBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
