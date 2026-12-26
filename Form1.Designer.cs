namespace BankAssignment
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
            this.label1 = new System.Windows.Forms.Label();
            this.GBInfo = new System.Windows.Forms.GroupBox();
            this.btnCount = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtDataCreated = new System.Windows.Forms.TextBox();
            this.txtAccountName = new System.Windows.Forms.TextBox();
            this.txtDeposit = new System.Windows.Forms.TextBox();
            this.txtAccountID = new System.Windows.Forms.TextBox();
            this.lblDataCreated = new System.Windows.Forms.Label();
            this.lblAccountName = new System.Windows.Forms.Label();
            this.lblDeposit = new System.Windows.Forms.Label();
            this.lblAccountID = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.GBCount = new System.Windows.Forms.GroupBox();
            this.lblDisplayCount = new System.Windows.Forms.Label();
            this.lblSecondCount = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.GBInfo.SuspendLayout();
            this.GBCount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DodgerBlue;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1281, 80);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bank Account Managment System";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // GBInfo
            // 
            this.GBInfo.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.GBInfo.Controls.Add(this.btnCount);
            this.GBInfo.Controls.Add(this.btnClear);
            this.GBInfo.Controls.Add(this.btnDelete);
            this.GBInfo.Controls.Add(this.btnUpdate);
            this.GBInfo.Controls.Add(this.btnSave);
            this.GBInfo.Controls.Add(this.txtDataCreated);
            this.GBInfo.Controls.Add(this.txtAccountName);
            this.GBInfo.Controls.Add(this.txtDeposit);
            this.GBInfo.Controls.Add(this.txtAccountID);
            this.GBInfo.Controls.Add(this.lblDataCreated);
            this.GBInfo.Controls.Add(this.lblAccountName);
            this.GBInfo.Controls.Add(this.lblDeposit);
            this.GBInfo.Controls.Add(this.lblAccountID);
            this.GBInfo.Controls.Add(this.lblHeader);
            this.GBInfo.Location = new System.Drawing.Point(9, 155);
            this.GBInfo.Name = "GBInfo";
            this.GBInfo.Size = new System.Drawing.Size(1272, 305);
            this.GBInfo.TabIndex = 2;
            this.GBInfo.TabStop = false;
            // 
            // btnCount
            // 
            this.btnCount.BackColor = System.Drawing.Color.OrangeRed;
            this.btnCount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCount.ForeColor = System.Drawing.Color.White;
            this.btnCount.Location = new System.Drawing.Point(1027, 214);
            this.btnCount.Name = "btnCount";
            this.btnCount.Size = new System.Drawing.Size(171, 60);
            this.btnCount.TabIndex = 14;
            this.btnCount.Text = "Total Count";
            this.btnCount.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.BlueViolet;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(794, 214);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(171, 60);
            this.btnClear.TabIndex = 13;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(535, 214);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(171, 60);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.DarkOrange;
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(285, 214);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(171, 60);
            this.btnUpdate.TabIndex = 11;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(33, 214);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(171, 60);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtDataCreated
            // 
            this.txtDataCreated.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDataCreated.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtDataCreated.Location = new System.Drawing.Point(945, 135);
            this.txtDataCreated.Name = "txtDataCreated";
            this.txtDataCreated.Size = new System.Drawing.Size(240, 34);
            this.txtDataCreated.TabIndex = 10;
            // 
            // txtAccountName
            // 
            this.txtAccountName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountName.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtAccountName.Location = new System.Drawing.Point(945, 76);
            this.txtAccountName.Name = "txtAccountName";
            this.txtAccountName.Size = new System.Drawing.Size(240, 34);
            this.txtAccountName.TabIndex = 9;
            // 
            // txtDeposit
            // 
            this.txtDeposit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDeposit.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtDeposit.Location = new System.Drawing.Point(163, 132);
            this.txtDeposit.Name = "txtDeposit";
            this.txtDeposit.Size = new System.Drawing.Size(240, 34);
            this.txtDeposit.TabIndex = 8;
            // 
            // txtAccountID
            // 
            this.txtAccountID.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAccountID.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtAccountID.Location = new System.Drawing.Point(163, 75);
            this.txtAccountID.Name = "txtAccountID";
            this.txtAccountID.Size = new System.Drawing.Size(240, 34);
            this.txtAccountID.TabIndex = 7;
            // 
            // lblDataCreated
            // 
            this.lblDataCreated.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataCreated.Location = new System.Drawing.Point(779, 138);
            this.lblDataCreated.Name = "lblDataCreated";
            this.lblDataCreated.Size = new System.Drawing.Size(186, 33);
            this.lblDataCreated.TabIndex = 6;
            this.lblDataCreated.Text = "Data Created:";
            // 
            // lblAccountName
            // 
            this.lblAccountName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccountName.Location = new System.Drawing.Point(779, 75);
            this.lblAccountName.Name = "lblAccountName";
            this.lblAccountName.Size = new System.Drawing.Size(160, 41);
            this.lblAccountName.TabIndex = 5;
            this.lblAccountName.Text = "Account Name:";
            // 
            // lblDeposit
            // 
            this.lblDeposit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeposit.Location = new System.Drawing.Point(41, 135);
            this.lblDeposit.Name = "lblDeposit";
            this.lblDeposit.Size = new System.Drawing.Size(124, 33);
            this.lblDeposit.TabIndex = 4;
            this.lblDeposit.Text = "Deposit:";
            // 
            // lblAccountID
            // 
            this.lblAccountID.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccountID.Location = new System.Drawing.Point(41, 76);
            this.lblAccountID.Name = "lblAccountID";
            this.lblAccountID.Size = new System.Drawing.Size(134, 33);
            this.lblAccountID.TabIndex = 3;
            this.lblAccountID.Text = "Account ID:";
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.lblHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.SystemColors.Control;
            this.lblHeader.Location = new System.Drawing.Point(45, -9);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(220, 41);
            this.lblHeader.TabIndex = 3;
            this.lblHeader.Text = "Account Information";
            // 
            // GBCount
            // 
            this.GBCount.BackColor = System.Drawing.Color.DarkGray;
            this.GBCount.Controls.Add(this.lblDisplayCount);
            this.GBCount.Controls.Add(this.lblSecondCount);
            this.GBCount.Location = new System.Drawing.Point(954, 466);
            this.GBCount.Name = "GBCount";
            this.GBCount.Size = new System.Drawing.Size(321, 56);
            this.GBCount.TabIndex = 3;
            this.GBCount.TabStop = false;
            // 
            // lblDisplayCount
            // 
            this.lblDisplayCount.BackColor = System.Drawing.Color.DarkOrange;
            this.lblDisplayCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDisplayCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplayCount.Location = new System.Drawing.Point(170, 8);
            this.lblDisplayCount.Name = "lblDisplayCount";
            this.lblDisplayCount.Size = new System.Drawing.Size(123, 42);
            this.lblDisplayCount.TabIndex = 1;
            this.lblDisplayCount.Text = "0";
            this.lblDisplayCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSecondCount
            // 
            this.lblSecondCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSecondCount.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.lblSecondCount.Location = new System.Drawing.Point(6, 8);
            this.lblSecondCount.Name = "lblSecondCount";
            this.lblSecondCount.Size = new System.Drawing.Size(186, 45);
            this.lblSecondCount.TabIndex = 0;
            this.lblSecondCount.Text = "Total Count:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(9, 556);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1272, 273);
            this.dataGridView1.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1611, 830);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.GBCount);
            this.Controls.Add(this.GBInfo);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "Form1";
            this.Text = "Bank Account Managment System";
            this.GBInfo.ResumeLayout(false);
            this.GBInfo.PerformLayout();
            this.GBCount.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox GBInfo;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.TextBox txtDataCreated;
        private System.Windows.Forms.TextBox txtAccountName;
        private System.Windows.Forms.TextBox txtDeposit;
        private System.Windows.Forms.TextBox txtAccountID;
        private System.Windows.Forms.Label lblDataCreated;
        private System.Windows.Forms.Label lblAccountName;
        private System.Windows.Forms.Label lblDeposit;
        private System.Windows.Forms.Label lblAccountID;
        private System.Windows.Forms.Button btnCount;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox GBCount;
        private System.Windows.Forms.Label lblDisplayCount;
        private System.Windows.Forms.Label lblSecondCount;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

