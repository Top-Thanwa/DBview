namespace DBview
{
    partial class Form2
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
            dgvResult = new DataGridView();
            cboCountry = new ComboBox();
            btnShow = new Button();
            label1 = new Label();
            btnShowAll = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResult).BeginInit();
            SuspendLayout();
            // 
            // dgvResult
            // 
            dgvResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResult.ColumnHeadersHeight = 29;
            dgvResult.Location = new Point(11, 65);
            dgvResult.Margin = new Padding(2);
            dgvResult.Name = "dgvResult";
            dgvResult.RowHeadersWidth = 51;
            dgvResult.Size = new Size(1024, 475);
            dgvResult.TabIndex = 5;
            // 
            // cboCountry
            // 
            cboCountry.FormattingEnabled = true;
            cboCountry.Location = new Point(272, 11);
            cboCountry.Margin = new Padding(2);
            cboCountry.Name = "cboCountry";
            cboCountry.Size = new Size(468, 33);
            cboCountry.TabIndex = 1;
            // 
            // btnShow
            // 
            btnShow.BackColor = SystemColors.Highlight;
            btnShow.Location = new Point(744, 12);
            btnShow.Margin = new Padding(2);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(99, 31);
            btnShow.TabIndex = 4;
            btnShow.Text = "แสดง";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(219, 14);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(49, 25);
            label1.TabIndex = 3;
            label1.Text = "Data";
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = SystemColors.Highlight;
            btnShowAll.Location = new Point(848, 11);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(106, 31);
            btnShowAll.TabIndex = 6;
            btnShowAll.Text = "แสดงข้อมูล";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1046, 561);
            Controls.Add(btnShowAll);
            Controls.Add(label1);
            Controls.Add(btnShow);
            Controls.Add(cboCountry);
            Controls.Add(dgvResult);
            Font = new Font("Leelawadee UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form2";
            Text = "Form2";
            WindowState = FormWindowState.Maximized;
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvResult;
        private ComboBox cboCountry;
        private Button btnShow;
        private Label label1;
        private Button btnShowAll;
    }
}