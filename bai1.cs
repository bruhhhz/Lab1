namespace PHATDAT_23520258
{
    public partial class bai1 : Form
    {
        public bai1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            int num1, num2;
            long sum = 0;
            if (int.TryParse(guna2TextBox1.Text.Trim(), out num1) && int.TryParse(guna2TextBox2.Text.Trim(), out num2))
            {
                sum = num1 + num2;
            }
            else
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ.");
                return; 
            }
            
            guna2TextBox3.Text = sum.ToString();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
    
}
