using System;
using System.Linq;
using System.Windows.Forms;
using TaskManagmentSystem.Models;

namespace TaskManagmentSystem
{
    public partial class CategoriesForm : Form
    {
        private readonly AppDbContext _db;

        public CategoriesForm(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
            LoadCategories();
        }

        private void LoadCategories()
        {
            dgvCategories.DataSource = null;
            dgvCategories.DataSource = _db.Categories
                                         .OrderBy(c => c.Name)
                                         .Select(c => new { c.Id, c.Name })
                                         .ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                var category = new Category { Name = txtCategoryName.Text.Trim() };
                _db.Categories.Add(category);
                _db.SaveChanges();
                txtCategoryName.Clear();
                LoadCategories();
            }
            else
            {
                MessageBox.Show("Please enter a category name.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow != null && !string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                int id = (int)dgvCategories.CurrentRow.Cells["Id"].Value;
                var category = _db.Categories.FirstOrDefault(c => c.Id == id);

                if (category != null)
                {
                    category.Name = txtCategoryName.Text.Trim();
                    _db.SaveChanges();
                    txtCategoryName.Clear();
                    LoadCategories();
                }
            }
            else
            {
                MessageBox.Show("Please select a category and enter a new name.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow != null)
            {
                int id = (int)dgvCategories.CurrentRow.Cells["Id"].Value;
                var category = _db.Categories.FirstOrDefault(c => c.Id == id);

                if (category != null)
                {
                    _db.Categories.Remove(category);
                    _db.SaveChanges();
                    LoadCategories();
                }
            }
            else
            {
                MessageBox.Show("Please select a category to delete.");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
