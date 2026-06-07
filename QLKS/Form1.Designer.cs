namespace QLKS
{
    partial class Form1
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
            this.groupBoxtk = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.buttontkhoten = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxmaphong = new System.Windows.Forms.ComboBox();
            this.buttontkmaphong = new System.Windows.Forms.Button();
            this.textBoxhoten = new System.Windows.Forms.TextBox();
            this.groupBoxtt = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.labelngay = new System.Windows.Forms.Label();
            this.labelphong = new System.Windows.Forms.Label();
            this.labelsongay = new System.Windows.Forms.Label();
            this.labeltongtien = new System.Windows.Forms.Label();
            this.labelkhacho = new System.Windows.Forms.Label();
            this.labeltongtientt = new System.Windows.Forms.Label();
            this.buttonexit = new System.Windows.Forms.Button();
            this.buttontthanhtoan = new System.Windows.Forms.Button();
            this.buttoninbaocao = new System.Windows.Forms.Button();
            this.groupBoxctkh = new System.Windows.Forms.GroupBox();
            this.listViewkhtt = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBoxtk.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBoxtt.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBoxctkh.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxtk
            // 
            this.groupBoxtk.Controls.Add(this.tableLayoutPanel1);
            this.groupBoxtk.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxtk.Location = new System.Drawing.Point(0, 1);
            this.groupBoxtk.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxtk.Name = "groupBoxtk";
            this.groupBoxtk.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxtk.Size = new System.Drawing.Size(1387, 192);
            this.groupBoxtk.TabIndex = 0;
            this.groupBoxtk.TabStop = false;
            this.groupBoxtk.Text = "Tìm kiếm nhanh";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.Controls.Add(this.buttontkhoten, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxmaphong, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttontkmaphong, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.textBoxhoten, 1, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 22);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 81F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1381, 164);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // buttontkhoten
            // 
            this.buttontkhoten.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttontkhoten.Location = new System.Drawing.Point(970, 85);
            this.buttontkhoten.Margin = new System.Windows.Forms.Padding(4);
            this.buttontkhoten.Name = "buttontkhoten";
            this.buttontkhoten.Size = new System.Drawing.Size(407, 75);
            this.buttontkhoten.TabIndex = 5;
            this.buttontkhoten.Text = "Tìm kiếm theo họ tên ";
            this.buttontkhoten.UseVisualStyleBackColor = true;
            this.buttontkhoten.Click += new System.EventHandler(this.buttontkhoten_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(268, 81);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã phòng";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(4, 81);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(268, 83);
            this.label2.TabIndex = 1;
            this.label2.Text = "Họ tên khách";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBoxmaphong
            // 
            this.comboBoxmaphong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comboBoxmaphong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxmaphong.FormattingEnabled = true;
            this.comboBoxmaphong.Location = new System.Drawing.Point(280, 24);
            this.comboBoxmaphong.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxmaphong.Name = "comboBoxmaphong";
            this.comboBoxmaphong.Size = new System.Drawing.Size(681, 33);
            this.comboBoxmaphong.TabIndex = 2;
            // 
            // buttontkmaphong
            // 
            this.buttontkmaphong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttontkmaphong.Location = new System.Drawing.Point(970, 4);
            this.buttontkmaphong.Margin = new System.Windows.Forms.Padding(4);
            this.buttontkmaphong.Name = "buttontkmaphong";
            this.buttontkmaphong.Size = new System.Drawing.Size(407, 73);
            this.buttontkmaphong.TabIndex = 4;
            this.buttontkmaphong.Text = "Tìm kiếm theo mã phòng";
            this.buttontkmaphong.UseVisualStyleBackColor = true;
            this.buttontkmaphong.Click += new System.EventHandler(this.buttontkmaphong_Click);
            // 
            // textBoxhoten
            // 
            this.textBoxhoten.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBoxhoten.Location = new System.Drawing.Point(280, 107);
            this.textBoxhoten.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxhoten.Name = "textBoxhoten";
            this.textBoxhoten.Size = new System.Drawing.Size(681, 30);
            this.textBoxhoten.TabIndex = 6;
            // 
            // groupBoxtt
            // 
            this.groupBoxtt.Controls.Add(this.tableLayoutPanel2);
            this.groupBoxtt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxtt.Location = new System.Drawing.Point(0, 209);
            this.groupBoxtt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxtt.Name = "groupBoxtt";
            this.groupBoxtt.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxtt.Size = new System.Drawing.Size(1387, 217);
            this.groupBoxtt.TabIndex = 1;
            this.groupBoxtt.TabStop = false;
            this.groupBoxtt.Text = "Thanh toán";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel2.Controls.Add(this.labelngay, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.labelphong, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.labelsongay, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.labeltongtien, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.labelkhacho, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.labeltongtientt, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.buttonexit, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.buttontthanhtoan, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.buttoninbaocao, 2, 2);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(5, 22);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 49F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1380, 188);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // labelngay
            // 
            this.labelngay.AutoSize = true;
            this.labelngay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelngay.Location = new System.Drawing.Point(694, 49);
            this.labelngay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelngay.Name = "labelngay";
            this.labelngay.Size = new System.Drawing.Size(268, 49);
            this.labelngay.TabIndex = 9;
            this.labelngay.Text = "-------";
            this.labelngay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelphong
            // 
            this.labelphong.AutoSize = true;
            this.labelphong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelphong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelphong.Location = new System.Drawing.Point(4, 0);
            this.labelphong.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelphong.Name = "labelphong";
            this.labelphong.Size = new System.Drawing.Size(682, 49);
            this.labelphong.TabIndex = 5;
            this.labelphong.Text = "Phòng khách hàng ở";
            this.labelphong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelsongay
            // 
            this.labelsongay.AutoSize = true;
            this.labelsongay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelsongay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelsongay.Location = new System.Drawing.Point(4, 49);
            this.labelsongay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelsongay.Name = "labelsongay";
            this.labelsongay.Size = new System.Drawing.Size(682, 49);
            this.labelsongay.TabIndex = 6;
            this.labelsongay.Text = "Số ngày khách ở";
            this.labelsongay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labeltongtien
            // 
            this.labeltongtien.AutoSize = true;
            this.labeltongtien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labeltongtien.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeltongtien.Location = new System.Drawing.Point(4, 98);
            this.labeltongtien.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labeltongtien.Name = "labeltongtien";
            this.labeltongtien.Size = new System.Drawing.Size(682, 90);
            this.labeltongtien.TabIndex = 7;
            this.labeltongtien.Text = "Tổng số tiền phải thanh toán";
            this.labeltongtien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelkhacho
            // 
            this.labelkhacho.AutoSize = true;
            this.labelkhacho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelkhacho.Location = new System.Drawing.Point(694, 0);
            this.labelkhacho.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelkhacho.Name = "labelkhacho";
            this.labelkhacho.Size = new System.Drawing.Size(268, 49);
            this.labelkhacho.TabIndex = 8;
            this.labelkhacho.Text = "-------";
            this.labelkhacho.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labeltongtientt
            // 
            this.labeltongtientt.AutoSize = true;
            this.labeltongtientt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labeltongtientt.Location = new System.Drawing.Point(694, 98);
            this.labeltongtientt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labeltongtientt.Name = "labeltongtientt";
            this.labeltongtientt.Size = new System.Drawing.Size(268, 90);
            this.labeltongtientt.TabIndex = 10;
            this.labeltongtientt.Text = "-------";
            this.labeltongtientt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonexit
            // 
            this.buttonexit.Location = new System.Drawing.Point(970, 53);
            this.buttonexit.Margin = new System.Windows.Forms.Padding(4);
            this.buttonexit.Name = "buttonexit";
            this.buttonexit.Size = new System.Drawing.Size(406, 41);
            this.buttonexit.TabIndex = 12;
            this.buttonexit.Text = "Thoát";
            this.buttonexit.UseVisualStyleBackColor = true;
            // 
            // buttontthanhtoan
            // 
            this.buttontthanhtoan.Location = new System.Drawing.Point(970, 4);
            this.buttontthanhtoan.Margin = new System.Windows.Forms.Padding(4);
            this.buttontthanhtoan.Name = "buttontthanhtoan";
            this.buttontthanhtoan.Size = new System.Drawing.Size(406, 41);
            this.buttontthanhtoan.TabIndex = 11;
            this.buttontthanhtoan.Text = "Tính tiền thanh toán";
            this.buttontthanhtoan.UseVisualStyleBackColor = true;
            this.buttontthanhtoan.Click += new System.EventHandler(this.buttontthanhtoan_Click);
            // 
            // buttoninbaocao
            // 
            this.buttoninbaocao.Location = new System.Drawing.Point(969, 101);
            this.buttoninbaocao.Name = "buttoninbaocao";
            this.buttoninbaocao.Size = new System.Drawing.Size(408, 84);
            this.buttoninbaocao.TabIndex = 13;
            this.buttoninbaocao.Text = "In bao cao";
            this.buttoninbaocao.UseVisualStyleBackColor = true;
            this.buttoninbaocao.Click += new System.EventHandler(this.buttoninbaocao_Click);
            // 
            // groupBoxctkh
            // 
            this.groupBoxctkh.Controls.Add(this.listViewkhtt);
            this.groupBoxctkh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxctkh.Location = new System.Drawing.Point(0, 431);
            this.groupBoxctkh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxctkh.Name = "groupBoxctkh";
            this.groupBoxctkh.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBoxctkh.Size = new System.Drawing.Size(1387, 187);
            this.groupBoxctkh.TabIndex = 1;
            this.groupBoxctkh.TabStop = false;
            this.groupBoxctkh.Text = "Chi tiết  khách hàng thanh toán";
            // 
            // listViewkhtt
            // 
            this.listViewkhtt.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.listViewkhtt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listViewkhtt.FullRowSelect = true;
            this.listViewkhtt.HideSelection = false;
            this.listViewkhtt.Location = new System.Drawing.Point(5, 21);
            this.listViewkhtt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listViewkhtt.MultiSelect = false;
            this.listViewkhtt.Name = "listViewkhtt";
            this.listViewkhtt.Size = new System.Drawing.Size(1375, 179);
            this.listViewkhtt.TabIndex = 0;
            this.listViewkhtt.UseCompatibleStateImageBehavior = false;
            this.listViewkhtt.View = System.Windows.Forms.View.Details;
            this.listViewkhtt.SelectedIndexChanged += new System.EventHandler(this.listViewkhtt_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "MAKH";
            this.columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Họ tên";
            this.columnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader2.Width = 150;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "CMND";
            this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader3.Width = 150;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Ngày đến";
            this.columnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader4.Width = 150;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Mã phòng";
            this.columnHeader5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader5.Width = 150;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1383, 630);
            this.Controls.Add(this.groupBoxctkh);
            this.Controls.Add(this.groupBoxtt);
            this.Controls.Add(this.groupBoxtk);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxtk.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.groupBoxtt.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.groupBoxctkh.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxtk;
        private System.Windows.Forms.GroupBox groupBoxtt;
        private System.Windows.Forms.GroupBox groupBoxctkh;
        private System.Windows.Forms.ListView listViewkhtt;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button buttontkhoten;
        private System.Windows.Forms.ComboBox comboBoxmaphong;
        private System.Windows.Forms.Button buttontkmaphong;
        private System.Windows.Forms.Label labelphong;
        private System.Windows.Forms.Label labelngay;
        private System.Windows.Forms.Label labelsongay;
        private System.Windows.Forms.Label labeltongtien;
        private System.Windows.Forms.Label labelkhacho;
        private System.Windows.Forms.Label labeltongtientt;
        private System.Windows.Forms.Button buttonexit;
        private System.Windows.Forms.Button buttontthanhtoan;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.TextBox textBoxhoten;
        private System.Windows.Forms.Button buttoninbaocao;
    }
}

