namespace TaskManagmentSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvTasks;
        private TextBox txtSearch;
        private ComboBox cmbStatus, cmbCategory, cmbPriority;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnCategories, btnLogout;
        private Label labelStatus, labelCategory, labelPriority, labelSearch, labelUser;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvTasks = new DataGridView();
            txtSearch = new TextBox();
            labelSearch = new Label();
            labelUser = new Label();
            cmbStatus = new ComboBox();
            cmbCategory = new ComboBox();
            cmbPriority = new ComboBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnCategories = new Button();
            btnLogout = new Button();
            labelStatus = new Label();
            labelCategory = new Label();
            labelPriority = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            SuspendLayout();

            // dgvTasks
            dgvTasks.Location = new System.Drawing.Point(12, 100);
            dgvTasks.Size = new System.Drawing.Size(670, 350);
            dgvTasks.ReadOnly = true;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // txtSearch
            txtSearch.Location = new System.Drawing.Point(120, 20);
            txtSearch.Size = new System.Drawing.Size(300, 30);
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            txtSearch.TextChanged += new System.EventHandler(txtSearch_TextChanged);

            // labelSearch
            labelSearch.Text = "Search:";
            labelSearch.Location = new System.Drawing.Point(30, 25);
            labelSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            // labelUser
            labelUser.Location = new System.Drawing.Point(450, 20);
            labelUser.Size = new System.Drawing.Size(250, 30);
            labelUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            labelUser.ForeColor = System.Drawing.Color.DarkBlue;

            // ComboBox Labels
            labelStatus.Text = "Status"; labelStatus.Location = new System.Drawing.Point(12, 70);
            labelCategory.Text = "Category"; labelCategory.Location = new System.Drawing.Point(200, 70);
            labelPriority.Text = "Priority"; labelPriority.Location = new System.Drawing.Point(400, 70);

            // ComboBoxes
            cmbStatus.Location = new System.Drawing.Point(57, 65);
            cmbCategory.Location = new System.Drawing.Point(263, 65);
            cmbPriority.Location = new System.Drawing.Point(460, 65);

            // Buttons
            btnAdd.Text = "Add"; btnAdd.Location = new System.Drawing.Point(700, 100); btnAdd.Click += new EventHandler(btnAdd_Click);
            btnEdit.Text = "Edit"; btnEdit.Location = new System.Drawing.Point(700, 150); btnEdit.Click += new EventHandler(btnEdit_Click);
            btnDelete.Text = "Delete"; btnDelete.Location = new System.Drawing.Point(700, 200); btnDelete.Click += new EventHandler(btnDelete_Click);
            btnRefresh.Text = "Refresh"; btnRefresh.Location = new System.Drawing.Point(700, 250); btnRefresh.Click += new EventHandler(btnRefresh_Click);
            btnCategories.Text = "Categories"; btnCategories.Location = new System.Drawing.Point(700, 300); btnCategories.Click += new EventHandler(btnCategories_Click);
            btnLogout.Text = "Logout"; btnLogout.Location = new System.Drawing.Point(700, 350); btnLogout.Click += new EventHandler(btnLogout_Click);

            // Form1
            ClientSize = new System.Drawing.Size(820, 470);
            Controls.Add(txtSearch);
            Controls.Add(labelSearch);
            Controls.Add(labelUser);
            Controls.Add(dgvTasks);
            Controls.Add(cmbStatus);
            Controls.Add(cmbCategory);
            Controls.Add(cmbPriority);
            Controls.Add(labelStatus);
            Controls.Add(labelCategory);
            Controls.Add(labelPriority);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(btnCategories);
            Controls.Add(btnLogout);

            Text = "Tasks Management";
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
