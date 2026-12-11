using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apartment_Management_System
{
	public partial class Register : Form
	{
		public Register()
		{
			InitializeComponent();
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void linkregister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Login login = new Login();
			login.Show();
			this.Hide();

		}

		private void check_showpass_CheckedChanged(object sender, EventArgs e)
		{
			txt_pass.PasswordChar = check_showpass.Checked ? '\0' : '*';
			txt_confirmpass.PasswordChar = check_showpass.Checked ? '\0' : '*';
		}

		private void btn_register_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txt_uname.Text) || string.IsNullOrEmpty(txt_confirmpass.Text) || string.IsNullOrEmpty(txt_pass.Text))
			{
				MessageBox.Show("Please complete information");
			}

			else if (txt_confirmpass.Text == txt_pass.Text)
			{
				string connection = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\Database1.mdf; Integrated Security = True";


				SqlConnection objconn = new SqlConnection(connection);
				objconn.Open();
				String comm = "Insert into [Login](Username, CPassword, Password) Values ('" + txt_uname.Text + "','" + txt_confirmpass.Text + "','" + txt_pass.Text + "')";
				SqlCommand objcomm = new SqlCommand(comm, objconn);

				int a = objcomm.ExecuteNonQuery();

				if (a > 0)
				{
					MessageBox.Show("Registered Succefully!");
					txt_uname.Clear();
					txt_confirmpass.Clear();
					txt_pass.Clear();
					errorProvider1.Clear();
				}
			}
			else
			{
				MessageBox.Show("Please confirm password.");
				errorProvider1.SetError(txt_confirmpass, "Confirm Password");
			}
		}
	}
}
