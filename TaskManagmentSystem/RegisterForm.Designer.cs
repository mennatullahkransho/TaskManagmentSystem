namespace TaskManagmentSystem
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.PictureBox pictureBoxBackground; 

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.pictureBoxBackground = new System.Windows.Forms.PictureBox();

            this.SuspendLayout();

            // pictureBoxBackground
            this.pictureBoxBackground.Image = Image.FromFile(@"E:\Menna\TaskManagmentSystem\TaskManagmentSystem\todolist.jpg"); 
            this.pictureBoxBackground.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxBackground.Size = new System.Drawing.Size(400, 260);
            this.pictureBoxBackground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxBackground.SendToBack();

            // lblName
            this.lblName.Text = "Name:";
            this.lblName.Location = new System.Drawing.Point(30, 30);
            this.lblName.ForeColor = System.Drawing.Color.Black;

            // txtName
            this.txtName.Location = new System.Drawing.Point(150, 30);
            this.txtName.Size = new System.Drawing.Size(200, 23);

            // lblEmail
            this.lblEmail.Text = "Email:";
            this.lblEmail.Location = new System.Drawing.Point(30, 70);
            this.lblEmail.ForeColor = System.Drawing.Color.Black;

            // txtEmail
            this.txtEmail.Location = new System.Drawing.Point(150, 70);
            this.txtEmail.Size = new System.Drawing.Size(200, 23);

            // lblPassword
            this.lblPassword.Text = "Password:";
            this.lblPassword.Location = new System.Drawing.Point(30, 110);
            this.lblPassword.ForeColor = System.Drawing.Color.Black;

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(150, 110);
            this.txtPassword.Size = new System.Drawing.Size(200, 23);
            this.txtPassword.PasswordChar = '*';

            // lblConfirmPassword
            this.lblConfirmPassword.Text = "Confirm Password:";
            this.lblConfirmPassword.Location = new System.Drawing.Point(30, 150);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.Black;

            // txtConfirmPassword
            this.txtConfirmPassword.Location = new System.Drawing.Point(150, 150);
            this.txtConfirmPassword.Size = new System.Drawing.Size(200, 23);
            this.txtConfirmPassword.PasswordChar = '*';

            // btnRegister
            this.btnRegister.Text = "Register";
            this.btnRegister.Location = new System.Drawing.Point(150, 200);
            this.btnRegister.Size = new System.Drawing.Size(90, 30);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // btnCancel
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new System.Drawing.Point(260, 200);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // RegisterForm
            this.ClientSize = new System.Drawing.Size(400, 260);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.pictureBoxBackground); 
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Register";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
