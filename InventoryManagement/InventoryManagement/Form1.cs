using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace InventoryManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bunifuMaterialTextbox2_OnValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblCreateAccount_Click(object sender, EventArgs e)
        {
            Signup su = new Signup();
            su.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool isLogin=false;
            if(!string.IsNullOrEmpty(txtLogUname.Text) && !string.IsNullOrEmpty(txtLogPw.Text))
            {
                DBConnectNew dB = new DBConnectNew();
                dB.setConnection();
                string query = "select * from Singup;";
                dB.setCommand(query);
                SqlDataReader reader = dB.ReadData();
                string userName = txtLogUname.Text;
                string pw = txtLogPw.Text;

                while(reader.Read())
                {
                    if((reader["uname"].ToString() == userName ) && (reader["pw"].ToString() == pw))
                    {
                        if(reader["type"].ToString() == "Admin")
                        {
                            isLogin = true;
                            Admin a = new Admin();
                            a.Show();
                            this.Hide();

                        }else
                        {
                            isLogin = true;
                            MainWindow mw = new MainWindow();
                            mw.Show();
                            this.Hide();
                        }

                    }
                    

                }
                if(!isLogin)
                {
  
                        MessageBox.Show("Wrong credentials !");
                    
                }
                
            }else
            {
                MessageBox.Show("fill every blank !");
            }
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void EnterPw(object sender, EventArgs e)
        {
            if (txtLogPw.Text == "Password")
            {
               txtLogPw.Text = "";
                txtLogPw.isPassword = true;
            }
        }
    }
}
