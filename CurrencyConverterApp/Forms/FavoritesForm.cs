using System;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : BaseScreenForm
    {
        private readonly INavigator _nav;

        public FavoritesForm() : this(null)
        {
        }

        public FavoritesForm(INavigator nav)
        {
            _nav = nav;
            InitializeComponent();
            UiTheme.StyleGrid(grid);
        }

        public override void RefreshData()
        {
            grid.Rows.Clear();
            foreach (var pair in AppState.Favorites.Pairs)
                grid.Rows.Add(pair.Item1, pair.Item2);
            grid.ClearSelection();
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            UseRow(e.RowIndex);
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || !grid.CurrentRow.Selected)
            {
                UiTheme.Show("اختر زوجاً من الجدول أولاً.", MessageBoxIcon.Warning);
                return;
            }
            UseRow(grid.CurrentRow.Index);
        }

        private void UseRow(int index)
        {
            if (_nav == null) return;
            var pair = AppState.Favorites.Pairs[index];
            BeginInvoke(new Action(() => _nav.ShowConverter(pair.Item1, pair.Item2)));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || !grid.CurrentRow.Selected)
            {
                UiTheme.Show("اختر زوجاً لحذفه.", MessageBoxIcon.Warning);
                return;
            }
            AppState.Favorites.RemoveAt(grid.CurrentRow.Index);
            RefreshData();
        }
    }
}
