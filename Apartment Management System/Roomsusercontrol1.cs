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
using System.Data.SqlClient;

namespace Apartment_Management_System
{
	public partial class Roomsusercontrol1 : UserControl
	{
		public Roomsusercontrol1()
		{
			InitializeComponent();
		}

		private void guna2TextBox3_TextChanged(object sender, EventArgs e)
		{
			
		}

		private void Roomdatagrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			loaddata();
		}

		private void Roomsusercontrol1_Load(object sender, EventArgs e)
		{
			
			loaddata();

			String connection2 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
			SqlConnection Objconnection1 = new SqlConnection(connection2);
			SqlConnection Objconnection2 = new SqlConnection(connection2);
			Objconnection1.Open();
			Objconnection2.Open();

			String padas1 = "Available";
			String padas2 = "Occupied";

			String comm1 = "SELECT * from [ApartmentRoomData2] where Status = '" + padas1 + "'";
			String comm2 = "SELECT * from [ApartmentRoomData2] where Status = '" + padas2 + "'";

			SqlCommand Objcomm1 = new SqlCommand(comm1, Objconnection1);
			SqlCommand Objcomm2 = new SqlCommand(comm2, Objconnection2);

			int Available = 0;
			int Occupied = 0;

			SqlDataReader dr1 = Objcomm1.ExecuteReader();
			SqlDataReader dr2 = Objcomm2.ExecuteReader();

			if (dr1.HasRows)
			{
				while (dr1.Read())
				{
					Available++;
				}
			}
			if (dr2.HasRows) 
			{
				while (dr2.Read())
				{
					Occupied++;
				}
			}
			lbl_available.Text = Available.ToString();
			lbl_occupied.Text = Occupied.ToString();
		}

			
		private void loaddata()
		{
			String connection1 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";

			SqlConnection Roomconnection = new SqlConnection(connection1);
			Roomconnection.Open();
			String comm1 = "SELECT * from [ApartmentRoomData2]";
			SqlCommand Roomcomm = new SqlCommand(comm1, Roomconnection);
			DataSet dd = new DataSet();
			SqlDataAdapter adpt = new SqlDataAdapter(Roomcomm);
			adpt.Fill(dd);
			Roomdatagrid.DataSource = dd.Tables[0];
			Roomconnection.Close();
		}

		private void lbl_available_Click(object sender, EventArgs e)
		{

		}

		private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
		{

		}
	}
}
