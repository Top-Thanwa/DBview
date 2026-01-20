namespace DBview
{
    partial class OrdersAndDetail
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            label1 = new Label();
            tbnShow = new Button();
            cboYear = new ComboBox();
            dgvOrders = new DataGridView();
            dgvOrderDetail = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetail).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 2, 0, 2);
            menuStrip1.Size = new Size(1000, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(116, 14);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(71, 25);
            label1.TabIndex = 10;
            label1.Text = "ปีที่สั่งซื้อ";
            // 
            // tbnShow
            // 
            tbnShow.BackColor = SystemColors.Highlight;
            tbnShow.Location = new Point(779, 6);
            tbnShow.Margin = new Padding(2);
            tbnShow.Name = "tbnShow";
            tbnShow.Size = new Size(136, 40);
            tbnShow.TabIndex = 11;
            tbnShow.Text = "แสดงข้อมูล";
            tbnShow.UseVisualStyleBackColor = false;
            tbnShow.Click += tbnShow_Click;
            // 
            // cboYear
            // 
            cboYear.FormattingEnabled = true;
            cboYear.Location = new Point(191, 11);
            cboYear.Margin = new Padding(2);
            cboYear.Name = "cboYear";
            cboYear.Size = new Size(584, 33);
            cboYear.TabIndex = 9;
            // 
            // dgvOrders
            // 
            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(12, 71);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.Size = new Size(976, 403);
            dgvOrders.TabIndex = 12;
            dgvOrders.CellClick += dgvOrders_CellClick;
            // 
            // dgvOrderDetail
            // 
            dgvOrderDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderDetail.Location = new Point(12, 505);
            dgvOrderDetail.Name = "dgvOrderDetail";
            dgvOrderDetail.RowHeadersWidth = 51;
            dgvOrderDetail.Size = new Size(976, 45);
            dgvOrderDetail.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 477);
            label2.Name = "label2";
            label2.Size = new Size(101, 25);
            label2.TabIndex = 14;
            label2.Text = "รายการสั่งซื้อ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 43);
            label3.Name = "label3";
            label3.Size = new Size(67, 25);
            label3.TabIndex = 15;
            label3.Text = "ใบสั่งซื้อ";
            // 
            // OrdersAndDetail
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 562);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dgvOrderDetail);
            Controls.Add(dgvOrders);
            Controls.Add(label1);
            Controls.Add(tbnShow);
            Controls.Add(cboYear);
            Controls.Add(menuStrip1);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4);
            Name = "OrdersAndDetail";
            Text = "OrdersAndDetail";
            WindowState = FormWindowState.Maximized;
            Load += OrdersAndDetail_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetail).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private Label label1;
        private Button tbnShow;
        private ComboBox cboYear;
        private DataGridView dgvOrders;
        private DataGridView dgvOrderDetail;
        private Label label2;
        private Label label3;
    }
}