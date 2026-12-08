
using EmployeeManagementSystem.DataBase;
using EmployeeManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeManagementSystem.Views
{
    public partial class MainForm : Form
    {
        private readonly AppTheme _theme;
        private readonly DBConnection _db;

        private Form? _activeForm;
        private Button? _activeButton;

        private List<Employee> _employees = new List<Employee>();

        public MainForm()
        {
            InitializeComponent();

            _theme = new AppTheme();
            _db = new DBConnection();

            ConfigureDashboardGrid();
            ApplyTheme();

            Rectangle area = Screen.FromControl(this).WorkingArea;
            Size = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));

            btnDashboard.Click += (s, e) =>
                ShowDashboard();

            btnEmployees.Click += (s, e) =>
                OpenForm(new EmployeeForm(), btnEmployees);

            btnDepartments.Click += (s, e) =>
                OpenForm(new DepartmentForm(), btnDepartments);

            btnPositions.Click += (s, e) =>
                OpenForm(new PositionForm(), btnPositions);

            btnAddEmployee.Click += (s, e) =>
                OpenForm(new EmployeeForm(), btnEmployees);

            btnExit.Click += BtnExit_Click;

            txtSearch.TextChanged += (s, e) =>
                LoadEmployeeTable(txtSearch.Text);

            Shown += (s, e) => ShowDashboard();
        }

        private void ConfigureDashboardGrid()
        {
            dgvRecentEmployees.AutoGenerateColumns = false;
            dgvRecentEmployees.Columns.Clear();
            dgvRecentEmployees.Columns.Add("Name", "Name");
            dgvRecentEmployees.Columns.Add("Department", "Department");
            dgvRecentEmployees.Columns.Add("Status", "Status");
            dgvRecentEmployees.Columns[0].FillWeight = 40;
            dgvRecentEmployees.Columns[1].FillWeight = 40;
            dgvRecentEmployees.Columns[2].FillWeight = 20;
        }

        private void ApplyTheme()
        {
            BackColor = _theme.Background;

            pnlSidebar.BackColor = _theme.Sidebar;
            pnlContent.BackColor = _theme.Background;
            pnlDashboard.BackColor = _theme.Background;

            lblTitle.Font = new Font(
                "Segoe UI Semibold", 22F);

            lblTitle.ForeColor = _theme.TextDark;
            lblSubtitle.ForeColor = _theme.TextMuted;

            StyleSidebarButton(btnDashboard, "\uE80F");
            StyleSidebarButton(btnEmployees, "\uE716");
            StyleSidebarButton(btnDepartments, "\uE821");
            StyleSidebarButton(btnPositions, "\uE8D4");
            StyleSidebarButton(btnExit, "\uE8AC");

            StyleCard(
                pnlCardEmployees,
                lblEmployees,
                lblEmployeesCount);

            StyleCard(
                pnlCardDepartments,
                lblDepartments,
                lblDepartmentsCount);

            StyleCard(
                pnlCardPositions,
                lblPositions,
                lblPositionsCount);

            pnlEmployeeList.BackColor = _theme.Card;

            lblEmployeeList.ForeColor = _theme.TextDark;

            txtSearch.BackColor = _theme.Card;
            txtSearch.ForeColor = _theme.TextDark;

            _theme.StylePrimaryButton(btnAddEmployee);
            _theme.StyleGrid(dgvRecentEmployees);

            dgvRecentEmployees.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRecentEmployees.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 &&
                    e.ColumnIndex >= 0 &&
                    dgvRecentEmployees.Columns[e.ColumnIndex].Name
                    == "Status")
                {
                    string status = e.Value?.ToString() ?? "";

                    e.CellStyle.ForeColor =
                        status.Equals(
                            "Active",
                            StringComparison.OrdinalIgnoreCase)
                        ? _theme.Success
                        : _theme.Danger;

                    e.CellStyle.SelectionForeColor =
                        e.CellStyle.ForeColor;
                }
            };

            SetActiveButton(btnDashboard);
        }

        private void StyleSidebarButton(
            Button button, string icon)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                _theme.SidebarHover;

            button.FlatAppearance.MouseDownBackColor =
                _theme.PrimaryDark;

            button.BackColor = _theme.Sidebar;
            button.ForeColor = Color.White;

            button.Font = _theme.BodyFont;
            button.TextAlign = ContentAlignment.MiddleLeft;

            button.Padding = new Padding(14, 0, 0, 0);
            button.Margin = new Padding(0, 3, 0, 3);

            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;

            Bitmap image = new Bitmap(24, 24);

            using (Graphics graphics = Graphics.FromImage(image))
            using (Font iconFont =
                new Font("Segoe MDL2 Assets", 14F))
            using (SolidBrush brush =
                new SolidBrush(Color.White))
            {
                graphics.DrawString(
                    icon,
                    iconFont,
                    brush,
                    new PointF(0, 0));
            }

            button.Image = image;

            button.ImageAlign =
                ContentAlignment.MiddleLeft;

            button.TextImageRelation =
                TextImageRelation.ImageBeforeText;

            button.Text = "   " + button.Text.Trim();

            button.Disposed += (s, e) => image.Dispose();
        }

        private void StyleCard(
            Panel card, Label title, Label count)
        {
            card.BackColor = _theme.Card;

            title.Font = _theme.BodyFont;
            title.ForeColor = _theme.TextMuted;

            count.Font = new Font(
                "Segoe UI Semibold", 28F);

            count.ForeColor = _theme.TextDark;
        }

        private void SetActiveButton(Button button)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = _theme.Sidebar;

                _activeButton.FlatAppearance.MouseOverBackColor =
                    _theme.SidebarHover;
            }

            _activeButton = button;

            _activeButton.BackColor = _theme.Primary;

            _activeButton.FlatAppearance.MouseOverBackColor =
                _theme.PrimaryDark;
        }

        private void ShowDashboard()
        {
            if (!CloseActiveForm())
            {
                return;
            }

            pnlDashboard.Visible = true;
            pnlDashboard.BringToFront();

            SetActiveButton(btnDashboard);

            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                EmployeeRepository employeeRepository =
                    new EmployeeRepository(_db);

                DepartmentRepository departmentRepository =
                    new DepartmentRepository(_db);

                PositionRepository positionRepository =
                    new PositionRepository(_db);

                _employees = employeeRepository.GetAll();

                lblEmployeesCount.Text =
                    _employees.Count.ToString();

                lblDepartmentsCount.Text =
                    departmentRepository.GetAll().Count.ToString();

                lblPositionsCount.Text =
                    positionRepository.GetAll().Count.ToString();

                LoadEmployeeTable(txtSearch.Text);
            }
            catch (SqlException ex)
            {
                lblEmployeesCount.Text = "-";
                lblDepartmentsCount.Text = "-";
                lblPositionsCount.Text = "-";

                _employees.Clear();
                dgvRecentEmployees.Rows.Clear();

                MessageBox.Show(
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadEmployeeTable(string search = "")
        {
            dgvRecentEmployees.Rows.Clear();

            search = search.Trim();

            foreach (Employee employee in _employees)
            {
                string name = employee.GetFullName();

                string department =
                    employee.DepartmentName ?? "";

                string status =
                    employee.Status ?? "";

                bool match =
                    string.IsNullOrWhiteSpace(search) ||
                    name.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||
                    department.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||
                    status.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase);

                if (match)
                {
                    dgvRecentEmployees.Rows.Add(
                        name,
                        department,
                        status);
                }
            }

            dgvRecentEmployees.ClearSelection();
        }

        private void OpenForm(Form form, Button button)
        {
            if (!CloseActiveForm())
            {
                form.Dispose();
                return;
            }

            pnlDashboard.Visible = false;

            _activeForm = form;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.AutoScroll = true;

            pnlContent.Controls.Add(form);

            form.FormClosed += (s, e) =>
            {
                if (ReferenceEquals(_activeForm, form))
                {
                    _activeForm = null;
                    ShowDashboard();
                }
            };

            SetActiveButton(button);

            form.Show();
            form.BringToFront();
        }

        private bool CloseActiveForm()
        {
            if (_activeForm == null)
            {
                return true;
            }

            Form form = _activeForm;

            _activeForm = null;

            form.Close();

            if (!form.IsDisposed)
            {
                _activeForm = form;
                return false;
            }

            pnlContent.Controls.Remove(form);

            return true;
        }

        private void BtnExit_Click(
            object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (CloseActiveForm())
                {
                    Close();
                }
            }
        }
    }
}
