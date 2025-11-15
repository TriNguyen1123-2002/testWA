using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
         
        
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        // Su kien nut nhan tinh tong
        private void button2_Click(object sender, EventArgs e)
        {
            int NL1 = int.Parse(textBox1.Text); // Lay du lieu cua tb1 chuyen thanh kieu so nguyen dua vao bien NL1
            double NL2 = double.Parse(textBox2.Text);
            
            double Tong = NL1 + NL2;

            Console.WriteLine("Ket qua : " + Tong);
        }

    }
}
