namespace _20260902_ComputadoraAdivina
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_superior = new System.Windows.Forms.Label();
            this.txt_Superior = new System.Windows.Forms.TextBox();
            this.lbl_inferior = new System.Windows.Forms.Label();
            this.txt_inferior = new System.Windows.Forms.TextBox();
            this.lbl_Computadora = new System.Windows.Forms.Label();
            this.txt_Computadora = new System.Windows.Forms.TextBox();
            this.lbl_intentos = new System.Windows.Forms.Label();
            this.txt_intentos = new System.Windows.Forms.TextBox();
            this.btn_Bajo = new System.Windows.Forms.Button();
            this.btn_altos = new System.Windows.Forms.Button();
            this.btn_Correcto = new System.Windows.Forms.Button();
            this.btn_iniciar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(282, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(278, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Computadora Adivina";
            // 
            // lbl_superior
            // 
            this.lbl_superior.AutoSize = true;
            this.lbl_superior.Location = new System.Drawing.Point(172, 97);
            this.lbl_superior.Name = "lbl_superior";
            this.lbl_superior.Size = new System.Drawing.Size(74, 15);
            this.lbl_superior.TabIndex = 1;
            this.lbl_superior.Text = "Lim Superior";
            // 
            // txt_Superior
            // 
            this.txt_Superior.Location = new System.Drawing.Point(304, 92);
            this.txt_Superior.Name = "txt_Superior";
            this.txt_Superior.Size = new System.Drawing.Size(100, 23);
            this.txt_Superior.TabIndex = 2;
            // 
            // lbl_inferior
            // 
            this.lbl_inferior.AutoSize = true;
            this.lbl_inferior.Location = new System.Drawing.Point(172, 136);
            this.lbl_inferior.Name = "lbl_inferior";
            this.lbl_inferior.Size = new System.Drawing.Size(71, 15);
            this.lbl_inferior.TabIndex = 3;
            this.lbl_inferior.Text = "Lim. Inferior";
            // 
            // txt_inferior
            // 
            this.txt_inferior.Location = new System.Drawing.Point(306, 133);
            this.txt_inferior.Name = "txt_inferior";
            this.txt_inferior.Size = new System.Drawing.Size(100, 23);
            this.txt_inferior.TabIndex = 4;
            // 
            // lbl_Computadora
            // 
            this.lbl_Computadora.AutoSize = true;
            this.lbl_Computadora.Location = new System.Drawing.Point(172, 182);
            this.lbl_Computadora.Name = "lbl_Computadora";
            this.lbl_Computadora.Size = new System.Drawing.Size(81, 15);
            this.lbl_Computadora.TabIndex = 5;
            this.lbl_Computadora.Text = "Computadora";
            // 
            // txt_Computadora
            // 
            this.txt_Computadora.Location = new System.Drawing.Point(304, 174);
            this.txt_Computadora.Name = "txt_Computadora";
            this.txt_Computadora.Size = new System.Drawing.Size(100, 23);
            this.txt_Computadora.TabIndex = 6;
            // 
            // lbl_intentos
            // 
            this.lbl_intentos.AutoSize = true;
            this.lbl_intentos.Location = new System.Drawing.Point(172, 214);
            this.lbl_intentos.Name = "lbl_intentos";
            this.lbl_intentos.Size = new System.Drawing.Size(50, 15);
            this.lbl_intentos.TabIndex = 7;
            this.lbl_intentos.Text = "Intentos";
            // 
            // txt_intentos
            // 
            this.txt_intentos.Location = new System.Drawing.Point(306, 214);
            this.txt_intentos.Name = "txt_intentos";
            this.txt_intentos.Size = new System.Drawing.Size(100, 23);
            this.txt_intentos.TabIndex = 8;
            // 
            // btn_Bajo
            // 
            this.btn_Bajo.Enabled = false;
            this.btn_Bajo.Location = new System.Drawing.Point(182, 267);
            this.btn_Bajo.Name = "btn_Bajo";
            this.btn_Bajo.Size = new System.Drawing.Size(75, 23);
            this.btn_Bajo.TabIndex = 9;
            this.btn_Bajo.Text = "Muy Bajo";
            this.btn_Bajo.UseVisualStyleBackColor = true;
            this.btn_Bajo.Click += new System.EventHandler(this.btn_Bajo_Click);
            // 
            // btn_altos
            // 
            this.btn_altos.Location = new System.Drawing.Point(304, 267);
            this.btn_altos.Name = "btn_altos";
            this.btn_altos.Size = new System.Drawing.Size(75, 23);
            this.btn_altos.TabIndex = 10;
            this.btn_altos.Text = "Muy Alto";
            this.btn_altos.UseVisualStyleBackColor = true;
            this.btn_altos.Click += new System.EventHandler(this.btn_altos_Click);
            // 
            // btn_Correcto
            // 
            this.btn_Correcto.Location = new System.Drawing.Point(428, 271);
            this.btn_Correcto.Name = "btn_Correcto";
            this.btn_Correcto.Size = new System.Drawing.Size(75, 23);
            this.btn_Correcto.TabIndex = 11;
            this.btn_Correcto.Text = "Correcto";
            this.btn_Correcto.UseVisualStyleBackColor = true;
            this.btn_Correcto.Click += new System.EventHandler(this.btn_Correcto_Click);
            // 
            // btn_iniciar
            // 
            this.btn_iniciar.Location = new System.Drawing.Point(455, 173);
            this.btn_iniciar.Name = "btn_iniciar";
            this.btn_iniciar.Size = new System.Drawing.Size(75, 23);
            this.btn_iniciar.TabIndex = 12;
            this.btn_iniciar.Text = "Iniciar";
            this.btn_iniciar.UseVisualStyleBackColor = true;
            this.btn_iniciar.Click += new System.EventHandler(this.btn_iniciar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_iniciar);
            this.Controls.Add(this.btn_Correcto);
            this.Controls.Add(this.btn_altos);
            this.Controls.Add(this.btn_Bajo);
            this.Controls.Add(this.txt_intentos);
            this.Controls.Add(this.lbl_intentos);
            this.Controls.Add(this.txt_Computadora);
            this.Controls.Add(this.lbl_Computadora);
            this.Controls.Add(this.txt_inferior);
            this.Controls.Add(this.lbl_inferior);
            this.Controls.Add(this.txt_Superior);
            this.Controls.Add(this.lbl_superior);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label lbl_superior;
        private TextBox txt_Superior;
        private Label lbl_inferior;
        private TextBox txt_inferior;
        private Label lbl_Computadora;
        private TextBox txt_Computadora;
        private Label lbl_intentos;
        private TextBox txt_intentos;
        private Button btn_Bajo;
        private Button btn_altos;
        private Button btn_Correcto;
        private Button btn_iniciar;
    }
}