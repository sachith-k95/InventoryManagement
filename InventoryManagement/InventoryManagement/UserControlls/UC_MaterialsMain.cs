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
    public partial class UC_MaterialsMain : UserControl
    {
        public UC_MaterialsMain()
        {
            InitializeComponent();
        }
        int indexRow;

        public void refresh()
        {
            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Materials";

            dataGridViewMaterial.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

        }
        private void UC_MaterialsMain_Load(object sender, EventArgs e)
        {
            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Materials";

            dataGridViewMaterial.DataSource = grid.ViewDataGrid(queryGrid) ;
            grid.CloseConnection();


            // load data to Supplier ComboBox
            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string query = "select * from Supplier;";
            db.setCommand(query);
            SqlDataReader reader = db.ReadData();
            while(reader.Read())
            {
                comboBoxSupplier.Items.Add(reader["name"].ToString());
                comboBoxMatSup.Items.Add(reader["name"].ToString());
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
                comboBoxOrder.Items.Add(reader1["name"].ToString());
            }
            db1.CloseConnection();

            // load data to warehouse ComboBox
            DBConnectNew db2 = new DBConnectNew();
            db2.setConnection();
            string query2 = "select * from Warehouse;";
            db2.setCommand(query2);
            SqlDataReader reader2 = db2.ReadData();
            while (reader2.Read())
            {
                comboBoxMatWare.Items.Add(reader2["name"].ToString());
            }
            db2.CloseConnection();
        }

        private void btnMatSubmit_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOrderID.Text) && !string.IsNullOrEmpty(txtMatQuan.Text) && !string.IsNullOrEmpty(txtMatDevDate.Text) && !string.IsNullOrEmpty(txtMatPrice.Text))
            {
                DBConnectNew dB = new DBConnectNew();
            dB.setConnection();
            string query = "insert into OrderMaterial values('" + txtOrderID.Text + "','" + comboBoxOrder.SelectedItem.ToString() + "','" + comboBoxSupplier.SelectedItem.ToString() + "','" + txtMatQuan.Text + "','" + txtMatDevDate.Text.ToString() + "','" + txtMatPrice.Text + "');";
            dB.setCommand(query);
            dB.CloseConnection();
            }
            else
            {
                MessageBox.Show("Fill every fields ..!");
            }



        }

        private void button1_Click(object sender, EventArgs e)
        {
            DBConnectNew dB = new DBConnectNew();
            dB.setConnection();
            string query = "insert into Materials values('" + txtMID.Text + "','" + txtMatName.Text + "','" + textBox1.Text + "','" + comboBoxMatWare.SelectedItem.ToString() + "','" + comboBoxMatSup.SelectedItem.ToString() + "','" + txtMatMFD.Text + "','" + txtMatEXP.Text + "');";
            dB.setCommand(query);
            dB.CloseConnection();
        }

        private void btnMatDel_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridViewMaterial.Rows[indexRow];
            newDataRow.Cells[0].Value = txtMID.Text;
            newDataRow.Cells[1].Value = txtMatName.Text;
            newDataRow.Cells[5].Value = txtMatMFD.Text;
            newDataRow.Cells[6].Value = txtMatEXP.Text;


            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "delete from Materials where MID = '" + txtMID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();

        }

        private void dataGridViewMaterial_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indexRow = e.RowIndex; // get the selected Row Index
            DataGridViewRow row = dataGridViewMaterial.Rows[indexRow];

            txtMID.Text = row.Cells[0].Value.ToString();
            txtMatName.Text = row.Cells[1].Value.ToString();
            textBox1.Text = row.Cells[2].Value.ToString();
            txtMatMFD.Text = row.Cells[5].Value.ToString();
            txtMatEXP.Text = row.Cells[6].Value.ToString();
        }

        private void btnMatUpdate_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridViewMaterial.Rows[indexRow];
            newDataRow.Cells[0].Value = txtMID.Text;
            newDataRow.Cells[1].Value = txtMatName.Text;
            newDataRow.Cells[2].Value = textBox1.Text;
            newDataRow.Cells[5].Value = txtMatMFD.Text;
            newDataRow.Cells[6].Value = txtMatEXP.Text;

            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "UPDATE Materials SET MID = '" + txtMID.Text + "', name = '" + txtMatName.Text + "',quantity ='" + textBox1.Text + "',warehouse = '"+comboBoxMatWare.SelectedItem.ToString()+ "',supplier = '" + comboBoxMatSup.SelectedItem.ToString() + "',MFD = '" + txtMatMFD.Text + "', EXP = '" + txtMatEXP.Text + "' where MID = '" + txtMID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();
        }

        private void panelMaterialOrder_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtMatSearch_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
