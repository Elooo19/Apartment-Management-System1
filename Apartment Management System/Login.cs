using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apartment_Management_System
{
	public partial class Login : Form
	{
		public Login()
		{
			InitializeComponent();
		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{

		try
		{
				if (string.IsNullOrEmpty(txt_unamelogin.Text) || string.IsNullOrEmpty(txt_passlogin.Text))
				{
					MessageBox.Show("Please complete information");
				}
				else
				{
					string connection1 = @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\Database1.mdf; Integrated Security = True";

					SqlConnection objconn1 = new SqlConnection(connection1);
					objconn1.Open();
					String comm1 = "SELECT * from [Login] where Username = '" + txt_unamelogin.Text + "'AND Password='" + txt_passlogin + "'";
					SqlCommand objcomm = new SqlCommand(comm1, objconn1);
					SqlDataReader objrd = objcomm.ExecuteReader();
					if (objrd.HasRows)
					{
						MessageBox.Show("Logged in Successfully");
						Dashboardform dashboard = new Dashboardform();
						dashboard.Show();

						this.Hide();
					}
					else
					{
						MessageBox.Show("Incorrect Username or Password");
						txt_unamelogin.Clear();
						txt_passlogin.Clear();

					}
				}

			}
			catch
		{
				MessageBox.Show("Inavlid: ");
		}
			
		}

		private void linkregister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Register register = new Register();
			register.Show();
			this.Hide();
		}

		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{

			txt_passlogin.PasswordChar = check_showpass.Checked ? '\0' : '*';
			
		}

		private void txt_passlogin_TextChanged(object sender, EventArgs e)
		{
		
		}

		private void txt_unamelogin_TextChanged(object sender, EventArgs e)
		{

		}
	}
}
