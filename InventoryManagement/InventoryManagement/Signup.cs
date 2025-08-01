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
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblLogin_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();

        }

        private void bunifuGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(txtSigServiceID.Text) && !string.IsNullOrEmpty(txtSigPw.Text) && !string.IsNullOrEmpty(txtSigRePw.Text) && !string.IsNullOrEmpty(txtSigUname.Text))
            {
                DBConnectNew dB = new DBConnectNew();
                dB.setConnection();
                string query = "insert into Admin values ('"+txtSigServiceID.Text+"','"+txtSigUname.Text+"','"+txtSigPw.Text+"');";
                if(txtSigPw.Text == txtSigRePw.Text)
                {
                    dB.setCommand(query);
                    MessageBox.Show("Done");
                }
                else
                {
                    MessageBox.Show("Password should be match!");
                }
                dB.CloseConnection();
            }else
            {
                MessageBox.Show("fill Every blank!");
            }

        }
    }
}
