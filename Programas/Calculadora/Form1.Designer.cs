namespace _20280824_Calculadora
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
            this.lbl_Titulo = new System.Windows.Forms.Label();
            this.lbl_num1 = new System.Windows.Forms.Label();
            this.txt_num1 = new System.Windows.Forms.TextBox();
            this.lbl_num2 = new System.Windows.Forms.Label();
            this.txt_num2 = new System.Windows.Forms.TextBox();
            this.lbl_res = new System.Windows.Forms.Label();
            this.txt_res = new System.Windows.Forms.TextBox();
            this.btn_sumar = new System.Windows.Forms.Button();
            this.btn_Restar = new System.Windows.Forms.Button();
            this.txt_oper = new System.Windows.Forms.TextBox();
            this.btn_Calcular = new System.Windows.Forms.Button();
            this.cb_oper = new System.Windows.Forms.ComboBox();
            this.btn_Calcular_CB = new System.Windows.Forms.Button();
            this.btn_Calc_SW = new System.Windows.Forms.Button();
            this.btn_Calc_CB_SW = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Titulo
            // 
            this.lbl_Titulo.AutoSize = true;
            this.lbl_Titulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbl_Titulo.Location = new System.Drawing.Point(302, 33);
            this.lbl_Titulo.Name = "lbl_Titulo";
            this.lbl_Titulo.Size = new System.Drawing.Size(158, 37);
            this.lbl_Titulo.TabIndex = 0;
            this.lbl_Titulo.Text = "Calculadora";
            // 
            // lbl_num1
            // 
            this.lbl_num1.AutoSize = true;
            this.lbl_num1.Location = new System.Drawing.Point(175, 117);
            this.lbl_num1.Name = "lbl_num1";
            this.lbl_num1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_num1.Size = new System.Drawing.Size(40, 15);
            this.lbl_num1.TabIndex = 1;
            this.lbl_num1.Text = "Num1";
            // 
            // txt_num1
            // 
            this.txt_num1.Location = new System.Drawing.Point(260, 109);
            this.txt_num1.Name = "txt_num1";
            this.txt_num1.Size = new System.Drawing.Size(100, 23);
            this.txt_num1.TabIndex = 2;
            // 
            // lbl_num2
            // 
            this.lbl_num2.AutoSize = true;
            this.lbl_num2.Location = new System.Drawing.Point(175, 154);
            this.lbl_num2.Name = "lbl_num2";
            this.lbl_num2.Size = new System.Drawing.Size(40, 15);
            this.lbl_num2.TabIndex = 3;
            this.lbl_num2.Text = "Num2";
            // 
            // txt_num2
            // 
            this.txt_num2.Location = new System.Drawing.Point(260, 151);
            this.txt_num2.Name = "txt_num2";
            this.txt_num2.Size = new System.Drawing.Size(100, 23);
            this.txt_num2.TabIndex = 4;
            // 
            // lbl_res
            // 
            this.lbl_res.AutoSize = true;
            this.lbl_res.Location = new System.Drawing.Point(175, 198);
            this.lbl_res.Name = "lbl_res";
            this.lbl_res.Size = new System.Drawing.Size(25, 15);
            this.lbl_res.TabIndex = 5;
            this.lbl_res.Text = "Res";
            // 
            // txt_res
            // 
            this.txt_res.Location = new System.Drawing.Point(260, 195);
            this.txt_res.Name = "txt_res";
            this.txt_res.Size = new System.Drawing.Size(100, 23);
            this.txt_res.TabIndex = 6;
            // 
            // btn_sumar
            // 
            this.btn_sumar.Location = new System.Drawing.Point(182, 259);
            this.btn_sumar.Name = "btn_sumar";
            this.btn_sumar.Size = new System.Drawing.Size(75, 23);
            this.btn_sumar.TabIndex = 7;
            this.btn_sumar.Text = "Sumar";
            this.btn_sumar.UseVisualStyleBackColor = true;
            this.btn_sumar.Click += new System.EventHandler(this.btn_sumar_Click);
            // 
            // btn_Restar
            // 
            this.btn_Restar.Location = new System.Drawing.Point(285, 259);
            this.btn_Restar.Name = "btn_Restar";
            this.btn_Restar.Size = new System.Drawing.Size(75, 23);
            this.btn_Restar.TabIndex = 8;
            this.btn_Restar.Text = "Restar";
            this.btn_Restar.UseVisualStyleBackColor = true;
            this.btn_Restar.Click += new System.EventHandler(this.btn_Restar_Click);
            // 
            // txt_oper
            // 
            this.txt_oper.Location = new System.Drawing.Point(115, 134);
            this.txt_oper.Name = "txt_oper";
            this.txt_oper.Size = new System.Drawing.Size(44, 23);
            this.txt_oper.TabIndex = 9;
            // 
            // btn_Calcular
            // 
            this.btn_Calcular.Location = new System.Drawing.Point(182, 305);
            this.btn_Calcular.Name = "btn_Calcular";
            this.btn_Calcular.Size = new System.Drawing.Size(75, 23);
            this.btn_Calcular.TabIndex = 10;
            this.btn_Calcular.Text = "Calcular";
            this.btn_Calcular.UseVisualStyleBackColor = true;
            this.btn_Calcular.Click += new System.EventHandler(this.btn_Calcular_Click);
            // 
            // cb_oper
            // 
            this.cb_oper.FormattingEnabled = true;
            this.cb_oper.Items.AddRange(new object[] {
            "+",
            "-",
            "*",
            "/"});
            this.cb_oper.Location = new System.Drawing.Point(115, 172);
            this.cb_oper.Name = "cb_oper";
            this.cb_oper.Size = new System.Drawing.Size(44, 23);
            this.cb_oper.TabIndex = 11;
            // 
            // btn_Calcular_CB
            // 
            this.btn_Calcular_CB.Location = new System.Drawing.Point(287, 302);
            this.btn_Calcular_CB.Name = "btn_Calcular_CB";
            this.btn_Calcular_CB.Size = new System.Drawing.Size(75, 23);
            this.btn_Calcular_CB.TabIndex = 12;
            this.btn_Calcular_CB.Text = "Calcular_CB";
            this.btn_Calcular_CB.UseVisualStyleBackColor = true;
            this.btn_Calcular_CB.Click += new System.EventHandler(this.btn_Calcular_CB_Click);
            // 
            // btn_Calc_SW
            // 
            this.btn_Calc_SW.Location = new System.Drawing.Point(186, 342);
            this.btn_Calc_SW.Name = "btn_Calc_SW";
            this.btn_Calc_SW.Size = new System.Drawing.Size(75, 23);
            this.btn_Calc_SW.TabIndex = 13;
            this.btn_Calc_SW.Text = "Calc_Sw";
            this.btn_Calc_SW.UseVisualStyleBackColor = true;
            this.btn_Calc_SW.Click += new System.EventHandler(this.btn_Calc_SW_Click);
            // 
            // btn_Calc_CB_SW
            // 
            this.btn_Calc_CB_SW.Location = new System.Drawing.Point(285, 342);
            this.btn_Calc_CB_SW.Name = "btn_Calc_CB_SW";
            this.btn_Calc_CB_SW.Size = new System.Drawing.Size(75, 23);
            this.btn_Calc_CB_SW.TabIndex = 14;
            this.btn_Calc_CB_SW.Text = "Calc_CB_SW";
            this.btn_Calc_CB_SW.UseVisualStyleBackColor = true;
            this.btn_Calc_CB_SW.Click += new System.EventHandler(this.btn_Calc_CB_SW_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_Calc_CB_SW);
            this.Controls.Add(this.btn_Calc_SW);
            this.Controls.Add(this.btn_Calcular_CB);
            this.Controls.Add(this.cb_oper);
            this.Controls.Add(this.btn_Calcular);
            this.Controls.Add(this.txt_oper);
            this.Controls.Add(this.btn_Restar);
            this.Controls.Add(this.btn_sumar);
            this.Controls.Add(this.txt_res);
            this.Controls.Add(this.lbl_res);
            this.Controls.Add(this.txt_num2);
            this.Controls.Add(this.lbl_num2);
            this.Controls.Add(this.txt_num1);
            this.Controls.Add(this.lbl_num1);
            this.Controls.Add(this.lbl_Titulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lbl_Titulo;
        private Label lbl_num1;
        private TextBox txt_num1;
        private Label lbl_num2;
        private TextBox txt_num2;
        private Label lbl_res;
        private TextBox txt_res;
        private Button btn_sumar;
        private Button btn_Restar;
        private TextBox txt_oper;
        private Button btn_Calcular;
        private ComboBox cb_oper;
        private Button btn_Calcular_CB;
        private Button btn_Calc_SW;
        private Button btn_Calc_CB_SW;
    }
}