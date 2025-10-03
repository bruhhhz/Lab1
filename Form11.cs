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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bai1 bai1 = new bai1();
            bai1.ShowDialog();
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bai2 bai2 = new bai2();
            bai2.ShowDialog();
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bai3 bai3 = new bai3();
            bai3.ShowDialog();
            this.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            bai5 bai5 = new bai5();
            bai5.ShowDialog();
            this.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            bai6 bai6 = new bai6();
            bai6.ShowDialog();
            this.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            bai7 bai7 = new bai7();
            bai7.ShowDialog();
            this.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            bai8 bai8 = new bai8();
            bai8.ShowDialog();
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            bai4 bai4 = new bai4();
            bai4.ShowDialog();
            this.Show();
        }
    }
}
