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

namespace InventoryManagement
{
    class DBConnectNew
    {
        SqlCommand cmd = null;
        SqlConnection con = null;

        string conString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=F:\assingment\InventoryManagementFinal\InventoryManagement\InventoryManagement\BrandixInven.mdf;Integrated Security=True;Connect Timeout=30";
        public void setConnection()
        {
            try
            {
                con = new SqlConnection(conString);
                con.Open();

            }catch(Exception e)
            {
                
                MessageBox.Show(e.Message);
                Console.WriteLine(e.Message);

            }
        }
        public void setCommand(string query)
        {
            try
            {
                cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            catch(Exception e)
            {
                MessageBox.Show(e.Message);
                Console.WriteLine(e.Message);
            }
           

        }
        public SqlDataReader ReadData()
        {
            SqlDataReader reader = cmd.ExecuteReader();
            return reader;
        }
        public DataTable ViewDataGrid(string query )
        {
            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
        public void CloseConnection()
        {
            con.Close();
        }
       
    }
}
