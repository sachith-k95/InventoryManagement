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
    public partial class UC_SupplierMain : UserControl
    {
        public UC_SupplierMain()
        {
            InitializeComponent();
        }

        int indexRow;

        public void refresh()
        {
            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Supplier";

            dataGridViewSup.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }



        private void UC_SupplierMain_Load(object sender, EventArgs e)
        {
            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Supplier";

            dataGridViewSup.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();


            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string query = "select * from Materials;";
            db.setCommand(query);
            SqlDataReader reader = db.ReadData();
            comboBox1.Items.Add("None");
            comboBox2.Items.Add("None");
            comboBox3.Items.Add("None");
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["name"].ToString());
                comboBox2.Items.Add(reader["name"].ToString());
                comboBox3.Items.Add(reader["name"].ToString());
            }
            db.CloseConnection();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSupSupID.Text) && !string.IsNullOrEmpty(txtSupSupName.Text) && !string.IsNullOrEmpty(txtSupConNo.Text) && !string.IsNullOrEmpty(txtSupEmail.Text) && !string.IsNullOrEmpty(txtSupAddr.Text))
            {
                DBConnectNew dB = new DBConnectNew();
                dB.setConnection();
                string query = "insert into Supplier values('" + txtSupSupID.Text + "','" + txtSupSupName.Text + "','" + txtSupConNo.Text + "','" + txtSupEmail.Text + "','" + txtSupAddr.Text + "','" + comboBox1.SelectedItem.ToString() + "','" + comboBox2.SelectedItem.ToString() + "','" + comboBox3.SelectedItem.ToString() + "');";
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
            string queryGrid = "select * from Supplier";

            dataGridViewSup.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridViewSup.Rows[indexRow];
            newDataRow.Cells[0].Value = txtSupSupID.Text;
            newDataRow.Cells[1].Value = txtSupSupName.Text;
            newDataRow.Cells[2].Value = txtSupConNo.Text;
            newDataRow.Cells[3].Value = txtSupEmail.Text;
            newDataRow.Cells[4].Value = txtSupAddr.Text;
           
            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "delete from Supplier where SupID = '" + txtSupSupID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();
        }

        private void dataGridViewSup_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indexRow = e.RowIndex; // get the selected Row Index
            DataGridViewRow row = dataGridViewSup.Rows[indexRow];

            txtSupSupID.Text = row.Cells[0].Value.ToString();
            txtSupSupName.Text = row.Cells[1].Value.ToString();
            txtSupConNo.Text = row.Cells[2].Value.ToString();
            txtSupEmail.Text = row.Cells[3].Value.ToString();
            txtSupAddr.Text = row.Cells[4].Value.ToString();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridViewSup.Rows[indexRow];
            newDataRow.Cells[0].Value = txtSupSupID.Text;
            newDataRow.Cells[1].Value = txtSupSupName.Text;
            newDataRow.Cells[2].Value = txtSupConNo.Text;
            newDataRow.Cells[3].Value = txtSupEmail.Text;
            newDataRow.Cells[4].Value = txtSupAddr.Text;
            

            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "UPDATE Supplier SET SupID = '" + txtSupSupID.Text + "', name = '" + txtSupSupName.Text + "',conNO ='" + txtSupConNo.Text + "',Email = '" + txtSupEmail.Text + "',Address = '" + txtSupAddr.Text + "',product1 = '" + comboBox1.SelectedItem.ToString() + "',product2 = '" + comboBox2.SelectedItem.ToString() + "',product3 = '" + comboBox3.SelectedItem.ToString() + "' where SupID = '" + txtSupSupID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();
        }
    }
}
