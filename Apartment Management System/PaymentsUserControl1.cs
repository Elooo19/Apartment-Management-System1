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
	public partial class PaymentsUserControl1 : UserControl
	{
		int billid;
		public PaymentsUserControl1()
		{
			InitializeComponent();
		}
		

		private void cmb_name_SelectedIndexChanged(object sender, EventArgs e)
		{

		try
		{
				string conn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";

				SqlConnection connection = new SqlConnection(conn);

				string query = @"SELECT t.[RoomNumber], r.[Price] FROM TenantsData t INNER JOIN [ApartmentRoomData2] r ON t.[RoomNumber] = r.[RoomNumber] WHERE t.Name = @Name";

				SqlCommand cmd = new SqlCommand(query, connection);

				cmd.Parameters.AddWithValue("@Name", cmb_name.Text);

				connection.Open();

				SqlDataReader reader = cmd.ExecuteReader();

				if (reader.Read())
				{
					txt_roomnumber.Text = reader["RoomNumber"].ToString();

					txt_rent.Text = reader["Price"].ToString();
				}

				connection.Close();
			}

		catch
		{
				MessageBox.Show("Invalid Input");
		}
			


		}

		private void dgv_bills_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

			try
			{
				if (e.RowIndex >= 0)
				{
					DataGridViewRow row = dgv_bills.Rows[e.RowIndex];

					billid = Convert.ToInt32(row.Cells["ID"].Value);
					cmb_name.Text = row.Cells["Name"].Value.ToString();
					txt_roomnumber.Text = row.Cells["RoomNumber"].Value.ToString();
					DateTimePicker1.Text = row.Cells["Date"].Value.ToString();
					txt_electricity.Text = row.Cells["Electricity Bill"].Value.ToString();
					txt_water.Text = row.Cells["Water Bill"].Value.ToString();
					cmb_status.Text = row.Cells["RoomNumber"].Value.ToString();
				}

				loadtenantsname();
			}

			catch 
			{
				MessageBox.Show("Invalid");
			}

		}

		private void PaymentsUserControl1_Load(object sender, EventArgs e)
		{
			payment();
			
			loadtenantsname();
			

			DateTimePicker1.Value = DateTime.Now;
		}

		private void loadtenantsname()
		{

			try
			{
				string connection1 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
				SqlConnection objconn1 = new SqlConnection(connection1);
				objconn1.Open();

				String comm = "SELECT [Name] from TenantsData";
				SqlCommand comm2 = new SqlCommand(comm, objconn1);
				SqlDataReader reader = comm2.ExecuteReader();

				cmb_name.Items.Clear();
				while (reader.Read())
				{
					cmb_name.Items.Add(reader["Name"].ToString());
				}



				objconn1.Close();


				payment();

			}

			catch
			{
				MessageBox.Show("Invalid");
			}
		}

		private void txt_roomnumber_TextChanged(object sender, EventArgs e)
		{

		}

		private void btn_add_Click(object sender, EventArgs e)
		{
		try
		{
				if (string.IsNullOrEmpty(txt_electricity.Text) || string.IsNullOrEmpty(txt_water.Text))
				{
					MessageBox.Show("Please Input Bill.");
				}
				else
				{
					string connection11 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
					SqlConnection Objconn1 = new SqlConnection(connection11);
					Objconn1.Open();
					String comm = "Insert into [Billing] ( Name, RoomNumber, Date, Rent, [Electricity Bill], [Water Bill], Total, Status) Values ('" + cmb_name.Text + "','" + txt_roomnumber.Text + "','" + DateTimePicker1.Value + "','" + txt_rent.Text + "','" + txt_electricity.Text + "','" + txt_water.Text + "','" + txt_totalamount.Text + "','" + cmb_status.Text + "')";
					SqlCommand objcomm1 = new SqlCommand(comm, Objconn1);

					int a = objcomm1.ExecuteNonQuery();



					if (a > 0)
					{
						MessageBox.Show("Bill Added");
					}


				}


				payment();
			}

		catch
		{
				MessageBox.Show("Invalid");
		}
		
			
		}

		private void txt_totalamount_TextChanged(object sender, EventArgs e)
		{
			
		}

		private void ComputeTotal()
		{
			decimal rent = 0;
			decimal electricity = 0;
			decimal water = 0;

			decimal.TryParse(txt_rent.Text, out rent);
			decimal.TryParse(txt_electricity.Text, out electricity);
			decimal.TryParse(txt_water.Text, out water);

			decimal total = rent + electricity + water;

			txt_totalamount.Text = total.ToString("0.00");
		}

		private void txt_electricity_TextChanged(object sender, EventArgs e)
		{
			ComputeTotal();
		}

		private void txt_water_TextChanged(object sender, EventArgs e)
		{
			ComputeTotal();
		}

		private void btn_pay_Click(object sender, EventArgs e)
		{
			updatepayment();
			payment();
		
		}

		private void btn_clear_Click(object sender, EventArgs e)
		{
			cmb_name.Text = "";
			txt_roomnumber.Text = "";
			txt_rent.Text = "";
			txt_electricity.Text = "";
			txt_water.Text = "";
			cmb_status.Text = "";

		}
		private void payment()
		{

		try
		{
				string connection2 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf"";Integrated Security=True";
				SqlConnection objconn2 = new SqlConnection(connection2);
				objconn2.Open();
				string updateQuery = "SELECT * FROM [Billing]";

				SqlDataAdapter adapter = new SqlDataAdapter(updateQuery, objconn2);

				DataTable dt = new DataTable();

				adapter.Fill(dt);

				dgv_bills.DataSource = dt;
			}

		catch
		{
				MessageBox.Show("Invalid");
		}
			
			
		}
		private void updatepayment()
		{

			try
			{
				if (string.IsNullOrEmpty(txt_electricity.Text) || string.IsNullOrEmpty(txt_water.Text))
				{
					MessageBox.Show("Please Input Bill.");
				}
				else
				{

					string connection2 = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Angelo Guillermo\source\repos\Apartment Management System1\Apartment Management System\BillingData.mdf;Integrated Security=True";
					SqlConnection objconn2 = new SqlConnection(connection2);
					objconn2.Open();
					string updateQuery = "UPDATE [Billing] SET Status = 'Paid' where [ID] = @ID";

					SqlCommand updatecomm = new SqlCommand(updateQuery, objconn2);

					updatecomm.Parameters.AddWithValue("@ID", billid);

					updatecomm.ExecuteNonQuery();
					objconn2.Close();


					MessageBox.Show("Tenants payment succcesfully recorded");
				}

			}
			catch
			{
				MessageBox.Show("Invalid");
			}
		}
	}
}
