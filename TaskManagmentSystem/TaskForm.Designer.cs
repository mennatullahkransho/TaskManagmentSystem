namespace TaskManagmentSystem
{
    partial class TaskForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCategory;

        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.ComboBox cmbPriority;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnManageCategories;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.lblPriority = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();

            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.cmbPriority = new System.Windows.Forms.ComboBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnManageCategories = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Text = "Title:";
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Size = new System.Drawing.Size(80, 23);

            // txtTitle
            this.txtTitle.Location = new System.Drawing.Point(110, 20);
            this.txtTitle.Size = new System.Drawing.Size(320, 23);

            // lblDescription
            this.lblDescription.Text = "Description:";
            this.lblDescription.Location = new System.Drawing.Point(20, 60);
            this.lblDescription.Size = new System.Drawing.Size(80, 23);

            // txtDescription
            this.txtDescription.Location = new System.Drawing.Point(110, 60);
            this.txtDescription.Size = new System.Drawing.Size(320, 80);
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // lblDueDate
            this.lblDueDate.Text = "Due Date:";
            this.lblDueDate.Location = new System.Drawing.Point(20, 155);
            this.lblDueDate.Size = new System.Drawing.Size(80, 23);

            // dtpDueDate
            this.dtpDueDate.Location = new System.Drawing.Point(110, 155);
            this.dtpDueDate.Size = new System.Drawing.Size(160, 23);
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // lblPriority
            this.lblPriority.Text = "Priority:";
            this.lblPriority.Location = new System.Drawing.Point(20, 195);
            this.lblPriority.Size = new System.Drawing.Size(80, 23);

            // cmbPriority
            this.cmbPriority.Location = new System.Drawing.Point(110, 195);
            this.cmbPriority.Size = new System.Drawing.Size(160, 23);

            // lblStatus
            this.lblStatus.Text = "Status:";
            this.lblStatus.Location = new System.Drawing.Point(20, 235);
            this.lblStatus.Size = new System.Drawing.Size(80, 23);

            // cmbStatus
            this.cmbStatus.Location = new System.Drawing.Point(110, 235);
            this.cmbStatus.Size = new System.Drawing.Size(160, 23);

            // lblCategory
            this.lblCategory.Text = "Category:";
            this.lblCategory.Location = new System.Drawing.Point(20, 275);
            this.lblCategory.Size = new System.Drawing.Size(80, 23);

            // cmbCategory
            this.cmbCategory.Location = new System.Drawing.Point(110, 275);
            this.cmbCategory.Size = new System.Drawing.Size(160, 23);

            // btnManageCategories
            this.btnManageCategories.Location = new System.Drawing.Point(290, 272);
            this.btnManageCategories.Size = new System.Drawing.Size(140, 28);
            this.btnManageCategories.Text = "Manage Categories";
            this.btnManageCategories.Click += new System.EventHandler(this.btnManageCategories_Click);

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(110, 320);
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(230, 320);
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // TaskForm
            this.ClientSize = new System.Drawing.Size(460, 370);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDueDate);
            this.Controls.Add(this.dtpDueDate);
            this.Controls.Add(this.lblPriority);
            this.Controls.Add(this.cmbPriority);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.btnManageCategories);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Task";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
