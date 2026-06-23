namespace BH_PhotoDownloadFromMssql
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnOpen = new Button();
            btnSelect = new Button();
            cmbCompress = new ComboBox();
            btnStart = new Button();
            label8 = new Label();
            label9 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtPath = new TextBox();
            txtTables = new TextBox();
            txtDb = new TextBox();
            txtPw = new TextBox();
            txtId = new TextBox();
            txtPort = new TextBox();
            txtAddress = new TextBox();
            label7 = new Label();
            groupBox2 = new GroupBox();
            txtLog = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnOpen);
            groupBox1.Controls.Add(btnSelect);
            groupBox1.Controls.Add(cmbCompress);
            groupBox1.Controls.Add(btnStart);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtPath);
            groupBox1.Controls.Add(txtTables);
            groupBox1.Controls.Add(txtDb);
            groupBox1.Controls.Add(txtPw);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(txtPort);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Dock = DockStyle.Left;
            groupBox1.Location = new Point(10, 10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(333, 430);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = " 설정 ";
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(187, 225);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(50, 23);
            btnOpen.TabIndex = 15;
            btnOpen.Text = "열기";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(131, 225);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(50, 23);
            btnSelect.TabIndex = 14;
            btnSelect.Text = "선택";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // cmbCompress
            // 
            cmbCompress.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompress.FormattingEnabled = true;
            cmbCompress.Items.AddRange(new object[] { "최대 압축", "압축 하지 않음" });
            cmbCompress.Location = new Point(131, 254);
            cmbCompress.Name = "cmbCompress";
            cmbCompress.Size = new Size(196, 23);
            cmbCompress.TabIndex = 17;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(131, 283);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(69, 35);
            btnStart.TabIndex = 18;
            btnStart.Text = "추출";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // label8
            // 
            label8.Location = new Point(6, 254);
            label8.Name = "label8";
            label8.Size = new Size(119, 23);
            label8.TabIndex = 16;
            label8.Text = "이미지 압축 정도";
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            label9.Location = new Point(6, 196);
            label9.Name = "label9";
            label9.Size = new Size(119, 23);
            label9.TabIndex = 12;
            label9.Text = "추출 경로";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Location = new Point(6, 167);
            label6.Name = "label6";
            label6.Size = new Size(119, 23);
            label6.TabIndex = 10;
            label6.Text = "테이블명";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.Location = new Point(6, 138);
            label5.Name = "label5";
            label5.Size = new Size(119, 23);
            label5.TabIndex = 8;
            label5.Text = "DB명";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Location = new Point(6, 109);
            label4.Name = "label4";
            label4.Size = new Size(119, 23);
            label4.TabIndex = 6;
            label4.Text = "비밀번호";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Location = new Point(6, 80);
            label3.Name = "label3";
            label3.Size = new Size(119, 23);
            label3.TabIndex = 4;
            label3.Text = "아이디";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Location = new Point(6, 51);
            label2.Name = "label2";
            label2.Size = new Size(119, 23);
            label2.TabIndex = 2;
            label2.Text = "포트";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Location = new Point(6, 22);
            label1.Name = "label1";
            label1.Size = new Size(119, 23);
            label1.TabIndex = 0;
            label1.Text = "주소";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPath
            // 
            txtPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPath.Location = new Point(131, 196);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(196, 23);
            txtPath.TabIndex = 13;
            // 
            // txtTables
            // 
            txtTables.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTables.Location = new Point(131, 167);
            txtTables.Name = "txtTables";
            txtTables.Size = new Size(196, 23);
            txtTables.TabIndex = 11;
            // 
            // txtDb
            // 
            txtDb.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDb.Location = new Point(131, 138);
            txtDb.Name = "txtDb";
            txtDb.Size = new Size(196, 23);
            txtDb.TabIndex = 9;
            // 
            // txtPw
            // 
            txtPw.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPw.Location = new Point(131, 109);
            txtPw.Name = "txtPw";
            txtPw.PasswordChar = '*';
            txtPw.Size = new Size(196, 23);
            txtPw.TabIndex = 7;
            // 
            // txtId
            // 
            txtId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtId.Location = new Point(131, 80);
            txtId.Name = "txtId";
            txtId.Size = new Size(196, 23);
            txtId.TabIndex = 5;
            // 
            // txtPort
            // 
            txtPort.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPort.Location = new Point(131, 51);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(196, 23);
            txtPort.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Location = new Point(131, 22);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(196, 23);
            txtAddress.TabIndex = 1;
            // 
            // label7
            // 
            label7.Dock = DockStyle.Left;
            label7.Location = new Point(343, 10);
            label7.Name = "label7";
            label7.Size = new Size(10, 430);
            label7.TabIndex = 1;
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtLog);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(353, 10);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(799, 430);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = " 로그 ";
            // 
            // txtLog
            // 
            txtLog.Dock = DockStyle.Fill;
            txtLog.Location = new Point(3, 19);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(793, 408);
            txtLog.TabIndex = 0;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1162, 450);
            Controls.Add(groupBox2);
            Controls.Add(label7);
            Controls.Add(groupBox1);
            Name = "frmMain";
            Padding = new Padding(10);
            Text = "BH_PhotoDownloadFromMssql";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnStart;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtTables;
        private TextBox txtDb;
        private TextBox txtPw;
        private TextBox txtId;
        private TextBox txtPort;
        private TextBox txtAddress;
        private Label label7;
        private GroupBox groupBox2;
        private TextBox txtLog;
        private Button btnOpen;
        private Button btnSelect;
        private ComboBox cmbCompress;
        private Label label8;
        private Label label9;
        private TextBox txtPath;
    }
}
