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
    public partial class bai8 : Form
    {
        public bai8()
        {
            InitializeComponent();
        }
        Random Rd = new Random();
        private void button1_Click(object sender, EventArgs e)
        {
            string mon = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(mon))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn!");
                return;
            }

            listBox1.Items.Add(mon);
            textBox1.Clear();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Danh sách món ăn trống!");
                return;
            }

            int random = Rd.Next(0, listBox1.Items.Count);
            string monan = listBox1.Items[random].ToString();
            textBox2.Text = monan;


        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn món ăn để xóa!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
