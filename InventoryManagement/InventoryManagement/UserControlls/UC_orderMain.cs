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
    public partial class UC_orderMain : UserControl
    {
        public UC_orderMain()
        {
            InitializeComponent();
        }

        int indexRow;

        public void refresh()
        {
            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from CustomerNInhouseOrder";

            dataGridViewOrd.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            DBConnectNew db1 = new DBConnectNew();
            db1.setConnection();
            string mat1 = null, mat2 = null, mat3 = null, mat4 = null, mat5 = null;
            int quan1 = 0, quan2 = 0, quan3 = 0, quan4 = 0, quan5 = 0;

            string query1 = "select * from Product where name='" + comboBoxOrdOrder.SelectedItem.ToString() + "';";
            db1.setCommand(query1);
            SqlDataReader reader = db1.ReadData();
            
            while (reader.Read())
            {
                mat1 = reader["mt1"].ToString();
                quan1 = int.Parse(reader["q1"].ToString());
                mat2 = reader["mt2"].ToString();
                quan2 = int.Parse(reader["q2"].ToString());
                mat3 = reader["mt3"].ToString();
                quan3 = int.Parse(reader["q3"].ToString());
                mat4 = reader["mt4"].ToString();
                quan4 = int.Parse(reader["q4"].ToString());
                mat5 = reader["mt5"].ToString();
                quan5 = int.Parse(reader["q5"].ToString());

            }
            // testing
            //label9.Text = mat1;
            //label10.Text = quan1.ToString();
            //label11.Text = mat2;
            //label12.Text = quan2.ToString();
            //label13.Text = mat3;
            //label14.Text = quan3.ToString();
            //label15.Text = mat4;
            //label16.Text = quan4.ToString();
            //label17.Text = mat5;
            //label18.Text = quan5.ToString();

            // /////////////////////////////
            db1.CloseConnection();
            bool mat1Status = false, mat2Status = false, mat3Status = false, mat4Status = false, mat5Status = false;
            bool notEnoughMaterialTrigger = false;
            // mat1 ..............................................................................

            DBConnectNew dBMat1 = new DBConnectNew();
            dBMat1.setConnection();
            string q1 = null;
            int m1Q1New = 0;
            try
            {
                q1 = "select * from Materials where name= '" + mat1.ToString() + "' ";
            }
            catch (Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
            dBMat1.setCommand(q1);
            SqlDataReader readerQuan1 = dBMat1.ReadData();
            while (readerQuan1.Read())
            {
                m1Q1New = int.Parse(readerQuan1["quantity"].ToString());
            }
            //label9.Text = m1Q1New.ToString();
            dBMat1.CloseConnection();

            if (m1Q1New > quan1)
                mat1Status = true;
            


            // mat2 ...........................................................................

            DBConnectNew dBMat2 = new DBConnectNew();
            dBMat2.setConnection();
            string q2 = null;
            int m2Q2New = 0;
            try
            {
                q2 = "select * from Materials where name= '" + mat2.ToString() + "' ";
            }
            catch (Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
            dBMat2.setCommand(q2);
            SqlDataReader readerQuan2 = dBMat2.ReadData();
            while (readerQuan2.Read())
            {
                m2Q2New = int.Parse(readerQuan2["quantity"].ToString());
            }
            //  label11.Text = m2Q2New.ToString();
            dBMat2.CloseConnection();

            if (m2Q2New > quan2)
                mat2Status = true;


            //mat3 .......................................................................

            DBConnectNew dBMat3 = new DBConnectNew();
            dBMat3.setConnection();
            string q3 = null;
            int m3Q3New = 0;
            try
            {
                q3 = "select * from Materials where name= '" + mat3.ToString() + "' ";
            }
            catch (Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
            dBMat3.setCommand(q3);
            SqlDataReader readerQuan3 = dBMat3.ReadData();
            while (readerQuan3.Read())
            {
                m3Q3New = int.Parse(readerQuan3["quantity"].ToString());
            }
            //   label13.Text = m3Q3New.ToString();
            dBMat3.CloseConnection();

            if (m3Q3New > quan3)
                mat3Status = true;



            // mat4 ..........................................................................................

            DBConnectNew dBMat4 = new DBConnectNew();
            dBMat4.setConnection();
            string q4 = null;
            int m4Q4New = 0;
            try
            {
                q4 = "select * from Materials where name= '" + mat4.ToString() + "' ";
            }
            catch (Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
            //  label15.Text = m4Q4New.ToString();
            dBMat4.setCommand(q4);
            SqlDataReader readerQuan4 = dBMat4.ReadData();
            while (readerQuan4.Read())
            {
                m4Q4New = int.Parse(readerQuan4["quantity"].ToString());
            }
            //  label15.Text = m4Q4New.ToString();
            dBMat4.CloseConnection();

            if (m4Q4New > quan4)
                mat4Status = true;



            //mat5 ........................................................................................

            DBConnectNew dBMat5 = new DBConnectNew();
            dBMat5.setConnection();
            string q5 = null;
            int m5Q5New = 0;
            try
            {
                q5 = "select * from Materials where name= '" + mat5.ToString() + "' ";
            }
            catch (Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
            dBMat5.setCommand(q5);
            SqlDataReader readerQuan5 = dBMat5.ReadData();
            while (readerQuan5.Read())
            {
                m5Q5New = int.Parse(readerQuan5["quantity"].ToString());
            }
            //  label17.Text = m5Q5New.ToString();
            dBMat5.CloseConnection();

            if (m5Q5New > quan5)
                mat5Status = true;

            // updating the test windowDetails
            if(mat1Status)
            {

            }else
            {
                notEnoughMaterialTrigger = true;
            }
            if (mat2Status)
            {

            }
            else
            {
                notEnoughMaterialTrigger = true;
            }
            if (mat3Status)
            {

            }
            else
            {
                notEnoughMaterialTrigger = true;
            }
            if (mat4Status)
            {

            }
            else
            {
                notEnoughMaterialTrigger = true;
            }
            if (mat5Status)
            {

            }
            else
            {
                notEnoughMaterialTrigger = true;
            }

            TestOrder to = new TestOrder(mat1, mat2, mat3, mat4, mat5,mat1Status, mat2Status, mat3Status, mat4Status, mat5Status, notEnoughMaterialTrigger);
            to.Show();
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UC_orderMain_Load(object sender, EventArgs e)
        {
            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from CustomerNInhouseOrder";

            dataGridViewOrd.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

            // load data to Product ComboBox
            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string query = "select * from Product;";
            db.setCommand(query);
            SqlDataReader reader = db.ReadData();
            while (reader.Read())
            {
                comboBoxOrdOrder.Items.Add(reader["name"].ToString());
                
            }
            db.CloseConnection();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOrdOrderID.Text) && !string.IsNullOrEmpty(txtOrdCusName.Text) && !string.IsNullOrEmpty(txtOrdQuantity.Text) && !string.IsNullOrEmpty(txtOrdPrice.Text) && !string.IsNullOrEmpty(txtOrdDeleDate.Text))
            {
                DBConnectNew dB1 = new DBConnectNew();
                dB1.setConnection();
                string query = "insert into CustomerNInhouseOrder values('" + txtOrdOrderID.Text + "','" + comboBoxOrdOrder.SelectedItem.ToString() + "','" + txtOrdCusName.Text + "','" + txtOrdQuantity.Text + "','" + txtOrdPrice.Text + "','" + txtOrdDeleDate.Text + "');";
                dB1.setCommand(query);
                dB1.CloseConnection();

                DBConnectNew dB2 = new DBConnectNew();
                dB2.setConnection();
                string query2 = "insert into WIP values('" + txtOrdOrderID.Text + "','" + comboBoxOrdOrder.SelectedItem.ToString() + "','" + txtOrdQuantity.Text + "');";
                dB2.setCommand(query2);
                dB2.CloseConnection();
            }
            else
            {
                MessageBox.Show("Fill every fields ..!");
            }
          

            // erace material from MaterialTable;


            DBConnectNew db1 = new DBConnectNew();
            db1.setConnection();
            string mat1 = null, mat2 = null, mat3 = null, mat4 = null, mat5 = null;
            int quan1 =0, quan2=0, quan3=0, quan4=0, quan5=0;

            string query1 = "select * from Product where name='"+ comboBoxOrdOrder.SelectedItem.ToString()+ "';";
            db1.setCommand(query1);
            SqlDataReader reader = db1.ReadData();

            while (reader.Read())
            {
                mat1 = reader["mt1"].ToString();
                quan1 = int.Parse(reader["q1"].ToString());
                mat2 = reader["mt2"].ToString();
                quan2 = int.Parse(reader["q2"].ToString());
                mat3 = reader["mt3"].ToString();
                quan3 = int.Parse(reader["q3"].ToString());
                mat4 = reader["mt4"].ToString();
                quan4 = int.Parse(reader["q4"].ToString());
                mat5 = reader["mt5"].ToString();
                quan5 = int.Parse(reader["q5"].ToString());

            }
            // testing
            //label9.Text = mat1;
            //label10.Text = quan1.ToString();
            //label11.Text = mat2;
            //label12.Text = quan2.ToString();
            //label13.Text = mat3;
            //label14.Text = quan3.ToString();
            //label15.Text = mat4;
            //label16.Text = quan4.ToString();
            //label17.Text = mat5;
            //label18.Text = quan5.ToString();

            // /////////////////////////////
            db1.CloseConnection();

            // mat1 ..............................................................................

            DBConnectNew dBMat1 = new DBConnectNew();
            dBMat1.setConnection();
            string q1 = null;
            int m1Q1New = 0;
            try
            {
                q1 = "select * from Materials where name= '" + mat1.ToString() + "' ";
            }
            catch(Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
            dBMat1.setCommand(q1);
            SqlDataReader readerQuan1 = dBMat1.ReadData();
            while(readerQuan1.Read())
            {
                m1Q1New = int.Parse(readerQuan1["quantity"].ToString());
            }
            //label9.Text = m1Q1New.ToString();
            dBMat1.CloseConnection();

            int totalMat1 = m1Q1New - quan1;

            DBConnectNew dbUpdate1 = new DBConnectNew();
            dbUpdate1.setConnection();
            string qUpdate1 = "update Materials set quantity= '" + totalMat1 + "' where name='" + mat1.ToString() + "'";
            dbUpdate1.setCommand(qUpdate1);
            dbUpdate1.CloseConnection();


            // mat2 ...........................................................................

            DBConnectNew dBMat2 = new DBConnectNew();
            dBMat2.setConnection();
            string q2 = null;
            int m2Q2New = 0;
            try
            {
                q2 = "select * from Materials where name= '" + mat2.ToString() + "' ";
            }
            catch (Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
            dBMat2.setCommand(q2);
            SqlDataReader readerQuan2 = dBMat2.ReadData();
            while (readerQuan2.Read())
            {
                m2Q2New = int.Parse(readerQuan2["quantity"].ToString());
            }
          //  label11.Text = m2Q2New.ToString();
            dBMat2.CloseConnection();

            int totalMat2 = m2Q2New - quan2;

            DBConnectNew dbUpdate2 = new DBConnectNew();
            dbUpdate2.setConnection();
            string qUpdate2 = "update Materials set quantity= '" + totalMat2 + "' where name='" + mat2.ToString() + "'";
            dbUpdate2.setCommand(qUpdate2);
            dbUpdate2.CloseConnection();

            //mat3 .......................................................................

            DBConnectNew dBMat3 = new DBConnectNew();
            dBMat3.setConnection();
            string q3 = null;
            int m3Q3New = 0;
            try
            {
                q3 = "select * from Materials where name= '" + mat3.ToString() + "' ";
            }
            catch (Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
            dBMat3.setCommand(q3);
            SqlDataReader readerQuan3 = dBMat3.ReadData();
            while (readerQuan3.Read())
            {
                m3Q3New = int.Parse(readerQuan3["quantity"].ToString());
            }
         //   label13.Text = m3Q3New.ToString();
            dBMat3.CloseConnection();

            int totalMat3 = m3Q3New - quan3;

            DBConnectNew dbUpdate3 = new DBConnectNew();
            dbUpdate3.setConnection();
            string qUpdate3 = "update Materials set quantity= '" + totalMat3 + "' where name='" + mat3.ToString() + "'";
            dbUpdate3.setCommand(qUpdate3);
            dbUpdate3.CloseConnection();

            // mat4 ..........................................................................................

            DBConnectNew dBMat4 = new DBConnectNew();
            dBMat4.setConnection();
            string q4 = null;
            int m4Q4New = 0;
            try
            {
                q4 = "select * from Materials where name= '" + mat4.ToString() + "' ";
            }
            catch (Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
          //  label15.Text = m4Q4New.ToString();
            dBMat4.setCommand(q4);
            SqlDataReader readerQuan4 = dBMat4.ReadData();
            while (readerQuan4.Read())
            {
                m4Q4New = int.Parse(readerQuan4["quantity"].ToString());
            }
          //  label15.Text = m4Q4New.ToString();
            dBMat4.CloseConnection();

            int totalMat4 = m4Q4New - quan4;

            DBConnectNew dbUpdate4 = new DBConnectNew();
            dbUpdate4.setConnection();
            string qUpdate4 = "update Materials set quantity= '" + totalMat4 + "' where name='" + mat4.ToString() + "'";
            dbUpdate4.setCommand(qUpdate4);
            dbUpdate4.CloseConnection();

            //mat5 ........................................................................................

            DBConnectNew dBMat5 = new DBConnectNew();
            dBMat5.setConnection();
            string q5 = null;
            int m5Q5New = 0;
            try
            {
                q5 = "select * from Materials where name= '" + mat5.ToString() + "' ";
            }
            catch (Exception e4)
            {
                MessageBox.Show(e4.Message);

            }
            dBMat5.setCommand(q5);
            SqlDataReader readerQuan5 = dBMat5.ReadData();
            while (readerQuan5.Read())
            {
                m5Q5New = int.Parse(readerQuan5["quantity"].ToString());
            }
          //  label17.Text = m5Q5New.ToString();
            dBMat5.CloseConnection();

            int totalMat5 = m5Q5New - quan5;

            DBConnectNew dbUpdate5 = new DBConnectNew();
            dbUpdate5.setConnection();
            string qUpdate5 = "update Materials set quantity= '" + totalMat5 + "' where name='" + mat5.ToString() + "'";
            dbUpdate5.setCommand(qUpdate5);
            dbUpdate5.CloseConnection();

            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from CustomerIInhouseOrder";

            dataGridViewOrd.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();
        }

        private void btnOrdDel_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridViewOrd.Rows[indexRow];
            newDataRow.Cells[0].Value = txtOrdOrderID.Text;
            newDataRow.Cells[2].Value = txtOrdCusName.Text;
            newDataRow.Cells[3].Value = txtOrdQuantity.Text;
            newDataRow.Cells[4].Value = txtOrdPrice.Text;
            newDataRow.Cells[5].Value = txtOrdDeleDate.Text;


            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "delete from CustomerNInhouseOrder where OID = '" + txtOrdOrderID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();
        }

        private void dataGridViewOrd_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            indexRow = e.RowIndex; // get the selected Row Index
            DataGridViewRow row = dataGridViewOrd.Rows[indexRow];

            txtOrdOrderID.Text = row.Cells[0].Value.ToString();
            txtOrdCusName.Text = row.Cells[2].Value.ToString();
            txtOrdQuantity.Text = row.Cells[3].Value.ToString();
            txtOrdPrice.Text = row.Cells[4].Value.ToString();
            txtOrdDeleDate.Text = row.Cells[5].Value.ToString();
        }

        private void btnOrdUpdate_Click(object sender, EventArgs e)
        {
            DataGridViewRow newDataRow = dataGridViewOrd.Rows[indexRow];
            newDataRow.Cells[0].Value = txtOrdOrderID.Text;
            newDataRow.Cells[2].Value = txtOrdCusName.Text;
            newDataRow.Cells[3].Value = txtOrdQuantity.Text;
            newDataRow.Cells[4].Value = txtOrdPrice.Text;
            newDataRow.Cells[5].Value = txtOrdDeleDate.Text;

            DBConnectNew db = new DBConnectNew();
            db.setConnection();
            string quary = "UPDATE CustomerNInhouseOrder SET OID = '" + int.Parse(txtOrdOrderID.Text) + "', ordertype = '" + comboBoxOrdOrder.SelectedItem.ToString() + "',cusName='" + txtOrdCusName.Text + "',quantity = '" + int.Parse(txtOrdQuantity.Text)+ "',price = '" + int.Parse(txtOrdPrice.Text) + "',DDate = '" + txtOrdDeleDate.Text + "' where OID = '" + txtOrdOrderID.Text + "'";
            db.setCommand(quary);
            db.CloseConnection();

            refresh();
        }
    }
}
