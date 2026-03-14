using System.Drawing;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Shared
{
    internal static class GridTheme
    {
        private static readonly Color HeaderBackColor = Color.FromArgb(23, 62, 122);
        private static readonly Color HeaderForeColor = Color.White;
        private static readonly Color GridBackColor = Color.White;
        private static readonly Color GridBorderColor = Color.FromArgb(218, 225, 236);
        private static readonly Color RowBackColor = Color.White;
        private static readonly Color AlternateRowBackColor = Color.FromArgb(246, 249, 253);
        private static readonly Color SelectionBackColor = Color.FromArgb(214, 228, 247);
        private static readonly Color SelectionForeColor = Color.FromArgb(26, 32, 44);
        private static readonly Color ForeColor = Color.FromArgb(45, 55, 72);

        public static void ApplyToAll(Control root)
        {
            if (root == null)
            {
                return;
            }

            foreach (Control child in root.Controls)
            {
                if (child is DataGridView grid)
                {
                    Apply(grid);
                }

                if (child.HasChildren)
                {
                    ApplyToAll(child);
                }
            }
        }

        public static void Apply(DataGridView grid)
        {
            if (grid == null)
            {
                return;
            }

            grid.BackgroundColor = GridBackColor;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = GridBorderColor;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersHeight = 48;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.RowTemplate.Height = 40;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToOrderColumns = false;

            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = RowBackColor,
                ForeColor = ForeColor,
                SelectionBackColor = SelectionBackColor,
                SelectionForeColor = SelectionForeColor,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Padding = new Padding(8, 0, 8, 0)
            };

            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AlternateRowBackColor,
                ForeColor = ForeColor,
                SelectionBackColor = SelectionBackColor,
                SelectionForeColor = SelectionForeColor,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Padding = new Padding(8, 0, 8, 0)
            };

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = HeaderBackColor,
                ForeColor = HeaderForeColor,
                SelectionBackColor = HeaderBackColor,
                SelectionForeColor = HeaderForeColor,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0),
                WrapMode = DataGridViewTriState.False
            };
        }
    }
}
