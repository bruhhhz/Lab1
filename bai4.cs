using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PHATDAT_23520258
{
    public partial class bai4 : Form
    {
        public bai4()
        {
            InitializeComponent();
            khoitaodulieu();

            comboBox1.SelectedIndexChanged += (s, e) => capnhatGhe();
            comboBox2.SelectedIndexChanged += (s, e) => capnhatGhe();

            checkedListBox1.ItemCheck += checkedListBox1_ItemCheck;
        }

        class phim
        {
            public string ten { get; set; }
            public double gia { get; set; }
            public List<int> phongchieu { get; set; }
        }

        Dictionary<string, phim> dsPhim = new Dictionary<string, phim>()
        {
            { "Đào, phở và piano", new phim { ten="Đào, phở và piano", gia=45000, phongchieu=new List<int>{1,2,3} } },
            { "Mai", new phim { ten="Mai", gia=100000, phongchieu=new List<int>{2,3} } },
            { "Gặp lại chị bầu", new phim { ten="Gặp lại chị bầu", gia=70000, phongchieu=new List<int>{1} } },
            { "Tarot", new phim { ten="Tarot", gia=90000, phongchieu=new List<int>{3} } }
        };

        Dictionary<string, List<string>> gheDaDat = new Dictionary<string, List<string>>();

        private void khoitaodulieu()
        {
            comboBox1.Items.Clear();
            foreach (var item in dsPhim.Keys)
                comboBox1.Items.Add(item);

            comboBox2.Items.Clear();
            comboBox2.Items.Add("1");
            comboBox2.Items.Add("2");
            comboBox2.Items.Add("3");

            checkedListBox1.Items.Clear();
            string[] hang = { "A", "B", "C" };
            for (int i = 0; i < hang.Length; i++)
                for (int j = 1; j <= 5; j++)
                    checkedListBox1.Items.Add($"{hang[i]}{j}");
        }

        double tinhgiave(string ghe, double gia)
        {
            string[] vevot = { "A1", "A5", "C1", "C5" };
            string[] vethuong = { "A2", "A3", "A4", "C2", "C3", "C4" };
            string[] vevip = { "B2", "B3", "B4" };
            if (vevot.Contains(ghe)) return gia / 4;
            if (vethuong.Contains(ghe)) return gia;
            if (vevip.Contains(ghe)) return gia * 2;

            return gia;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tenkh = textBox1.Text.Trim();
            double tongtien = 0;
            List<string> ghedachon = new List<string>();

            if (string.IsNullOrEmpty(tenkh))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!");
                return;
            }

            if (comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn phim và phòng chiếu!");
                return;
            }

            if (checkedListBox1.CheckedItems.Count == 0 || checkedListBox1.CheckedItems.Count > 2)
            {
                MessageBox.Show("Vui lòng chọn 1 đến 2 ghế ngồi!");
                return;
            }

            string tenphim = comboBox1.SelectedItem.ToString();
            int phong = int.Parse(comboBox2.SelectedItem.ToString());
            phim ph = dsPhim[tenphim];

            if (!ph.phongchieu.Contains(phong))
            {
                MessageBox.Show($"Phim {tenphim} không chiếu ở phòng {phong}!");
                return;
            }

            for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                string ghe = checkedListBox1.CheckedItems[i].ToString().Replace(" (Đã đặt)", "");
                double gia = tinhgiave(ghe, ph.gia);
                tongtien += gia;
                ghedachon.Add(ghe);
            }

            string key = $"{tenphim}_Phong{phong}";
            if (!gheDaDat.ContainsKey(key))
                gheDaDat[key] = new List<string>();

            gheDaDat[key].AddRange(ghedachon);

            capnhatGhe();

            textBox2.Text =
                $"Khách hàng: {tenkh}\r\n" +
                $"Phim: {tenphim}\r\n" +
                $"Phòng chiếu: {phong}\r\n" +
                $"Ghế: {string.Join(", ", ghedachon)}\r\n" +
                $"Tổng tiền: {tongtien:N0}đ";
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked &&
                checkedListBox1.CheckedItems.Count >= 2)
            {
                MessageBox.Show("Bạn chỉ được chọn tối đa 2 ghế!");
                e.NewValue = CheckState.Unchecked;
            }
        }

        private void capnhatGhe()
        {
            if (comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1) return;

            string tenphim = comboBox1.SelectedItem.ToString();
            int phong = int.Parse(comboBox2.SelectedItem.ToString());
            string key = $"{tenphim}_Phong{phong}";

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                string ghe = checkedListBox1.Items[i].ToString().Replace(" (Đã đặt)", "");

                if (gheDaDat.ContainsKey(key) && gheDaDat[key].Contains(ghe))
                {
                    checkedListBox1.Items[i] = ghe + " (Đã đặt)";
                }
                else
                {
                    checkedListBox1.Items[i] = ghe;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, false);
            capnhatGhe();
            textBox2.Clear();
        }
    }
}
