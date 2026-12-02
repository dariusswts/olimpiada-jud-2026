namespace SpiralaTheodorus
{
    partial class Spirala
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
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblNumar = new System.Windows.Forms.Label();
            this.picSpirala = new System.Windows.Forms.PictureBox();
            this.txtNumar = new System.Windows.Forms.TextBox();
            this.chkMargini = new System.Windows.Forms.CheckBox();
            this.chkUmplere = new System.Windows.Forms.CheckBox();
            this.chkEtichete = new System.Windows.Forms.CheckBox();
            this.btnDeseneaza = new System.Windows.Forms.Button();
            this.btnReseteaza = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picSpirala)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(362, 25);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(35, 13);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "label1";
            // 
            // lblNumar
            // 
            this.lblNumar.AutoSize = true;
            this.lblNumar.Location = new System.Drawing.Point(746, 160);
            this.lblNumar.Name = "lblNumar";
            this.lblNumar.Size = new System.Drawing.Size(143, 13);
            this.lblNumar.TabIndex = 1;
            this.lblNumar.Text = "Stabiliți numărul de triunghiuri";
            // 
            // picSpirala
            // 
            this.picSpirala.BackColor = System.Drawing.Color.White;
            this.picSpirala.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picSpirala.Location = new System.Drawing.Point(20, 50);
            this.picSpirala.Name = "picSpirala";
            this.picSpirala.Size = new System.Drawing.Size(600, 600);
            this.picSpirala.TabIndex = 2;
            this.picSpirala.TabStop = false;
            // 
            // txtNumar
            // 
            this.txtNumar.Location = new System.Drawing.Point(769, 176);
            this.txtNumar.Name = "txtNumar";
            this.txtNumar.Size = new System.Drawing.Size(100, 20);
            this.txtNumar.TabIndex = 3;
            this.txtNumar.Text = "17";
            // 
            // chkMargini
            // 
            this.chkMargini.AutoSize = true;
            this.chkMargini.Location = new System.Drawing.Point(769, 235);
            this.chkMargini.Name = "chkMargini";
            this.chkMargini.Size = new System.Drawing.Size(60, 17);
            this.chkMargini.TabIndex = 4;
            this.chkMargini.Text = "Margini";
            this.chkMargini.UseVisualStyleBackColor = true;
            // 
            // chkUmplere
            // 
            this.chkUmplere.AutoSize = true;
            this.chkUmplere.Location = new System.Drawing.Point(769, 305);
            this.chkUmplere.Name = "chkUmplere";
            this.chkUmplere.Size = new System.Drawing.Size(65, 17);
            this.chkUmplere.TabIndex = 5;
            this.chkUmplere.Text = "Umplere";
            this.chkUmplere.UseVisualStyleBackColor = true;
            // 
            // chkEtichete
            // 
            this.chkEtichete.AutoSize = true;
            this.chkEtichete.Location = new System.Drawing.Point(769, 382);
            this.chkEtichete.Name = "chkEtichete";
            this.chkEtichete.Size = new System.Drawing.Size(65, 17);
            this.chkEtichete.TabIndex = 6;
            this.chkEtichete.Text = "Etichete";
            this.chkEtichete.UseVisualStyleBackColor = true;
            this.chkEtichete.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // btnDeseneaza
            // 
            this.btnDeseneaza.Location = new System.Drawing.Point(769, 443);
            this.btnDeseneaza.Name = "btnDeseneaza";
            this.btnDeseneaza.Size = new System.Drawing.Size(75, 23);
            this.btnDeseneaza.TabIndex = 7;
            this.btnDeseneaza.Text = "Deseneaza";
            this.btnDeseneaza.UseVisualStyleBackColor = true;
            // 
            // btnReseteaza
            // 
            this.btnReseteaza.Location = new System.Drawing.Point(769, 524);
            this.btnReseteaza.Name = "btnReseteaza";
            this.btnReseteaza.Size = new System.Drawing.Size(75, 23);
            this.btnReseteaza.TabIndex = 8;
            this.btnReseteaza.Text = "Reseteaza";
            this.btnReseteaza.UseVisualStyleBackColor = true;
            // 
            // Spirala
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 761);
            this.Controls.Add(this.btnReseteaza);
            this.Controls.Add(this.btnDeseneaza);
            this.Controls.Add(this.chkEtichete);
            this.Controls.Add(this.chkUmplere);
            this.Controls.Add(this.chkMargini);
            this.Controls.Add(this.txtNumar);
            this.Controls.Add(this.picSpirala);
            this.Controls.Add(this.lblNumar);
            this.Controls.Add(this.lblEmail);
            this.Name = "Spirala";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Spirala";
            ((System.ComponentModel.ISupportInitialize)(this.picSpirala)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblNumar;
        private System.Windows.Forms.PictureBox picSpirala;
        private System.Windows.Forms.TextBox txtNumar;
        private System.Windows.Forms.CheckBox chkMargini;
        private System.Windows.Forms.CheckBox chkUmplere;
        private System.Windows.Forms.CheckBox chkEtichete;
        private System.Windows.Forms.Button btnDeseneaza;
        private System.Windows.Forms.Button btnReseteaza;
    }
}