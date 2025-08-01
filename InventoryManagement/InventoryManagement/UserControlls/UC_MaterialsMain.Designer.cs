namespace InventoryManagement.UserControlls
{
    partial class UC_MaterialsMain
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnMatDel = new System.Windows.Forms.Button();
            this.btnMatUpdate = new System.Windows.Forms.Button();
            this.dataGridViewMaterial = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panelMaterialOrder = new System.Windows.Forms.Panel();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtMatName = new System.Windows.Forms.TextBox();
            this.comboBoxMatSup = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.comboBoxMatWare = new System.Windows.Forms.ComboBox();
            this.comboBoxSupplier = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.btnMatSubmit = new System.Windows.Forms.Button();
            this.txtName = new System.Windows.Forms.Label();
            this.comboBoxOrder = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMatEXP = new System.Windows.Forms.TextBox();
            this.txtMatQuan = new System.Windows.Forms.TextBox();
            this.txtMatMFD = new System.Windows.Forms.TextBox();
            this.txtMatPrice = new System.Windows.Forms.TextBox();
            this.txtMID = new System.Windows.Forms.TextBox();
            this.txtMatDevDate = new System.Windows.Forms.TextBox();
            this.txtOrderID = new System.Windows.Forms.TextBox();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMaterial)).BeginInit();
            this.panelMaterialOrder.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMatDel
            // 
            this.btnMatDel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnMatDel.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnMatDel.FlatAppearance.BorderSize = 0;
            this.btnMatDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMatDel.Font = new System.Drawing.Font("Copperplate Gothic Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMatDel.ForeColor = System.Drawing.Color.Black;
            this.btnMatDel.Location = new System.Drawing.Point(696, 414);
            this.btnMatDel.Name = "btnMatDel";
            this.btnMatDel.Size = new System.Drawing.Size(150, 26);
            this.btnMatDel.TabIndex = 63;
            this.btnMatDel.Text = "Delete";
            this.btnMatDel.UseVisualStyleBackColor = false;
            this.btnMatDel.Click += new System.EventHandler(this.btnMatDel_Click);
            // 
            // btnMatUpdate
            // 
            this.btnMatUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(158)))), ((int)(((byte)(0)))));
            this.btnMatUpdate.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnMatUpdate.FlatAppearance.BorderSize = 0;
            this.btnMatUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMatUpdate.Font = new System.Drawing.Font("Copperplate Gothic Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMatUpdate.ForeColor = System.Drawing.Color.Black;
            this.btnMatUpdate.Location = new System.Drawing.Point(696, 446);
            this.btnMatUpdate.Name = "btnMatUpdate";
            this.btnMatUpdate.Size = new System.Drawing.Size(150, 45);
            this.btnMatUpdate.TabIndex = 62;
            this.btnMatUpdate.Text = "Update";
            this.btnMatUpdate.UseVisualStyleBackColor = false;
            this.btnMatUpdate.Click += new System.EventHandler(this.btnMatUpdate_Click);
            // 
            // dataGridViewMaterial
            // 
            this.dataGridViewMaterial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMaterial.Location = new System.Drawing.Point(63, 319);
            this.dataGridViewMaterial.Name = "dataGridViewMaterial";
            this.dataGridViewMaterial.Size = new System.Drawing.Size(627, 163);
            this.dataGridViewMaterial.TabIndex = 47;
            this.dataGridViewMaterial.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewMaterial_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(316, 30);
            this.label1.TabIndex = 43;
            this.label1.Text = "View and Place Materials";
            // 
            // panelMaterialOrder
            // 
            this.panelMaterialOrder.BackColor = System.Drawing.Color.White;
            this.panelMaterialOrder.Controls.Add(this.label15);
            this.panelMaterialOrder.Controls.Add(this.label14);
            this.panelMaterialOrder.Controls.Add(this.textBox1);
            this.panelMaterialOrder.Controls.Add(this.txtMatName);
            this.panelMaterialOrder.Controls.Add(this.comboBoxMatSup);
            this.panelMaterialOrder.Controls.Add(this.button1);
            this.panelMaterialOrder.Controls.Add(this.comboBoxMatWare);
            this.panelMaterialOrder.Controls.Add(this.comboBoxSupplier);
            this.panelMaterialOrder.Controls.Add(this.label16);
            this.panelMaterialOrder.Controls.Add(this.btnMatSubmit);
            this.panelMaterialOrder.Controls.Add(this.txtName);
            this.panelMaterialOrder.Controls.Add(this.comboBoxOrder);
            this.panelMaterialOrder.Controls.Add(this.label13);
            this.panelMaterialOrder.Controls.Add(this.label8);
            this.panelMaterialOrder.Controls.Add(this.label12);
            this.panelMaterialOrder.Controls.Add(this.label7);
            this.panelMaterialOrder.Controls.Add(this.label11);
            this.panelMaterialOrder.Controls.Add(this.label6);
            this.panelMaterialOrder.Controls.Add(this.label10);
            this.panelMaterialOrder.Controls.Add(this.label5);
            this.panelMaterialOrder.Controls.Add(this.label9);
            this.panelMaterialOrder.Controls.Add(this.label4);
            this.panelMaterialOrder.Controls.Add(this.label3);
            this.panelMaterialOrder.Controls.Add(this.txtMatEXP);
            this.panelMaterialOrder.Controls.Add(this.txtMatQuan);
            this.panelMaterialOrder.Controls.Add(this.txtMatMFD);
            this.panelMaterialOrder.Controls.Add(this.txtMatPrice);
            this.panelMaterialOrder.Controls.Add(this.txtMID);
            this.panelMaterialOrder.Controls.Add(this.txtMatDevDate);
            this.panelMaterialOrder.Controls.Add(this.txtOrderID);
            this.panelMaterialOrder.Location = new System.Drawing.Point(89, 33);
            this.panelMaterialOrder.Name = "panelMaterialOrder";
            this.panelMaterialOrder.Size = new System.Drawing.Size(717, 271);
            this.panelMaterialOrder.TabIndex = 64;
            this.panelMaterialOrder.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMaterialOrder_Paint);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Consolas", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.SystemColors.Desktop;
            this.label15.Location = new System.Drawing.Point(435, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(214, 24);
            this.label15.TabIndex = 80;
            this.label15.Text = "Add New Materials";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Consolas", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.Desktop;
            this.label14.Location = new System.Drawing.Point(95, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(190, 24);
            this.label14.TabIndex = 79;
            this.label14.Text = "Order Materials";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(474, 78);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(151, 20);
            this.textBox1.TabIndex = 78;
            // 
            // txtMatName
            // 
            this.txtMatName.Location = new System.Drawing.Point(474, 52);
            this.txtMatName.Name = "txtMatName";
            this.txtMatName.Size = new System.Drawing.Size(151, 20);
            this.txtMatName.TabIndex = 78;
            // 
            // comboBoxMatSup
            // 
            this.comboBoxMatSup.FormattingEnabled = true;
            this.comboBoxMatSup.Location = new System.Drawing.Point(474, 131);
            this.comboBoxMatSup.Name = "comboBoxMatSup";
            this.comboBoxMatSup.Size = new System.Drawing.Size(151, 21);
            this.comboBoxMatSup.TabIndex = 77;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(181)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Copperplate Gothic Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(426, 225);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(223, 26);
            this.button1.TabIndex = 76;
            this.button1.Text = "Submit";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // comboBoxMatWare
            // 
            this.comboBoxMatWare.FormattingEnabled = true;
            this.comboBoxMatWare.Location = new System.Drawing.Point(474, 104);
            this.comboBoxMatWare.Name = "comboBoxMatWare";
            this.comboBoxMatWare.Size = new System.Drawing.Size(151, 21);
            this.comboBoxMatWare.TabIndex = 75;
            // 
            // comboBoxSupplier
            // 
            this.comboBoxSupplier.FormattingEnabled = true;
            this.comboBoxSupplier.Location = new System.Drawing.Point(134, 99);
            this.comboBoxSupplier.Name = "comboBoxSupplier";
            this.comboBoxSupplier.Size = new System.Drawing.Size(151, 21);
            this.comboBoxSupplier.TabIndex = 75;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(386, 82);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(73, 16);
            this.label16.TabIndex = 72;
            this.label16.Text = "Quantity :";
            // 
            // btnMatSubmit
            // 
            this.btnMatSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(181)))), ((int)(((byte)(0)))));
            this.btnMatSubmit.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnMatSubmit.FlatAppearance.BorderSize = 0;
            this.btnMatSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMatSubmit.Font = new System.Drawing.Font("Copperplate Gothic Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMatSubmit.ForeColor = System.Drawing.Color.Black;
            this.btnMatSubmit.Location = new System.Drawing.Point(62, 208);
            this.btnMatSubmit.Name = "btnMatSubmit";
            this.btnMatSubmit.Size = new System.Drawing.Size(223, 26);
            this.btnMatSubmit.TabIndex = 74;
            this.btnMatSubmit.Text = "Submit";
            this.btnMatSubmit.UseVisualStyleBackColor = false;
            this.btnMatSubmit.Click += new System.EventHandler(this.btnMatSubmit_Click);
            // 
            // txtName
            // 
            this.txtName.AutoSize = true;
            this.txtName.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(405, 51);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(53, 16);
            this.txtName.TabIndex = 72;
            this.txtName.Text = "Name :";
            // 
            // comboBoxOrder
            // 
            this.comboBoxOrder.FormattingEnabled = true;
            this.comboBoxOrder.Location = new System.Drawing.Point(134, 72);
            this.comboBoxOrder.Name = "comboBoxOrder";
            this.comboBoxOrder.Size = new System.Drawing.Size(151, 21);
            this.comboBoxOrder.TabIndex = 73;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(412, 162);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(44, 16);
            this.label13.TabIndex = 71;
            this.label13.Text = "MFD :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(65, 72);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 16);
            this.label8.TabIndex = 72;
            this.label8.Text = "Order :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(417, 189);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(39, 16);
            this.label12.TabIndex = 70;
            this.label12.Text = "EXP :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(13, 155);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 16);
            this.label7.TabIndex = 71;
            this.label7.Text = "Delevery Date :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(371, 105);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(88, 16);
            this.label11.TabIndex = 69;
            this.label11.Text = "Warehouse :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(26, 184);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 16);
            this.label6.TabIndex = 70;
            this.label6.Text = "Price (Total) :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(388, 129);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(71, 16);
            this.label10.TabIndex = 68;
            this.label10.Text = "Supplier :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(46, 129);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 16);
            this.label5.TabIndex = 69;
            this.label5.Text = "Quantity :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(378, 28);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 16);
            this.label9.TabIndex = 67;
            this.label9.Text = "MaterialID :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(46, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 16);
            this.label4.TabIndex = 68;
            this.label4.Text = "Supplier :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(51, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 16);
            this.label3.TabIndex = 67;
            this.label3.Text = "OrderID :";
            // 
            // txtMatEXP
            // 
            this.txtMatEXP.Location = new System.Drawing.Point(474, 185);
            this.txtMatEXP.Name = "txtMatEXP";
            this.txtMatEXP.Size = new System.Drawing.Size(151, 20);
            this.txtMatEXP.TabIndex = 65;
            // 
            // txtMatQuan
            // 
            this.txtMatQuan.Location = new System.Drawing.Point(134, 125);
            this.txtMatQuan.Name = "txtMatQuan";
            this.txtMatQuan.Size = new System.Drawing.Size(151, 20);
            this.txtMatQuan.TabIndex = 66;
            // 
            // txtMatMFD
            // 
            this.txtMatMFD.Location = new System.Drawing.Point(474, 159);
            this.txtMatMFD.Name = "txtMatMFD";
            this.txtMatMFD.Size = new System.Drawing.Size(151, 20);
            this.txtMatMFD.TabIndex = 64;
            // 
            // txtMatPrice
            // 
            this.txtMatPrice.Location = new System.Drawing.Point(134, 180);
            this.txtMatPrice.Name = "txtMatPrice";
            this.txtMatPrice.Size = new System.Drawing.Size(151, 20);
            this.txtMatPrice.TabIndex = 65;
            // 
            // txtMID
            // 
            this.txtMID.Location = new System.Drawing.Point(474, 27);
            this.txtMID.Name = "txtMID";
            this.txtMID.Size = new System.Drawing.Size(151, 20);
            this.txtMID.TabIndex = 62;
            // 
            // txtMatDevDate
            // 
            this.txtMatDevDate.Location = new System.Drawing.Point(134, 154);
            this.txtMatDevDate.Name = "txtMatDevDate";
            this.txtMatDevDate.Size = new System.Drawing.Size(151, 20);
            this.txtMatDevDate.TabIndex = 64;
            // 
            // txtOrderID
            // 
            this.txtOrderID.Location = new System.Drawing.Point(134, 48);
            this.txtOrderID.Name = "txtOrderID";
            this.txtOrderID.Size = new System.Drawing.Size(151, 20);
            this.txtOrderID.TabIndex = 62;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 20;
            this.bunifuElipse1.TargetControl = this.panelMaterialOrder;
            // 
            // UC_MaterialsMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.panelMaterialOrder);
            this.Controls.Add(this.btnMatDel);
            this.Controls.Add(this.btnMatUpdate);
            this.Controls.Add(this.dataGridViewMaterial);
            this.Controls.Add(this.label1);
            this.Name = "UC_MaterialsMain";
            this.Size = new System.Drawing.Size(860, 526);
            this.Load += new System.EventHandler(this.UC_MaterialsMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMaterial)).EndInit();
            this.panelMaterialOrder.ResumeLayout(false);
            this.panelMaterialOrder.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnMatDel;
        private System.Windows.Forms.Button btnMatUpdate;
        private System.Windows.Forms.DataGridView dataGridViewMaterial;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelMaterialOrder;
        private System.Windows.Forms.Button btnMatSubmit;
        private System.Windows.Forms.ComboBox comboBoxOrder;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMatQuan;
        private System.Windows.Forms.TextBox txtMatPrice;
        private System.Windows.Forms.TextBox txtMatDevDate;
        private System.Windows.Forms.TextBox txtOrderID;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.ComboBox comboBoxSupplier;
        private System.Windows.Forms.TextBox txtMatName;
        private System.Windows.Forms.ComboBox comboBoxMatSup;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox comboBoxMatWare;
        private System.Windows.Forms.Label txtName;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMatEXP;
        private System.Windows.Forms.TextBox txtMatMFD;
        private System.Windows.Forms.TextBox txtMID;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label16;
    }
}
