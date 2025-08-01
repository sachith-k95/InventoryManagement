using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagement.UserControlls
{
    public partial class UC_inventoryMain : UserControl
    {
        public UC_inventoryMain()
        {
            InitializeComponent();
        }

        private void UC_inventoryMain_Load(object sender, EventArgs e)
        {
            // load Data to data grid ........

            DBConnectNew grid = new DBConnectNew();
            grid.setConnection();
            string queryGrid = "select * from Materials";
            dataGridViewInvAvailableMat.DataSource = grid.ViewDataGrid(queryGrid);
            grid.CloseConnection();

            // load Data to data grid ........

            DBConnectNew grid1 = new DBConnectNew();
            grid1.setConnection();
            string queryGrid1 = "select * from FinishedProduct";
            dataGridViewInvAvailableProd.DataSource = grid1.ViewDataGrid(queryGrid1);
            grid1.CloseConnection();

            // load Data to data grid ........

            DBConnectNew grid2 = new DBConnectNew();
            grid2.setConnection();
            string queryGrid2 = "select * from WIP";
            dataGridViewWIPP.DataSource = grid2.ViewDataGrid(queryGrid2);
            grid2.CloseConnection();
        }
    }
}
