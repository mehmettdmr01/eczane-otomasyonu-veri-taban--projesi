using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PharmacyOtomation
{
    public partial class FormPharmacist : Form
    {
        // We keep the prescription barcode in memory for the sales process
        private string currentBarcode = "";

        public FormPharmacist()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------
        // BUTTON 1: SEARCH BY NATIONAL ID (TC)
        // ---------------------------------------------------------
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // If the textbox name is different in your design (e.g. textBox1), change it here
            if (string.IsNullOrWhiteSpace(txtSearchBarcode.Text))
            {
                MessageBox.Show("Please enter the Patient National ID.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = SqlHelper.GetConnection())
            {
                try
                {
                    conn.Open();

                    // Calling the stored procedure
                    SqlCommand cmd = new SqlCommand("sp_GetPrescriptionByTC", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TC", txtSearchBarcode.Text.Trim());

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Special error check (If error code comes from SQL)
                    if (dt.Columns.Contains("HataKodu"))
                    {
                        MessageBox.Show("Database Error: 'Prescriptions' table not found in SQL.\nPlease check database tables.", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Fill the Grid
                    dgvDetails.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        // 1. Store barcode in memory
                        currentBarcode = dt.Rows[0]["PrescriptionBarcode"].ToString();

                        // 2. Show patient name
                        string hastaAdi = dt.Rows[0]["Hasta Adı"].ToString();
                        MessageBox.Show($"PRESCRIPTION FOUND!\nPatient: {hastaAdi}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 3. Enable the sale button
                        btnCompleteSale.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("No 'Unsold' prescription found for this National ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        currentBarcode = "";
                        btnCompleteSale.Enabled = false;
                        dgvDetails.DataSource = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("System Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---------------------------------------------------------
        // BUTTON 2: COMPLETE SALE AND DECREASE STOCK
        // ---------------------------------------------------------
        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentBarcode))
            {
                MessageBox.Show("Please search by National ID first.", "Action Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = SqlHelper.GetConnection())
            {
                try
                {
                    conn.Open();

                    // Call sale procedure (Stock update happens here in SQL)
                    SqlCommand cmd = new SqlCommand("sp_CompleteSale", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PrescriptionBarcode", currentBarcode);

                    cmd.ExecuteNonQuery();

                    // --- SUCCESS MESSAGE ---
                    MessageBox.Show("Sale completed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // --- CLEAN UP ---
                    dgvDetails.DataSource = null;     // Clear list
                    txtSearchBarcode.Clear();         // Clear text box
                    currentBarcode = "";              // Reset barcode
                    btnCompleteSale.Enabled = false;  // Disable button
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Sale Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormStart frm = new FormStart(); // Your start form
            frm.Show();
            this.Close();
        }

        // Empty events (Do not delete to avoid designer errors)
        private void dgvDetails_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtSearchBarcode_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}