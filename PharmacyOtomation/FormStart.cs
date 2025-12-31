using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyOtomation
{
    public partial class FormStart : Form
    {
        public FormStart()
        {
            InitializeComponent();
        }

        // 1. DOKTOR GİRİŞİ BUTONU
        // (Tasarım ekranında Doktor butonuna çift tıkladığında açılan yere bu kodu yaz)
        private void btnDoctorLogin_Click(object sender, EventArgs e)
        {
            // Login ekranını "Doctor" modunda aç
            FormLogin frm = new FormLogin("Doctor");
            frm.Show();
            this.Hide(); // Bu karşılama ekranını gizle
        }

        // 2. ECZACI GİRİŞİ BUTONU
        // (Tasarım ekranında Eczacı butonuna çift tıkladığında açılan yere bu kodu yaz)
        private void btnPharmacistLogin_Click(object sender, EventArgs e)
        {
            // Login ekranını "Pharmacist" modunda aç
            FormLogin frm = new FormLogin("Pharmacist");
            frm.Show();
            this.Hide();
        }

        // 3. YÖNETİCİ (ADMIN) GİRİŞİ BUTONU
        // (Senin kodundaki button2 muhtemelen bunlardan biri olabilir, içine bunu yapıştır)
        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            // Login ekranını "Admin" modunda aç
            FormLogin frm = new FormLogin("Admin");
            frm.Show();
            this.Hide();
        }

        // (İsteğe Bağlı) Programı tamamen kapatmak için bir Çıkış butonu eklersen:
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        // Bu kodu, tasarım ekranındaki hatayı düzeltmek için ekliyoruz
        private void button2_Click(object sender, EventArgs e)
        {
            // Burası boş kalabilir, sorun değil.
        }
    }

}