namespace _20260921_Boton_Color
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
            this.btn_Boton1 = new System.Windows.Forms.Button();
            this.btn_Semaforo = new System.Windows.Forms.Button();
            this.btn_Boton3 = new System.Windows.Forms.Button();
            this.btn_Boton4 = new System.Windows.Forms.Button();
            this.txt_Color = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(288, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Color de Botones";
            // 
            // btn_Boton1
            // 
            this.btn_Boton1.Location = new System.Drawing.Point(191, 145);
            this.btn_Boton1.Name = "btn_Boton1";
            this.btn_Boton1.Size = new System.Drawing.Size(75, 23);
            this.btn_Boton1.TabIndex = 1;
            this.btn_Boton1.Text = "Boton1";
            this.btn_Boton1.UseVisualStyleBackColor = true;
            this.btn_Boton1.Click += new System.EventHandler(this.btn_Boton1_Click);
            // 
            // btn_Semaforo
            // 
            this.btn_Semaforo.BackColor = System.Drawing.Color.Green;
            this.btn_Semaforo.Location = new System.Drawing.Point(361, 142);
            this.btn_Semaforo.Name = "btn_Semaforo";
            this.btn_Semaforo.Size = new System.Drawing.Size(75, 23);
            this.btn_Semaforo.TabIndex = 2;
            this.btn_Semaforo.Text = "Semaforo";
            this.btn_Semaforo.UseVisualStyleBackColor = false;
            this.btn_Semaforo.Click += new System.EventHandler(this.btn_Semaforo_Click);
            // 
            // btn_Boton3
            // 
            this.btn_Boton3.Location = new System.Drawing.Point(498, 142);
            this.btn_Boton3.Name = "btn_Boton3";
            this.btn_Boton3.Size = new System.Drawing.Size(75, 23);
            this.btn_Boton3.TabIndex = 3;
            this.btn_Boton3.Text = "Boton3";
            this.btn_Boton3.UseVisualStyleBackColor = true;
            this.btn_Boton3.Click += new System.EventHandler(this.btn_Boton3_Click);
            // 
            // btn_Boton4
            // 
            this.btn_Boton4.Location = new System.Drawing.Point(190, 211);
            this.btn_Boton4.Name = "btn_Boton4";
            this.btn_Boton4.Size = new System.Drawing.Size(75, 23);
            this.btn_Boton4.TabIndex = 4;
            this.btn_Boton4.Text = "Button4";
            this.btn_Boton4.UseVisualStyleBackColor = true;
            this.btn_Boton4.Click += new System.EventHandler(this.btn_Boton4_Click);
            // 
            // txt_Color
            // 
            this.txt_Color.Location = new System.Drawing.Point(194, 250);
            this.txt_Color.Name = "txt_Color";
            this.txt_Color.Size = new System.Drawing.Size(100, 23);
            this.txt_Color.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txt_Color);
            this.Controls.Add(this.btn_Boton4);
            this.Controls.Add(this.btn_Boton3);
            this.Controls.Add(this.btn_Semaforo);
            this.Controls.Add(this.btn_Boton1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Button btn_Boton1;
        private Button btn_Semaforo;
        private Button btn_Boton3;
        private Button btn_Boton4;
        private TextBox txt_Color;
    }
}