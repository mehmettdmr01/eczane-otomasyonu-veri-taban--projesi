using System;
using System.Data;
using System.Data.SqlClient; // SQL Connection
using System.Drawing; // Colors
using System.Windows.Forms;

namespace PharmacyOtomation
{
    public partial class FormDoctor : Form
    {
        // --- VARIABLES ---
        private int currentDoctorID;
        private int selectedPatientID = 0;
        private string selectedPatientName = "";

        // Basket (Medicines to be added are stored here)
        private DataTable dtPrescriptionBasket;

        // Constructor
        public FormDoctor(int id)
        {
            InitializeComponent();
            currentDoctorID = id;
        }

        // --- ON FORM LOAD ---
        private void FormDoctor_Load(object sender, EventArgs e)
        {
            // 1. Prepare Basket Table
            dtPrescriptionBasket = new DataTable();
            dtPrescriptionBasket.Columns.Add("MedicineID", typeof(int));
            dtPrescriptionBasket.Columns.Add("Barkod", typeof(string));
            dtPrescriptionBasket.Columns.Add("UrunAdi", typeof(string));
            dtPrescriptionBasket.Columns.Add("EtkinMadde", typeof(string));
            dtPrescriptionBasket.Columns.Add("KullanimYasi", typeof(int));
            dtPrescriptionBasket.Columns.Add("Adet", typeof(int));

            // 2. Bind to Grid
            if (dgvPrescriptionList != null)
                dgvPrescriptionList.DataSource = dtPrescriptionBasket;

            // 3. Load Patients
            LoadPatients("");

            this.Text = "DOCTOR PANEL - (Dr. ID: " + currentDoctorID + ")";
        }

