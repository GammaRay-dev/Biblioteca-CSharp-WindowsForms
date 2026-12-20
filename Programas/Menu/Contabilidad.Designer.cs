namespace _20261123_Menu
{
    partial class Contabilidad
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
            this.label1 = new System.Windows.Forms.Label();
            this.txt_mensaje = new System.Windows.Forms.TextBox();
            this.btn_hola = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(229, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(359, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "MODULO DE CONTABILIDAD";
            // 
            // txt_mensaje
            // 
            this.txt_mensaje.Location = new System.Drawing.Point(271, 146);
            this.txt_mensaje.Name = "txt_mensaje";
            this.txt_mensaje.Size = new System.Drawing.Size(100, 23);
            this.txt_mensaje.TabIndex = 1;
            // 
            // btn_hola
            // 
            this.btn_hola.Location = new System.Drawing.Point(281, 194);
            this.btn_hola.Name = "btn_hola";
            this.btn_hola.Size = new System.Drawing.Size(75, 23);
            this.btn_hola.TabIndex = 2;
            this.btn_hola.Text = "Hola";
            this.btn_hola.UseVisualStyleBackColor = true;
            this.btn_hola.Click += new System.EventHandler(this.btn_hola_Click);
            // 
            // Contabilidad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_hola);
            this.Controls.Add(this.txt_mensaje);
            this.Controls.Add(this.label1);
            this.Name = "Contabilidad";
            this.Text = "Contabilidad";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private TextBox txt_mensaje;
        private Button btn_hola;
    }
}