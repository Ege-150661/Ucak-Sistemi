namespace NTP_UçakBiletSatışSistemi_Performans
{
    partial class UM_Ucak_Modelleri_Listele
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
            this.txtGeriDön = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtGeriDön
            // 
            this.txtGeriDön.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtGeriDön.Location = new System.Drawing.Point(-128, 26);
            this.txtGeriDön.Name = "txtGeriDön";
            this.txtGeriDön.Size = new System.Drawing.Size(1230, 55);
            this.txtGeriDön.TabIndex = 54;
            this.txtGeriDön.Text = "Geri Dön";
            this.txtGeriDön.UseVisualStyleBackColor = true;
            this.txtGeriDön.Click += new System.EventHandler(this.txtGeriDön_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 120);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(975, 372);
            this.panel1.TabIndex = 53;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(975, 372);
            this.dataGridView1.TabIndex = 44;
            // 
            // UM_Ucak_Modelleri_Listele
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(975, 492);
            this.Controls.Add(this.txtGeriDön);
            this.Controls.Add(this.panel1);
            this.MaximumSize = new System.Drawing.Size(991, 531);
            this.MinimumSize = new System.Drawing.Size(991, 531);
            this.Name = "UM_Ucak_Modelleri_Listele";
            this.Text = "UM_Ucak_Modelleri_Listele";
            this.Load += new System.EventHandler(this.UM_Ucak_Modelleri_Listele_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button txtGeriDön;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}