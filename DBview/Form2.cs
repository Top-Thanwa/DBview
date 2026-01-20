using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace DBview
{
    public partial class Form2 : Form
    {
        string connectionString = "Data Source=.\\SQLExpress; Initial Catalog=Northwind;" +
            " Integrated Security=True; Encrypt=False;";
        public Form2()
        {
            InitializeComponent();
        }

        void showAllCustomers()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            //สร้างคำสั่ง
            String sql = "SELECT * FROM Customers";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvResult.DataSource = dt;
            conn.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            showAllCustomers();
            ShowCustomers();

        }

        //แสดงรายชื่อลูกค้า
        void ShowCustomers()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            String sql = "SELECT DISTINCT Country FROM Customers ORDER BY Country ASC";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboCountry.DataSource = dt;
            cboCountry.DisplayMember = "Country";
            cboCountry.ValueMember = "Country";
            conn.Close();
        }

        void showCustomerCountry(string country)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            //สร้างคำสั่ง
            //String sql = "SELECT * FROM Customers WHERE Country = '"+country+"'";
            String sql = "SELECT * FROM Customers WHERE Country = @country";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@country", country);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvResult.DataSource = dt;
            conn.Close();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            showCustomerCountry(cboCountry.SelectedValue.ToString());
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            showAllCustomers();
        }
        /*        
private void cboCountry_SelectedIndexChanged(object sender, EventArgs e)
{
   showCustomerCountry(cboCountry.SelectedValue.ToString());
}
*/
    }
}
