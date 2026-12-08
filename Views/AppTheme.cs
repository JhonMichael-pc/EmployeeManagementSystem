using System.Drawing;
using System.Windows.Forms;

namespace EmployeeManagementSystem.Views
{
    public class AppTheme
    {
        public Color Sidebar { get; } = Color.FromArgb(15, 23, 42);
        public Color SidebarHover { get; } = Color.FromArgb(30, 41, 59);
        public Color Primary { get; } = Color.FromArgb(37, 99, 235);
        public Color PrimaryDark { get; } = Color.FromArgb(29, 78, 216);
        public Color Background { get; } = Color.FromArgb(241, 245, 249);
        public Color Card { get; } = Color.White;
        public Color TextDark { get; } = Color.FromArgb(15, 23, 42);
        public Color TextMuted { get; } = Color.FromArgb(100, 116, 139);
        public Color Border { get; } = Color.FromArgb(226, 232, 240);
        public Color Danger { get; } = Color.FromArgb(220, 38, 38);
        public Color Success { get; } = Color.FromArgb(22, 163, 74);

        public Font BodyFont { get; } = new Font("Segoe UI", 10F);
        public Font TitleFont { get; } = new Font("Segoe UI Semibold", 16F);
        public Font SubtitleFont { get; } = new Font("Segoe UI", 10F);

        public void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Primary;
            button.ForeColor = Color.White;
            button.Font = BodyFont;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.MouseOverBackColor = PrimaryDark;
        }

        public void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Border;
            button.BackColor = Color.White;
            button.ForeColor = TextDark;
            button.Font = BodyFont;
            button.Cursor = Cursors.Hand;
        }

        public void StyleDangerButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Danger;
            button.ForeColor = Color.White;
            button.Font = BodyFont;
            button.Cursor = Cursors.Hand;
        }

        public void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Card;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowTemplate.Height = 36;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Card;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Card;

            grid.DefaultCellStyle.BackColor = Card;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = TextDark;
        }
    }
}