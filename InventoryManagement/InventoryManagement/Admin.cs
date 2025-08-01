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
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Admin";

            dataGridView1.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

            // load data to Material ComboBox
            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string query = "select * from Admin;";
            db.setCommand(query);
            SqlDataReader reader = db.ReadData();
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["uname"].ToString());

            }
            db.CloseConnection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMatSubmit_Click(object sender, EventArgs e)
        {
            // get data from admin
            DBConnectNew dbGetData = new DBConnectNew();
            dbGetData.setConnection();
            string query = "select * from Admin where uname='" + comboBox1.SelectedItem.ToString() + "';";
            int id = 0;
            string uname = null, pw = null;
            dbGetData.setCommand(query);
            SqlDataReader reader = dbGetData.ReadData();
            while(reader.Read())
            {
                id = int.Parse(reader["Id"].ToString());
                uname = reader["uname"].ToString();
                pw = reader["pw"].ToString();
            }
            dbGetData.CloseConnection();

            // add data to signup
            DBConnectNew dbAddData = new DBConnectNew();
            dbAddData.setConnection();
            string qInsert = "insert into Singup values ('" + id + "','" + uname + "','" + pw + "','"+comboBox2.SelectedItem.ToString()+"');";
            dbAddData.setCommand(qInsert);
            dbAddData.CloseConnection();


            // delete data from admin
            DBConnectNew dbDelData = new DBConnectNew();
            dbDelData.setConnection();
            string qDelete = "delete from Admin where uname='" + comboBox1.SelectedItem.ToString() + "';";
            dbDelData.setCommand(qDelete);
            dbDelData.CloseConnection();

            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Admin";

            dataGridView1.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblCreateAccount_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Signup s = new Signup();

            s.Show();
            this.Hide();
        }
    }
}
