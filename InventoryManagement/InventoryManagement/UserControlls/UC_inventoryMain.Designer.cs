namespace InventoryManagement.UserControlls
{
    partial class UC_inventoryMain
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
            this.dataGridViewInvAvailableMat = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewInvAvailableProd = new System.Windows.Forms.DataGridView();
            this.dataGridViewWIPP = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInvAvailableMat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInvAvailableProd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWIPP)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewInvAvailableMat
            // 
            this.dataGridViewInvAvailableMat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewInvAvailableMat.Location = new System.Drawing.Point(26, 71);
            this.dataGridViewInvAvailableMat.Name = "dataGridViewInvAvailableMat";
            this.dataGridViewInvAvailableMat.Size = new System.Drawing.Size(805, 206);
            this.dataGridViewInvAvailableMat.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 30);
            this.label1.TabIndex = 67;
            this.label1.Text = "Inventory";
            // 
            // dataGridViewInvAvailableProd
            // 
            this.dataGridViewInvAvailableProd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewInvAvailableProd.Location = new System.Drawing.Point(26, 316);
            this.dataGridViewInvAvailableProd.Name = "dataGridViewInvAvailableProd";
            this.dataGridViewInvAvailableProd.Size = new System.Drawing.Size(387, 184);
            this.dataGridViewInvAvailableProd.TabIndex = 69;
            // 
            // dataGridViewWIPP
            // 
            this.dataGridViewWIPP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewWIPP.Location = new System.Drawing.Point(444, 316);
            this.dataGridViewWIPP.Name = "dataGridViewWIPP";
            this.dataGridViewWIPP.Size = new System.Drawing.Size(387, 184);
            this.dataGridViewWIPP.TabIndex = 70;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.Location = new System.Drawing.Point(23, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 17);
            this.label2.TabIndex = 71;
            this.label2.Text = "Available Materials";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label4.Location = new System.Drawing.Point(23, 293);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 17);
            this.label4.TabIndex = 71;
            this.label4.Text = "Available Products";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Location = new System.Drawing.Point(446, 293);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(167, 17);
            this.label5.TabIndex = 72;
            this.label5.Text = "Work In Process Products";
            // 
            // UC_inventoryMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridViewWIPP);
            this.Controls.Add(this.dataGridViewInvAvailableProd);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewInvAvailableMat);
            this.Name = "UC_inventoryMain";
            this.Size = new System.Drawing.Size(860, 526);
            this.Load += new System.EventHandler(this.UC_inventoryMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInvAvailableMat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInvAvailableProd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWIPP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewInvAvailableMat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewInvAvailableProd;
        private System.Windows.Forms.DataGridView dataGridViewWIPP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}
