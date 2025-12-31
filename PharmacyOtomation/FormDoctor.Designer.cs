namespace PharmacyOtomation
{
    partial class FormDoctor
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
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvPrescriptionList = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.lblBasketPatient = new System.Windows.Forms.Label();
            this.Prescribe = new System.Windows.Forms.TabPage();
            this.lblSelectedPatient = new System.Windows.Forms.Label();
            this.dgvMedicines = new System.Windows.Forms.DataGridView();
            this.colAdd = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnSearchMedicine = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSearchMedicine = new System.Windows.Forms.TextBox();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnSearchPatient = new System.Windows.Forms.Button();
            this.dgvPatients = new System.Windows.Forms.DataGridView();
            this.colSelect = new System.Windows.Forms.DataGridViewButtonColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearchPatient = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptionList)).BeginInit();
            this.Prescribe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Silver;
            this.btnBack.Location = new System.Drawing.Point(713, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvPrescriptionList);
            this.tabPage3.Controls.Add(this.button1);
            this.tabPage3.Controls.Add(this.lblBasketPatient);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(674, 397);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Prescription Medications";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvPrescriptionList
            // 
            this.dgvPrescriptionList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrescriptionList.Location = new System.Drawing.Point(22, 71);
            this.dgvPrescriptionList.Name = "dgvPrescriptionList";
            this.dgvPrescriptionList.RowHeadersWidth = 51;
            this.dgvPrescriptionList.RowTemplate.Height = 24;
            this.dgvPrescriptionList.Size = new System.Drawing.Size(629, 312);
            this.dgvPrescriptionList.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(433, 24);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(218, 24);
            this.button1.TabIndex = 1;
            this.button1.Text = "APPROVE THE PRESCRIPTION";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnCreatePrescription_Click);
            // 
            // lblBasketPatient
            // 
            this.lblBasketPatient.AutoSize = true;
            this.lblBasketPatient.Location = new System.Drawing.Point(34, 24);
            this.lblBasketPatient.Name = "lblBasketPatient";
            this.lblBasketPatient.Size = new System.Drawing.Size(221, 16);
            this.lblBasketPatient.TabIndex = 0;
            this.lblBasketPatient.Text = "No patients have been selected yet.";
            this.lblBasketPatient.Click += new System.EventHandler(this.label3_Click);
            // 
            // Prescribe
            // 
            this.Prescribe.Controls.Add(this.lblSelectedPatient);
            this.Prescribe.Controls.Add(this.dgvMedicines);
            this.Prescribe.Controls.Add(this.btnSearchMedicine);
            this.Prescribe.Controls.Add(this.label2);
            this.Prescribe.Controls.Add(this.txtSearchMedicine);
            this.Prescribe.Location = new System.Drawing.Point(4, 25);
            this.Prescribe.Name = "Prescribe";
            this.Prescribe.Padding = new System.Windows.Forms.Padding(3);
            this.Prescribe.Size = new System.Drawing.Size(674, 397);
            this.Prescribe.TabIndex = 1;
            this.Prescribe.Text = "Prescribe";
            this.Prescribe.UseVisualStyleBackColor = true;
            // 
            // lblSelectedPatient
            // 
            this.lblSelectedPatient.AutoSize = true;
            this.lblSelectedPatient.Location = new System.Drawing.Point(425, 20);
            this.lblSelectedPatient.Name = "lblSelectedPatient";
            this.lblSelectedPatient.Size = new System.Drawing.Size(0, 16);
            this.lblSelectedPatient.TabIndex = 4;
            // 
            // dgvMedicines
            // 
            this.dgvMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAdd});
            this.dgvMedicines.Location = new System.Drawing.Point(35, 58);
            this.dgvMedicines.Name = "dgvMedicines";
            this.dgvMedicines.RowHeadersWidth = 51;
            this.dgvMedicines.RowTemplate.Height = 24;
            this.dgvMedicines.Size = new System.Drawing.Size(625, 321);
            this.dgvMedicines.TabIndex = 3;
            this.dgvMedicines.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMedicines_CellContentClick);
            // 
            // colAdd
            // 
            this.colAdd.HeaderText = "Process";
            this.colAdd.MinimumWidth = 6;
            this.colAdd.Name = "colAdd";
            this.colAdd.Text = "ADD";
            this.colAdd.UseColumnTextForButtonValue = true;
            this.colAdd.Width = 125;
            // 
            // btnSearchMedicine
            // 
            this.btnSearchMedicine.Location = new System.Drawing.Point(332, 16);
            this.btnSearchMedicine.Name = "btnSearchMedicine";
            this.btnSearchMedicine.Size = new System.Drawing.Size(75, 23);
            this.btnSearchMedicine.TabIndex = 2;
            this.btnSearchMedicine.Text = "Search";
            this.btnSearchMedicine.UseVisualStyleBackColor = true;
            this.btnSearchMedicine.Click += new System.EventHandler(this.btnSearchMedicine_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mediciene Name";
            // 
            // txtSearchMedicine
            // 
            this.txtSearchMedicine.Location = new System.Drawing.Point(148, 17);
            this.txtSearchMedicine.Name = "txtSearchMedicine";
            this.txtSearchMedicine.Size = new System.Drawing.Size(178, 22);
            this.txtSearchMedicine.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnSearchPatient);
            this.tabPage1.Controls.Add(this.dgvPatients);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.txtSearchPatient);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(674, 397);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Patients";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnSearchPatient
            // 
            this.btnSearchPatient.Location = new System.Drawing.Point(256, 28);
            this.btnSearchPatient.Name = "btnSearchPatient";
            this.btnSearchPatient.Size = new System.Drawing.Size(83, 30);
            this.btnSearchPatient.TabIndex = 3;
            this.btnSearchPatient.Text = "Search";
            this.btnSearchPatient.UseVisualStyleBackColor = true;
            this.btnSearchPatient.Click += new System.EventHandler(this.btnSearchPatient_Click);
            // 
            // dgvPatients
            // 
            this.dgvPatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSelect});
            this.dgvPatients.Location = new System.Drawing.Point(13, 70);
            this.dgvPatients.Name = "dgvPatients";
            this.dgvPatients.ReadOnly = true;
            this.dgvPatients.RowHeadersWidth = 51;
            this.dgvPatients.RowTemplate.Height = 24;
            this.dgvPatients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatients.Size = new System.Drawing.Size(645, 313);
            this.dgvPatients.TabIndex = 2;
            this.dgvPatients.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatients_CellContentClick);
            // 
            // colSelect
            // 
            this.colSelect.HeaderText = "Process";
            this.colSelect.MinimumWidth = 6;
            this.colSelect.Name = "colSelect";
            this.colSelect.ReadOnly = true;
            this.colSelect.Text = "SELECT";
            this.colSelect.UseColumnTextForButtonValue = true;
            this.colSelect.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Patient ID";
            // 
            // txtSearchPatient
            // 
            this.txtSearchPatient.Location = new System.Drawing.Point(82, 32);
            this.txtSearchPatient.Name = "txtSearchPatient";
            this.txtSearchPatient.Size = new System.Drawing.Size(150, 22);
            this.txtSearchPatient.TabIndex = 0;
            this.txtSearchPatient.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.Prescribe);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(682, 426);
            this.tabControl1.TabIndex = 11;
            // 
            // FormDoctor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnBack);
            this.Name = "FormDoctor";
            this.Text = "FormDoctor";
            this.Load += new System.EventHandler(this.FormDoctor_Load);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptionList)).EndInit();
            this.Prescribe.ResumeLayout(false);
            this.Prescribe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvPrescriptionList;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblBasketPatient;
        private System.Windows.Forms.TabPage Prescribe;
        private System.Windows.Forms.Label lblSelectedPatient;
        private System.Windows.Forms.DataGridView dgvMedicines;
        private System.Windows.Forms.DataGridViewButtonColumn colAdd;
        private System.Windows.Forms.Button btnSearchMedicine;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSearchMedicine;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btnSearchPatient;
        private System.Windows.Forms.DataGridView dgvPatients;
        private System.Windows.Forms.DataGridViewButtonColumn colSelect;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearchPatient;
        private System.Windows.Forms.TabControl tabControl1;
    }
}