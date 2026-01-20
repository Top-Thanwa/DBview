using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBview
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        void showCategory()
        {
            SqlConnection conn = DBconnection.conn_DB();

            String sql = "SELECT CategoryID, CategoryName " +
                "FROM Categories ORDER BY CategoryName ASC";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboCategory.DataSource = dt;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryID";

            conn.Close();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            showCategory();
            showProduct();
        }

        void showProduct()
        {
            SqlConnection conn = DBconnection.conn_DB();

            String sql = "SELECT * FROM Products";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvResult.DataSource = dt;
            conn.Close();
        }

        void showProduct(int cid)
        {
            SqlConnection conn = DBconnection.conn_DB();

            String sql = "SELECT *" +
                "FROM Products WHERE CategoryID = @categoryID";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@categoryID", cid);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvResult.DataSource = dt;
            conn.Close();
        }

        private void tbtnShow_Click(object sender, EventArgs e)
        {
            int cid = Convert.ToInt32(cboCategory.SelectedValue);
            if (cid == 0) showProduct();
            else showProduct(cid);
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            showProduct();
        }
    }
}
