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
	public partial class DashboardUserControl1 : UserControl
	{
		public DashboardUserControl1()
		{
			InitializeComponent();
		}

		private void DashboardUserControl1_Load(object sender, EventArgs e)
		{

			try
			{


				loaddata();
				loadtotalincome();
				loadtotaltenants();

				String connection2 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";

				SqlConnection Objconnection3 = new SqlConnection(connection2);
				SqlConnection Objconnection4 = new SqlConnection(connection2);



				Objconnection3.Open();
				Objconnection4.Open();

				String padas1 = "Tenants";
				String padas2 = "Income";
				String padas3 = "Available";
				String padas4 = "Occupied";


				String comm1 = "SELECT * from [TenantsData] where Name = '" + padas1 + "'";
				String comm2 = "SELECT * from [Billing] where Rent = '" + padas2 + "'";
				String comm3 = "SELECT * from [ApartmentRoomData2] where Status = '" + padas3 + "'";
				String comm4 = "SELECT * from [ApartmentRoomData2] where Status = '" + padas4 + "'";




				SqlCommand Objcomm3 = new SqlCommand(comm3, Objconnection3);
				SqlCommand Objcomm4 = new SqlCommand(comm4, Objconnection4);

				int Available = 0;
				int Income = 0;
				int Occupied = 0;
				int Tenants = 0;



				SqlDataReader dr3 = Objcomm3.ExecuteReader();
				SqlDataReader dr4 = Objcomm4.ExecuteReader();


				if (dr3.HasRows)
				{
					while (dr3.Read())
					{
						Available++;
					}
				}
				if (dr4.HasRows)
				{
					while (dr4.Read())
					{
						Occupied++;
					}
				}

				lbl_totalavailableroom.Text = Available.ToString();
				lbl_totaloccupiedroom.Text = Occupied.ToString();

			}
			catch
			{
				MessageBox.Show("Invalid:");
			}


		}
		private void loaddata()
		{
		try
		{
				String connection1 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";

				SqlConnection Roomconnection = new SqlConnection(connection1);
				Roomconnection.Open();
				String comm1 = "SELECT [RoomNumber], [Name], [Total], [Date], [Status] from [Billing] ORDER BY [ID] DESC";
				SqlCommand Roomcomm = new SqlCommand(comm1, Roomconnection);
				DataSet dd = new DataSet();
				SqlDataAdapter adpt = new SqlDataAdapter(Roomcomm);
				adpt.Fill(dd);
				dgvrecent.DataSource = dd.Tables[0];
				Roomconnection.Close();
		}
		catch
		{
				MessageBox.Show("Invalid:");
		}
			
		}
		private void loadtotaltenants()
		{
		try
		{
				string connect = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
				SqlConnection connection = new SqlConnection(connect);
				connection.Open();
				String comm = "SELECT COUNT(*) from [TenantsData]";
				SqlCommand cmd = new SqlCommand(comm, connection);

				int total = Convert.ToInt32(cmd.ExecuteScalar());

				lbl_totaltenants.Text = total.ToString();
		}
		catch
		{
				MessageBox.Show("Error: ");
		}
			
		}
		private void loadtotalincome()
		{

		try
		{
				string connect1 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
				SqlConnection connection1 = new SqlConnection(connect1);
				connection1.Open();
				String comm1 = "SELECT ISNULL (SUM(Total),0) from [Billing] where Status ='Paid'";
				SqlCommand cmd1 = new SqlCommand(comm1, connection1);

				decimal income = Convert.ToDecimal(cmd1.ExecuteScalar());

				lblincome.Text = income.ToString();
			}
		catch
		{
				MessageBox.Show("Error: ");
		}

			
		}

		private void guna2HtmlLabel7_Click(object sender, EventArgs e)
		{

		}

		private void dgvrecent_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void lblincome_Click(object sender, EventArgs e)
		{

		}

		private void dgvrecent_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{

		}
	}
}
