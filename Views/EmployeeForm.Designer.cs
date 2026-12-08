using System.Drawing;
using System.Windows.Forms;

namespace EmployeeManagementSystem.Views
{
    partial class EmployeeForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlFieldFirstName;
        private Panel pnlFieldLastName;
        private Panel pnlFieldPhone;
        private Panel pnlFieldEmail;
        private Panel pnlFieldHireDate;
        private Panel pnlFieldSalary;
        private Panel pnlFieldDepartment;
        private Panel pnlFieldPosition;
        private Panel pnlFieldSupervisor;
        private Panel pnlFieldStatus;
        private Panel pnlHeader;
        private Panel pnlForm;
        private Panel pnlRecords;
        private Panel pnlFilters;

        private TableLayoutPanel tblMain;
        private TableLayoutPanel tblFields;
        private FlowLayoutPanel pnlActions;

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblFormTitle;
        private Label lblRecords;

        private Label lblFirstName;
        private Label lblLastName;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblHireDate;
        private Label lblSalary;
        private Label lblDepartment;
        private Label lblPosition;
        private Label lblSupervisor;
        private Label lblStatus;

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtSearch;

        private DateTimePicker dtpHireDate;
        private NumericUpDown nudSalary;

        private ComboBox cmbStatus;
        private ComboBox cmbDepartment;
        private ComboBox cmbPosition;
        private ComboBox cmbSupervisor;
        private ComboBox cmbFilterDepartment;

        private Button btnNew;
        private Button btnSave;
        private Button btnDelete;
        private Button btnCancel;

