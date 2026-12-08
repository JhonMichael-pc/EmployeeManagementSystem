using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Presenters;

namespace EmployeeManagementSystem.Views
{
    public partial class PositionForm : Form, IPositionView
    {
        private int _positionId;
        private bool _isClearing;
        private readonly AppTheme _theme;

        public event EventHandler NewRequested;
        public event EventHandler SaveRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler CancelRequested;

        public PositionForm()
        {
            InitializeComponent();
            _theme = new AppTheme();
            ApplyTheme();
            ConfigureGrid();
            btnNew.Click += (s, e) => NewRequested?.Invoke(this, EventArgs.Empty);
            btnSave.Click += (s, e) => SaveRequested?.Invoke(this, EventArgs.Empty);
            btnDelete.Click += (s, e) => DeleteRequested?.Invoke(this, EventArgs.Empty);
            btnCancel.Click += (s, e) => CancelRequested?.Invoke(this, EventArgs.Empty);
            dgvPositions.SelectionChanged += DgvPositions_SelectionChanged;
            dgvPositions.DataBindingComplete += (s, e) =>
            {
                if (_positionId == 0)
                {
                    dgvPositions.ClearSelection();
                    dgvPositions.CurrentCell = null;
                }
            };
            dgvPositions.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                if (dgvPositions.Columns[e.ColumnIndex].Name != "IsActive") return;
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
                new PositionPresenter(this);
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
            lblPositionTitle.ForeColor = _theme.TextDark;
            lblDescription.ForeColor = _theme.TextDark;
            _theme.StyleGrid(dgvPositions);
            _theme.StylePrimaryButton(btnNew);
            _theme.StylePrimaryButton(btnSave);
            _theme.StyleDangerButton(btnDelete);
            _theme.StyleSecondaryButton(btnCancel);
            dgvPositions.RowTemplate.Height = 28;
            dgvPositions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPositions.ColumnHeadersHeight = 34;
            dgvPositions.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void ConfigureGrid()
        {
            dgvPositions.AutoGenerateColumns = false;
            dgvPositions.Columns.Clear();
            dgvPositions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "Position", DataPropertyName = "Title", FillWeight = 32, MinimumWidth = 100 });
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Description", DataPropertyName = "Description", FillWeight = 50, MinimumWidth = 140 });
            dgvPositions.Columns.Add(new DataGridViewTextBoxColumn { Name = "IsActive", HeaderText = "Status", DataPropertyName = "IsActive", FillWeight = 18, MinimumWidth = 75 });
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PositionId { get { return _positionId; } set { _positionId = value; } }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PositionTitle { get { return txtTitle.Text; } set { txtTitle.Text = value; } }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PositionDescription { get { return txtDescription.Text; } set { txtDescription.Text = value; } }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool PositionIsActive { get { return chkIsActive.Checked; } set { chkIsActive.Checked = value; } }

        public void ShowPositions(List<Position> positions)
        {
            _isClearing = true;
            try
            {
                dgvPositions.DataSource = null;
                dgvPositions.DataSource = positions;
                dgvPositions.ClearSelection();
                dgvPositions.CurrentCell = null;
                lblRecords.Text = $"Position Records ({positions.Count})";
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
                _positionId = 0;
                txtTitle.Clear();
                txtDescription.Clear();
                chkIsActive.Checked = true;
                dgvPositions.ClearSelection();
                dgvPositions.CurrentCell = null;
                SetMode(false);
                txtTitle.Focus();
            }
            finally { _isClearing = false; }
        }

        private void SetMode(bool editing)
        {
            btnNew.Enabled = !editing;
            btnSave.Enabled = editing;
            btnDelete.Enabled = editing;
            lblFormTitle.Text = editing ? "Edit Position" : "New Position";
            lblFormTitle.ForeColor = editing ? _theme.Primary : _theme.TextDark;
            btnNew.BackColor = editing ? _theme.Border : _theme.Primary;
            btnSave.BackColor = editing ? _theme.Primary : _theme.Border;
            btnDelete.BackColor = editing ? _theme.Danger : _theme.Border;
            btnNew.ForeColor = editing ? _theme.TextMuted : Color.White;
            btnSave.ForeColor = editing ? Color.White : _theme.TextMuted;
            btnDelete.ForeColor = editing ? Color.White : _theme.TextMuted;
            Text = editing ? "Positions - Editing" : "Positions - New position";
        }

        private void DgvPositions_SelectionChanged(object sender, EventArgs e)
        {
            if (_isClearing || dgvPositions.SelectedRows.Count == 0) return;
            Position selected = dgvPositions.SelectedRows[0].DataBoundItem as Position;
            if (selected == null) return;
            _positionId = selected.Id;
            txtTitle.Text = selected.Title;
            txtDescription.Text = selected.Description ?? "";
            chkIsActive.Checked = selected.IsActive;
            SetMode(true);
        }

        private void PositionForm_Load(object sender, EventArgs e)
        {
        }
    }
}
