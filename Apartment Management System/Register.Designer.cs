namespace Apartment_Management_System
{
	partial class Register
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register));
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.pictureBox2 = new System.Windows.Forms.PictureBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.check_showpass = new System.Windows.Forms.CheckBox();
			this.txt_confirmpass = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.btn_register = new System.Windows.Forms.Button();
			this.txt_pass = new System.Windows.Forms.TextBox();
			this.txt_uname = new System.Windows.Forms.TextBox();
			this.linklogin = new System.Windows.Forms.LinkLabel();
			this.lblpassword = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.lblusername = new System.Windows.Forms.Label();
			this.pictureBox3 = new System.Windows.Forms.PictureBox();
			this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new System.Windows.Forms.ErrorProvider(this.components);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
			this.panel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider2)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBox1
			// 
			this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(0, 0);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(408, 484);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 1;
			this.pictureBox1.TabStop = false;
			// 
			// pictureBox2
			// 
			this.pictureBox2.Location = new System.Drawing.Point(523, 174);
			this.pictureBox2.Name = "pictureBox2";
			this.pictureBox2.Size = new System.Drawing.Size(100, 50);
			this.pictureBox2.TabIndex = 2;
			this.pictureBox2.TabStop = false;
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.groupBox1);
			this.panel1.Controls.Add(this.pictureBox3);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new System.Drawing.Point(407, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(413, 484);
			this.panel1.TabIndex = 3;
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.White;
			this.groupBox1.Controls.Add(this.check_showpass);
			this.groupBox1.Controls.Add(this.txt_confirmpass);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.btn_register);
			this.groupBox1.Controls.Add(this.txt_pass);
			this.groupBox1.Controls.Add(this.txt_uname);
			this.groupBox1.Controls.Add(this.linklogin);
			this.groupBox1.Controls.Add(this.lblpassword);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.lblusername);
			this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox1.Location = new System.Drawing.Point(49, 42);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(314, 388);
			this.groupBox1.TabIndex = 9;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "        Register                                             ";
			// 
			// check_showpass
			// 
			this.check_showpass.AutoSize = true;
			this.check_showpass.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.check_showpass.Location = new System.Drawing.Point(179, 280);
			this.check_showpass.Name = "check_showpass";
			this.check_showpass.Size = new System.Drawing.Size(105, 17);
			this.check_showpass.TabIndex = 15;
			this.check_showpass.Text = "Show password";
			this.check_showpass.UseVisualStyleBackColor = true;
			this.check_showpass.CheckedChanged += new System.EventHandler(this.check_showpass_CheckedChanged);
			// 
			// txt_confirmpass
			// 
			this.txt_confirmpass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txt_confirmpass.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txt_confirmpass.Location = new System.Drawing.Point(32, 243);
			this.txt_confirmpass.Name = "txt_confirmpass";
			this.txt_confirmpass.PasswordChar = '*';
			this.txt_confirmpass.Size = new System.Drawing.Size(252, 31);
			this.txt_confirmpass.TabIndex = 14;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(28, 220);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(132, 20);
			this.label1.TabIndex = 13;
			this.label1.Text = "Confirm Password";
			this.label1.Click += new System.EventHandler(this.label1_Click);
			// 
			// btn_register
			// 
			this.btn_register.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
			this.btn_register.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btn_register.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn_register.ForeColor = System.Drawing.Color.White;
			this.btn_register.Location = new System.Drawing.Point(32, 340);
			this.btn_register.Name = "btn_register";
			this.btn_register.Size = new System.Drawing.Size(252, 42);
			this.btn_register.TabIndex = 12;
			this.btn_register.Text = "Register";
			this.btn_register.UseVisualStyleBackColor = false;
			this.btn_register.Click += new System.EventHandler(this.btn_register_Click);
			// 
			// txt_pass
			// 
			this.txt_pass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txt_pass.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txt_pass.Location = new System.Drawing.Point(32, 161);
			this.txt_pass.Name = "txt_pass";
			this.txt_pass.PasswordChar = '*';
			this.txt_pass.Size = new System.Drawing.Size(252, 31);
			this.txt_pass.TabIndex = 11;
			// 
			// txt_uname
			// 
			this.txt_uname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txt_uname.Cursor = System.Windows.Forms.Cursors.Default;
			this.txt_uname.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txt_uname.Location = new System.Drawing.Point(32, 77);
			this.txt_uname.Name = "txt_uname";
			this.txt_uname.Size = new System.Drawing.Size(252, 31);
			this.txt_uname.TabIndex = 10;
			// 
			// linklogin
			// 
			this.linklogin.AutoSize = true;
			this.linklogin.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.linklogin.Location = new System.Drawing.Point(203, 309);
			this.linklogin.Name = "linklogin";
			this.linklogin.Size = new System.Drawing.Size(37, 15);
			this.linklogin.TabIndex = 6;
			this.linklogin.TabStop = true;
			this.linklogin.Text = "Login";
			this.linklogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkregister_LinkClicked);
			// 
			// lblpassword
			// 
			this.lblpassword.AutoSize = true;
			this.lblpassword.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblpassword.Location = new System.Drawing.Point(28, 138);
			this.lblpassword.Name = "lblpassword";
			this.lblpassword.Size = new System.Drawing.Size(73, 20);
			this.lblpassword.TabIndex = 8;
			this.lblpassword.Text = "Password";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(64, 309);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(142, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "Already have an account?";
			// 
			// lblusername
			// 
			this.lblusername.AutoSize = true;
			this.lblusername.BackColor = System.Drawing.Color.Transparent;
			this.lblusername.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblusername.Location = new System.Drawing.Point(28, 55);
			this.lblusername.Name = "lblusername";
			this.lblusername.Size = new System.Drawing.Size(78, 20);
			this.lblusername.TabIndex = 3;
			this.lblusername.Text = "Username";
			// 
			// pictureBox3
			// 
			this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
			this.pictureBox3.Location = new System.Drawing.Point(0, 0);
			this.pictureBox3.Name = "pictureBox3";
			this.pictureBox3.Size = new System.Drawing.Size(413, 484);
			this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox3.TabIndex = 0;
			this.pictureBox3.TabStop = false;
			// 
			// errorProvider1
			// 
			this.errorProvider1.ContainerControl = this;
			// 
			// errorProvider2
			// 
			this.errorProvider2.ContainerControl = this;
			// 
			// Register
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(820, 484);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.pictureBox2);
			this.Controls.Add(this.pictureBox1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "Register";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Form2";
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
			this.panel1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider2)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.PictureBox pictureBox2;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.PictureBox pictureBox3;
		private System.Windows.Forms.ErrorProvider errorProvider1;
		private System.Windows.Forms.ErrorProvider errorProvider2;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.CheckBox check_showpass;
		private System.Windows.Forms.TextBox txt_confirmpass;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btn_register;
		private System.Windows.Forms.TextBox txt_pass;
		private System.Windows.Forms.TextBox txt_uname;
		private System.Windows.Forms.LinkLabel linklogin;
		private System.Windows.Forms.Label lblpassword;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label lblusername;
	}
}