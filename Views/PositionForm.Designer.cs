using System.Drawing;
using System.Windows.Forms;

namespace EmployeeManagementSystem.Views
{
    partial class PositionForm
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tblMain, tblFields;
        private Panel pnlHeader, pnlForm, pnlRecords;
        private FlowLayoutPanel pnlActions;
        private Label lblTitle, lblSubtitle, lblFormTitle, lblRecords, lblPositionTitle, lblDescription;
        private TextBox txtTitle, txtDescription;
        private CheckBox chkIsActive;
        private Button btnNew, btnSave, btnDelete, btnCancel;
        private DataGridView dgvPositions;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tblMain = new TableLayoutPanel();
            tblFields = new TableLayoutPanel();
            pnlHeader = new Panel();
            pnlForm = new Panel();
            pnlRecords = new Panel();
            pnlActions = new FlowLayoutPanel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblFormTitle = new Label();
            lblRecords = new Label();
            lblPositionTitle = new Label();
            lblDescription = new Label();
            txtTitle = new TextBox();
            txtDescription = new TextBox();
            chkIsActive = new CheckBox();
            btnNew = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            dgvPositions = new DataGridView();
            SuspendLayout();
            tblMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPositions).BeginInit();

            tblMain.Dock = DockStyle.Fill;
            tblMain.ColumnCount = 1;
            tblMain.RowCount = 3;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMain.Controls.Add(pnlHeader, 0, 0);
            tblMain.Controls.Add(pnlForm, 0, 1);
            tblMain.Controls.Add(pnlRecords, 0, 2);

            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Margin = new Padding(0);
            lblTitle.Text = "Positions";
            lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 39;
            lblSubtitle.Text = "Manage job positions and responsibilities";
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Height = 24;
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);

            pnlForm.Dock = DockStyle.Fill;
            pnlForm.BackColor = Color.White;
            pnlForm.Margin = new Padding(0, 0, 0, 12);
            pnlForm.Padding = new Padding(16, 10, 16, 10);
            lblFormTitle.Text = "New Position";
            lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblFormTitle.Dock = DockStyle.Top;
            lblFormTitle.Height = 32;

            tblFields.Dock = DockStyle.Fill;
            tblFields.ColumnCount = 2;
            tblFields.RowCount = 2;
            tblFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tblFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Enter position title";
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Enter description";
            tblFields.Controls.Add(CreateField(lblPositionTitle, "Position Title", txtTitle), 0, 0);
            tblFields.Controls.Add(CreateField(lblDescription, "Description", txtDescription), 1, 0);
            chkIsActive.Text = "Active position";
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Checked = true;
            chkIsActive.AutoSize = true;
            chkIsActive.Anchor = AnchorStyles.Left;
            tblFields.Controls.Add(chkIsActive, 0, 1);
            tblFields.SetColumnSpan(chkIsActive, 2);

            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.Height = 38;
            pnlActions.WrapContents = false;
            btnNew.Text = "+ New";
            btnSave.Text = "Save";
            btnDelete.Text = "Delete";
            btnCancel.Text = "Cancel";
            btnNew.Size = new Size(100, 32);
            btnNew.Margin = new Padding(0, 3, 8, 0);
            btnNew.UseVisualStyleBackColor = false;

            btnSave.Size = new Size(100, 32);
            btnSave.Margin = new Padding(0, 3, 8, 0);
            btnSave.UseVisualStyleBackColor = false;

            btnDelete.Size = new Size(100, 32);
            btnDelete.Margin = new Padding(0, 3, 8, 0);
            btnDelete.UseVisualStyleBackColor = false;

            btnCancel.Size = new Size(100, 32);
            btnCancel.Margin = new Padding(0, 3, 8, 0);
            btnCancel.UseVisualStyleBackColor = false;

            pnlActions.Controls.Add(btnNew);
            pnlActions.Controls.Add(btnSave);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Controls.Add(btnCancel); pnlForm.Controls.Add(tblFields);
            pnlForm.Controls.Add(pnlActions);
            pnlForm.Controls.Add(lblFormTitle);

            pnlRecords.Dock = DockStyle.Fill;
            pnlRecords.Margin = new Padding(0);
            pnlRecords.Padding = new Padding(16, 10, 16, 10);
            pnlRecords.BackColor = Color.White;
            lblRecords.Text = "Position Records";
            lblRecords.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblRecords.Dock = DockStyle.Top;
            lblRecords.Height = 36;
            dgvPositions.Name = "dgvPositions";
            dgvPositions.Dock = DockStyle.Fill;
            dgvPositions.AllowUserToAddRows = false;
            dgvPositions.AllowUserToDeleteRows = false;
            dgvPositions.ReadOnly = true;
            dgvPositions.MultiSelect = false;
            dgvPositions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            pnlRecords.Controls.Add(dgvPositions);
            pnlRecords.Controls.Add(lblRecords);

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new System.Drawing.Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(840, 590);
            Padding = new Padding(20, 14, 20, 14);
            Controls.Add(tblMain);
            Name = "PositionForm";
            Text = "Positions";
            Load += PositionForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPositions).EndInit();
            tblMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel CreateField(Label label, string text, TextBox input)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Margin = new Padding(0, 0, 12, 0);
            label.Text = text;
            label.Dock = DockStyle.Top;
            label.Height = 22;
            input.Dock = DockStyle.Top;
            input.BorderStyle = BorderStyle.FixedSingle;
            panel.Controls.Add(input);
            panel.Controls.Add(label);
            return panel;
        }
    }
}
