namespace Decorator
{
    partial class Form1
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
            this.lbPrice = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btReser = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btAddSauce = new System.Windows.Forms.Button();
            this.btAddPotato = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbPrice.Location = new System.Drawing.Point(495, 24);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(86, 31);
            this.lbPrice.TabIndex = 99;
            this.lbPrice.Text = "label1";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(492, 76);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(216, 351);
            this.textBox1.TabIndex = 2;
            this.textBox1.TabStop = false;
            // 
            // btReser
            // 
            this.btReser.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btReser.Location = new System.Drawing.Point(734, 76);
            this.btReser.Name = "btReser";
            this.btReser.Size = new System.Drawing.Size(114, 59);
            this.btReser.TabIndex = 2;
            this.btReser.Text = "Reset";
            this.btReser.UseVisualStyleBackColor = true;
            this.btReser.Click += new System.EventHandler(this.btReset_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(25, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(428, 380);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btAddSauce
            // 
            this.btAddSauce.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btAddSauce.Location = new System.Drawing.Point(734, 141);
            this.btAddSauce.Name = "btAddSauce";
            this.btAddSauce.Size = new System.Drawing.Size(114, 59);
            this.btAddSauce.TabIndex = 0;
            this.btAddSauce.Text = "Sauce";
            this.btAddSauce.UseVisualStyleBackColor = true;
            this.btAddSauce.Click += new System.EventHandler(this.btAddSauce_Click);
            // 
            // btAddPotato
            // 
            this.btAddPotato.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btAddPotato.Location = new System.Drawing.Point(734, 206);
            this.btAddPotato.Name = "btAddPotato";
            this.btAddPotato.Size = new System.Drawing.Size(114, 59);
            this.btAddPotato.TabIndex = 1;
            this.btAddPotato.Text = "Potato";
            this.btAddPotato.UseVisualStyleBackColor = true;
            this.btAddPotato.Click += new System.EventHandler(this.btAddPotato_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 450);
            this.Controls.Add(this.btAddPotato);
            this.Controls.Add(this.btAddSauce);
            this.Controls.Add(this.btReser);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lbPrice);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btReser;
        private System.Windows.Forms.Button btAddSauce;
        private System.Windows.Forms.Button btAddPotato;
    }
}

