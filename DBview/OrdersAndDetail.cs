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
    public partial class OrdersAndDetail : Form
    {
        public OrdersAndDetail()
        {
            InitializeComponent();
        }

        void showYear()
        {
            SqlConnection conn = DBconnection.conn_DB();

            String sql = "SELECT DISTINCT YEAR(OrderDate) as YearOrder" +
                " FROM Orders ORDER BY YearOrder ASC";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboYear.DataSource = dt;
            cboYear.DisplayMember = "YearOrder";
            cboYear.ValueMember = "YearOrder";

            conn.Close();
        }

        void showOrder()
        {
            SqlConnection conn = DBconnection.conn_DB();

            String sql = "SELECT OrderID, OrderDate, CustomerID, Shipcountry, EmployeeID" +
                " FROM Orders";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvOrders.DataSource = dt;
            conn.Close();
        }

        void showOrderYear(int year)
        {
            SqlConnection conn = DBconnection.conn_DB();

            String sql = "SELECT OrderID, OrderDate, CustomerID, Shipcountry, EmployeeID" +
                " FROM Orders WHERE YEAR(OrderDate) = @orderYear";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@orderYear", year);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvOrders.DataSource = dt;
            conn.Close();
        }

        private void OrdersAndDetail_Load(object sender, EventArgs e)
        {
            showYear();
            showOrder();
        }

        private void tbnShow_Click(object sender, EventArgs e)
        {
            int year = int.Parse(cboYear.Text);
            showOrderYear(year);
        }

        void showDetail(int orderID)
        {
            SqlConnection conn = DBconnection.conn_DB();

            /*String sql = "SELECT OrderID, od.ProductID, ProductName, CategoryName, od.UnitPrice, Quantity, " +
                "(od.UnitPrice * Quantity) as SumP," +
                "(od.UnitPrice * Quantity*Discount) as Total, " +
                "(od.UnitPrice * Quantity*(1-Discount)) as SumTotal " +
                "FROM [Order Details] od JOIN Products p ON od.ProductID=p.ProductID " +
                "                        JOIN Categories c ON p.CategoryID=c.CategoryID " +
                "WHERE OrderID = @OrderID";*/

            SqlCommand cmd = new SqlCommand("sp_OrderDetail", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OrderID", orderID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvOrderDetail.DataSource = dt;
            conn.Close();

        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            int orderID = Convert.ToInt32(dgvOrders.Rows[rowIndex].Cells["OrderID"].Value);
            showDetail(orderID);
        }
    }
}
