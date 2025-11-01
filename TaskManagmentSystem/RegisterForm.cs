using System;
using System.Linq;
using System.Windows.Forms;
using TaskManagmentSystem.Models;

namespace TaskManagmentSystem
{
    public partial class RegisterForm : Form
    {
        private readonly AppDbContext _db;

        public RegisterForm()
        {
            InitializeComponent();
            _db = new AppDbContext();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            var existingUser = _db.Users.FirstOrDefault(u => u.Email == email);
            if (existingUser != null)
            {
                MessageBox.Show("This email is already registered.");
                return;
            }

            var newUser = new User
            {
                Name = name,
                Email = email,
                Password = password
            };

            _db.Users.Add(newUser);
            _db.SaveChanges();

            MessageBox.Show("Registration successful! You can now login.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
