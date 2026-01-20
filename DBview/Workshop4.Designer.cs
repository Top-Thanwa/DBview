namespace DBview
{
    partial class Workshop4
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
            groupBox1 = new GroupBox();
            btnShowAll = new Button();
            btnSearch = new Button();
            cboCountry = new ComboBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnNext = new Button();
            btnLast = new Button();
            btnPrev = new Button();
            btnFirst = new Button();
            lbRecord = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtTitle = new TextBox();
            txtContact = new TextBox();
            txtCompany = new TextBox();
            txtID = new TextBox();
            dgvResult = new DataGridView();
            label6 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResult).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(btnShowAll);
            groupBox1.Controls.Add(btnSearch);
            groupBox1.Controls.Add(cboCountry);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(976, 111);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "ค้นหาลูกค้าต่างประเทศที่อาศัย";
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = SystemColors.Highlight;
            btnShowAll.Location = new Point(788, 39);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(102, 34);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "แสดงข้อมูล";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.Highlight;
            btnSearch.Location = new Point(688, 39);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 34);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "ค้นหา";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // cboCountry
            // 
            cboCountry.FormattingEnabled = true;
            cboCountry.Location = new Point(123, 39);
            cboCountry.Name = "cboCountry";
            cboCountry.Size = new Size(559, 33);
            cboCountry.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 42);
            label1.Name = "label1";
            label1.Size = new Size(62, 25);
            label1.TabIndex = 0;
            label1.Text = "ประเทศ";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(btnNext);
            groupBox2.Controls.Add(btnLast);
            groupBox2.Controls.Add(btnPrev);
            groupBox2.Controls.Add(btnFirst);
            groupBox2.Controls.Add(lbRecord);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(txtTitle);
            groupBox2.Controls.Add(txtContact);
            groupBox2.Controls.Add(txtCompany);
            groupBox2.Controls.Add(txtID);
            groupBox2.Location = new Point(12, 129);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(976, 283);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "ข้อมูลลูกค้า";
            // 
            // btnNext
            // 
            btnNext.BackColor = SystemColors.MenuHighlight;
            btnNext.Location = new Point(586, 213);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(51, 52);
            btnNext.TabIndex = 12;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnLast
            // 
            btnLast.BackColor = SystemColors.MenuHighlight;
            btnLast.Location = new Point(643, 213);
            btnLast.Name = "btnLast";
            btnLast.Size = new Size(59, 52);
            btnLast.TabIndex = 11;
            btnLast.Text = ">|";
            btnLast.UseVisualStyleBackColor = false;
            btnLast.Click += btnLast_Click;
            // 
            // btnPrev
            // 
            btnPrev.BackColor = SystemColors.MenuHighlight;
            btnPrev.Location = new Point(198, 213);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(51, 52);
            btnPrev.TabIndex = 10;
            btnPrev.Text = "<";
            btnPrev.UseVisualStyleBackColor = false;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnFirst
            // 
            btnFirst.BackColor = SystemColors.MenuHighlight;
            btnFirst.Location = new Point(133, 213);
            btnFirst.Name = "btnFirst";
            btnFirst.Size = new Size(59, 52);
            btnFirst.TabIndex = 9;
            btnFirst.Text = "|<";
            btnFirst.UseVisualStyleBackColor = false;
            btnFirst.Click += btnFirst_Click;
            // 
            // lbRecord
            // 
            lbRecord.BackColor = SystemColors.ButtonHighlight;
            lbRecord.Location = new Point(265, 213);
            lbRecord.Name = "lbRecord";
            lbRecord.Size = new Size(294, 52);
            lbRecord.TabIndex = 8;
            lbRecord.Text = "label6";
            lbRecord.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(56, 141);
            label5.Name = "label5";
            label5.Size = new Size(119, 25);
            label5.TabIndex = 7;
            label5.Text = "ตำแหน่งผู้ติดต่อ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(91, 104);
            label4.Name = "label4";
            label4.Size = new Size(84, 25);
            label4.TabIndex = 6;
            label4.Text = "ชื่อผู้ติดต่อ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(102, 70);
            label3.Name = "label3";
            label3.Size = new Size(73, 25);
            label3.TabIndex = 5;
            label3.Text = "ชื่อบริษัท";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(96, 36);
            label2.Name = "label2";
            label2.Size = new Size(79, 25);
            label2.TabIndex = 4;
            label2.Text = "รหัสลูกค้า";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(181, 141);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(538, 31);
            txtTitle.TabIndex = 3;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(181, 104);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(538, 31);
            txtContact.TabIndex = 2;
            // 
            // txtCompany
            // 
            txtCompany.Location = new Point(181, 67);
            txtCompany.Name = "txtCompany";
            txtCompany.Size = new Size(538, 31);
            txtCompany.TabIndex = 1;
            // 
            // txtID
            // 
            txtID.Location = new Point(181, 30);
            txtID.Name = "txtID";
            txtID.Size = new Size(195, 31);
            txtID.TabIndex = 0;
            // 
            // dgvResult
            // 
            dgvResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResult.Location = new Point(25, 443);
            dgvResult.Name = "dgvResult";
            dgvResult.RowHeadersWidth = 51;
            dgvResult.Size = new Size(948, 107);
            dgvResult.TabIndex = 2;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(15, 415);
            label6.Name = "label6";
            label6.Size = new Size(114, 25);
            label6.TabIndex = 3;
            label6.Text = "ยอดสั่งซื้อรายปี";
            // 
            // Workshop4
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 562);
            Controls.Add(label6);
            Controls.Add(dgvResult);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Workshop4";
            Text = "Workshop4";
            WindowState = FormWindowState.Maximized;
            Load += Workshop4_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnShowAll;
        private Button btnSearch;
        private ComboBox cboCountry;
        private Label label1;
        private GroupBox groupBox2;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtTitle;
        private TextBox txtContact;
        private TextBox txtCompany;
        private TextBox txtID;
        private Label lbRecord;
        private Button btnPrev;
        private Button btnFirst;
        private Button btnNext;
        private Button btnLast;
        private DataGridView dgvResult;
        private Label label6;
    }
}