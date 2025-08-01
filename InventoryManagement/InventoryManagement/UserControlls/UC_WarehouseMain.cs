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
    public partial class UC_WarehouseMain : UserControl
    {
        public UC_WarehouseMain()
        {
            InitializeComponent();
        }

        int indexRow;

        public void refresh()
        {
            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Warehouse";

            dataGridViewWare.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

        }
        private void UC_WarehouseMain_Load(object sender, EventArgs e)
        {
            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Warehouse";
            dataGridViewWare.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

            // load data to Product ComboBox
            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string query = "select * from Product;";
            db.setCommand(query);

            SqlDataReader reader = db.ReadData();
            comboBoxWareMatNProd1.Items.Add("None");
            comboBoxWareMatNProd2.Items.Add("None");
            comboBoxWareMatNProd3.Items.Add("None");
            comboBoxWareMatNProd4.Items.Add("None");

            while (reader.Read())
            {
                comboBoxWareMatNProd1.Items.Add(reader["name"].ToString());
                comboBoxWareMatNProd2.Items.Add(reader["name"].ToString());
                comboBoxWareMatNProd3.Items.Add(reader["name"].ToString());
                comboBoxWareMatNProd4.Items.Add(reader["name"].ToString());
               

            }
            db.CloseConnection();

            // load data to Material ComboBox
            DBConnectNew db1 = new DBConnectNew();
            db1.setConnection();
            string query1 = "select * from Materials;";
            db1.setCommand(query1);
            SqlDataReader reader1 = db1.ReadData();
            while (reader1.Read())
            {
                comboBoxWareMatNProd1.Items.Add(reader1["name"].ToString());
                comboBoxWareMatNProd2.Items.Add(reader1["name"].ToString());
                comboBoxWareMatNProd3.Items.Add(reader1["name"].ToString());
                comboBoxWareMatNProd4.Items.Add(reader1["name"].ToString());
             
            }
            db1.CloseConnection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DBConnectNew dB = new DBConnectNew();
            dB.setConnection();
            string query = null;
            try
            {
               query = "insert into Warehouse values('" + txtWareWareID.Text + "','" + textBox1.Text + "','" + txtWareLoc.Text + "','" + txtWareAddr.Text + "','" + txtWareConNo.Text + "','" + comboBoxWareMatNProd1.SelectedItem.ToString() + "','" + txtWarQun1.Text + "','" + comboBoxWareMatNProd2.SelectedItem.ToString() + "','" + txtWarQun2.Text + "','" + comboBoxWareMatNProd3.SelectedItem.ToString() + "','" + txtWarQun3.Text + "','" + comboBoxWareMatNProd4.SelectedItem.ToString() + "','" + txtWarQun4.Text + "');";
            }catch(Exception e3)
            {
                MessageBox.Show(e3.Message);
            }
            
            dB.setCommand(query);
            dB.CloseConnection();

            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Warehouse";
            dataGridViewWare.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridViewWare.Rows[indexRow];
            newDataRow.Cells[0].Value = txtWareWareID.Text;
            newDataRow.Cells[1].Value = textBox1.Text;
            newDataRow.Cells[2].Value = txtWareLoc.Text;
            newDataRow.Cells[3].Value = txtWareAddr.Text;
            newDataRow.Cells[4].Value = txtWareConNo.Text;
            newDataRow.Cells[6].Value = txtWarQun1.Text;
            newDataRow.Cells[8].Value = txtWarQun2.Text;
            newDataRow.Cells[10].Value = txtWarQun3.Text;
            newDataRow.Cells[12].Value = txtWarQun4.Text;

            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "delete from Warehouse where WID = '" + txtWareWareID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();
        }

        private void dataGridViewWare_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indexRow = e.RowIndex; // get the selected Row Index
            DataGridViewRow row = dataGridViewWare.Rows[indexRow];

            txtWareWareID.Text = row.Cells[0].Value.ToString();
            textBox1.Text = row.Cells[1].Value.ToString();
            txtWareLoc.Text = row.Cells[2].Value.ToString();
            txtWareAddr.Text = row.Cells[3].Value.ToString();
            txtWareConNo.Text = row.Cells[4].Value.ToString();
            txtWarQun1.Text = row.Cells[6].Value.ToString();
            txtWarQun2.Text = row.Cells[8].Value.ToString();
            txtWarQun3.Text = row.Cells[10].Value.ToString();
            txtWarQun4.Text = row.Cells[12].Value.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridViewWare.Rows[indexRow];
            newDataRow.Cells[0].Value = txtWareWareID.Text;
            newDataRow.Cells[1].Value = textBox1.Text;
            newDataRow.Cells[2].Value = txtWareLoc.Text;
            newDataRow.Cells[3].Value = txtWareAddr.Text;
            newDataRow.Cells[4].Value = txtWareConNo.Text;
            newDataRow.Cells[6].Value = txtWarQun1.Text;
            newDataRow.Cells[8].Value = txtWarQun2.Text;
            newDataRow.Cells[10].Value = txtWarQun3.Text;
            newDataRow.Cells[12].Value = txtWarQun4.Text;


            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "UPDATE Warehouse SET WID = '" + txtWareWareID.Text + "', name = '" + textBox1.Text + "',location ='" + txtWareLoc.Text + "',address = '" + txtWareAddr.Text + "',conNO = '" + txtWareConNo.Text + "',pOrM1 = '" + comboBoxWareMatNProd1.SelectedItem.ToString() + "',q1 = '" + txtWarQun1.Text + "',pOrM2 = '" + comboBoxWareMatNProd2.SelectedItem.ToString() + "',q2 = '" + txtWarQun2.Text + "',pOrM3 = '" + comboBoxWareMatNProd3.SelectedItem.ToString() + "',q3 = '" + txtWarQun3.Text + "',pOrM4 = '" + comboBoxWareMatNProd4.SelectedItem.ToString() + "',q4 = '" + txtWarQun4.Text + "' where WID = '" + txtWareWareID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();
        }
    }
}
