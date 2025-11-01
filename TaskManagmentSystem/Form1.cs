using System;
using System.Linq;
using System.Windows.Forms;
using TaskManagerApp.Services;
using TaskManagmentSystem.Models;
using ModelsTaskStatus = TaskManagmentSystem.Models.TaskStatus;

namespace TaskManagmentSystem
{
    public partial class Form1 : Form
    {
        private readonly AppDbContext _db;
        private readonly TaskService _taskService;
        private readonly CategoryService _categoryService;
        private User _currentUser;

        public Form1(User user)
        {
            InitializeComponent();
            _currentUser = user;

            // ⁄—÷ «”„ «·„” Œœ„
            labelUser.Text = $"Hello, {_currentUser.Name}";

            _db = new AppDbContext();
            _taskService = new TaskService(_db);
            _categoryService = new CategoryService(_db);

            LoadFilters();
            LoadTasks();
        }

        private void LoadFilters()
        {
            // ›· —… «·Õ«·…
            cmbStatus.DataSource = null;
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("All");
            cmbStatus.Items.AddRange(Enum.GetNames(typeof(ModelsTaskStatus)));
            cmbStatus.SelectedIndex = 0;

            // ›· —… «· ’‰Ì›« 
            var categories = _categoryService.GetAll().ToList();

            // ≈÷«›… ⁄‰’— "All" ÊÂ„Ì
            var allCategory = new Category { Id = 0, Name = "All" };
            categories.Insert(0, allCategory);

            cmbCategory.DataSource = null;
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.SelectedIndex = 0;

            // ›· —… «·√Ê·ÊÌ« 
            var priorities = _taskService.GetDistinctPriorities();
            priorities.Insert(0, "All");
            cmbPriority.DataSource = null;
            cmbPriority.DataSource = priorities;
            cmbPriority.SelectedIndex = 0;
        }

        private void LoadTasks()
        {
            int? categoryId = null;
            if (cmbCategory.SelectedItem is Category c && c.Id != 0)
                categoryId = c.Id;

            ModelsTaskStatus? status = null;
            if (cmbStatus.SelectedItem != null && cmbStatus.SelectedItem.ToString() != "All")
                status = Enum.Parse<ModelsTaskStatus>(cmbStatus.SelectedItem.ToString());

            string? priority = null;
            if (cmbPriority.SelectedItem != null && cmbPriority.SelectedItem.ToString() != "All")
                priority = cmbPriority.SelectedItem.ToString();

            var query = new TaskQuery
            {
                Search = txtSearch.Text,
                Status = status,
                CategoryId = categoryId,
                Priority = priority
            };

            var tasks = _taskService.GetTasks(query)
                .Where(t => t.UserId == _currentUser.Id)
                .ToList();

            dgvTasks.DataSource = tasks
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.DueDate,
                    t.Priority,
                    Status = t.Status.ToString(),
                    Category = t.Category?.Name,
                    User = t.User?.Name
                }).ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var f = new TaskForm(_db, null, _currentUser);
            if (f.ShowDialog() == DialogResult.OK)
                LoadTasks();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow != null)
            {
                int id = (int)dgvTasks.CurrentRow.Cells["Id"].Value;
                var task = _db.TaskItems.FirstOrDefault(t => t.Id == id);

                if (task != null)
                {
                    var f = new TaskForm(_db, task, _currentUser);
                    if (f.ShowDialog() == DialogResult.OK)
                        LoadTasks();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow != null)
            {
                int id = (int)dgvTasks.CurrentRow.Cells["Id"].Value;
                _taskService.Delete(id);
                LoadTasks();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadTasks();

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadTasks();
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e) => LoadTasks();
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e) => LoadTasks();
        private void cmbPriority_SelectedIndexChanged(object sender, EventArgs e) => LoadTasks();

        private void btnCategories_Click(object sender, EventArgs e)
        {
            var catForm = new CategoriesForm(_db);
            if (catForm.ShowDialog() == DialogResult.OK)
                LoadFilters();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.LoggedInUser != null)
                {
                    _currentUser = loginForm.LoggedInUser;
                    labelUser.Text = $"Hello, {_currentUser.Name}";
                    LoadTasks();
                    this.Show();
                }
                else
                {
                    this.Close();
                }
            }
        }
    }
}
