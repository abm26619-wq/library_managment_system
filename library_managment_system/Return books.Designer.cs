namespace library_managment_system
{
    partial class Return_books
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnreturn = new System.Windows.Forms.Button();
            this.lblissueid = new System.Windows.Forms.Label();
            this.cbissueid = new System.Windows.Forms.ComboBox();
            this.lblreturnid = new System.Windows.Forms.Label();
            this.tbreturnid = new System.Windows.Forms.TextBox();
            this.lblreturndate = new System.Windows.Forms.Label();
            this.dtpreturndate = new System.Windows.Forms.DateTimePicker();
            this.btnback = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel1.Controls.Add(this.btnback);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-5, -10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1044, 119);
            this.panel1.TabIndex = 29;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(221, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(552, 64);
            this.label1.TabIndex = 0;
            this.label1.Text = "ISSUE MANAGEMENT";
            // 
            // btnclear
            // 
            this.btnclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.Location = new System.Drawing.Point(716, 314);
            this.btnclear.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(149, 66);
            this.btnclear.TabIndex = 47;
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnreturn
            // 
            this.btnreturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreturn.Location = new System.Drawing.Point(716, 210);
            this.btnreturn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnreturn.Name = "btnreturn";
            this.btnreturn.Size = new System.Drawing.Size(149, 66);
            this.btnreturn.TabIndex = 48;
            this.btnreturn.Text = "RETURN";
            this.btnreturn.UseVisualStyleBackColor = true;
            this.btnreturn.Click += new System.EventHandler(this.btnreturn_Click);
            // 
            // lblissueid
            // 
            this.lblissueid.AutoSize = true;
            this.lblissueid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblissueid.Location = new System.Drawing.Point(95, 267);
            this.lblissueid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblissueid.Name = "lblissueid";
            this.lblissueid.Size = new System.Drawing.Size(72, 20);
            this.lblissueid.TabIndex = 49;
            this.lblissueid.Text = "IssueID";
            // 
            // cbissueid
            // 
            this.cbissueid.FormattingEnabled = true;
            this.cbissueid.Location = new System.Drawing.Point(248, 259);
            this.cbissueid.Name = "cbissueid";
            this.cbissueid.Size = new System.Drawing.Size(228, 28);
            this.cbissueid.TabIndex = 57;
            // 
            // lblreturnid
            // 
            this.lblreturnid.AutoSize = true;
            this.lblreturnid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblreturnid.Location = new System.Drawing.Point(95, 178);
            this.lblreturnid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblreturnid.Name = "lblreturnid";
            this.lblreturnid.Size = new System.Drawing.Size(83, 20);
            this.lblreturnid.TabIndex = 58;
            this.lblreturnid.Text = "ReturnID";
            // 
            // tbreturnid
            // 
            this.tbreturnid.Location = new System.Drawing.Point(248, 172);
            this.tbreturnid.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tbreturnid.Name = "tbreturnid";
            this.tbreturnid.Size = new System.Drawing.Size(228, 26);
            this.tbreturnid.TabIndex = 59;
            // 
            // lblreturndate
            // 
            this.lblreturndate.AutoSize = true;
            this.lblreturndate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblreturndate.Location = new System.Drawing.Point(95, 354);
            this.lblreturndate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblreturndate.Name = "lblreturndate";
            this.lblreturndate.Size = new System.Drawing.Size(108, 20);
            this.lblreturndate.TabIndex = 60;
            this.lblreturndate.Text = "Return Date";
            // 
            // dtpreturndate
            // 
            this.dtpreturndate.Location = new System.Drawing.Point(248, 354);
            this.dtpreturndate.Name = "dtpreturndate";
            this.dtpreturndate.Size = new System.Drawing.Size(310, 26);
            this.dtpreturndate.TabIndex = 61;
            // 
            // btnback
            // 
            this.btnback.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnback.Location = new System.Drawing.Point(30, 48);
            this.btnback.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(112, 66);
            this.btnback.TabIndex = 62;
            this.btnback.Text = "BACK";
            this.btnback.UseVisualStyleBackColor = true;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // Return_books
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1035, 585);
            this.Controls.Add(this.dtpreturndate);
            this.Controls.Add(this.lblreturndate);
            this.Controls.Add(this.tbreturnid);
            this.Controls.Add(this.lblreturnid);
            this.Controls.Add(this.cbissueid);
            this.Controls.Add(this.lblissueid);
            this.Controls.Add(this.btnreturn);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.panel1);
            this.Name = "Return_books";
            this.Text = "Return_books";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnreturn;
        private System.Windows.Forms.Label lblissueid;
        private System.Windows.Forms.ComboBox cbissueid;
        private System.Windows.Forms.Label lblreturnid;
        private System.Windows.Forms.TextBox tbreturnid;
        private System.Windows.Forms.Label lblreturndate;
        private System.Windows.Forms.DateTimePicker dtpreturndate;
        private System.Windows.Forms.Button btnback;
    }
}