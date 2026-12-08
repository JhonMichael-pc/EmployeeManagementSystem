using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Presenters;

namespace EmployeeManagementSystem.Views
{
    public partial class EmployeeForm : Form, IEmployeeView
    {
        private int _employeeId;
        private bool _loading;
        private bool _isClearing;

        private readonly AppTheme _theme;

        public event EventHandler SaveRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler NewRequested;
        public event EventHandler FilterChanged;
        public event EventHandler CancelRequested;
        public event EventHandler SearchChanged;

        public EmployeeForm()
        {
            InitializeComponent();

            _theme = new AppTheme();

            ApplyTheme();

            btnNew.Click += (s, e) =>
                NewRequested?.Invoke(this, EventArgs.Empty);

            btnSave.Click += (s, e) =>
                SaveRequested?.Invoke(this, EventArgs.Empty);

            btnDelete.Click += (s, e) =>
                DeleteRequested?.Invoke(this, EventArgs.Empty);

            btnCancel.Click += (s, e) =>
                CancelRequested?.Invoke(this, EventArgs.Empty);

            txtSearch.TextChanged += (s, e) =>
            {
                if (!_loading)
                    SearchChanged?.Invoke(this, EventArgs.Empty);
            };

            cmbFilterDepartment.SelectedIndexChanged += (s, e) =>
            {
                if (!_loading)
                    FilterChanged?.Invoke(this, EventArgs.Empty);
            };

            dgvEmployees.SelectionChanged +=
                DgvEmployees_SelectionChanged;

            dgvEmployees.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 ||
                    e.ColumnIndex < 0 ||
                    e.Value == null)
                    return;

                if (dgvEmployees.Columns[e.ColumnIndex].Name != "Status")
                    return;

                bool active = string.Equals(
                    e.Value.ToString(),
                    "Active",
                    StringComparison.OrdinalIgnoreCase);

                e.CellStyle.ForeColor =
                    active ? _theme.Success : _theme.Danger;

