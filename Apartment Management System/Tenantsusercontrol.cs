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
using System.Data;
using System.Data.SqlClient;

namespace Apartment_Management_System
{
	public partial class TenantsUI : UserControl
	{
		int tenantID;
		string oldroom;
		public TenantsUI()
		{
			InitializeComponent();
		}

		private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
		{

		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{

		}

		private void panel3_Paint(object sender, PaintEventArgs e)
		{

		}

		private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void guna2Button4_Click(object sender, EventArgs e)
		{
			//ADD FUNCTION

			try
			{
				string connection11 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
				SqlConnection Objconn1 = new SqlConnection(connection11);
				Objconn1.Open();
				String comm = "Insert into [TenantsData](Name, ContactNumber, [RoomNumber]) Values ('" + txt_name.Text + "','" + txt_contact.Text + "','" + txt_roomnumber.Text + "')";
				SqlCommand objcomm1 = new SqlCommand(comm, Objconn1);

				int a = objcomm1.ExecuteNonQuery();



				if (a > 0)
				{
					MessageBox.Show("Registered Succefully!");
				}

				string connection2 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
				SqlConnection objconn2 = new SqlConnection(connection2);
				objconn2.Open();
				string updateQuery = "UPDATE ApartmentRoomData2 SET Status = 'Occupied' where RoomNumber = @RoomNumber";

				SqlCommand updatecomm = new SqlCommand(updateQuery, objconn2);

				updatecomm.Parameters.AddWithValue("RoomNumber", txt_roomnumber.Text);

				updatecomm.ExecuteNonQuery();
				objconn2.Close();

				loaddata();
				loadroomnumbers();

			}
			catch
			{
				MessageBox.Show("Invalid");
			}

		}
		private void loaddata()
		{

			try
			{
				String connection2 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";

				SqlConnection tenantconnection = new SqlConnection(connection2);
				tenantconnection.Open();
				String comm2 = "SELECT * from [TenantsData]";
				SqlCommand tenantcomm = new SqlCommand(comm2, tenantconnection);
				DataSet dd = new DataSet();
				SqlDataAdapter adpt = new SqlDataAdapter(tenantcomm);
				adpt.Fill(dd);
				tenantdatagrid.DataSource = dd.Tables[0];
				tenantconnection.Close();
			}
			catch
			{
				MessageBox.Show("Invalid");
			}
		}

		private void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				loadroomnumbers();
				loaddata();


				if (e.RowIndex >= 0)
				{
					DataGridViewRow row = tenantdatagrid.Rows[e.RowIndex];

					txt_id.Text = row.Cells["TenantsID"].Value.ToString();
					txt_name.Text = row.Cells["Name"].Value.ToString();
					txt_contact.Text = row.Cells["ContactNumber"].Value.ToString();
					txt_roomnumber.Text = row.Cells["RoomNumber"].Value.ToString();
					oldroom = row.Cells["RoomNumber"].Value.ToString();
				}
			}
			catch
			{
				MessageBox.Show("Invalid");
			}
		}

		private void TenantsUI_Load(object sender, EventArgs e)
		{
			
			loaddata();
			loadroomnumbers();

		}
		private void loadroomnumbers()
		{

		try
		{
				String connection2 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf"";Integrated Security=True";
				SqlConnection Objconnection1 = new SqlConnection(connection2);
				Objconnection1.Open();


				String comm1 = "SELECT [RoomNumber] from [ApartmentRoomData2]";
				SqlCommand Objcomm1 = new SqlCommand(comm1, Objconnection1);
				SqlDataReader dr = Objcomm1.ExecuteReader();

				txt_roomnumber.Items.Clear();
				while (dr.Read())
				{
					txt_roomnumber.Items.Add(dr["RoomNumber"].ToString());
				}
				Objconnection1.Close();
			}
		catch
		{
				MessageBox.Show("Invalid");
		}
		
		}

		private void guna2Button6_Click(object sender, EventArgs e)
		{

			try
			{

				txt_roomnumber.Enabled = false;
				//UPDATE FUNCTION
				string connection3 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
				SqlConnection objconn3 = new SqlConnection(connection3);
				String comm1 = "UPDATE TenantsData SET [Name] = @Name, ContactNumber = @ContactNumber, RoomNumber = @RoomNumber WHERE [TenantsID] = @TenantsID";
				objconn3.Open();
				SqlCommand comm3 = new SqlCommand(comm1, objconn3);


				comm3.Parameters.AddWithValue("@Name", txt_name.Text);
				comm3.Parameters.AddWithValue("@ContactNumber", txt_contact.Text);
				comm3.Parameters.AddWithValue("@RoomNumber", txt_roomnumber.Text);
				comm3.Parameters.AddWithValue("@TenantsID", txt_id.Text);



				int rowsAffected = comm3.ExecuteNonQuery();


				string connection2 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
				SqlConnection objconn2 = new SqlConnection(connection2);
				objconn2.Open();
				string updateQuery = "UPDATE ApartmentRoomData2 SET Status = 'Occupied' where [RoomNumber] = @RoomNumber";

				SqlCommand updatecomm = new SqlCommand(updateQuery, objconn2);

				updatecomm.Parameters.AddWithValue("RoomNumber", txt_roomnumber.Text);

				updatecomm.ExecuteNonQuery();



				string newupdateQuery = "UPDATE ApartmentRoomData2 SET Status = 'Available' where [RoomNumber] = @OldRoom";

				SqlCommand updatecomm1 = new SqlCommand(newupdateQuery, objconn2);

				updatecomm1.Parameters.AddWithValue("OldRoom", oldroom);


				updatecomm1.ExecuteNonQuery();
				objconn2.Close();

				loaddata();
				loadroomnumbers();



				MessageBox.Show("Tenant Updtate Successfully.");



			}
			catch
			{
				MessageBox.Show("Invalid");
			}

			
		}

		private void txt_id_TextChanged(object sender, EventArgs e)
		{

		}

		private void guna2Button7_Click(object sender, EventArgs e)
		{
			txt_name.Clear();
			txt_id.Clear();
			txt_contact.Clear();
			txt_roomnumber.Text = "";
		}

		private void guna2Button5_Click(object sender, EventArgs e)
		{
			//DELETE FUNCTION

			try
			{
				string connection3 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
				SqlConnection objconn3 = new SqlConnection(connection3);
				String comm1 = "DELETE from TenantsData WHERE [TenantsID] = @TenantsID";
				objconn3.Open();
				SqlCommand comm3 = new SqlCommand(comm1, objconn3);
				comm3.Parameters.AddWithValue("@TenantsID", txt_id.Text);

				int rowsAffected = comm3.ExecuteNonQuery();



				string connection2 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
				SqlConnection objconn2 = new SqlConnection(connection2);
				objconn2.Open();
				string updateQuery = "UPDATE ApartmentRoomData2 SET Status = 'Available' where [RoomNumber] = @RoomNumber";

				SqlCommand updatecomm = new SqlCommand(updateQuery, objconn2);

				updatecomm.Parameters.AddWithValue("RoomNumber", txt_roomnumber.Text);

				updatecomm.ExecuteNonQuery();
				objconn2.Close();

				loaddata();
				loadroomnumbers();

				MessageBox.Show("Tenant Data Deleted Successfully.");


			}
			catch
			{
				MessageBox.Show("Invalid");
			}
		}

		private void txt_name_TextChanged(object sender, EventArgs e)
		{

		}

		private void txt_search_TextChanged(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{
			
		}

		private void guna2GroupBox1_Click(object sender, EventArgs e)
		{

		}
	}
}
