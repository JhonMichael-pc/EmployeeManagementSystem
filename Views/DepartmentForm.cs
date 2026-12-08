using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Presenters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Reflection.PortableExecutable;
using System.Windows.Forms;

namespace EmployeeManagementSystem.Views
{
    public partial class DepartmentForm : Form, IDepartmentView
    {
        private int _departmentId;
        private bool _isClearing;
        private readonly AppTheme _theme;

        public event EventHandler NewRequested;
        public event EventHandler SaveRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler CancelRequested;

        public DepartmentForm()
        {
            InitializeComponent();
            _theme = new AppTheme();
            ApplyTheme();
            ConfigureGrid();
            btnNew.Click += (s, e) => NewRequested?.Invoke(this, EventArgs.Empty);
            btnSave.Click += (s, e) => SaveRequested?.Invoke(this, EventArgs.Empty);
            btnDelete.Click += (s, e) => DeleteRequested?.Invoke(this, EventArgs.Empty);
            btnCancel.Click += (s, e) => CancelRequested?.Invoke(this, EventArgs.Empty);
            dgvDepartments.SelectionChanged += DgvDepartments_SelectionChanged;
            dgvDepartments.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                if (dgvDepartments.Columns[e.ColumnIndex].Name != "IsActive") return;
                if (e.Value is bool active)
                {
                    e.Value = active ? "Active" : "Inactive";
                    e.CellStyle.ForeColor = active ? _theme.Success : _theme.Danger;
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                    e.FormattingApplied = true;
                }
            };
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                new DepartmentPresenter(this);
                ClearForm();
            }
            else SetMode(false);
        }

        private void ApplyTheme()
        {
            BackColor = _theme.Background;
            pnlHeader.BackColor = _theme.Background;
            pnlForm.BackColor = _theme.Card;
            pnlRecords.BackColor = _theme.Card;
            lblTitle.ForeColor = _theme.TextDark;
            lblSubtitle.ForeColor = _theme.TextMuted;
            lblRecords.ForeColor = _theme.TextDark;
            lblName.ForeColor = _theme.TextDark;
            lblDescription.ForeColor = _theme.TextDark;
            _theme.StyleGrid(dgvDepartments);
            _theme.StylePrimaryButton(btnNew);
            _theme.StylePrimaryButton(btnSave);
            _theme.StyleDangerButton(btnDelete);
            _theme.StyleSecondaryButton(btnCancel);
            dgvDepartments.RowTemplate.Height = 28;
            dgvDepartments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDepartments.ColumnHeadersHeight = 34;
            dgvDepartments.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void ConfigureGrid()
        {
            dgvDepartments.AutoGenerateColumns = false;
            dgvDepartments.Columns.Clear();
            dgvDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepartments.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Name", DataPropertyName = "Name", FillWeight = 32, MinimumWidth = 100 });
            dgvDepartments.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Description", DataPropertyName = "Description", FillWeight = 50, MinimumWidth = 140 });
            dgvDepartments.Columns.Add(new DataGridViewTextBoxColumn { Name = "IsActive", HeaderText = "Status", DataPropertyName = "IsActive", FillWeight = 18, MinimumWidth = 75 });
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int DepartmentId { get { return _departmentId; } set { _departmentId = value; } }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DepartmentName { get { return txtName.Text; } set { txtName.Text = value; } }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DepartmentDescription { get { return txtDescription.Text; } set { txtDescription.Text = value; } }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DepartmentIsActive { get { return chkIsActive.Checked; } set { chkIsActive.Checked = value; } }

        public void ShowDepartments(List<Department> departments)
        {
            _isClearing = true;
            try
            {
                dgvDepartments.DataSource = null;
                dgvDepartments.DataSource = departments;
                dgvDepartments.ClearSelection();
                dgvDepartments.CurrentCell = null;
                lblRecords.Text = $"Department Records ({departments.Count})";
            }
            finally { _isClearing = false; }
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public bool Confirm(string message)
        {
            return MessageBox.Show(message, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public void ClearForm()
        {
            _isClearing = true;
            try
            {
                _departmentId = 0;
                txtName.Clear();
                txtDescription.Clear();
                chkIsActive.Checked = true;
                dgvDepartments.ClearSelection();
                dgvDepartments.CurrentCell = null;
                SetMode(false);
                txtName.Focus();
            }
            finally { _isClearing = false; }
        }

        private void SetMode(bool editing)
        {
            btnNew.Enabled = !editing;
            btnSave.Enabled = editing;
            btnDelete.Enabled = editing;
            lblFormTitle.Text = editing ? "Edit Department" : "New Department";
            lblFormTitle.ForeColor = editing ? _theme.Primary : _theme.TextDark;
            btnNew.BackColor = editing ? _theme.Border : _theme.Primary;
            btnSave.BackColor = editing ? _theme.Primary : _theme.Border;
            btnDelete.BackColor = editing ? _theme.Danger : _theme.Border;
            btnNew.ForeColor = editing ? _theme.TextMuted : Color.White;
            btnSave.ForeColor = editing ? Color.White : _theme.TextMuted;
            btnDelete.ForeColor = editing ? Color.White : _theme.TextMuted;
            Text = editing ? "Departments - Editing" : "Departments - New department";
        }

        private void DgvDepartments_SelectionChanged(object sender, EventArgs e)
        {
            if (_isClearing || dgvDepartments.SelectedRows.Count == 0) return;
            Department selected = dgvDepartments.SelectedRows[0].DataBoundItem as Department;
            if (selected == null) return;
            _departmentId = selected.Id;
            txtName.Text = selected.Name;
            txtDescription.Text = selected.Description;
            chkIsActive.Checked = selected.IsActive;
            SetMode(true);
        }

        private void DepartmentForm_Load(object sender, EventArgs e)
        {
        }
    }
}
