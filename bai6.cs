using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PHATDAT_23520258
{
    public partial class bai6 : Form
    {
        public bai6()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bai6_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int ngay, thang, nam;
            if (!int.TryParse(textBox1.Text.Trim(), out ngay) || !int.TryParse(textBox2.Text.Trim(), out thang) || !int.TryParse(textBox3.Text.Trim(), out nam))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ!");
                return;
            }

            bool namNhuan = DateTime.IsLeapYear(nam);

            int[] soNgayTrongThang = { 31, namNhuan ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            if (thang < 1 || thang > 12)
            {
                MessageBox.Show("Tháng không hợp lệ!");
                return;
            }
            if (ngay < 1 || ngay > soNgayTrongThang[thang - 1])
            {
                MessageBox.Show("Ngày không hợp lệ!");
                return;
            }

            string cung = "";
            switch (thang)
            {
                case 1: cung = (ngay <= 19) ? "Ma Kết" : "Bảo Bình"; break;
                case 2: cung = (ngay <= 18) ? "Bảo Bình" : "Song Ngư"; break;
                case 3: cung = (ngay <= 20) ? "Song Ngư" : "Bạch Dương"; break;
                case 4: cung = (ngay <= 20) ? "Bạch Dương" : "Kim Ngưu"; break;
                case 5: cung = (ngay <= 21) ? "Kim Ngưu" : "Song Tử"; break;
                case 6: cung = (ngay <= 21) ? "Song Tử" : "Cự Giải"; break;
                case 7: cung = (ngay <= 22) ? "Cự Giải" : "Sư Tử"; break;
                case 8: cung = (ngay <= 22) ? "Sư Tử" : "Xử Nữ"; break;
                case 9: cung = (ngay <= 23) ? "Xử Nữ" : "Thiên Bình"; break;
                case 10: cung = (ngay <= 23) ? "Thiên Bình" : "Thần Nông"; break;
                case 11: cung = (ngay <= 22) ? "Thần Nông" : "Nhân Mã"; break;
                case 12: cung = (ngay <= 21) ? "Nhân Mã" : "Ma Kết"; break;
            }

            textBox4.Text = "Cung hoàng đạo: " + cung;


        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
