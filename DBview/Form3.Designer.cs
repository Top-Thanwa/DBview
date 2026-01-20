namespace DBview
{
    partial class Form3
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
            label1 = new Label();
            tbtnShow = new Button();
            cboCategory = new ComboBox();
            dgvResult = new DataGridView();
            btnShowAll = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResult).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(143, 20);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(102, 25);
            label1.TabIndex = 7;
            label1.Text = "ประเภทสินค้า";
            // 
            // tbtnShow
            // 
            tbtnShow.BackColor = SystemColors.Highlight;
            tbtnShow.Location = new Point(721, 18);
            tbtnShow.Margin = new Padding(2);
            tbtnShow.Name = "tbtnShow";
            tbtnShow.Size = new Size(78, 32);
            tbtnShow.TabIndex = 8;
            tbtnShow.Text = "แสดง";
            tbtnShow.UseVisualStyleBackColor = false;
            tbtnShow.Click += tbtnShow_Click;
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(249, 17);
            cboCategory.Margin = new Padding(2);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(468, 33);
            cboCategory.TabIndex = 6;
            // 
            // dgvResult
            // 
            dgvResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResult.ColumnHeadersHeight = 29;
            dgvResult.Location = new Point(-12, 71);
            dgvResult.Margin = new Padding(2);
            dgvResult.Name = "dgvResult";
            dgvResult.RowHeadersWidth = 51;
            dgvResult.Size = new Size(1024, 475);
            dgvResult.TabIndex = 9;
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = SystemColors.Highlight;
            btnShowAll.Location = new Point(804, 18);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(102, 34);
            btnShowAll.TabIndex = 10;
            btnShowAll.Text = "แสดงข้อมูล";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 562);
            Controls.Add(btnShowAll);
            Controls.Add(label1);
            Controls.Add(tbtnShow);
            Controls.Add(cboCategory);
            Controls.Add(dgvResult);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form3";
            Text = "Form3";
            WindowState = FormWindowState.Maximized;
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button tbtnShow;
        private ComboBox cboCategory;
        private DataGridView dgvResult;
        private Button btnShowAll;
    }
}