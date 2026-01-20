using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBview
{
    public partial class formMain : Form
    {
        public formMain()
        {
            InitializeComponent();
        }

        private void workshop2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            frm.MdiParent = this;
            frm.Show();
        }

        private void workshop1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.MdiParent = this;
            frm.Show();
        }

        private void workshop3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrdersAndDetail frm = new OrdersAndDetail();
            frm.MdiParent = this;
            frm.Show();
        }

        private void workshop4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Workshop4 frm = new Workshop4();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
