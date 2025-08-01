using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace InventoryManagement.UserControlls
{
    public partial class UC_ProductsMain : UserControl
    {
        public UC_ProductsMain()
        {
            InitializeComponent();
        }

        int indexRow;

        public void refresh()
        {
            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Product";

            dataGridView1.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

        }

        private void UC_ProductsMain_Load(object sender, EventArgs e)
        {
            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Product";

            dataGridView1.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

            // load data to Material ComboBox
            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string query = "select * from Materials;";
            db.setCommand(query);
            SqlDataReader reader = db.ReadData();
            comboBox1.Items.Add("None");
            comboBox2.Items.Add("None");
            comboBox3.Items.Add("None");
            comboBox4.Items.Add("None");
            comboBox5.Items.Add("None");
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["name"].ToString());
                comboBox2.Items.Add(reader["name"].ToString());
                comboBox3.Items.Add(reader["name"].ToString());
                comboBox4.Items.Add(reader["name"].ToString());
                comboBox5.Items.Add(reader["name"].ToString());

            }
            db.CloseConnection();

            // loading data to left pnnel (Product)

            DBConnectNew db2 = new DBConnectNew();
            db2.setConnection();
            string query2 = "select * from WIP;";
            db2.setCommand(query2);
            SqlDataReader reader2 = db2.ReadData();
            while (reader2.Read())
            {
                comboBoxProdProdType.Items.Add(reader2["Product"].ToString());

            }
            db2.CloseConnection();

            // loading data to left pnnel (Warehouse)
            DBConnectNew db3 = new DBConnectNew();
            db3.setConnection();
            string query3 = "select * from Warehouse;";
            db3.setCommand(query3);
            SqlDataReader reader3 = db3.ReadData();
            while (reader3.Read())
            {
                comboBoxProdWarehouseID.Items.Add(reader3["name"].ToString());

            }
            db3.CloseConnection();


        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtProdProdID.Text) && !string.IsNullOrEmpty(txtProdName.Text) && !string.IsNullOrEmpty(txtProdPrice.Text))
            {
                DBConnectNew dB = new DBConnectNew();
                dB.setConnection();
                string query = null;
                try
                {
                    query = "insert into Product values('" + txtProdProdID.Text + "','" + txtProdName.Text + "','" + txtProdPrice.Text + "','" + comboBox1.SelectedItem.ToString() + "','" + txtProdQuantity1.Text + "','" + comboBox2.SelectedItem.ToString() + "','" + txtProdQuantity2.Text + "','" + comboBox3.SelectedItem.ToString() + "','" + txtProdQuantity3.Text + "','" + comboBox4.SelectedItem.ToString() + "','" + txtProdQuantity4.Text + "','" + comboBox5.SelectedItem.ToString() + "','" + txtProdQuantity5.Text + "');";
                }
                catch (Exception e1)
                {
                    MessageBox.Show(e1.Message);
                }

                dB.setCommand(query);
                dB.CloseConnection();
            }
            else
            {
                MessageBox.Show("Fill every fields ..!");
            }
          

            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Product";

            dataGridView1.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string query = "insert into FinishedProduct values('" + textBox1.Text + "','" + comboBoxProdProdType.SelectedItem.ToString() + "','" + comboBoxProdWarehouseID.SelectedItem.ToString() + "');";
            db.setCommand(query);
            db.CloseConnection();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridView1.Rows[indexRow];
            newDataRow.Cells[0].Value = txtProdProdID.Text;
            newDataRow.Cells[1].Value = txtProdName.Text;
            newDataRow.Cells[2].Value = txtProdPrice.Text;
            newDataRow.Cells[4].Value = txtProdQuantity1.Text;
            newDataRow.Cells[6].Value = txtProdQuantity2.Text;
            newDataRow.Cells[8].Value = txtProdQuantity3.Text;
            newDataRow.Cells[10].Value = txtProdQuantity4.Text;
            newDataRow.Cells[12].Value = txtProdQuantity5.Text;

            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "delete from Product where PID = '" + txtProdProdID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indexRow = e.RowIndex; // get the selected Row Index
            DataGridViewRow row = dataGridView1.Rows[indexRow];

            txtProdProdID.Text = row.Cells[0].Value.ToString();
            txtProdName.Text = row.Cells[1].Value.ToString();
            txtProdPrice.Text = row.Cells[2].Value.ToString();
            txtProdQuantity1.Text = row.Cells[4].Value.ToString();
            txtProdQuantity2.Text = row.Cells[6].Value.ToString();
            txtProdQuantity3.Text = row.Cells[8].Value.ToString();
            txtProdQuantity4.Text = row.Cells[10].Value.ToString();
            txtProdQuantity5.Text = row.Cells[12].Value.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridView1.Rows[indexRow];
            newDataRow.Cells[0].Value = txtProdProdID.Text;
            newDataRow.Cells[1].Value = txtProdName.Text;
            newDataRow.Cells[2].Value = txtProdPrice.Text;
            newDataRow.Cells[4].Value = txtProdQuantity1.Text;
            newDataRow.Cells[6].Value = txtProdQuantity2.Text;
            newDataRow.Cells[8].Value = txtProdQuantity3.Text;
            newDataRow.Cells[10].Value = txtProdQuantity4.Text;
            newDataRow.Cells[12].Value = txtProdQuantity5.Text;

            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "UPDATE Product SET PID = '" + txtProdProdID.Text + "', name = '" + txtProdName.Text + "',price ='" + txtProdPrice.Text + "',mt1 = '" + comboBox1.SelectedItem.ToString() + "',q1 = '" + txtProdQuantity1.Text + "',mt2 = '" + comboBox2.SelectedItem.ToString() + "',q2 = '" + txtProdQuantity2.Text + "',mt3 = '" + comboBox3.SelectedItem.ToString() + "',q3 = '" + txtProdQuantity3.Text + "',mt4 = '" + comboBox4.SelectedItem.ToString() + "',q4 = '" + txtProdQuantity4.Text + "',mt5 = '" + comboBox5.SelectedItem.ToString() + "',q5 = '" + txtProdQuantity5.Text + "' where PID = '" + txtProdProdID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();
        }
    }
}
