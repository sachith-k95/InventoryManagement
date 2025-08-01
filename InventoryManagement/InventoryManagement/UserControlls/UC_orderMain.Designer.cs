namespace InventoryManagement.UserControlls
{
    partial class UC_orderMain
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOrdDel = new System.Windows.Forms.Button();
            this.btnOrdUpdate = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.comboBoxOrdOrder = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtOrdQuantity = new System.Windows.Forms.TextBox();
            this.txtOrdPrice = new System.Windows.Forms.TextBox();
            this.txtOrdDeleDate = new System.Windows.Forms.TextBox();
            this.txtOrdCusName = new System.Windows.Forms.TextBox();
            this.txtOrdOrderID = new System.Windows.Forms.TextBox();
            this.dataGridViewOrd = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrd)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.btnOrdDel);
            this.panel1.Controls.Add(this.btnOrdUpdate);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.comboBoxOrdOrder);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtOrdQuantity);
            this.panel1.Controls.Add(this.txtOrdPrice);
            this.panel1.Controls.Add(this.txtOrdDeleDate);
            this.panel1.Controls.Add(this.txtOrdCusName);
            this.panel1.Controls.Add(this.txtOrdOrderID);
            this.panel1.Controls.Add(this.dataGridViewOrd);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(860, 526);
            this.panel1.TabIndex = 3;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnOrdDel
            // 
            this.btnOrdDel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.btnOrdDel.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnOrdDel.FlatAppearance.BorderSize = 0;
            this.btnOrdDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrdDel.Font = new System.Drawing.Font("Copperplate Gothic Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrdDel.ForeColor = System.Drawing.Color.Black;
            this.btnOrdDel.Location = new System.Drawing.Point(693, 417);
            this.btnOrdDel.Name = "btnOrdDel";
            this.btnOrdDel.Size = new System.Drawing.Size(150, 26);
            this.btnOrdDel.TabIndex = 42;
            this.btnOrdDel.Text = "Delete";
            this.btnOrdDel.UseVisualStyleBackColor = false;
            this.btnOrdDel.Click += new System.EventHandler(this.btnOrdDel_Click);
            // 
            // btnOrdUpdate
            // 
            this.btnOrdUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(158)))), ((int)(((byte)(0)))));
            this.btnOrdUpdate.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnOrdUpdate.FlatAppearance.BorderSize = 0;
            this.btnOrdUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrdUpdate.Font = new System.Drawing.Font("Copperplate Gothic Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrdUpdate.ForeColor = System.Drawing.Color.Black;
            this.btnOrdUpdate.Location = new System.Drawing.Point(693, 449);
            this.btnOrdUpdate.Name = "btnOrdUpdate";
            this.btnOrdUpdate.Size = new System.Drawing.Size(150, 45);
            this.btnOrdUpdate.TabIndex = 41;
            this.btnOrdUpdate.Text = "Update";
            this.btnOrdUpdate.UseVisualStyleBackColor = false;
            this.btnOrdUpdate.Click += new System.EventHandler(this.btnOrdUpdate_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(181)))), ((int)(((byte)(0)))));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Copperplate Gothic Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(435, 111);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(223, 54);
            this.button2.TabIndex = 40;
            this.button2.Text = "Submit";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkOrange;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Copperplate Gothic Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(435, 65);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(223, 32);
            this.button1.TabIndex = 39;
            this.button1.Text = "Test Order";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // comboBoxOrdOrder
            // 
            this.comboBoxOrdOrder.FormattingEnabled = true;
            this.comboBoxOrdOrder.Location = new System.Drawing.Point(240, 99);
            this.comboBoxOrdOrder.Name = "comboBoxOrdOrder";
            this.comboBoxOrdOrder.Size = new System.Drawing.Size(151, 21);
            this.comboBoxOrdOrder.TabIndex = 38;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(157, 100);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(68, 16);
            this.label8.TabIndex = 37;
            this.label8.Text = "Product :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(119, 209);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 16);
            this.label7.TabIndex = 36;
            this.label7.Text = "Delevery Date :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(132, 186);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 16);
            this.label6.TabIndex = 35;
            this.label6.Text = "Price (Total) :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(152, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 16);
            this.label5.TabIndex = 34;
            this.label5.Text = "Quantity :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(104, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 16);
            this.label4.TabIndex = 33;
            this.label4.Text = "Customer Name :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(157, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 16);
            this.label3.TabIndex = 32;
            this.label3.Text = "OrderID :";
            // 
            // txtOrdQuantity
            // 
            this.txtOrdQuantity.Location = new System.Drawing.Point(240, 156);
            this.txtOrdQuantity.Name = "txtOrdQuantity";
            this.txtOrdQuantity.Size = new System.Drawing.Size(151, 20);
            this.txtOrdQuantity.TabIndex = 31;
            // 
            // txtOrdPrice
            // 
            this.txtOrdPrice.Location = new System.Drawing.Point(240, 182);
            this.txtOrdPrice.Name = "txtOrdPrice";
            this.txtOrdPrice.Size = new System.Drawing.Size(151, 20);
            this.txtOrdPrice.TabIndex = 30;
            // 
            // txtOrdDeleDate
            // 
            this.txtOrdDeleDate.Location = new System.Drawing.Point(240, 208);
            this.txtOrdDeleDate.Name = "txtOrdDeleDate";
            this.txtOrdDeleDate.Size = new System.Drawing.Size(151, 20);
            this.txtOrdDeleDate.TabIndex = 29;
            // 
            // txtOrdCusName
            // 
            this.txtOrdCusName.Location = new System.Drawing.Point(240, 130);
            this.txtOrdCusName.Name = "txtOrdCusName";
            this.txtOrdCusName.Size = new System.Drawing.Size(151, 20);
            this.txtOrdCusName.TabIndex = 28;
            // 
            // txtOrdOrderID
            // 
            this.txtOrdOrderID.Location = new System.Drawing.Point(240, 72);
            this.txtOrdOrderID.Name = "txtOrdOrderID";
            this.txtOrdOrderID.Size = new System.Drawing.Size(151, 20);
            this.txtOrdOrderID.TabIndex = 27;
            // 
            // dataGridViewOrd
            // 
            this.dataGridViewOrd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrd.Location = new System.Drawing.Point(60, 281);
            this.dataGridViewOrd.Name = "dataGridViewOrd";
            this.dataGridViewOrd.Size = new System.Drawing.Size(627, 213);
            this.dataGridViewOrd.TabIndex = 26;
            this.dataGridViewOrd.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewOrd_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(43, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 30);
            this.label1.TabIndex = 22;
            this.label1.Text = "View and Place Orders";
            // 
            // UC_orderMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "UC_orderMain";
            this.Size = new System.Drawing.Size(860, 526);
            this.Load += new System.EventHandler(this.UC_orderMain_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrd)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnOrdDel;
        private System.Windows.Forms.Button btnOrdUpdate;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox comboBoxOrdOrder;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtOrdQuantity;
        private System.Windows.Forms.TextBox txtOrdPrice;
        private System.Windows.Forms.TextBox txtOrdDeleDate;
        private System.Windows.Forms.TextBox txtOrdCusName;
        private System.Windows.Forms.TextBox txtOrdOrderID;
        private System.Windows.Forms.DataGridView dataGridViewOrd;
        private System.Windows.Forms.Label label1;
    }
}
