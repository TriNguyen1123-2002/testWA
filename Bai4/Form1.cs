using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a = 10;
            double b = 5.67;
            MessageBox.Show("Canh bao 1");
            MessageBox.Show(a.ToString() + " and " + b.ToString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Noi Dung","Canh bao 1");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Troi co mua khong", "Thoi tiet", MessageBoxButtons.YesNo);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã xảy ra lỗi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        #region Nút nhấn xác nhận
        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Xử lý khi người dùng chọn Yes
                // Thong thuong thuc hien ghi du lieu xuong PLC
                MessageBox.Show("Đã xảy ra lỗi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //Application.Exit();
            }else
            {
                MessageBox.Show("Nội dung", "Tiếp Tục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

    }
}
