using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PHATDAT_23520258
{
    public partial class bai5 : Form
    {
        public bai5()
        {
            InitializeComponent();

            comboBox1.Items.Add("Bảng cửu chương");
            comboBox1.Items.Add("Tính toán giá trị");
            comboBox1.SelectedIndex = 0;
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void bai5_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1, num2;
            if (!int.TryParse(textBox1.Text.Trim(), out num1) || !int.TryParse(textBox2.Text.Trim(), out num2))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ.");
                return;
            }
            textBox3.Clear();


            if (comboBox1.SelectedItem?.ToString() == "Bảng cửu chương")
            {

                int n = num2 - num1;
                textBox3.AppendText($"Bảng cửu chương của {n}\r\n");
                for (int i = 1; i <= 10; i++)
                {
                    textBox3.AppendText($"{n} x {i} = {n * i}\r\n");
                }
            }
            else if (comboBox1.SelectedItem?.ToString() == "Tính toán giá trị")
            {
                int hieu = num1 - num2;

                string giaithua;
                if (hieu >= 0)
                {
                    BigInteger giaiThua = 1;
                    for (int i = 1; i <= hieu; i++)
                        giaiThua *= i;
                    giaithua = giaiThua.ToString();
                }
                else
                {
                    giaithua = "không xác định (số âm)";
                }

                double tong = 0;
                if (num2 > 0)
                {
                    for (int i = 1; i <= num2; i++)
                    {
                        tong += Math.Pow(num1, i);
                    }
                }
                else if (num2 < 0)
                {
                    for (int i = -1; i >= num2; i--)
                    {
                        tong += Math.Pow(num1, i); 
                    }
                }

                textBox3.AppendText($"(A - B)! = {giaithua}\r\n");
                textBox3.AppendText($"Tổng S = {tong}\r\n");
            }

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

        }
    }
}
