namespace Apartment_Management_System
{
	partial class Loginform
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Loginform));
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
			this.lblusername = new System.Windows.Forms.Label();
			this.lblpassword = new System.Windows.Forms.Label();
			this.txt_unamelogin = new System.Windows.Forms.TextBox();
			this.check_showpass = new System.Windows.Forms.CheckBox();
			this.txt_passlogin = new System.Windows.Forms.TextBox();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.btn_login = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(0, 0);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(1953, 1208);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			// 
			// panel1
			// 
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.guna2HtmlLabel2);
			this.panel1.Controls.Add(this.lblusername);
			this.panel1.Controls.Add(this.lblpassword);
			this.panel1.Controls.Add(this.txt_unamelogin);
			this.panel1.Controls.Add(this.check_showpass);
			this.panel1.Controls.Add(this.txt_passlogin);
			this.panel1.Controls.Add(this.pictureBox2);
			this.panel1.Controls.Add(this.btn_login);
			this.panel1.Location = new System.Drawing.Point(548, 349);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(820, 484);
			this.panel1.TabIndex = 1;
			// 
			// guna2HtmlLabel2
			// 
			this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
			this.guna2HtmlLabel2.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.guna2HtmlLabel2.Location = new System.Drawing.Point(529, 50);
			this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
			this.guna2HtmlLabel2.Size = new System.Drawing.Size(151, 67);
			this.guna2HtmlLabel2.TabIndex = 33;
			this.guna2HtmlLabel2.Text = "LOGIN";
			// 
			// lblusername
			// 
			this.lblusername.AutoSize = true;
			this.lblusername.BackColor = System.Drawing.Color.Transparent;
			this.lblusername.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblusername.Location = new System.Drawing.Point(454, 147);
			this.lblusername.Name = "lblusername";
			this.lblusername.Size = new System.Drawing.Size(83, 21);
			this.lblusername.TabIndex = 3;
			this.lblusername.Text = "Username";
			// 
			// lblpassword
			// 
			this.lblpassword.AutoSize = true;
			this.lblpassword.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblpassword.Location = new System.Drawing.Point(454, 250);
			this.lblpassword.Name = "lblpassword";
			this.lblpassword.Size = new System.Drawing.Size(79, 21);
			this.lblpassword.TabIndex = 8;
			this.lblpassword.Text = "Password";
			// 
			// txt_unamelogin
			// 
			this.txt_unamelogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txt_unamelogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txt_unamelogin.Location = new System.Drawing.Point(458, 170);
			this.txt_unamelogin.Name = "txt_unamelogin";
			this.txt_unamelogin.Size = new System.Drawing.Size(304, 35);
			this.txt_unamelogin.TabIndex = 0;
			// 
			// check_showpass
			// 
			this.check_showpass.AutoSize = true;
			this.check_showpass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.check_showpass.Location = new System.Drawing.Point(654, 315);
			this.check_showpass.Name = "check_showpass";
			this.check_showpass.Size = new System.Drawing.Size(108, 19);
			this.check_showpass.TabIndex = 11;
			this.check_showpass.Text = "Show password";
			this.check_showpass.UseVisualStyleBackColor = true;
			this.check_showpass.CheckedChanged += new System.EventHandler(this.check_showpass_CheckedChanged);
			// 
			// txt_passlogin
			// 
			this.txt_passlogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txt_passlogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txt_passlogin.Location = new System.Drawing.Point(458, 274);
			this.txt_passlogin.Name = "txt_passlogin";
			this.txt_passlogin.PasswordChar = '*';
			this.txt_passlogin.Size = new System.Drawing.Size(304, 35);
			this.txt_passlogin.TabIndex = 1;
			// 
			// pictureBox2
			// 
			this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Left;
			this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
			this.pictureBox2.Location = new System.Drawing.Point(0, 0);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(408, 482);
			this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox2.TabIndex = 1;
			this.pictureBox2.TabStop = false;
			// 
			// btn_login
			// 
			this.btn_login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
			this.btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_login.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn_login.ForeColor = System.Drawing.Color.White;
			this.btn_login.Location = new System.Drawing.Point(463, 367);
			this.btn_login.Name = "btn_login";
			this.btn_login.Size = new System.Drawing.Size(299, 42);
			this.btn_login.TabIndex = 2;
			this.btn_login.Text = "Login";
			this.btn_login.UseVisualStyleBackColor = false;
			this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
			// 
			// Loginform
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1888, 1122);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.pictureBox1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "Loginform";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.PictureBox pictureBox2;
		private System.Windows.Forms.CheckBox check_showpass;
		private System.Windows.Forms.TextBox txt_passlogin;
		private System.Windows.Forms.TextBox txt_unamelogin;
		private System.Windows.Forms.Label lblpassword;
		private System.Windows.Forms.Label lblusername;
		private System.Windows.Forms.Button btn_login;
		private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
	}
}