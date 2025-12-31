namespace PharmacyOtomation
{
    partial class FormAdmin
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
            this.btnBack = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabAddUser = new System.Windows.Forms.TabPage();
            this.txtNewPassConfirm = new System.Windows.Forms.TextBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.chkPharmacist = new System.Windows.Forms.CheckBox();
            this.chkDoctor = new System.Windows.Forms.CheckBox();
            this.txtNewPass = new System.Windows.Forms.TextBox();
            this.txtNewUser = new System.Windows.Forms.TextBox();
            this.tabDeleteUser = new System.Windows.Forms.TabPage();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.txtDeleteUser = new System.Windows.Forms.TextBox();
            this.tabListUsers = new System.Windows.Forms.TabPage();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.tabListPrescriptions = new System.Windows.Forms.TabPage();
            this.dgvAllPrescriptions = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabAddUser.SuspendLayout();
            this.tabDeleteUser.SuspendLayout();
            this.tabListUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabListPrescriptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllPrescriptions)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(695, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabAddUser);
            this.tabControl1.Controls.Add(this.tabDeleteUser);
            this.tabControl1.Controls.Add(this.tabListUsers);
            this.tabControl1.Controls.Add(this.tabListPrescriptions);
            this.tabControl1.Location = new System.Drawing.Point(23, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(623, 393);
            this.tabControl1.TabIndex = 1;
            // 
            // tabAddUser
            // 
            this.tabAddUser.Controls.Add(this.label3);
            this.tabAddUser.Controls.Add(this.label2);
            this.tabAddUser.Controls.Add(this.label1);
            this.tabAddUser.Controls.Add(this.txtNewPassConfirm);
            this.tabAddUser.Controls.Add(this.btnAddUser);
            this.tabAddUser.Controls.Add(this.chkPharmacist);
            this.tabAddUser.Controls.Add(this.chkDoctor);
            this.tabAddUser.Controls.Add(this.txtNewPass);
            this.tabAddUser.Controls.Add(this.txtNewUser);
            this.tabAddUser.Location = new System.Drawing.Point(4, 25);
            this.tabAddUser.Name = "tabAddUser";
            this.tabAddUser.Padding = new System.Windows.Forms.Padding(3);
            this.tabAddUser.Size = new System.Drawing.Size(615, 364);
            this.tabAddUser.TabIndex = 0;
            this.tabAddUser.Text = "Add User";
            this.tabAddUser.UseVisualStyleBackColor = true;
            // 
            // txtNewPassConfirm
            // 
            this.txtNewPassConfirm.Location = new System.Drawing.Point(133, 134);
            this.txtNewPassConfirm.Name = "txtNewPassConfirm";
            this.txtNewPassConfirm.Size = new System.Drawing.Size(134, 22);
            this.txtNewPassConfirm.TabIndex = 5;
            // 
            // btnAddUser
            // 
            this.btnAddUser.Location = new System.Drawing.Point(88, 254);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(107, 40);
            this.btnAddUser.TabIndex = 4;
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // chkPharmacist
            // 
            this.chkPharmacist.AutoSize = true;
            this.chkPharmacist.Location = new System.Drawing.Point(192, 200);
            this.chkPharmacist.Name = "chkPharmacist";
            this.chkPharmacist.Size = new System.Drawing.Size(96, 20);
            this.chkPharmacist.TabIndex = 3;
            this.chkPharmacist.Text = "Pharmacist";
            this.chkPharmacist.UseVisualStyleBackColor = true;
            // 
            // chkDoctor
            // 
            this.chkDoctor.AutoSize = true;
            this.chkDoctor.Location = new System.Drawing.Point(47, 200);
            this.chkDoctor.Name = "chkDoctor";
            this.chkDoctor.Size = new System.Drawing.Size(69, 20);
            this.chkDoctor.TabIndex = 2;
            this.chkDoctor.Text = "Doctor";
            this.chkDoctor.UseVisualStyleBackColor = true;
            // 
            // txtNewPass
            // 
            this.txtNewPass.Location = new System.Drawing.Point(133, 89);
            this.txtNewPass.Name = "txtNewPass";
            this.txtNewPass.Size = new System.Drawing.Size(134, 22);
            this.txtNewPass.TabIndex = 1;
            // 
            // txtNewUser
            // 
            this.txtNewUser.Location = new System.Drawing.Point(133, 43);
            this.txtNewUser.Name = "txtNewUser";
            this.txtNewUser.Size = new System.Drawing.Size(100, 22);
            this.txtNewUser.TabIndex = 0;
            // 
            // tabDeleteUser
            // 
            this.tabDeleteUser.Controls.Add(this.label4);
            this.tabDeleteUser.Controls.Add(this.btnDeleteUser);
            this.tabDeleteUser.Controls.Add(this.txtDeleteUser);
            this.tabDeleteUser.Location = new System.Drawing.Point(4, 25);
            this.tabDeleteUser.Name = "tabDeleteUser";
            this.tabDeleteUser.Padding = new System.Windows.Forms.Padding(3);
            this.tabDeleteUser.Size = new System.Drawing.Size(615, 364);
            this.tabDeleteUser.TabIndex = 1;
            this.tabDeleteUser.Text = "DeleteUser";
            this.tabDeleteUser.UseVisualStyleBackColor = true;
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.Location = new System.Drawing.Point(24, 115);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteUser.TabIndex = 1;
            this.btnDeleteUser.Text = "Delete";
            this.btnDeleteUser.UseVisualStyleBackColor = true;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // txtDeleteUser
            // 
            this.txtDeleteUser.Location = new System.Drawing.Point(116, 62);
            this.txtDeleteUser.Name = "txtDeleteUser";
            this.txtDeleteUser.Size = new System.Drawing.Size(100, 22);
            this.txtDeleteUser.TabIndex = 0;
            this.txtDeleteUser.TextChanged += new System.EventHandler(this.txtDeleteUser_TextChanged);
            // 
            // tabListUsers
            // 
            this.tabListUsers.Controls.Add(this.dgvUsers);
            this.tabListUsers.Location = new System.Drawing.Point(4, 25);
            this.tabListUsers.Name = "tabListUsers";
            this.tabListUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tabListUsers.Size = new System.Drawing.Size(615, 364);
            this.tabListUsers.TabIndex = 2;
            this.tabListUsers.Text = "Users";
            this.tabListUsers.UseVisualStyleBackColor = true;
            // 
            // dgvUsers
            // 
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(18, 23);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 24;
            this.dgvUsers.Size = new System.Drawing.Size(562, 306);
            this.dgvUsers.TabIndex = 0;
            // 
            // tabListPrescriptions
            // 
            this.tabListPrescriptions.Controls.Add(this.dgvAllPrescriptions);
            this.tabListPrescriptions.Location = new System.Drawing.Point(4, 25);
            this.tabListPrescriptions.Name = "tabListPrescriptions";
            this.tabListPrescriptions.Padding = new System.Windows.Forms.Padding(3);
            this.tabListPrescriptions.Size = new System.Drawing.Size(615, 364);
            this.tabListPrescriptions.TabIndex = 3;
            this.tabListPrescriptions.Text = "Prescriptions";
            this.tabListPrescriptions.UseVisualStyleBackColor = true;
            // 
            // dgvAllPrescriptions
            // 
            this.dgvAllPrescriptions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllPrescriptions.Location = new System.Drawing.Point(19, 32);
            this.dgvAllPrescriptions.Name = "dgvAllPrescriptions";
            this.dgvAllPrescriptions.RowHeadersWidth = 51;
            this.dgvAllPrescriptions.RowTemplate.Height = 24;
            this.dgvAllPrescriptions.Size = new System.Drawing.Size(573, 308);
            this.dgvAllPrescriptions.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "New User";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "New Pass";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 137);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "New Pass Confirm";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 68);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 16);
            this.label4.TabIndex = 2;
            this.label4.Text = " User Name";
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnBack);
            this.Name = "FormAdmin";
            this.Text = "FormAdmin";
            this.Load += new System.EventHandler(this.FormAdmin_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabAddUser.ResumeLayout(false);
            this.tabAddUser.PerformLayout();
            this.tabDeleteUser.ResumeLayout(false);
            this.tabDeleteUser.PerformLayout();
            this.tabListUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabListPrescriptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllPrescriptions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabAddUser;
        private System.Windows.Forms.TabPage tabDeleteUser;
        private System.Windows.Forms.CheckBox chkPharmacist;
        private System.Windows.Forms.CheckBox chkDoctor;
        private System.Windows.Forms.TextBox txtNewPass;
        private System.Windows.Forms.TextBox txtNewUser;
        private System.Windows.Forms.TabPage tabListUsers;
        private System.Windows.Forms.TabPage tabListPrescriptions;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.TextBox txtDeleteUser;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridView dgvAllPrescriptions;
        private System.Windows.Forms.TextBox txtNewPassConfirm;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
    }
}