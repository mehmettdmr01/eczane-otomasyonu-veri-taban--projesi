using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PharmacyOtomation
{
    public partial class FormLogin : Form
    {
        // Hangi modda açıldığımızı tutacak değişken
        private string hedefRol;

        // Kurucu metoda (Constructor) parametre ekliyoruz: string role
        public FormLogin(string role)
        {
            InitializeComponent();
            hedefRol = role; // Gelen rolü değişkene at

            // Formun başlığını ve üzerindeki yazıyı dinamik değiştir
            // Form üzerinde "lblHeader" adında büyük bir Label olduğunu varsayıyorum.
            // Eğer yoksa formun Text'ini değiştiririz.

            if (hedefRol == "Doctor")
            {
                this.Text = "Doktor Giriş Paneli";
                // lblBaslik.Text = "DOKTOR GİRİŞİ"; // Formda başlık label'ı varsa
                // this.BackColor = Color.LightBlue; // İstersen rengi de değiştirebilirsin
            }
            else if (hedefRol == "Pharmacist")
            {
                this.Text = "Eczacı Giriş Paneli";
                // lblBaslik.Text = "ECZACI GİRİŞİ";
            }
            else if (hedefRol == "Admin")
            {
                this.Text = "Yönetici Giriş Paneli";
                // lblBaslik.Text = "YÖNETİCİ GİRİŞİ";
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = SqlHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_UserLogin", conn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // 1. Veritabanındaki rolü al
                        string dbRole = reader["Role"].ToString();
                        int userId = Convert.ToInt32(reader["UserID"]);

                        // 2. KONTROL: Kullanıcı doğru kapıdan mı girmeye çalışıyor?
                        // Eğer Doktor kapısından (hedefRol="Doctor") Eczacı (dbRole="Pharmacist") girmeye çalışırsa engelle.
                        if (dbRole != hedefRol)
                        {
                            MessageBox.Show($"Bu ekrandan sadece {hedefRol} girişi yapılabilir! Sizin yetkiniz: {dbRole}", "Yetkisiz Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // 3. Her şey doğruysa yönlendir
                        this.Hide();

                        if (dbRole == "Doctor")
                        {
                            FormDoctor frm = new FormDoctor(userId);
                            frm.Show();
                        }
                        else if (dbRole == "Pharmacist")
                        {
                            FormPharmacist frm = new FormPharmacist();
                            frm.Show();
                        }
                        else if (dbRole == "Admin")
                        {
                            FormAdmin frm = new FormAdmin();
                            frm.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı Adı veya Şifre Hatalı!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        // Form kapandığında (X'e basıldığında) uygulamayı tamamen kapatmak istersen:
        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            // İsteğe bağlı: Giriş ekranı kapanınca ana menüye (FormStart) dönmek istersen:
            // FormStart frm = new FormStart();
            // frm.Show();

            // Veya komple kapatmak için:
            Application.Exit();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // 1. Başlangıç ekranını yeniden oluştur ve göster
            FormStart frm = new FormStart();
            frm.Show();

            // 2. Bu giriş ekranını GİZLE (Hide). 
            // Eğer Close() kullanırsan, alttaki FormClosed olayı çalışır ve program komple kapanır.
            this.Hide();
        }
    }
}