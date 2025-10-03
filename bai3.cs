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
    public partial class bai3 : Form
    {
        public bai3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bai3_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int so;
            if (int.TryParse(textBox1.Text.Trim(), out so))
            {
                if (so >= 0 && so <= 9)
                {
                    string[] docSo = { "không", "một", "hai", "ba", "bốn",
                               "năm", "sáu", "bảy", "tám", "chín" };

                    textBox2.Text = docSo[so];
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập số nguyên từ 0 đến 9.");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ.");
                return;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
