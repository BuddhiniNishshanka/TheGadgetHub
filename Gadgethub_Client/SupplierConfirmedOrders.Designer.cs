namespace Gadgethub_Client
{
    partial class SupplierConfirmedOrders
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
            this.dgvSupplierConfirmedOrders = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplierConfirmedOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSupplierConfirmedOrders
            // 
            this.dgvSupplierConfirmedOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSupplierConfirmedOrders.Location = new System.Drawing.Point(27, 119);
            this.dgvSupplierConfirmedOrders.Name = "dgvSupplierConfirmedOrders";
            this.dgvSupplierConfirmedOrders.RowHeadersWidth = 51;
            this.dgvSupplierConfirmedOrders.RowTemplate.Height = 24;
            this.dgvSupplierConfirmedOrders.Size = new System.Drawing.Size(1256, 256);
            this.dgvSupplierConfirmedOrders.TabIndex = 0;
            this.dgvSupplierConfirmedOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSupplierConfirmedOrders_CellContentClick);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Ivory;
            this.btnBack.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBack.Location = new System.Drawing.Point(1174, 428);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(109, 38);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(517, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(293, 38);
            this.label1.TabIndex = 2;
            this.label1.Text = "Confirmed Orders";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // SupplierConfirmedOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1348, 513);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dgvSupplierConfirmedOrders);
            this.Name = "SupplierConfirmedOrders";
            this.Text = "SupplierConfirmedOrders";
            this.Load += new System.EventHandler(this.SupplierConfirmedOrders_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplierConfirmedOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSupplierConfirmedOrders;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label label1;
    }
}