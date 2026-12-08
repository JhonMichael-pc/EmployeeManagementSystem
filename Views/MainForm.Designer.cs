
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Font = System.Drawing.Font;

namespace EmployeeManagementSystem.Views
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlDashboard;
        private Panel pnlHeader;

        private Panel pnlCardEmployees;
        private Panel pnlCardDepartments;
        private Panel pnlCardPositions;
        private Panel pnlEmployeeList;

        private Button btnDashboard;
        private Button btnEmployees;
        private Button btnDepartments;
        private Button btnPositions;
        private Button btnExit;
        private Button btnAddEmployee;

        private Label lblTitle;
        private Label lblBrand;
        private Label lblWorkspace;
        private Label lblSubtitle;

        private Label lblEmployeesCount;
        private Label lblDepartmentsCount;
        private Label lblPositionsCount;

        private Label lblEmployees;
        private Label lblDepartments;
        private Label lblPositions;
        private Label lblEmployeeList;

        private TextBox txtSearch;
        private DataGridView dgvRecentEmployees;

        private TableLayoutPanel tblCards;
        private TableLayoutPanel tblDashboard;
        private FlowLayoutPanel pnlNavigation;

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
            pnlSidebar = new Panel();
            pnlNavigation = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnEmployees = new Button();
            btnDepartments = new Button();
            btnPositions = new Button();
            lblWorkspace = new Label();
            lblBrand = new Label();
            btnExit = new Button();
            pnlContent = new Panel();
            pnlDashboard = new Panel();
            tblDashboard = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            tblCards = new TableLayoutPanel();
            pnlCardEmployees = new Panel();
            lblEmployeesCount = new Label();
            lblEmployees = new Label();
            pnlCardDepartments = new Panel();
            lblDepartmentsCount = new Label();
            lblDepartments = new Label();
            pnlCardPositions = new Panel();
            lblPositionsCount = new Label();
            lblPositions = new Label();
            pnlEmployeeList = new Panel();
            dgvRecentEmployees = new DataGridView();
            pnlSearch = new Panel();
            txtSearch = new TextBox();
            pnlListHeader = new Panel();
            lblEmployeeList = new Label();
            btnAddEmployee = new Button();
            pnlSidebar.SuspendLayout();
            pnlNavigation.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlDashboard.SuspendLayout();
            tblDashboard.SuspendLayout();
            pnlHeader.SuspendLayout();
            tblCards.SuspendLayout();
            pnlCardEmployees.SuspendLayout();
            pnlCardDepartments.SuspendLayout();
            pnlCardPositions.SuspendLayout();
            pnlEmployeeList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentEmployees).BeginInit();
            pnlSearch.SuspendLayout();
            pnlListHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(pnlNavigation);
            pnlSidebar.Controls.Add(lblWorkspace);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Controls.Add(btnExit);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(12);
            pnlSidebar.Size = new Size(220, 720);
            pnlSidebar.TabIndex = 1;
            // 
            // pnlNavigation
            // 
            pnlNavigation.Controls.Add(btnDashboard);
            pnlNavigation.Controls.Add(btnEmployees);
            pnlNavigation.Controls.Add(btnDepartments);
            pnlNavigation.Controls.Add(btnPositions);
            pnlNavigation.Dock = DockStyle.Top;
            pnlNavigation.FlowDirection = FlowDirection.TopDown;
            pnlNavigation.Location = new Point(12, 112);
            pnlNavigation.Name = "pnlNavigation";
            pnlNavigation.Size = new Size(196, 260);
            pnlNavigation.TabIndex = 0;
            pnlNavigation.WrapContents = false;
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(3, 3);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(196, 48);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            // 
            // btnEmployees
            // 
            btnEmployees.Location = new Point(3, 57);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(196, 48);
            btnEmployees.TabIndex = 1;
            btnEmployees.Text = "Employees";
            // 
            // btnDepartments
            // 
            btnDepartments.Location = new Point(3, 111);
            btnDepartments.Name = "btnDepartments";
            btnDepartments.Size = new Size(196, 48);
            btnDepartments.TabIndex = 2;
            btnDepartments.Text = "Departments";
            // 
            // btnPositions
            // 
            btnPositions.Location = new Point(3, 165);
            btnPositions.Name = "btnPositions";
            btnPositions.Size = new Size(196, 48);
            btnPositions.TabIndex = 3;
            btnPositions.Text = "Positions";
            // 
            // lblWorkspace
            // 
            lblWorkspace.Dock = DockStyle.Top;
            lblWorkspace.Font = new Font("Segoe UI", 9F);
            lblWorkspace.ForeColor = Color.FromArgb(148, 163, 184);
            lblWorkspace.Location = new Point(12, 77);
            lblWorkspace.Name = "lblWorkspace";
            lblWorkspace.Size = new Size(196, 35);
            lblWorkspace.TabIndex = 1;
            lblWorkspace.Text = "WORKSPACE";
            // 
            // lblBrand
            // 
            lblBrand.Dock = DockStyle.Top;
            lblBrand.Font = new Font("Segoe UI Semibold", 15F);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(12, 12);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(196, 65);
            lblBrand.TabIndex = 2;
            lblBrand.Text = "Employee System";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnExit
            // 
            btnExit.Dock = DockStyle.Bottom;
            btnExit.Location = new Point(12, 660);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(196, 48);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(pnlDashboard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(220, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(880, 720);
            pnlContent.TabIndex = 0;
            // 
            // pnlDashboard
            // 
            pnlDashboard.Controls.Add(tblDashboard);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(0, 0);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Padding = new Padding(18);
            pnlDashboard.Size = new Size(880, 720);
            pnlDashboard.TabIndex = 0;
            // 
            // tblDashboard
            // 
            tblDashboard.ColumnCount = 1;
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDashboard.Controls.Add(pnlHeader, 0, 0);
            tblDashboard.Controls.Add(tblCards, 0, 1);
            tblDashboard.Controls.Add(pnlEmployeeList, 0, 2);
            tblDashboard.Dock = DockStyle.Fill;
            tblDashboard.Location = new Point(22, 22);
            tblDashboard.Name = "tblDashboard";
            tblDashboard.RowCount = 3;
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblDashboard.Size = new Size(836, 676);
            tblDashboard.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(3, 3);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(830, 79);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.Location = new Point(0, 45);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(830, 30);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "Welcome to Employee Management System";
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI Semibold", 22F);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(830, 45);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Dashboard";
            // 
            // tblCards
            // 
            tblCards.ColumnCount = 3;
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tblCards.Controls.Add(pnlCardEmployees, 0, 0);
            tblCards.Controls.Add(pnlCardDepartments, 1, 0);
            tblCards.Controls.Add(pnlCardPositions, 2, 0);
            tblCards.Dock = DockStyle.Fill;
            tblCards.Location = new Point(3, 88);
            tblCards.Name = "tblCards";
            tblCards.RowCount = 1;
            tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblCards.Size = new Size(830, 134);
            tblCards.TabIndex = 1;
            // 
            // pnlCardEmployees
            // 
            pnlCardEmployees.Controls.Add(lblEmployeesCount);
            pnlCardEmployees.Controls.Add(lblEmployees);
            pnlCardEmployees.Dock = DockStyle.Fill;
            pnlCardEmployees.Location = new Point(0, 0);
            pnlCardEmployees.Margin = new Padding(0, 0, 8, 10);
            pnlCardEmployees.Name = "pnlCardEmployees";
            pnlCardEmployees.Padding = new Padding(16);
            pnlCardEmployees.Size = new Size(268, 119);
            pnlCardEmployees.TabIndex = 0;
            // 
            // lblEmployeesCount
            // 
            lblEmployeesCount.Dock = DockStyle.Fill;
            lblEmployeesCount.Font = new Font("Segoe UI Semibold", 28F);
            lblEmployeesCount.Location = new Point(16, 46);
            lblEmployeesCount.Name = "lblEmployeesCount";
            lblEmployeesCount.Size = new Size(236, 57);
            lblEmployeesCount.TabIndex = 0;
            lblEmployeesCount.Text = "0";
            // 
            // lblEmployees
            // 
            lblEmployees.Dock = DockStyle.Top;
            lblEmployees.Location = new Point(16, 16);
            lblEmployees.Name = "lblEmployees";
            lblEmployees.Size = new Size(236, 30);
            lblEmployees.TabIndex = 1;
            lblEmployees.Text = "Employees";
            // 
            // pnlCardDepartments
            // 
            pnlCardDepartments.Controls.Add(lblDepartmentsCount);
            pnlCardDepartments.Controls.Add(lblDepartments);
            pnlCardDepartments.Dock = DockStyle.Fill;
            pnlCardDepartments.Location = new Point(284, 0);
            pnlCardDepartments.Margin = new Padding(8, 0, 8, 10);
            pnlCardDepartments.Name = "pnlCardDepartments";
            pnlCardDepartments.Padding = new Padding(16);
            pnlCardDepartments.Size = new Size(260, 119);
            pnlCardDepartments.TabIndex = 1;
            // 
            // lblDepartmentsCount
            // 
            lblDepartmentsCount.Dock = DockStyle.Fill;
            lblDepartmentsCount.Font = new Font("Segoe UI Semibold", 28F);
            lblDepartmentsCount.Location = new Point(16, 46);
            lblDepartmentsCount.Name = "lblDepartmentsCount";
            lblDepartmentsCount.Size = new Size(228, 57);
            lblDepartmentsCount.TabIndex = 0;
            lblDepartmentsCount.Text = "0";
            // 
            // lblDepartments
            // 
            lblDepartments.Dock = DockStyle.Top;
            lblDepartments.Location = new Point(16, 16);
            lblDepartments.Name = "lblDepartments";
            lblDepartments.Size = new Size(228, 30);
            lblDepartments.TabIndex = 1;
            lblDepartments.Text = "Departments";
            // 
            // pnlCardPositions
            // 
            pnlCardPositions.Controls.Add(lblPositionsCount);
            pnlCardPositions.Controls.Add(lblPositions);
            pnlCardPositions.Dock = DockStyle.Fill;
            pnlCardPositions.Location = new Point(560, 0);
            pnlCardPositions.Margin = new Padding(8, 0, 0, 10);
            pnlCardPositions.Name = "pnlCardPositions";
            pnlCardPositions.Padding = new Padding(16);
            pnlCardPositions.Size = new Size(270, 119);
            pnlCardPositions.TabIndex = 2;
            // 
            // lblPositionsCount
            // 
            lblPositionsCount.Dock = DockStyle.Fill;
            lblPositionsCount.Font = new Font("Segoe UI Semibold", 28F);
            lblPositionsCount.Location = new Point(16, 46);
            lblPositionsCount.Name = "lblPositionsCount";
            lblPositionsCount.Size = new Size(238, 57);
            lblPositionsCount.TabIndex = 0;
            lblPositionsCount.Text = "0";
            // 
            // lblPositions
            // 
            lblPositions.Dock = DockStyle.Top;
            lblPositions.Location = new Point(16, 16);
            lblPositions.Name = "lblPositions";
            lblPositions.Size = new Size(238, 30);
            lblPositions.TabIndex = 1;
            lblPositions.Text = "Positions";
            // 
            // pnlEmployeeList
            // 
            pnlEmployeeList.Controls.Add(dgvRecentEmployees);
            pnlEmployeeList.Controls.Add(pnlSearch);
            pnlEmployeeList.Controls.Add(pnlListHeader);
            pnlEmployeeList.Dock = DockStyle.Fill;
            pnlEmployeeList.Location = new Point(3, 228);
            pnlEmployeeList.Name = "pnlEmployeeList";
            pnlEmployeeList.Padding = new Padding(16);
            pnlEmployeeList.Size = new Size(830, 445);
            pnlEmployeeList.TabIndex = 2;
            // 
            // dgvRecentEmployees
            // 
            dgvRecentEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentEmployees.Dock = DockStyle.Fill;
            dgvRecentEmployees.Location = new Point(16, 119);
            dgvRecentEmployees.Name = "dgvRecentEmployees";
            dgvRecentEmployees.Size = new Size(798, 310);
            dgvRecentEmployees.TabIndex = 0;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(16, 64);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(0, 8, 0, 8);
            pnlSearch.Size = new Size(798, 45);
            pnlSearch.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Top;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(0, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search employee...";
            txtSearch.Size = new Size(798, 27);
            txtSearch.TabIndex = 0;
            // 
            // pnlListHeader
            // 
            pnlListHeader.Controls.Add(lblEmployeeList);
            pnlListHeader.Controls.Add(btnAddEmployee);
            pnlListHeader.Dock = DockStyle.Top;
            pnlListHeader.Location = new Point(16, 16);
            pnlListHeader.Name = "pnlListHeader";
            pnlListHeader.Size = new Size(798, 48);
            pnlListHeader.TabIndex = 2;
            // 
            // lblEmployeeList
            // 
            lblEmployeeList.Dock = DockStyle.Fill;
            lblEmployeeList.Font = new Font("Segoe UI Semibold", 14F);
            lblEmployeeList.Location = new Point(0, 0);
            lblEmployeeList.Name = "lblEmployeeList";
            lblEmployeeList.Size = new Size(683, 48);
            lblEmployeeList.TabIndex = 0;
            lblEmployeeList.Text = "Employees";
            lblEmployeeList.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAddEmployee
            // 
            btnAddEmployee.Dock = DockStyle.Right;
            btnAddEmployee.Location = new Point(683, 0);
            btnAddEmployee.Name = "btnAddEmployee";
            btnAddEmployee.Size = new Size(115, 48);
            btnAddEmployee.TabIndex = 1;
            btnAddEmployee.Text = "+ Add New";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 640);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Employee Management System";
            pnlSidebar.ResumeLayout(false);
            pnlNavigation.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
            tblDashboard.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            tblCards.ResumeLayout(false);
            pnlCardEmployees.ResumeLayout(false);
            pnlCardDepartments.ResumeLayout(false);
            pnlCardPositions.ResumeLayout(false);
            pnlEmployeeList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentEmployees).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlListHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlSearch;
        private Panel pnlListHeader;
    }
}
