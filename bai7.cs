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
    public partial class bai7 : Form
    {
        public bai7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string thongtin = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(thongtin))
            {
                MessageBox.Show("Vui lòng nhập thông tin!");
                return;
            }

            string[] phan = thongtin.Split(',');
            if (phan.Length < 2)
            {                 MessageBox.Show("Vui lòng nhập đầy thông tin gồm tên và điểm!");
                return;
            }

            string ten = phan[0].Trim();
            textBox2.Clear();
            textBox2.AppendText($"Họ và tên: {ten}\r\n");

            double[] diem = new double[phan.Length - 1];
            for (int i = 1; i < phan.Length; i++)
            {
                if (!double.TryParse(phan[i].Trim(), out diem[i - 1]) || diem[i - 1] < 0 || diem[i - 1] > 10)
                {
                    MessageBox.Show($"Điểm không hợp lệ: {phan[i].Trim()}. Vui lòng nhập điểm từ 0 đến 10.");
                    return;
                }

            }
            for (int i = 0; i < diem.Length; i++)
            {
                textBox2.AppendText($"Điểm {i + 1}: {diem[i]}\r\n");
            }
            
            double diemtb = diem.Average();
            textBox2.AppendText($"Điểm trung bình: {diemtb:F2}\r\n");
            double diemmax = diem.Max();
            textBox2.AppendText($"Điểm cao nhất: {diemmax}\r\n");
            double diemmin = diem.Min();
            textBox2.AppendText($"Điểm thấp nhất: {diemmin}\r\n");
            int somondau = diem.Count(d => d >= 5);
            textBox2.AppendText($"Số môn đậu: {somondau}\r\n");
            int somonrot = diem.Count(d => d < 5);
            textBox2.AppendText($"Số môn rớt: {somonrot}\r\n");

            string xeploai =" ";
            if (diemtb >= 8 && diem.All(d => d >= 6.5))
                xeploai = "Giỏi";
            else if (diemtb >= 6.5 && diem.All(d => d >= 5))
                xeploai = "Khá";
            else if (diemtb >= 5 && diem.All(d => d >= 3.5))
                xeploai = "Trung bình";
            else if (diemtb >= 3.5 && diem.All(d => d >=2))
                xeploai = "Yếu";
            else
                xeploai = "Kém";

            textBox2.AppendText($"Xếp loại: {xeploai}\r\n");
        }
    }
}