        // =================================================================
        // SECTION 1: PATIENT OPERATIONS
        // =================================================================
        private void LoadPatients(string searchTerm)
        {
            using (SqlConnection conn = SqlHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_SearchPatients", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TC", searchTerm);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPatients.DataSource = dt;

                    // Hide ID column
                    if (dgvPatients.Columns.Contains("PatientID"))
                        dgvPatients.Columns["PatientID"].Visible = false;
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void btnSearchPatient_Click(object sender, EventArgs e)
        {
            LoadPatients(txtSearchPatient.Text.Trim());
        }

        private void dgvPatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Button name must be colSelect in Design
            if (dgvPatients.Columns[e.ColumnIndex].Name == "colSelect")
            {
                DataRowView row = dgvPatients.Rows[e.RowIndex].DataBoundItem as DataRowView;
                if (row != null)
                {
                    selectedPatientID = Convert.ToInt32(row["PatientID"]);
                    selectedPatientName = row["Ad Soyad"].ToString();
                    string tc = row["TC"].ToString();

                    MessageBox.Show($"Patient Selected: {selectedPatientName}", "Selection Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Update Labels
                    if (lblSelectedPatient != null) lblSelectedPatient.Text = $"PATIENT: {selectedPatientName} (ID: {tc})";
                    if (lblBasketPatient != null) lblBasketPatient.Text = $"PATIENT: {selectedPatientName}";

                    // Switch to 2nd Tab
                    tabControl1.SelectedIndex = 1;
                }
            }
        }

        // =================================================================
        // SECTION 2: MEDICINE OPERATIONS
        // =================================================================
        private void btnSearchMedicine_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = SqlHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_SearchMedicines", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SearchTerm", txtSearchMedicine.Text.Trim());
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMedicines.DataSource = dt;
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void dgvMedicines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Button name must be colAdd
            if (e.RowIndex >= 0 && dgvMedicines.Columns[e.ColumnIndex].Name == "colAdd")
            {
                DataRowView row = dgvMedicines.Rows[e.RowIndex].DataBoundItem as DataRowView;
                if (row != null)
                {
                    string ad = row["UrunAdi"].ToString();
                    // Check stock safely
                    int mevcutStok = row["Stok"] != DBNull.Value ? Convert.ToInt32(row["Stok"]) : 0;

                    int istenenAdet = AdetSor(ad); // Ask Quantity Window

                    if (istenenAdet > 0)
                    {
                        if (istenenAdet > mevcutStok)
                        {
                            MessageBox.Show($"Insufficient Stock! Available: {mevcutStok}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Add to basket
                        dtPrescriptionBasket.Rows.Add(
                            row["Id"], row["Barkod"], ad, row["EtkinMadde"], row["KullanimYasi"], istenenAdet
                        );
                    }
                }
            }
        }

        // =================================================================
        // SECTION 3: CREATE PRESCRIPTION (WITH 30-DAY RULE)
        // =================================================================

        // LINK THIS METHOD TO THE BUTTON IN DESIGN VIEW!
        private void btnCreatePrescription_Click(object sender, EventArgs e)
        {
            // --- VALIDATION 1: BASICS ---
            if (selectedPatientID == 0)
            {
                MessageBox.Show("Please select a PATIENT first!", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabControl1.SelectedIndex = 0;
                return;
            }
            if (dtPrescriptionBasket == null || dtPrescriptionBasket.Rows.Count == 0)
            {
                MessageBox.Show("Please add MEDICINES to the list!", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- VALIDATION 2: 30-DAY RULE CHECK ---
            using (SqlConnection checkConn = SqlHelper.GetConnection())
            {
                try
                {
                    checkConn.Open();
                    foreach (DataRow row in dtPrescriptionBasket.Rows)
                    {
                        int medicineID = Convert.ToInt32(row["MedicineID"]);
                        string medicineName = row["UrunAdi"].ToString();

                        // SQL Query: Check if this patient took this medicine in the last 30 days
                        string checkSql = @"
                            SELECT COUNT(*) 
                            FROM Prescriptions p
                            JOIN PrescriptionDetails pd ON p.PrescriptionID = pd.PrescriptionID
                            WHERE p.PatientID = @PatID
                              AND pd.MedicineID = @MedID
                              AND p.DateCreated >= DATEADD(DAY, -30, GETDATE())";

                        SqlCommand cmdCheck = new SqlCommand(checkSql, checkConn);
                        cmdCheck.Parameters.AddWithValue("@PatID", selectedPatientID);
                        cmdCheck.Parameters.AddWithValue("@MedID", medicineID);

                        int count = (int)cmdCheck.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show($"WARNING: You cannot prescribe '{medicineName}'!\n\n" +
                                            "Reason: This medicine was already prescribed to the patient within the last 30 days.\n" +
                                            "Please remove this medicine from the list.",
                                            "Rule Violation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return; // Stop the process
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Validation Error: " + ex.Message);
                    return;
                }
            }

            // --- PROCESS: SAVE TO DATABASE ---
            using (SqlConnection conn = SqlHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();

                try
                {
                    string barkod = DateTime.Now.ToString("yyMMddHHmmss");

                    // 1. Add Header
                    string sqlHead = @"INSERT INTO Prescriptions (DoctorID, PatientID, PrescriptionBarcode, DateCreated, Status) 
                                     VALUES (@DocID, @PatID, @Bar, GETDATE(), 0); 
                                     SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdHead = new SqlCommand(sqlHead, conn, trans);
                    cmdHead.Parameters.AddWithValue("@DocID", currentDoctorID);
                    cmdHead.Parameters.AddWithValue("@PatID", selectedPatientID);
                    cmdHead.Parameters.AddWithValue("@Bar", barkod);

                    int newID = Convert.ToInt32(cmdHead.ExecuteScalar());

                    // 2. Add Medicines
                    foreach (DataRow r in dtPrescriptionBasket.Rows)
                    {
                        string sqlDet = "INSERT INTO PrescriptionDetails (PrescriptionID, MedicineID, Quantity) VALUES (@PID, @MID, @Qty)";
                        SqlCommand cmdDet = new SqlCommand(sqlDet, conn, trans);
                        cmdDet.Parameters.AddWithValue("@PID", newID);
                        cmdDet.Parameters.AddWithValue("@MID", r["MedicineID"]);
                        cmdDet.Parameters.AddWithValue("@Qty", r["Adet"]);
                        cmdDet.ExecuteNonQuery();
                    }

                    trans.Commit(); // Commit Transaction

                    MessageBox.Show($"PRESCRIPTION CREATED!\nBarcode: {barkod}\n\nThe pharmacist can process using this barcode.",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clean up
                    dtPrescriptionBasket.Clear();
                    selectedPatientID = 0;
                    if (lblSelectedPatient != null) lblSelectedPatient.Text = "No Patient Selected Yet";
                    if (lblBasketPatient != null) lblBasketPatient.Text = "No Patient Selected Yet";
                    tabControl1.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    trans.Rollback(); // Undo changes if error occurs
                    MessageBox.Show("REGISTRATION ERROR!\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- HELPER METHODS ---
        private int AdetSor(string ilacAdi)
        {
            Form p = new Form() { Width = 350, Height = 150, Text = "Quantity", StartPosition = FormStartPosition.CenterScreen };
            Label l = new Label() { Left = 20, Top = 20, Text = "How many " + ilacAdi + "?", Width = 300 };
            NumericUpDown n = new NumericUpDown() { Left = 20, Top = 50, Minimum = 1, Value = 1 };
            Button b = new Button() { Text = "OK", Left = 150, Top = 48, DialogResult = DialogResult.OK };
            p.Controls.Add(l); p.Controls.Add(n); p.Controls.Add(b); p.AcceptButton = b;
            return p.ShowDialog() == DialogResult.OK ? (int)n.Value : 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormStart().Show();
            this.Hide();
        }

        // Empty events (Do not delete to avoid errors in Designer)
        private void txtNationalID_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void dgvPatients_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtQueryBarcode_TextChanged(object sender, EventArgs e) { }
    }
}