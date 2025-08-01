using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagement
{
    public partial class TestOrder : Form
    {
        string m1 = null, m2 = null, m3 = null, m4 = null, m5 = null;
        bool okToProcess = false;

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        bool okM1 = false, okM2 = false, okM3 = false, okM4 = false, okM5 = false;
        string ok = "ok", no = "no";
        public TestOrder(string mat1, string mat2, string mat3, string mat4, string mat5, bool okM1 ,bool okM2 ,bool okM3 ,bool okM4 ,bool okM5 , bool notEnoughTri)
        {
            InitializeComponent();

            label1.Text = mat1;
            label2.Text = mat2;
            label3.Text = mat3;
            label4.Text = mat4;
            label5.Text = mat5;

            if (notEnoughTri)
                okToProcess = true;
            else
                okToProcess = false;

            if (okM1)
                label6.Text = ok;
            else
            {
                label6.ForeColor = Color.Red;
                label6.Text = no;
            }
                

            if (okM2)
                label7.Text = ok;
            else
            {
                label7.ForeColor = Color.Red;
                label7.Text = no;
            }
               

            if (okM3)
                label8.Text = ok;
            else
            {
                label8.ForeColor = Color.Red;
                label8.Text = no;
            }
                

            if (okM4)
                label9.Text = ok;
            else
            {
                label9.ForeColor = Color.Red;
                label9.Text = no;
            }
                

            if (okM5)
                label10.Text = ok;
            else
            {
                label9.ForeColor = Color.Red;
                label10.Text = no;

            }
                

            if(!okToProcess)
            {
                label11.ForeColor = Color.Green;
                label11.Text = "OK to process !";
            }else
            {
                label11.ForeColor = Color.Red;
                label11.Text = "No enough Material!";
            }
        }

        private void TestOrder_Load(object sender, EventArgs e)
        {

        }
    }
}
