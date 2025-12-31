using System;
using System.Data;
using System.Data.SqlClient; // SQL Connection library
using System.Windows.Forms;

namespace PharmacyOtomation
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        // --- ON FORM LOAD ---
        private void FormAdmin_Load(object sender, EventArgs e)
        {
            LoadUsers();          // List Users
            LoadPrescriptions();  // List All Prescriptions
        }

        // =============================================================
        // SECTION 1: LISTING OPERATIONS (READ)
        // =============================================================

        // Fetch Users from Database
        private void LoadUsers()
        {
            using (SqlConnection conn = SqlHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("sp_GetAllUsers", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dgvUsers != null)
                    {
                        dgvUsers.DataSource = dt;

                        // Hide the password column for security
                        if (dgvUsers.Columns.Contains("Password"))
                        {
                            dgvUsers.Columns["Password"].Visible = false;
                        }

                        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading user list:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Fetch All Prescriptions from Database
        private void LoadPrescriptions()
        {
            using (SqlConnection conn = SqlHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("sp_GetAllPrescriptionsForAdmin", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dgvAllPrescriptions != null)
                    {
                        dgvAllPrescriptions.DataSource = dt;
                        dgvAllPrescriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading prescription list:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =============================================================
        // SECTION 2: ADD USER (CREATE)
        // =============================================================

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            // 1. Empty Field Check
            if (string.IsNullOrWhiteSpace(txtNewUser.Text) || string.IsNullOrWhiteSpace(txtNewPass.Text))
            {
                MessageBox.Show("Username and password fields cannot be empty.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Password Mismatch Check
            if (txtNewPass.Text != txtNewPassConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.", "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Role Selection Check
            string role = "";
            if (chkDoctor.Checked) role = "Doctor";
            else if (chkPharmacist.Checked) role = "Pharmacist";
            else
            {
                MessageBox.Show("Please select a role (Doctor or Pharmacist) for the user.", "Role Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Database Insert
            using (SqlConnection conn = SqlHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_RegisterUser", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", txtNewUser.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtNewPass.Text.Trim());
                    cmd.Parameters.AddWithValue("@Role", role);

                    int result = Convert.ToInt32(cmd.ExecuteScalar());

                    if (result == 1)
                    {
                        MessageBox.Show("New user successfully added to the system.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Clear fields
                        txtNewUser.Clear(); txtNewPass.Clear(); txtNewPassConfirm.Clear();
                        chkDoctor.Checked = false; chkPharmacist.Checked = false;

                        // Refresh list
                        LoadUsers();
                    }
                    else
                    {
                        MessageBox.Show("This username is already registered in the system. Please try a different name.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while adding the user:\n" + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Checkbox Logic (Only one can be selected)
        private void chkDoctor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDoctor.Checked) chkPharmacist.Checked = false;
        }

        private void chkPharmacist_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPharmacist.Checked) chkDoctor.Checked = false;
        }

        // =============================================================
        // SECTION 3: DELETE USER (DELETE)
        // =============================================================

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDeleteUser.Text))
            {
                MessageBox.Show("Please enter the username to delete.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Security: Admin cannot delete themselves
            if (txtDeleteUser.Text.ToLower() == "admin")
            {
                MessageBox.Show("The 'Admin' user cannot be deleted!", "Action Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // Confirmation Dialog
            DialogResult response = MessageBox.Show($"Are you sure you want to delete the user '{txtDeleteUser.Text}'?\n(This action cannot be undone)",
                                                 "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (response == DialogResult.Yes)
            {
                using (SqlConnection conn = SqlHelper.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("sp_DeleteUser", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Username", txtDeleteUser.Text.Trim());

                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows > 0)
                        {
                            MessageBox.Show("User successfully deleted.", "Operation Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtDeleteUser.Clear();
                            LoadUsers(); // Refresh list
                        }
                        else
                        {
                            MessageBox.Show("The specified user was not found in the system.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred during the deletion process:\n" + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // =============================================================
        // OTHER: BACK BUTTON AND NAVIGATION
        // =============================================================

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormStart frm = new FormStart();
            frm.Show();
            this.Close();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsers();
            LoadPrescriptions();
        }

        // Empty events to prevent designer errors
        private void txtDeleteUser_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}