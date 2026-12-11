using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Apartment_Management_System
{
	public partial class Dashboardform : Form
	{
		public Dashboardform()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{

		}

		private void button2_Click(object sender, EventArgs e)
		{
			TenantsUI tenants = new TenantsUI();
			guna2Panel1.Controls.Clear();
			guna2Panel1.Controls.Add(tenants);
		}

		private void guna2CustomGradientPanel2_Paint(object sender, PaintEventArgs e)
		{

		}

		private void btn_rooms_Click(object sender, EventArgs e)
		{
			Roomsusercontrol1 rooms = new Roomsusercontrol1();
			guna2Panel1.Controls.Clear();
			guna2Panel1.Controls.Add(rooms);
		}

		private void btn_dashboard_Click(object sender, EventArgs e)
		{
			DashboardUserControl1 dash = new DashboardUserControl1();
			guna2Panel1.Controls.Clear();
			guna2Panel1.Controls.Add(dash);
				
		}

		

		private void btn_payment_Click(object sender, EventArgs e)
		{
			PaymentsUserControl1 rooms = new PaymentsUserControl1();
			guna2Panel1.Controls.Clear();
			guna2Panel1.Controls.Add(rooms);
		}

		

		private void pictureBox1_Click(object sender, EventArgs e)
		{

		}

		private void Dashboardform_Load(object sender, EventArgs e)
		{
			DashboardUserControl1 dash = new DashboardUserControl1();
			guna2Panel1.Controls.Add(dash);
		}

		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void guna2Button1_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}

		private void btn_logout_Click(object sender, EventArgs e)
		{
			Form1 Logout = new Form1();
			Logout.Show();
			this.Hide();
			
		}
	}
}
