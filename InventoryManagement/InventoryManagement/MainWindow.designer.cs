namespace InventoryManagement
{
    partial class MainWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
            this.button1 = new System.Windows.Forms.Button();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.timerButtonCollapse = new System.Windows.Forms.Timer(this.components);
            this.timerDepartmentCollapse = new System.Windows.Forms.Timer(this.components);
            this.btnWarehouse = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnMaterials = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnSuppliers = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnOrder = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.bunifuGradientPanel1 = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.uC_WarehouseMain1 = new InventoryManagement.UserControlls.UC_WarehouseMain();
            this.uC_ProductsMain1 = new InventoryManagement.UserControlls.UC_ProductsMain();
            this.uC_inventoryMain2 = new InventoryManagement.UserControlls.UC_inventoryMain();
            this.uC_SupplierMain1 = new InventoryManagement.UserControlls.UC_SupplierMain();
            this.uC_MaterialsMain1 = new InventoryManagement.UserControlls.UC_MaterialsMain();
            this.uC_inventoryMain1 = new InventoryManagement.UserControlls.UC_inventoryMain();
            this.uC_orderMain1 = new InventoryManagement.UserControlls.UC_orderMain();
            this.uC_viewOrders1 = new InventoryManagement.UserControlls.SubUserConOne.UC_viewOrders();
            this.uC_inventoryMain3 = new InventoryManagement.UserControlls.UC_inventoryMain();
            this.uC_MaterialsMain2 = new InventoryManagement.UserControlls.UC_MaterialsMain();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.bunifuGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.panel1.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(804, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(44, 30);
            this.button1.TabIndex = 1;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 20;
            this.bunifuElipse1.TargetControl = this;
            // 
            // timerButtonCollapse
            // 
            this.timerButtonCollapse.Interval = 1;
            this.timerButtonCollapse.Tick += new System.EventHandler(this.timerButtonCollapse_Tick);
            // 
            // timerDepartmentCollapse
            // 
            this.timerDepartmentCollapse.Interval = 1;
            this.timerDepartmentCollapse.Tick += new System.EventHandler(this.timerDepartmentCollapse_Tick);
            // 
            // btnWarehouse
            // 
            this.btnWarehouse.BackColor = System.Drawing.Color.Transparent;
            this.btnWarehouse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWarehouse.FlatAppearance.BorderSize = 3;
            this.btnWarehouse.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnWarehouse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnWarehouse.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnWarehouse.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWarehouse.Location = new System.Drawing.Point(3, 3);
            this.btnWarehouse.Name = "btnWarehouse";
            this.btnWarehouse.Size = new System.Drawing.Size(176, 32);
            this.btnWarehouse.TabIndex = 2;
            this.btnWarehouse.Text = "Warehouse";
            this.btnWarehouse.UseVisualStyleBackColor = false;
            this.btnWarehouse.Click += new System.EventHandler(this.btnCources_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel1.Controls.Add(this.btnWarehouse);
            this.flowLayoutPanel1.Controls.Add(this.btnMaterials);
            this.flowLayoutPanel1.Controls.Add(this.btnProducts);
            this.flowLayoutPanel1.Controls.Add(this.btnSuppliers);
            this.flowLayoutPanel1.Controls.Add(this.btnInventory);
            this.flowLayoutPanel1.Controls.Add(this.btnOrder);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(29, 172);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(181, 274);
            this.flowLayoutPanel1.TabIndex = 2;
            // 
            // btnMaterials
            // 
            this.btnMaterials.BackColor = System.Drawing.Color.Transparent;
            this.btnMaterials.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaterials.FlatAppearance.BorderSize = 3;
            this.btnMaterials.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnMaterials.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMaterials.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMaterials.Location = new System.Drawing.Point(3, 41);
            this.btnMaterials.Name = "btnMaterials";
            this.btnMaterials.Size = new System.Drawing.Size(176, 32);
            this.btnMaterials.TabIndex = 3;
            this.btnMaterials.Text = "Materials";
            this.btnMaterials.UseVisualStyleBackColor = false;
            this.btnMaterials.Click += new System.EventHandler(this.btnMaterials_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.BackColor = System.Drawing.Color.Transparent;
            this.btnProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProducts.FlatAppearance.BorderSize = 3;
            this.btnProducts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnProducts.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProducts.Location = new System.Drawing.Point(3, 79);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(176, 32);
            this.btnProducts.TabIndex = 4;
            this.btnProducts.Text = "Products";
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnSuppliers
            // 
            this.btnSuppliers.BackColor = System.Drawing.Color.Transparent;
            this.btnSuppliers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuppliers.FlatAppearance.BorderSize = 3;
            this.btnSuppliers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSuppliers.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuppliers.Location = new System.Drawing.Point(3, 117);
            this.btnSuppliers.Name = "btnSuppliers";
            this.btnSuppliers.Size = new System.Drawing.Size(176, 32);
            this.btnSuppliers.TabIndex = 5;
            this.btnSuppliers.Text = "Suppliers";
            this.btnSuppliers.UseVisualStyleBackColor = false;
            this.btnSuppliers.Click += new System.EventHandler(this.btnSuppliers_Click);
            // 
            // btnInventory
            // 
            this.btnInventory.BackColor = System.Drawing.Color.Transparent;
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.FlatAppearance.BorderSize = 3;
            this.btnInventory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnInventory.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInventory.Location = new System.Drawing.Point(3, 155);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(176, 32);
            this.btnInventory.TabIndex = 2;
            this.btnInventory.Text = "Inventory";
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += new System.EventHandler(this.btnDepartment_Click_1);
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.Transparent;
            this.btnOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOrder.FlatAppearance.BorderSize = 3;
            this.btnOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOrder.Font = new System.Drawing.Font("Constantia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrder.Location = new System.Drawing.Point(3, 193);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(176, 32);
            this.btnOrder.TabIndex = 1;
            this.btnOrder.Text = "Order";
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(31, 522);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(36, 29);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(73, 522);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(36, 29);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(115, 522);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(36, 29);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 5;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(157, 522);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(36, 29);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 6;
            this.pictureBox4.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(61, 497);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "All rights reserved";
            // 
            // bunifuGradientPanel1
            // 
            this.bunifuGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel1.BackgroundImage")));
            this.bunifuGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox5);
            this.bunifuGradientPanel1.Controls.Add(this.flowLayoutPanel1);
            this.bunifuGradientPanel1.Controls.Add(this.label1);
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox4);
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox1);
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox3);
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox2);
            this.bunifuGradientPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.bunifuGradientPanel1.GradientBottomLeft = System.Drawing.Color.Black;
            this.bunifuGradientPanel1.GradientBottomRight = System.Drawing.Color.White;
            this.bunifuGradientPanel1.GradientTopLeft = System.Drawing.Color.Black;
            this.bunifuGradientPanel1.GradientTopRight = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.bunifuGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            this.bunifuGradientPanel1.Quality = 10;
            this.bunifuGradientPanel1.Size = new System.Drawing.Size(234, 561);
            this.bunifuGradientPanel1.TabIndex = 8;
            this.bunifuGradientPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.bunifuGradientPanel1_Paint);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(31, 12);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(179, 101);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 8;
            this.pictureBox5.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(234, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(860, 35);
            this.panel1.TabIndex = 9;
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.uC_WarehouseMain1);
            this.panelMain.Controls.Add(this.uC_ProductsMain1);
            this.panelMain.Controls.Add(this.uC_inventoryMain2);
            this.panelMain.Controls.Add(this.uC_SupplierMain1);
            this.panelMain.Controls.Add(this.uC_MaterialsMain1);
            this.panelMain.Controls.Add(this.uC_inventoryMain1);
            this.panelMain.Controls.Add(this.uC_orderMain1);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(234, 35);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(860, 526);
            this.panelMain.TabIndex = 10;
            // 
            // uC_WarehouseMain1
            // 
            this.uC_WarehouseMain1.Location = new System.Drawing.Point(0, 0);
            this.uC_WarehouseMain1.Name = "uC_WarehouseMain1";
            this.uC_WarehouseMain1.Size = new System.Drawing.Size(860, 526);
            this.uC_WarehouseMain1.TabIndex = 6;
            this.uC_WarehouseMain1.Load += new System.EventHandler(this.uC_WarehouseMain1_Load);
            // 
            // uC_ProductsMain1
            // 
            this.uC_ProductsMain1.Location = new System.Drawing.Point(0, 0);
            this.uC_ProductsMain1.Name = "uC_ProductsMain1";
            this.uC_ProductsMain1.Size = new System.Drawing.Size(860, 526);
            this.uC_ProductsMain1.TabIndex = 5;
            // 
            // uC_inventoryMain2
            // 
            this.uC_inventoryMain2.Location = new System.Drawing.Point(0, 0);
            this.uC_inventoryMain2.Name = "uC_inventoryMain2";
            this.uC_inventoryMain2.Size = new System.Drawing.Size(860, 526);
            this.uC_inventoryMain2.TabIndex = 4;
            // 
            // uC_SupplierMain1
            // 
            this.uC_SupplierMain1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(227)))), ((int)(((byte)(227)))));
            this.uC_SupplierMain1.Location = new System.Drawing.Point(0, 0);
            this.uC_SupplierMain1.Name = "uC_SupplierMain1";
            this.uC_SupplierMain1.Size = new System.Drawing.Size(860, 526);
            this.uC_SupplierMain1.TabIndex = 3;
            // 
            // uC_MaterialsMain1
            // 
            this.uC_MaterialsMain1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(227)))), ((int)(((byte)(227)))));
            this.uC_MaterialsMain1.Location = new System.Drawing.Point(0, 0);
            this.uC_MaterialsMain1.Name = "uC_MaterialsMain1";
            this.uC_MaterialsMain1.Size = new System.Drawing.Size(860, 526);
            this.uC_MaterialsMain1.TabIndex = 2;
            // 
            // uC_inventoryMain1
            // 
            this.uC_inventoryMain1.Location = new System.Drawing.Point(0, 0);
            this.uC_inventoryMain1.Name = "uC_inventoryMain1";
            this.uC_inventoryMain1.Size = new System.Drawing.Size(860, 526);
            this.uC_inventoryMain1.TabIndex = 1;
            // 
            // uC_orderMain1
            // 
            this.uC_orderMain1.Location = new System.Drawing.Point(0, 0);
            this.uC_orderMain1.Name = "uC_orderMain1";
            this.uC_orderMain1.Size = new System.Drawing.Size(860, 526);
            this.uC_orderMain1.TabIndex = 0;
            // 
            // uC_viewOrders1
            // 
            this.uC_viewOrders1.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.uC_viewOrders1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.uC_viewOrders1.Location = new System.Drawing.Point(0, 0);
            this.uC_viewOrders1.Name = "uC_viewOrders1";
            this.uC_viewOrders1.Size = new System.Drawing.Size(689, 526);
            this.uC_viewOrders1.TabIndex = 11;
            // 
            // uC_inventoryMain3
            // 
            this.uC_inventoryMain3.Location = new System.Drawing.Point(8, 8);
            this.uC_inventoryMain3.Name = "uC_inventoryMain3";
            this.uC_inventoryMain3.Size = new System.Drawing.Size(860, 526);
            this.uC_inventoryMain3.TabIndex = 12;
            // 
            // uC_MaterialsMain2
            // 
            this.uC_MaterialsMain2.BackColor = System.Drawing.SystemColors.Control;
            this.uC_MaterialsMain2.Location = new System.Drawing.Point(16, 16);
            this.uC_MaterialsMain2.Name = "uC_MaterialsMain2";
            this.uC_MaterialsMain2.Size = new System.Drawing.Size(860, 526);
            this.uC_MaterialsMain2.TabIndex = 13;
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1094, 561);
            this.Controls.Add(this.uC_MaterialsMain2);
            this.Controls.Add(this.uC_inventoryMain3);
            this.Controls.Add(this.uC_viewOrders1);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.bunifuGradientPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainWindow";
            this.Text = "MainWindow";
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.bunifuGradientPanel1.ResumeLayout(false);
            this.bunifuGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Timer timerButtonCollapse;
        private System.Windows.Forms.Timer timerDepartmentCollapse;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnWarehouse;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private Bunifu.Framework.UI.BunifuGradientPanel bunifuGradientPanel1;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Button btnMaterials;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnSuppliers;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panel1;
        private UserControlls.UC_orderMain uC_orderMain1;
        private UserControlls.UC_inventoryMain uC_inventoryMain1;
        private UserControlls.UC_MaterialsMain uC_MaterialsMain1;
        private UserControlls.UC_SupplierMain uC_SupplierMain1;
        private UserControlls.UC_inventoryMain uC_inventoryMain2;
        private UserControlls.UC_ProductsMain uC_ProductsMain1;
        private UserControlls.UC_WarehouseMain uC_WarehouseMain1;
        private UserControlls.UC_MaterialsMain uC_MaterialsMain2;
        private UserControlls.UC_inventoryMain uC_inventoryMain3;
        private UserControlls.SubUserConOne.UC_viewOrders uC_viewOrders1;
    }
}