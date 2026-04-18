namespace StudentNamespace
{
    partial class frmStudentInfo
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
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtStudID = new System.Windows.Forms.TextBox();
            this.txtLName = new System.Windows.Forms.TextBox();
            this.txtFName = new System.Windows.Forms.TextBox();
            this.StudentIDList = new System.Windows.Forms.ListBox();
            this.FirstNameList = new System.Windows.Forms.ListBox();
            this.LastNameList = new System.Windows.Forms.ListBox();
            this.buttSub = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Georgia", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student ID *";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Georgia", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(200, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 14);
            this.label2.TabIndex = 1;
            this.label2.Text = "Last Name *";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Georgia", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(385, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 14);
            this.label3.TabIndex = 2;
            this.label3.Text = "First Name *";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 109);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 14);
            this.label4.TabIndex = 3;
            this.label4.Text = "Student ID List";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(200, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 14);
            this.label5.TabIndex = 4;
            this.label5.Text = "First Name List";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(385, 109);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(104, 14);
            this.label6.TabIndex = 5;
            this.label6.Text = "Last Name List";
            // 
            // txtStudID
            // 
            this.txtStudID.BackColor = System.Drawing.Color.LavenderBlush;
            this.txtStudID.Location = new System.Drawing.Point(12, 34);
            this.txtStudID.Name = "txtStudID";
            this.txtStudID.Size = new System.Drawing.Size(183, 20);
            this.txtStudID.TabIndex = 6;
            // 
            // txtLName
            // 
            this.txtLName.BackColor = System.Drawing.Color.LavenderBlush;
            this.txtLName.Location = new System.Drawing.Point(201, 34);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(183, 20);
            this.txtLName.TabIndex = 7;
            // 
            // txtFName
            // 
            this.txtFName.BackColor = System.Drawing.Color.LavenderBlush;
            this.txtFName.Location = new System.Drawing.Point(388, 34);
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(183, 20);
            this.txtFName.TabIndex = 8;
            // 
            // StudentIDList
            // 
            this.StudentIDList.BackColor = System.Drawing.Color.LavenderBlush;
            this.StudentIDList.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentIDList.FormattingEnabled = true;
            this.StudentIDList.ItemHeight = 14;
            this.StudentIDList.Location = new System.Drawing.Point(15, 125);
            this.StudentIDList.Name = "StudentIDList";
            this.StudentIDList.Size = new System.Drawing.Size(180, 186);
            this.StudentIDList.TabIndex = 9;
            // 
            // FirstNameList
            // 
            this.FirstNameList.BackColor = System.Drawing.Color.LavenderBlush;
            this.FirstNameList.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FirstNameList.FormattingEnabled = true;
            this.FirstNameList.ItemHeight = 14;
            this.FirstNameList.Location = new System.Drawing.Point(201, 125);
            this.FirstNameList.Name = "FirstNameList";
            this.FirstNameList.Size = new System.Drawing.Size(180, 186);
            this.FirstNameList.TabIndex = 10;
            // 
            // LastNameList
            // 
            this.LastNameList.BackColor = System.Drawing.Color.LavenderBlush;
            this.LastNameList.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LastNameList.FormattingEnabled = true;
            this.LastNameList.ItemHeight = 14;
            this.LastNameList.Location = new System.Drawing.Point(388, 125);
            this.LastNameList.Name = "LastNameList";
            this.LastNameList.Size = new System.Drawing.Size(180, 186);
            this.LastNameList.TabIndex = 11;
            // 
            // buttSub
            // 
            this.buttSub.BackColor = System.Drawing.Color.PaleVioletRed;
            this.buttSub.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttSub.Location = new System.Drawing.Point(496, 60);
            this.buttSub.Name = "buttSub";
            this.buttSub.Size = new System.Drawing.Size(75, 27);
            this.buttSub.TabIndex = 12;
            this.buttSub.Text = "Submit";
            this.buttSub.UseVisualStyleBackColor = false;
            this.buttSub.Click += new System.EventHandler(this.buttSub_Click);
            // 
            // frmStudentInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.HotPink;
            this.ClientSize = new System.Drawing.Size(588, 349);
            this.Controls.Add(this.buttSub);
            this.Controls.Add(this.LastNameList);
            this.Controls.Add(this.FirstNameList);
            this.Controls.Add(this.StudentIDList);
            this.Controls.Add(this.txtFName);
            this.Controls.Add(this.txtLName);
            this.Controls.Add(this.txtStudID);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.Name = "frmStudentInfo";
            this.Text = "Student Info";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtStudID;
        private System.Windows.Forms.TextBox txtLName;
        private System.Windows.Forms.TextBox txtFName;
        private System.Windows.Forms.ListBox StudentIDList;
        private System.Windows.Forms.ListBox FirstNameList;
        private System.Windows.Forms.ListBox LastNameList;
        private System.Windows.Forms.Button buttSub;
    }
}

