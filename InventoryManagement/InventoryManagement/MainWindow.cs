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
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void MainWindow_Load(object sender, EventArgs e)
        {
            //uC_inventoryMain1.Hide();
            //uC_MaterialsMain1.Hide();
            //uC_ProductsMain1.Hide();
            //uC_SupplierMain1.Hide();
            //uC_WarehouseMain1.Hide();
            
        }

        bool isCollapse;
        private void bunifuFlatButton2_Click(object sender, EventArgs e)
        {
            

        }

        private void timerButtonCollapse_Tick(object sender, EventArgs e)
        {
            //if (!isCollapse)
            //{
            //    pnlCourcesDrop.Height += 5;
            //    if (pnlCourcesDrop.Size == pnlCourcesDrop.MaximumSize)
            //    {
            //        isCollapse = true;
            //        timerButtonCollapse.Stop();

            //    }
            //}
            //else
            //{
            //    pnlCourcesDrop.Height -= 5;
            //    if (pnlCourcesDrop.Size == pnlCourcesDrop.MinimumSize)
            //    {
            //        isCollapse = false;
            //        timerButtonCollapse.Stop();

            //    }
            //}

        }

        private void button5_Click(object sender, EventArgs e)
        {
          //  timerButtonCollapse.Start();
        }

        bool isDepartmentCollapse;
        private void timerDepartmentCollapse_Tick(object sender, EventArgs e)
        {
            
            //if(!isDepartmentCollapse)
            //{
            //    pnlDepartmentDrop.Height += 5;
            //    if (pnlDepartmentDrop.Size == pnlDepartmentDrop.MaximumSize)
            //    {
            //        isDepartmentCollapse = true;
            //        timerDepartmentCollapse.Stop();

            //    }
            //}
            //else
            //{
            //    pnlDepartmentDrop.Height -= 5;
            //    if (pnlDepartmentDrop.Size == pnlDepartmentDrop.MinimumSize)
            //    {
            //        isDepartmentCollapse = false;
            //        timerDepartmentCollapse.Stop();

            //    }
            //}
        }

        private void btnDepartment_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        // BUtton Inventory

        private void btnDepartment_Click_1(object sender, EventArgs e)
        {
            uC_inventoryMain1.Show();
            uC_inventoryMain1.BringToFront();
        }

        private void btnCources_Click(object sender, EventArgs e)
        {
            uC_WarehouseMain1.Show();
            uC_WarehouseMain1.BringToFront();

        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            uC_orderMain1.Show();
            uC_orderMain1.BringToFront();
        }

        private void btnMaterials_Click(object sender, EventArgs e)
        {
            uC_MaterialsMain1.Show();
            uC_MaterialsMain1.BringToFront();


        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            uC_SupplierMain1.Show();
            uC_SupplierMain1.BringToFront();

        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            uC_ProductsMain1.Show();
            uC_ProductsMain1.BringToFront();

        }

        private void uC_WarehouseMain1_Load(object sender, EventArgs e)
        {

        }

        private void bunifuGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