        private DataGridView dgvEmployees;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlFieldFirstName = new Panel();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            pnlFieldLastName = new Panel();
            txtLastName = new TextBox();
            lblLastName = new Label();
            pnlFieldPhone = new Panel();
            txtPhone = new TextBox();
            lblPhone = new Label();
            pnlFieldEmail = new Panel();
            txtEmail = new TextBox();
            lblEmail = new Label();
            pnlFieldHireDate = new Panel();
            dtpHireDate = new DateTimePicker();
            lblHireDate = new Label();
            pnlFieldSalary = new Panel();
            nudSalary = new NumericUpDown();
            lblSalary = new Label();
            pnlFieldDepartment = new Panel();
            cmbDepartment = new ComboBox();
            lblDepartment = new Label();
            pnlFieldPosition = new Panel();
            cmbPosition = new ComboBox();
            lblPosition = new Label();
            pnlFieldSupervisor = new Panel();
            cmbSupervisor = new ComboBox();
            lblSupervisor = new Label();
            pnlFieldStatus = new Panel();
            cmbStatus = new ComboBox();
            lblStatus = new Label();
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlForm = new Panel();
            tblFields = new TableLayoutPanel();
            pnlActions = new FlowLayoutPanel();
            btnNew = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            lblFormTitle = new Label();
            pnlRecords = new Panel();
            dgvEmployees = new DataGridView();
            pnlFilters = new Panel();
            txtSearch = new TextBox();
            pnlFilterSpace = new Panel();
            cmbFilterDepartment = new ComboBox();
            lblRecords = new Label();
            tblMain = new TableLayoutPanel();
            pnlFieldFirstName.SuspendLayout();
            pnlFieldLastName.SuspendLayout();
            pnlFieldPhone.SuspendLayout();
            pnlFieldEmail.SuspendLayout();
            pnlFieldHireDate.SuspendLayout();
            pnlFieldSalary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSalary).BeginInit();
            pnlFieldDepartment.SuspendLayout();
            pnlFieldPosition.SuspendLayout();
            pnlFieldSupervisor.SuspendLayout();
            pnlFieldStatus.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlForm.SuspendLayout();
            tblFields.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            pnlFilters.SuspendLayout();
            tblMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFieldFirstName
            // 
            pnlFieldFirstName.Controls.Add(txtFirstName);
            pnlFieldFirstName.Controls.Add(lblFirstName);
            pnlFieldFirstName.Dock = DockStyle.Fill;
            pnlFieldFirstName.Location = new Point(0, 0);
            pnlFieldFirstName.Margin = new Padding(0, 0, 8, 2);
            pnlFieldFirstName.Name = "pnlFieldFirstName";
            pnlFieldFirstName.Size = new Size(198, 51);
            pnlFieldFirstName.TabIndex = 0;
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = Color.White;
            txtFirstName.Dock = DockStyle.Top;
            txtFirstName.ForeColor = Color.FromArgb(15, 23, 42);
            txtFirstName.Location = new Point(0, 20);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "Enter first name";
            txtFirstName.Size = new Size(198, 25);
            txtFirstName.TabIndex = 0;
            // 
            // lblFirstName
            // 
            lblFirstName.Dock = DockStyle.Top;
            lblFirstName.ForeColor = Color.FromArgb(51, 65, 85);
            lblFirstName.Location = new Point(0, 0);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(198, 20);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name";
            // 
            // pnlFieldLastName
            // 
            pnlFieldLastName.Controls.Add(txtLastName);
            pnlFieldLastName.Controls.Add(lblLastName);
            pnlFieldLastName.Dock = DockStyle.Fill;
            pnlFieldLastName.Location = new Point(206, 0);
            pnlFieldLastName.Margin = new Padding(0, 0, 8, 2);
            pnlFieldLastName.Name = "pnlFieldLastName";
            pnlFieldLastName.Size = new Size(198, 51);
            pnlFieldLastName.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.BackColor = Color.White;
            txtLastName.Dock = DockStyle.Top;
            txtLastName.ForeColor = Color.FromArgb(15, 23, 42);
            txtLastName.Location = new Point(0, 20);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "Enter last name";
            txtLastName.Size = new Size(198, 25);
            txtLastName.TabIndex = 0;
            // 
            // lblLastName
            // 
            lblLastName.Dock = DockStyle.Top;
            lblLastName.ForeColor = Color.FromArgb(51, 65, 85);
            lblLastName.Location = new Point(0, 0);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(198, 20);
            lblLastName.TabIndex = 0;
            lblLastName.Text = "Last Name";
            // 
            // pnlFieldPhone
            // 
            pnlFieldPhone.Controls.Add(txtPhone);
            pnlFieldPhone.Controls.Add(lblPhone);
            pnlFieldPhone.Dock = DockStyle.Fill;
            pnlFieldPhone.Location = new Point(412, 0);
            pnlFieldPhone.Margin = new Padding(0, 0, 8, 2);
            pnlFieldPhone.Name = "pnlFieldPhone";
            pnlFieldPhone.Size = new Size(198, 51);
            pnlFieldPhone.TabIndex = 2;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.White;
            txtPhone.Dock = DockStyle.Top;
            txtPhone.ForeColor = Color.FromArgb(15, 23, 42);
            txtPhone.Location = new Point(0, 20);
            txtPhone.MaxLength = 15;
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "Enter phone";
            txtPhone.Size = new Size(198, 25);
            txtPhone.TabIndex = 0;
            // 
            // lblPhone
            // 
            lblPhone.Dock = DockStyle.Top;
            lblPhone.ForeColor = Color.FromArgb(51, 65, 85);
            lblPhone.Location = new Point(0, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(198, 20);
            lblPhone.TabIndex = 0;
            lblPhone.Text = "Phone";
            // 
            // pnlFieldEmail
            // 
            pnlFieldEmail.Controls.Add(txtEmail);
            pnlFieldEmail.Controls.Add(lblEmail);
            pnlFieldEmail.Dock = DockStyle.Fill;
            pnlFieldEmail.Location = new Point(618, 0);
            pnlFieldEmail.Margin = new Padding(0, 0, 8, 2);
            pnlFieldEmail.Name = "pnlFieldEmail";
            pnlFieldEmail.Size = new Size(198, 51);
            pnlFieldEmail.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.Dock = DockStyle.Top;
            txtEmail.ForeColor = Color.FromArgb(15, 23, 42);
            txtEmail.Location = new Point(0, 20);
            txtEmail.MaxLength = 50;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter email";
            txtEmail.Size = new Size(198, 25);
            txtEmail.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.Dock = DockStyle.Top;
            lblEmail.ForeColor = Color.FromArgb(51, 65, 85);
            lblEmail.Location = new Point(0, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(198, 20);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email";
            // 
            // pnlFieldHireDate
            // 
            pnlFieldHireDate.Controls.Add(dtpHireDate);
            pnlFieldHireDate.Controls.Add(lblHireDate);
            pnlFieldHireDate.Dock = DockStyle.Fill;
            pnlFieldHireDate.Location = new Point(0, 53);
            pnlFieldHireDate.Margin = new Padding(0, 0, 8, 2);
            pnlFieldHireDate.Name = "pnlFieldHireDate";
            pnlFieldHireDate.Size = new Size(198, 51);
            pnlFieldHireDate.TabIndex = 4;
            // 
            // dtpHireDate
            // 
            dtpHireDate.BackColor = Color.White;
            dtpHireDate.Dock = DockStyle.Top;
            dtpHireDate.ForeColor = Color.FromArgb(15, 23, 42);
            dtpHireDate.Format = DateTimePickerFormat.Short;
            dtpHireDate.Location = new Point(0, 20);
            dtpHireDate.Name = "dtpHireDate";
            dtpHireDate.Size = new Size(198, 25);
            dtpHireDate.TabIndex = 0;
            // 
            // lblHireDate
            // 
            lblHireDate.Dock = DockStyle.Top;
            lblHireDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblHireDate.Location = new Point(0, 0);
            lblHireDate.Name = "lblHireDate";
            lblHireDate.Size = new Size(198, 20);
            lblHireDate.TabIndex = 0;
            lblHireDate.Text = "Hire Date";
            // 
            // pnlFieldSalary
            // 
            pnlFieldSalary.Controls.Add(nudSalary);
            pnlFieldSalary.Controls.Add(lblSalary);
            pnlFieldSalary.Dock = DockStyle.Fill;
            pnlFieldSalary.Location = new Point(206, 53);
            pnlFieldSalary.Margin = new Padding(0, 0, 8, 2);
            pnlFieldSalary.Name = "pnlFieldSalary";
            pnlFieldSalary.Size = new Size(198, 51);
            pnlFieldSalary.TabIndex = 5;
            // 
            // nudSalary
            // 
            nudSalary.BackColor = Color.White;
            nudSalary.DecimalPlaces = 2;
            nudSalary.Dock = DockStyle.Top;
            nudSalary.ForeColor = Color.FromArgb(15, 23, 42);
            nudSalary.Location = new Point(0, 20);
            nudSalary.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudSalary.Name = "nudSalary";
            nudSalary.Size = new Size(198, 25);
            nudSalary.TabIndex = 0;
            nudSalary.ThousandsSeparator = true;
            // 
            // lblSalary
            // 
            lblSalary.Dock = DockStyle.Top;
            lblSalary.ForeColor = Color.FromArgb(51, 65, 85);
            lblSalary.Location = new Point(0, 0);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(198, 20);
            lblSalary.TabIndex = 0;
            lblSalary.Text = "Salary";
            // 
            // pnlFieldDepartment
            // 
            pnlFieldDepartment.Controls.Add(cmbDepartment);
            pnlFieldDepartment.Controls.Add(lblDepartment);
            pnlFieldDepartment.Dock = DockStyle.Fill;
            pnlFieldDepartment.Location = new Point(412, 53);
            pnlFieldDepartment.Margin = new Padding(0, 0, 8, 2);
            pnlFieldDepartment.Name = "pnlFieldDepartment";
            pnlFieldDepartment.Size = new Size(198, 51);
            pnlFieldDepartment.TabIndex = 6;
            // 
            // cmbDepartment
            // 
            cmbDepartment.BackColor = Color.White;
            cmbDepartment.Dock = DockStyle.Top;
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.ForeColor = Color.FromArgb(15, 23, 42);
            cmbDepartment.Location = new Point(0, 20);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(198, 25);
            cmbDepartment.TabIndex = 0;
            // 
            // lblDepartment
            // 
            lblDepartment.Dock = DockStyle.Top;
            lblDepartment.ForeColor = Color.FromArgb(51, 65, 85);
            lblDepartment.Location = new Point(0, 0);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(198, 20);
            lblDepartment.TabIndex = 0;
            lblDepartment.Text = "Department";
            // 
            // pnlFieldPosition
            // 
            pnlFieldPosition.Controls.Add(cmbPosition);
            pnlFieldPosition.Controls.Add(lblPosition);
            pnlFieldPosition.Dock = DockStyle.Fill;
            pnlFieldPosition.Location = new Point(618, 53);
            pnlFieldPosition.Margin = new Padding(0, 0, 8, 2);
            pnlFieldPosition.Name = "pnlFieldPosition";
            pnlFieldPosition.Size = new Size(198, 51);
            pnlFieldPosition.TabIndex = 7;
            // 
            // cmbPosition
            // 
            cmbPosition.BackColor = Color.White;
            cmbPosition.Dock = DockStyle.Top;
            cmbPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPosition.ForeColor = Color.FromArgb(15, 23, 42);
            cmbPosition.Location = new Point(0, 20);
            cmbPosition.Name = "cmbPosition";
            cmbPosition.Size = new Size(198, 25);
            cmbPosition.TabIndex = 0;
            // 
            // lblPosition
            // 
            lblPosition.Dock = DockStyle.Top;
            lblPosition.ForeColor = Color.FromArgb(51, 65, 85);
            lblPosition.Location = new Point(0, 0);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(198, 20);
            lblPosition.TabIndex = 0;
            lblPosition.Text = "Position";
            // 
            // pnlFieldSupervisor
            // 
            pnlFieldSupervisor.Controls.Add(cmbSupervisor);
            pnlFieldSupervisor.Controls.Add(lblSupervisor);
            pnlFieldSupervisor.Dock = DockStyle.Fill;
            pnlFieldSupervisor.Location = new Point(0, 106);
            pnlFieldSupervisor.Margin = new Padding(0, 0, 8, 2);
            pnlFieldSupervisor.Name = "pnlFieldSupervisor";
            pnlFieldSupervisor.Size = new Size(198, 52);
            pnlFieldSupervisor.TabIndex = 8;
            // 
            // cmbSupervisor
            // 
            cmbSupervisor.BackColor = Color.White;
            cmbSupervisor.Dock = DockStyle.Top;
            cmbSupervisor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupervisor.ForeColor = Color.FromArgb(15, 23, 42);
            cmbSupervisor.Location = new Point(0, 20);
            cmbSupervisor.Name = "cmbSupervisor";
            cmbSupervisor.Size = new Size(198, 25);
            cmbSupervisor.TabIndex = 0;
            // 
            // lblSupervisor
            // 
            lblSupervisor.Dock = DockStyle.Top;
            lblSupervisor.ForeColor = Color.FromArgb(51, 65, 85);
            lblSupervisor.Location = new Point(0, 0);
            lblSupervisor.Name = "lblSupervisor";
            lblSupervisor.Size = new Size(198, 20);
            lblSupervisor.TabIndex = 0;
            lblSupervisor.Text = "Supervisor";
            // 
            // pnlFieldStatus
            // 
            pnlFieldStatus.Controls.Add(cmbStatus);
            pnlFieldStatus.Controls.Add(lblStatus);
            pnlFieldStatus.Dock = DockStyle.Fill;
            pnlFieldStatus.Location = new Point(206, 106);
            pnlFieldStatus.Margin = new Padding(0, 0, 8, 2);
            pnlFieldStatus.Name = "pnlFieldStatus";
            pnlFieldStatus.Size = new Size(198, 52);
            pnlFieldStatus.TabIndex = 9;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.White;
            cmbStatus.Dock = DockStyle.Top;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.ForeColor = Color.FromArgb(15, 23, 42);
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.Location = new Point(0, 20);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(198, 25);
            cmbStatus.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Top;
            lblStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblStatus.Location = new Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(198, 20);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Status";
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(3, 3);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(842, 58);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(0, 34);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(842, 24);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "Manage employee information and records";
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI Semibold", 20F);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(842, 34);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Employees";
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(tblFields);
            pnlForm.Controls.Add(pnlActions);
            pnlForm.Controls.Add(lblFormTitle);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(0, 64);
            pnlForm.Margin = new Padding(0, 0, 0, 10);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(12, 10, 12, 10);
            pnlForm.Size = new Size(848, 250);
            pnlForm.TabIndex = 1;
            // 
            // tblFields
            // 
            tblFields.ColumnCount = 4;
            tblFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblFields.Controls.Add(pnlFieldFirstName, 0, 0);
            tblFields.Controls.Add(pnlFieldLastName, 1, 0);
            tblFields.Controls.Add(pnlFieldPhone, 2, 0);
            tblFields.Controls.Add(pnlFieldEmail, 3, 0);
            tblFields.Controls.Add(pnlFieldHireDate, 0, 1);
            tblFields.Controls.Add(pnlFieldSalary, 1, 1);
            tblFields.Controls.Add(pnlFieldDepartment, 2, 1);
            tblFields.Controls.Add(pnlFieldPosition, 3, 1);
            tblFields.Controls.Add(pnlFieldSupervisor, 0, 2);
            tblFields.Controls.Add(pnlFieldStatus, 1, 2);
            tblFields.Dock = DockStyle.Fill;
            tblFields.Location = new Point(12, 40);
            tblFields.Name = "tblFields";
            tblFields.RowCount = 3;
            tblFields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblFields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tblFields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            tblFields.Size = new Size(824, 160);
            tblFields.TabIndex = 0;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnNew);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Controls.Add(btnCancel);
            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.Location = new Point(12, 200);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(824, 40);
            pnlActions.TabIndex = 1;
            pnlActions.WrapContents = false;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(3, 3);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(96, 32);
            btnNew.TabIndex = 0;
            btnNew.Text = "+ New";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(105, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 32);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(207, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(96, 32);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(309, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(96, 32);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            // 
            // lblFormTitle
            // 
            lblFormTitle.Dock = DockStyle.Top;
            lblFormTitle.Font = new Font("Segoe UI Semibold", 14F);
            lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormTitle.Location = new Point(12, 10);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(824, 30);
            lblFormTitle.TabIndex = 2;
            lblFormTitle.Text = "New Employee";
            // 
            // pnlRecords
            // 
            pnlRecords.BackColor = Color.White;
            pnlRecords.Controls.Add(dgvEmployees);
            pnlRecords.Controls.Add(pnlFilters);
            pnlRecords.Controls.Add(lblRecords);
            pnlRecords.Dock = DockStyle.Fill;
            pnlRecords.Location = new Point(0, 324);
            pnlRecords.Margin = new Padding(0);
            pnlRecords.Name = "pnlRecords";
            pnlRecords.Padding = new Padding(12, 10, 12, 10);
            pnlRecords.Size = new Size(848, 252);
            pnlRecords.TabIndex = 2;
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvEmployees.BackgroundColor = Color.White;
            dgvEmployees.BorderStyle = BorderStyle.None;
            dgvEmployees.Dock = DockStyle.Fill;
            dgvEmployees.Location = new Point(12, 78);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new Size(824, 164);
            dgvEmployees.TabIndex = 0;
            // 
            // pnlFilters
            // 
            pnlFilters.Controls.Add(txtSearch);
            pnlFilters.Controls.Add(pnlFilterSpace);
            pnlFilters.Controls.Add(cmbFilterDepartment);
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Location = new Point(12, 40);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(0, 3, 0, 4);
            pnlFilters.Size = new Size(824, 38);
            pnlFilters.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(0, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search employee...";
            txtSearch.Size = new Size(622, 27);
            txtSearch.TabIndex = 0;
            // 
            // pnlFilterSpace
            // 
            pnlFilterSpace.Dock = DockStyle.Right;
            pnlFilterSpace.Location = new Point(622, 3);
            pnlFilterSpace.Name = "pnlFilterSpace";
            pnlFilterSpace.Size = new Size(12, 31);
            pnlFilterSpace.TabIndex = 1;
            // 
            // cmbFilterDepartment
            // 
            cmbFilterDepartment.Dock = DockStyle.Right;
            cmbFilterDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterDepartment.Location = new Point(634, 3);
            cmbFilterDepartment.Name = "cmbFilterDepartment";
            cmbFilterDepartment.Size = new Size(190, 25);
            cmbFilterDepartment.TabIndex = 2;
            // 
            // lblRecords
            // 
            lblRecords.Dock = DockStyle.Top;
            lblRecords.Font = new Font("Segoe UI Semibold", 14F);
            lblRecords.ForeColor = Color.FromArgb(15, 23, 42);
            lblRecords.Location = new Point(12, 10);
            lblRecords.Name = "lblRecords";
            lblRecords.Size = new Size(824, 30);
            lblRecords.TabIndex = 2;
            lblRecords.Text = "Employee Records";
            // 
            // tblMain
            // 
            tblMain.ColumnCount = 1;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMain.Controls.Add(pnlHeader, 0, 0);
            tblMain.Controls.Add(pnlForm, 0, 1);
            tblMain.Controls.Add(pnlRecords, 0, 2);
            tblMain.Dock = DockStyle.Fill;
            tblMain.Location = new Point(16, 12);
            tblMain.Name = "tblMain";
            tblMain.RowCount = 3;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 260F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMain.Size = new Size(848, 576);
            tblMain.TabIndex = 0;
            // 
            // EmployeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(880, 600);
            Controls.Add(tblMain);
            Font = new Font("Segoe UI", 10F);
            Name = "EmployeeForm";
            Padding = new Padding(16, 12, 16, 12);
            Text = "Employees";
            Load += EmployeeForm_Load;
            pnlFieldFirstName.ResumeLayout(false);
            pnlFieldFirstName.PerformLayout();
            pnlFieldLastName.ResumeLayout(false);
            pnlFieldLastName.PerformLayout();
            pnlFieldPhone.ResumeLayout(false);
            pnlFieldPhone.PerformLayout();
            pnlFieldEmail.ResumeLayout(false);
            pnlFieldEmail.PerformLayout();
            pnlFieldHireDate.ResumeLayout(false);
            pnlFieldSalary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudSalary).EndInit();
            pnlFieldDepartment.ResumeLayout(false);
            pnlFieldPosition.ResumeLayout(false);
            pnlFieldSupervisor.ResumeLayout(false);
            pnlFieldStatus.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            tblFields.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            pnlRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            pnlFilters.ResumeLayout(false);
            pnlFilters.PerformLayout();
            tblMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlFilterSpace;
    }
}