                e.CellStyle.SelectionForeColor =
                    e.CellStyle.ForeColor;
            };

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Active");
            cmbStatus.Items.Add("Inactive");
            cmbStatus.SelectedIndex = 0;

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                new EmployeePresenter(this);
                ClearForm();
            }
            else
            {
                SetMode(false);
            }
        }

        private void ApplyTheme()
        {
            BackColor = _theme.Background;

            pnlHeader.BackColor = _theme.Background;
            pnlForm.BackColor = _theme.Card;
            pnlRecords.BackColor = _theme.Card;

            lblTitle.ForeColor = _theme.TextDark;
            lblSubtitle.ForeColor = _theme.TextMuted;
            lblFormTitle.ForeColor = _theme.TextDark;
            lblRecords.ForeColor = _theme.TextDark;

            _theme.StyleGrid(dgvEmployees);
            _theme.StylePrimaryButton(btnNew);
            _theme.StylePrimaryButton(btnSave);
            _theme.StyleDangerButton(btnDelete);
            _theme.StyleSecondaryButton(btnCancel);

            btnNew.UseVisualStyleBackColor = false;
            btnSave.UseVisualStyleBackColor = false;
            btnDelete.UseVisualStyleBackColor = false;
            btnCancel.UseVisualStyleBackColor = false;

            txtSearch.BackColor = _theme.Card;
            txtSearch.ForeColor = _theme.TextDark;

            dgvEmployees.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvEmployees.ColumnHeadersHeight = 30;
            dgvEmployees.RowTemplate.Height = 28;
            dgvEmployees.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvEmployees.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            dgvEmployees.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvEmployees.DefaultCellStyle.Padding =
                new Padding(5, 0, 5, 0);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchText
        {
            get { return txtSearch.Text; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int EmployeeId
        {
            get { return _employeeId; }
            set { _employeeId = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FirstName
        {
            get { return txtFirstName.Text; }
            set { txtFirstName.Text = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LastName
        {
            get { return txtLastName.Text; }
            set { txtLastName.Text = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Phone
        {
            get { return txtPhone.Text; }
            set { txtPhone.Text = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Email
        {
            get { return txtEmail.Text; }
            set { txtEmail.Text = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime HireDate
        {
            get { return dtpHireDate.Value; }
            set { dtpHireDate.Value = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Salary
        {
            get { return nudSalary.Value; }
            set { nudSalary.Value = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Status
        {
            get { return cmbStatus.Text; }
            set { cmbStatus.Text = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SelectedDepartmentId
        {
            get { return GetSelectedId(cmbDepartment); }
            set { SetSelectedId(cmbDepartment, value); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SelectedPositionId
        {
            get { return GetSelectedId(cmbPosition); }
            set { SetSelectedId(cmbPosition, value); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SelectedSupervisorId
        {
            get { return GetSelectedId(cmbSupervisor); }
            set { SetSelectedId(cmbSupervisor, value); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? FilterDepartmentId
        {
            get
            {
                int? id = GetSelectedId(cmbFilterDepartment);

                if (!id.HasValue || id.Value == 0)
                    return null;

                return id;
            }
        }

        public void ShowEmployees(List<Employee> employees)
        {
            _isClearing = true;

            try
            {
                dgvEmployees.AutoGenerateColumns = true;
                dgvEmployees.DataSource = null;
                dgvEmployees.DataSource = employees;

                string[] hidden =
                {
                    "Id",
                    "DepartmentId",
                    "PositionId",
                    "SupervisorId",
                    "IsActive",
                    "DisplayName"
                };

                foreach (string name in hidden)
                {
                    if (dgvEmployees.Columns[name] != null)
                        dgvEmployees.Columns[name].Visible = false;
                }

                SetHeader("FirstName", "First Name");
                SetHeader("LastName", "Last Name");
                SetHeader("HireDate", "Hire Date");
                SetHeader("DepartmentName", "Department");
                SetHeader("PositionTitle", "Position");

                string[] order =
                {
                    "FirstName",
                    "LastName",
                    "DepartmentName",
                    "PositionTitle",
                    "Phone",
                    "Email",
                    "HireDate",
                    "Salary",
                    "Status"
                };

                for (int i = 0; i < order.Length; i++)
                {
                    if (dgvEmployees.Columns[order[i]] != null)
                    {
                        dgvEmployees.Columns[order[i]].DisplayIndex = i;
                    }
                }

                if (dgvEmployees.Columns["Salary"] != null)
                {
                    dgvEmployees.Columns["Salary"]
                        .DefaultCellStyle.Format = "N2";
                }

                if (dgvEmployees.Columns["HireDate"] != null)
                {
                    dgvEmployees.Columns["HireDate"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                dgvEmployees.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.None;

                int[] widths = { 105, 105, 150, 120, 115, 180, 100, 100, 85 };
                for (int i = 0; i < order.Length; i++)
                {
                    if (dgvEmployees.Columns[order[i]] != null)
                        dgvEmployees.Columns[order[i]].Width = widths[i];
                }

                dgvEmployees.ClearSelection();
                dgvEmployees.CurrentCell = null;

                lblRecords.Text =
                    $"Employee Records ({employees.Count})";
            }
            finally
            {
                _isClearing = false;
            }
        }

        public void LoadDepartments(List<Department> departments)
        {
            _loading = true;

            try
            {
                cmbDepartment.DataSource =
                    new List<Department>(departments);

                cmbDepartment.DisplayMember = "Name";
                cmbDepartment.ValueMember = "Id";
                cmbDepartment.SelectedIndex = -1;

                List<Department> filterList =
                    new List<Department>();

                filterList.Add(
                    new Department(0, "All departments", null, true));

                filterList.AddRange(departments);

                cmbFilterDepartment.DataSource = filterList;
                cmbFilterDepartment.DisplayMember = "Name";
                cmbFilterDepartment.ValueMember = "Id";
                cmbFilterDepartment.SelectedIndex = 0;
            }
            finally
            {
                _loading = false;
            }
        }

        public void LoadPositions(List<Position> positions)
        {
            cmbPosition.DataSource = positions;
            cmbPosition.DisplayMember = "Title";
            cmbPosition.ValueMember = "Id";
            cmbPosition.SelectedIndex = -1;
        }

        public void LoadSupervisors(List<Employee> supervisors)
        {
            int? previous = GetSelectedId(cmbSupervisor);

            cmbSupervisor.DataSource =
                new List<Employee>(supervisors);

            cmbSupervisor.DisplayMember = "DisplayName";
            cmbSupervisor.ValueMember = "Id";

            SetSelectedId(cmbSupervisor, previous);
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(
                message,
                "Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public bool Confirm(string message)
        {
            DialogResult result = MessageBox.Show(
                message,
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            return result == DialogResult.Yes;
        }

        public void ClearForm()
        {
            _isClearing = true;

            try
            {
                _employeeId = 0;

                txtFirstName.Clear();
                txtLastName.Clear();
                txtPhone.Clear();
                txtEmail.Clear();

                dtpHireDate.Value = DateTime.Today;
                nudSalary.Value = 0;

                cmbStatus.SelectedIndex = 0;
                cmbDepartment.SelectedIndex = -1;
                cmbPosition.SelectedIndex = -1;
                cmbSupervisor.SelectedIndex = -1;

                dgvEmployees.ClearSelection();
                dgvEmployees.CurrentCell = null;

                SetMode(false);
                txtFirstName.Focus();
            }
            finally
            {
                _isClearing = false;
            }
        }

        private void SetHeader(string column, string text)
        {
            if (dgvEmployees.Columns[column] != null)
                dgvEmployees.Columns[column].HeaderText = text;
        }

        private int? GetSelectedId(ComboBox combo)
        {
            if (combo.SelectedIndex < 0)
                return null;

            if (combo.SelectedValue is int id)
                return id;

            return null;
        }

        private void SetSelectedId(ComboBox combo, int? id)
        {
            if (!id.HasValue)
            {
                combo.SelectedIndex = -1;
                return;
            }

            combo.SelectedValue = id.Value;

            if (!(combo.SelectedValue is int selectedId) ||
                selectedId != id.Value)
            {
                combo.SelectedIndex = -1;
            }
        }

        private void DgvEmployees_SelectionChanged(
            object sender, EventArgs e)
        {
            if (_isClearing)
                return;

            if (dgvEmployees.SelectedRows.Count == 0)
                return;

            Employee selected =
                dgvEmployees.SelectedRows[0].DataBoundItem as Employee;

            if (selected == null)
                return;

            _employeeId = selected.Id;

            txtFirstName.Text = selected.FirstName;
            txtLastName.Text = selected.LastName;
            txtPhone.Text = selected.Phone;
            txtEmail.Text = selected.Email ?? "";

            dtpHireDate.Value = selected.HireDate;
            nudSalary.Value = selected.Salary;

            cmbStatus.Text = selected.Status;

            SelectedDepartmentId = selected.DepartmentId;
            SelectedPositionId = selected.PositionId;
            SelectedSupervisorId = selected.SupervisorId;

            SetMode(true);
        }

        private void SetMode(bool editing)
        {
            btnNew.Enabled = !editing;
            btnSave.Enabled = editing;
            btnDelete.Enabled = editing;

            lblFormTitle.Text = editing
                ? "Edit Employee"
                : "New Employee";

            lblFormTitle.ForeColor = editing
                ? _theme.Primary
                : _theme.TextDark;

            btnNew.BackColor = editing
                ? _theme.Border
                : _theme.Primary;

            btnSave.BackColor = editing
                ? _theme.Primary
                : _theme.Border;

            btnDelete.BackColor = editing
                ? _theme.Danger
                : _theme.Border;

            btnNew.ForeColor = editing
                ? _theme.TextMuted
                : Color.White;

            btnSave.ForeColor = editing
                ? Color.White
                : _theme.TextMuted;

            btnDelete.ForeColor = editing
                ? Color.White
                : _theme.TextMuted;

            Text = editing
                ? "Employees - Editing"
                : "Employees - New employee";
        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                ClearForm();
        }
    }
}
