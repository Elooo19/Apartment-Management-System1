namespace Apartment_Management_System
{
	partial class Login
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
			this.panel1 = new System.Windows.Forms.Panel();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.check_showpass = new System.Windows.Forms.CheckBox();
			this.txt_passlogin = new System.Windows.Forms.TextBox();
			this.txt_unamelogin = new System.Windows.Forms.TextBox();
			this.lblpassword = new System.Windows.Forms.Label();
			this.lblusername = new System.Windows.Forms.Label();
			this.btn_login = new System.Windows.Forms.Button();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.panel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.groupBox1);
			this.panel1.Controls.Add(this.pictureBox2);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new System.Drawing.Point(407, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(413, 484);
			this.panel1.TabIndex = 1;
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.White;
			this.groupBox1.Controls.Add(this.check_showpass);
			this.groupBox1.Controls.Add(this.txt_passlogin);
			this.groupBox1.Controls.Add(this.txt_unamelogin);
			this.groupBox1.Controls.Add(this.lblpassword);
			this.groupBox1.Controls.Add(this.lblusername);
			this.groupBox1.Controls.Add(this.btn_login);
			this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox1.Location = new System.Drawing.Point(62, 90);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(291, 305);
			this.groupBox1.TabIndex = 9;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "        LOGIN                                             ";
			// 
			// check_showpass
			// 
			this.check_showpass.AutoSize = true;
			this.check_showpass.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.check_showpass.Location = new System.Drawing.Point(164, 189);
			this.check_showpass.Name = "check_showpass";
			this.check_showpass.Size = new System.Drawing.Size(105, 17);
			this.check_showpass.TabIndex = 11;
			this.check_showpass.Text = "Show password";
			this.check_showpass.UseVisualStyleBackColor = true;
			this.check_showpass.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
			// 
			// txt_passlogin
			// 
			this.txt_passlogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txt_passlogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txt_passlogin.Location = new System.Drawing.Point(17, 152);
			this.txt_passlogin.Name = "txt_passlogin";
			this.txt_passlogin.PasswordChar = '*';
			this.txt_passlogin.Size = new System.Drawing.Size(252, 31);
			this.txt_passlogin.TabIndex = 10;
			this.txt_passlogin.TextChanged += new System.EventHandler(this.txt_passlogin_TextChanged);
			// 
			// txt_unamelogin
			// 
			this.txt_unamelogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txt_unamelogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txt_unamelogin.Location = new System.Drawing.Point(17, 81);
			this.txt_unamelogin.Name = "txt_unamelogin";
			this.txt_unamelogin.Size = new System.Drawing.Size(252, 31);
			this.txt_unamelogin.TabIndex = 9;
			this.txt_unamelogin.TextChanged += new System.EventHandler(this.txt_unamelogin_TextChanged);
			// 
			// lblpassword
			// 
			this.lblpassword.AutoSize = true;
			this.lblpassword.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblpassword.Location = new System.Drawing.Point(13, 129);
			this.lblpassword.Name = "lblpassword";
			this.lblpassword.Size = new System.Drawing.Size(73, 20);
			this.lblpassword.TabIndex = 8;
			this.lblpassword.Text = "Password";
			// 
			// lblusername
			// 
			this.lblusername.AutoSize = true;
			this.lblusername.BackColor = System.Drawing.Color.Transparent;
			this.lblusername.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblusername.Location = new System.Drawing.Point(13, 58);
			this.lblusername.Name = "lblusername";
			this.lblusername.Size = new System.Drawing.Size(78, 20);
			this.lblusername.TabIndex = 3;
			this.lblusername.Text = "Username";
			// 
			// btn_login
			// 
			this.btn_login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
			this.btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_login.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn_login.ForeColor = System.Drawing.Color.White;
			this.btn_login.Location = new System.Drawing.Point(17, 231);
			this.btn_login.Name = "btn_login";
			this.btn_login.Size = new System.Drawing.Size(252, 42);
			this.btn_login.TabIndex = 7;
			this.btn_login.Text = "Login";
			this.btn_login.UseVisualStyleBackColor = false;
			this.btn_login.Click += new System.EventHandler(this.button1_Click);
			// 
			// pictureBox2
			// 
			this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
			this.pictureBox2.Location = new System.Drawing.Point(0, 0);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(413, 484);
			this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox2.TabIndex = 0;
			this.pictureBox2.TabStop = false;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(0, 0);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(408, 484);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			// 
			// Login
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(820, 484);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.pictureBox1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "Login";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Form1";
			this.panel1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.PictureBox pictureBox2;
		private System.Windows.Forms.Label lblpassword;
		private System.Windows.Forms.Label lblusername;
		private System.Windows.Forms.Button btn_login;
		private System.Windows.Forms.TextBox txt_unamelogin;
		private System.Windows.Forms.TextBox txt_passlogin;
		private System.Windows.Forms.CheckBox check_showpass;
		private System.Windows.Forms.GroupBox groupBox1;
	}
}

