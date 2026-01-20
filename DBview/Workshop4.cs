using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBview
{
    public partial class Workshop4 : Form
    {
        BindingSource bs;
        public Workshop4()
        {
            InitializeComponent();
        }

        void selectCountry()
        {
            SqlConnection conn = DBconnection.conn_DB();

            String sql = "SELECT DISTINCT Country " +
                "FROM Customers " +
                "ORDER BY Country ASC";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboCountry.DataSource = dt;
            cboCountry.DisplayMember = "Country";
            cboCountry.ValueMember = "Country";

            conn.Close();

        }

        void showCustomer(String country)
        {
            SqlConnection conn = DBconnection.conn_DB();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;

            if (country == "")
            {
                cmd.CommandText = "SELECT * FROM Customers";
            }
            else
            {
                cmd.CommandText = "SELECT * FROM Customers WHERE Country = @country";
                cmd.Parameters.AddWithValue("@country", country);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            bs = new BindingSource();
            bs.DataSource = dt;
            conn.Close();

            txtID.DataBindings.Clear();
            txtCompany.DataBindings.Clear();
            txtContact.DataBindings.Clear();
            txtTitle.DataBindings.Clear();

            txtID.DataBindings.Add("text", bs, "CustomerID");
            txtCompany.DataBindings.Add("Text", bs, "CompanyName");
            txtContact.DataBindings.Add("Text", bs, "ContactName");
            txtTitle.DataBindings.Add("Text", bs, "ContactTitle");
        }

        void showPosition()
        {
            lbRecord.Text = "รายการที่ " + (bs.Position + 1).ToString() + " / " + bs.Count.ToString();
            showOrder();
        }

        void showOrder()
        {
            SqlConnection conn = DBconnection.conn_DB();

            SqlCommand cmd = new SqlCommand();

            cmd.Connection = conn;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "sp_CustomerOrder";
            cmd.Parameters.Add("@customerID", SqlDbType.NChar).Value = txtID.Text;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvResult.DataSource = dt;
            conn.Close();

            //dgvResult.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }

        private void Workshop4_Load(object sender, EventArgs e)
        {
            selectCountry();

            string country = "";
            showCustomer(country);

            showPosition();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string country = cboCountry.SelectedValue.ToString();
            showCustomer(country);
            showPosition();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            string country = "";
            showCustomer(country);
            showPosition();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            bs.MoveFirst();
            showPosition();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            bs.MovePrevious();
            showPosition();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            bs.MoveNext();
            showPosition();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            bs.MoveLast();
            showPosition();
        }
    }
}
