using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apartment_Management_System
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void Form1_Load(object sender, EventArgs e)
		{

		}

		private void guna2Button1_Click(object sender, EventArgs e)
		{
			Dashboardform dashboard = new Dashboardform();
			dashboard.Show();
			this.Close();
		}

		private void guna2Button2_Click(object sender, EventArgs e)
		{
			Loginform Logout = new Loginform();
			Logout.Show();
			this.Close();
		}
	}
}
