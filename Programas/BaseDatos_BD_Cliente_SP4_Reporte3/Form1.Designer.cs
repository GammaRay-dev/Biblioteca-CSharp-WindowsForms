namespace _20261026_BaseDatos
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
            this.btn_listar = new System.Windows.Forms.Button();
            this.lbl_titulo = new System.Windows.Forms.Label();
            this.lst_cliente = new System.Windows.Forms.ListBox();
            this.lbl_cedula = new System.Windows.Forms.Label();
            this.txt_cedula = new System.Windows.Forms.TextBox();
            this.lbl_nombre = new System.Windows.Forms.Label();
            this.txt_nombre = new System.Windows.Forms.TextBox();
            this.lbl_apellido = new System.Windows.Forms.Label();
            this.txt_apellido = new System.Windows.Forms.TextBox();
            this.btn_buscar = new System.Windows.Forms.Button();
            this.btn_agregar = new System.Windows.Forms.Button();
            this.btn_modificar = new System.Windows.Forms.Button();
            this.btn_eliminar = new System.Windows.Forms.Button();
            this.dgv_Cliente = new System.Windows.Forms.DataGridView();
            this.btn_listar2 = new System.Windows.Forms.Button();
            this.lbl_provincia = new System.Windows.Forms.Label();
            this.cb_provincia = new System.Windows.Forms.ComboBox();
            this.btn_provincia = new System.Windows.Forms.Button();
            this.btn_reporte = new System.Windows.Forms.Button();
            this.lbl_distrito = new System.Windows.Forms.Label();
            this.cb_distrito = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cliente)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_listar
            // 
            this.btn_listar.Location = new System.Drawing.Point(76, 85);
            this.btn_listar.Name = "btn_listar";
            this.btn_listar.Size = new System.Drawing.Size(75, 23);
            this.btn_listar.TabIndex = 0;
            this.btn_listar.Text = "Listar";
            this.btn_listar.UseVisualStyleBackColor = true;
            this.btn_listar.Click += new System.EventHandler(this.btn_listar_Click);
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbl_titulo.Location = new System.Drawing.Point(274, 34);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(184, 37);
            this.lbl_titulo.TabIndex = 1;
            this.lbl_titulo.Text = "Base de Datos";
            // 
            // lst_cliente
            // 
            this.lst_cliente.FormattingEnabled = true;
            this.lst_cliente.ItemHeight = 15;
            this.lst_cliente.Location = new System.Drawing.Point(46, 140);
            this.lst_cliente.Name = "lst_cliente";
            this.lst_cliente.Size = new System.Drawing.Size(184, 94);
            this.lst_cliente.TabIndex = 2;
            // 
            // lbl_cedula
            // 
            this.lbl_cedula.AutoSize = true;
            this.lbl_cedula.Location = new System.Drawing.Point(318, 143);
            this.lbl_cedula.Name = "lbl_cedula";
            this.lbl_cedula.Size = new System.Drawing.Size(44, 15);
            this.lbl_cedula.TabIndex = 3;
            this.lbl_cedula.Text = "Cedula";
            // 
            // txt_cedula
            // 
            this.txt_cedula.Location = new System.Drawing.Point(415, 135);
            this.txt_cedula.Name = "txt_cedula";
            this.txt_cedula.Size = new System.Drawing.Size(100, 23);
            this.txt_cedula.TabIndex = 4;
            // 
            // lbl_nombre
            // 
            this.lbl_nombre.AutoSize = true;
            this.lbl_nombre.Location = new System.Drawing.Point(323, 182);
            this.lbl_nombre.Name = "lbl_nombre";
            this.lbl_nombre.Size = new System.Drawing.Size(51, 15);
            this.lbl_nombre.TabIndex = 5;
            this.lbl_nombre.Text = "Nombre";
            // 
            // txt_nombre
            // 
            this.txt_nombre.Location = new System.Drawing.Point(418, 179);
            this.txt_nombre.Name = "txt_nombre";
            this.txt_nombre.Size = new System.Drawing.Size(100, 23);
            this.txt_nombre.TabIndex = 6;
            // 
            // lbl_apellido
            // 
            this.lbl_apellido.AutoSize = true;
            this.lbl_apellido.Location = new System.Drawing.Point(324, 223);
            this.lbl_apellido.Name = "lbl_apellido";
            this.lbl_apellido.Size = new System.Drawing.Size(49, 15);
            this.lbl_apellido.TabIndex = 7;
            this.lbl_apellido.Text = "apellido";
            // 
            // txt_apellido
            // 
            this.txt_apellido.Location = new System.Drawing.Point(418, 220);
            this.txt_apellido.Name = "txt_apellido";
            this.txt_apellido.Size = new System.Drawing.Size(100, 23);
            this.txt_apellido.TabIndex = 8;
            // 
            // btn_buscar
            // 
            this.btn_buscar.Location = new System.Drawing.Point(557, 134);
            this.btn_buscar.Name = "btn_buscar";
            this.btn_buscar.Size = new System.Drawing.Size(75, 23);
            this.btn_buscar.TabIndex = 9;
            this.btn_buscar.Text = "Buscar";
            this.btn_buscar.UseVisualStyleBackColor = true;
            this.btn_buscar.Click += new System.EventHandler(this.btn_buscar_Click);
            // 
            // btn_agregar
            // 
            this.btn_agregar.Location = new System.Drawing.Point(561, 181);
            this.btn_agregar.Name = "btn_agregar";
            this.btn_agregar.Size = new System.Drawing.Size(75, 23);
            this.btn_agregar.TabIndex = 10;
            this.btn_agregar.Text = "Agregar";
            this.btn_agregar.UseVisualStyleBackColor = true;
            this.btn_agregar.Click += new System.EventHandler(this.btn_agregar_Click);
            // 
            // btn_modificar
            // 
            this.btn_modificar.Location = new System.Drawing.Point(566, 222);
            this.btn_modificar.Name = "btn_modificar";
            this.btn_modificar.Size = new System.Drawing.Size(75, 23);
            this.btn_modificar.TabIndex = 11;
            this.btn_modificar.Text = "Modificar";
            this.btn_modificar.UseVisualStyleBackColor = true;
            this.btn_modificar.Click += new System.EventHandler(this.btn_modificar_Click);
            // 
            // btn_eliminar
            // 
            this.btn_eliminar.Location = new System.Drawing.Point(573, 264);
            this.btn_eliminar.Name = "btn_eliminar";
            this.btn_eliminar.Size = new System.Drawing.Size(75, 23);
            this.btn_eliminar.TabIndex = 12;
            this.btn_eliminar.Text = "Eliminar";
            this.btn_eliminar.UseVisualStyleBackColor = true;
            this.btn_eliminar.Click += new System.EventHandler(this.btn_eliminar_Click);
            // 
            // dgv_Cliente
            // 
            this.dgv_Cliente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Cliente.Location = new System.Drawing.Point(46, 320);
            this.dgv_Cliente.Name = "dgv_Cliente";
            this.dgv_Cliente.RowTemplate.Height = 25;
            this.dgv_Cliente.Size = new System.Drawing.Size(440, 150);
            this.dgv_Cliente.TabIndex = 13;
            // 
            // btn_listar2
            // 
            this.btn_listar2.Location = new System.Drawing.Point(46, 291);
            this.btn_listar2.Name = "btn_listar2";
            this.btn_listar2.Size = new System.Drawing.Size(75, 23);
            this.btn_listar2.TabIndex = 14;
            this.btn_listar2.Text = "Listar2";
            this.btn_listar2.UseVisualStyleBackColor = true;
            this.btn_listar2.Click += new System.EventHandler(this.btn_listar2_Click);
            // 
            // lbl_provincia
            // 
            this.lbl_provincia.AutoSize = true;
            this.lbl_provincia.Location = new System.Drawing.Point(329, 255);
            this.lbl_provincia.Name = "lbl_provincia";
            this.lbl_provincia.Size = new System.Drawing.Size(56, 15);
            this.lbl_provincia.TabIndex = 15;
            this.lbl_provincia.Text = "provincia";
            // 
            // cb_provincia
            // 
            this.cb_provincia.FormattingEnabled = true;
            this.cb_provincia.Location = new System.Drawing.Point(418, 255);
            this.cb_provincia.Name = "cb_provincia";
            this.cb_provincia.Size = new System.Drawing.Size(109, 23);
            this.cb_provincia.TabIndex = 16;
            this.cb_provincia.SelectedIndexChanged += new System.EventHandler(this.cb_provincia_SelectedIndexChanged);
            // 
            // btn_provincia
            // 
            this.btn_provincia.Location = new System.Drawing.Point(573, 304);
            this.btn_provincia.Name = "btn_provincia";
            this.btn_provincia.Size = new System.Drawing.Size(75, 23);
            this.btn_provincia.TabIndex = 17;
            this.btn_provincia.Text = "Provincia";
            this.btn_provincia.UseVisualStyleBackColor = true;
            this.btn_provincia.Click += new System.EventHandler(this.btn_provincia_Click);
            // 
            // btn_reporte
            // 
            this.btn_reporte.Location = new System.Drawing.Point(577, 343);
            this.btn_reporte.Name = "btn_reporte";
            this.btn_reporte.Size = new System.Drawing.Size(75, 23);
            this.btn_reporte.TabIndex = 18;
            this.btn_reporte.Text = "Reporte";
            this.btn_reporte.UseVisualStyleBackColor = true;
            this.btn_reporte.Click += new System.EventHandler(this.btn_reporte_Click);
            // 
            // lbl_distrito
            // 
            this.lbl_distrito.AutoSize = true;
            this.lbl_distrito.Location = new System.Drawing.Point(329, 291);
            this.lbl_distrito.Name = "lbl_distrito";
            this.lbl_distrito.Size = new System.Drawing.Size(45, 15);
            this.lbl_distrito.TabIndex = 19;
            this.lbl_distrito.Text = "Distrito";
            // 
            // cb_distrito
            // 
            this.cb_distrito.FormattingEnabled = true;
            this.cb_distrito.Location = new System.Drawing.Point(415, 288);
            this.cb_distrito.Name = "cb_distrito";
            this.cb_distrito.Size = new System.Drawing.Size(121, 23);
            this.cb_distrito.TabIndex = 20;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 572);
            this.Controls.Add(this.cb_distrito);
            this.Controls.Add(this.lbl_distrito);
            this.Controls.Add(this.btn_reporte);
            this.Controls.Add(this.btn_provincia);
            this.Controls.Add(this.cb_provincia);
            this.Controls.Add(this.lbl_provincia);
            this.Controls.Add(this.btn_listar2);
            this.Controls.Add(this.dgv_Cliente);
            this.Controls.Add(this.btn_eliminar);
            this.Controls.Add(this.btn_modificar);
            this.Controls.Add(this.btn_agregar);
            this.Controls.Add(this.btn_buscar);
            this.Controls.Add(this.txt_apellido);
            this.Controls.Add(this.lbl_apellido);
            this.Controls.Add(this.txt_nombre);
            this.Controls.Add(this.lbl_nombre);
            this.Controls.Add(this.txt_cedula);
            this.Controls.Add(this.lbl_cedula);
            this.Controls.Add(this.lst_cliente);
            this.Controls.Add(this.lbl_titulo);
            this.Controls.Add(this.btn_listar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cliente)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btn_listar;
        private Label lbl_titulo;
        private ListBox lst_cliente;
        private Label lbl_cedula;
        private TextBox txt_cedula;
        private Label lbl_nombre;
        private TextBox txt_nombre;
        private Label lbl_apellido;
        private TextBox txt_apellido;
        private Button btn_buscar;
        private Button btn_agregar;
        private Button btn_modificar;
        private Button btn_eliminar;
        private DataGridView dgv_Cliente;
        private Button btn_listar2;
        private Label lbl_provincia;
        private ComboBox cb_provincia;
        private Button btn_provincia;
        private Button btn_reporte;
        private Label lbl_distrito;
        private ComboBox cb_distrito;
    }
}