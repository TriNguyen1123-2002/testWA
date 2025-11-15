using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai12_PhuongThuc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Form Load la 1 phuong thuc
        private void Form1_Load(object sender, EventArgs e)
        {
            // Goi phuong thuc tinh tong
            int a ,b;
            //int b = 5;
            Console.Write("Nhap a:");
             a = int.Parse(Console.ReadLine());
            Console.Write("Nhap b:");
             b = int.Parse(Console.ReadLine());

            int c = Total_2_Tag(a, b);
            Console.WriteLine(c);

            Class1.tinhtong(7, 8);
            
        }

        public int Total_2_Tag(int tag1, int tag2)
        {
          int c = tag1 + tag2;
          return c;
        }
         
    }
}
