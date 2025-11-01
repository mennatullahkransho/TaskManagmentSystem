using System;
using System.Linq;
using System.Windows.Forms;
using TaskManagmentSystem.Models;

// alias to avoid System.Threading.Tasks.TaskStatus conflict
using ModelsTaskStatus = TaskManagmentSystem.Models.TaskStatus;

namespace TaskManagmentSystem
{
    public partial class TaskForm : Form
    {
        private readonly AppDbContext _db;
        private readonly TaskItem? _task;
        private readonly bool _isEdit;
        private readonly User _currentUser;

        public TaskForm(AppDbContext db, TaskItem? task, User currentUser)
        {
            InitializeComponent();

            _db = db ?? throw new ArgumentNullException(nameof(db));
            _task = task;
            _isEdit = task != null;
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));

            SetupForm();
        }

        private void SetupForm()
        {
            // priorities
            cmbPriority.Items.Clear();
            cmbPriority.Items.AddRange(new object[] { "Low", "Medium", "High" });
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;

            // statuses
            cmbStatus.DataSource = Enum.GetValues(typeof(ModelsTaskStatus));
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // categories from DB
            var cats = _db.Categories.OrderBy(c => c.Name).ToList();
            cmbCategory.DataSource = cats;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            if (_isEdit)
            {
                // load existing task values
                txtTitle.Text = _task!.Title;
                txtDescription.Text = _task.Description;
                dtpDueDate.Value = _task.DueDate;
                cmbPriority.SelectedItem = _task.Priority;
                cmbStatus.SelectedItem = _task.Status;
                cmbCategory.SelectedValue = _task.CategoryId;
            }
            else
            {
                // defaults for new task
                dtpDueDate.Value = DateTime.Today;
                cmbPriority.SelectedItem = "Medium";
                cmbStatus.SelectedItem = ModelsTaskStatus.Pending;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (cmbCategory.SelectedItem == null || !(cmbCategory.SelectedValue is int))
            {
                MessageBox.Show("Please select a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var categoryId = (int)cmbCategory.SelectedValue;
                var priority = cmbPriority.SelectedItem?.ToString() ?? "Medium";
                var status = (ModelsTaskStatus)cmbStatus.SelectedItem!;

                if (!_isEdit)
                {
                    // Create new task and set current user as owner
                    var newTask = new TaskItem
                    {
                        Title = txtTitle.Text.Trim(),
                        Description = txtDescription.Text.Trim(),
                        DueDate = dtpDueDate.Value,
                        Priority = priority,
                        Status = status,
                        CategoryId = categoryId,
                        UserId = _currentUser.Id,
                        CreatedAt = DateTime.Now,
                        CompletedAt = status == ModelsTaskStatus.Completed ? DateTime.Now : (DateTime?)null
                    };

                    _db.TaskItems.Add(newTask);
                }
                else
                {
                    // Update existing task (keep user ownership as is)
                    _task!.Title = txtTitle.Text.Trim();
                    _task.Description = txtDescription.Text.Trim();
                    _task.DueDate = dtpDueDate.Value;
                    _task.Priority = priority;
                    _task.Status = status;
                    _task.CategoryId = categoryId;

                    // manage CompletedAt
                    if (_task.Status == ModelsTaskStatus.Completed && _task.CompletedAt == null)
                        _task.CompletedAt = DateTime.Now;
                    else if (_task.Status != ModelsTaskStatus.Completed)
                        _task.CompletedAt = null;

                    _db.TaskItems.Update(_task);
                }

                _db.SaveChanges();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving task: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnManageCategories_Click(object sender, EventArgs e)
        {
            using (var f = new CategoriesForm(_db))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    // reload categories after management
                    var cats = _db.Categories.OrderBy(c => c.Name).ToList();
                    cmbCategory.DataSource = cats;
                    cmbCategory.DisplayMember = "Name";
                    cmbCategory.ValueMember = "Id";
                }
            }
        }
    }
}
