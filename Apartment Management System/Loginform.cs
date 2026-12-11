using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apartment_Management_System
{
	public partial class Loginform : Form
	{
		public Loginform()
		{
			InitializeComponent();
		}

		private void btn_login_Click(object sender, EventArgs e)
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

		private void check_showpass_CheckedChanged(object sender, EventArgs e)
		{
			txt_passlogin.PasswordChar = check_showpass.Checked ? '\0' : '*';
		}
	}
}
