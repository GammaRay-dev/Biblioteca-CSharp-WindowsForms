using Microsoft.Data.SqlClient;


namespace _20261026_BaseDatos
{
    public partial class Form1 : Form
    {
        private Cliente cliente = new Cliente();
        public Form1()
        {
            InitializeComponent();
            //cb_provincia.Items.Clear();
            cb_provincia.DataSource = cliente.listarProvincia();
            cb_provincia.DisplayMember = "descripcion";
            cb_provincia.ValueMember = "codigo";

            cb_distrito.DataSource = cliente.listarDistrito("00");
            cb_distrito.DisplayMember = "descripcion";
            cb_distrito.ValueMember = "codigo";
        }

        private void btn_listar_Click(object sender, EventArgs e)
        {
            string cedula = "", nombre = "", apellido = "";
            string sql = "", conexion="";

            BD bd = new BD();

            try
            {
                //conexion = @"Data Source=DESKTOP-JUHQR2B\SQLEXPRESS;Initial Catalog=20262_1gs221;User=20261gs221;Password=20261gs221;Integrated Security=True;TrustServerCertificate=True;";
                //SqlConnection conn = new SqlConnection(conexion);
                //conn.Open();
                sql = "Select * from cliente order by cedula";
                bd.ExecuteReader(sql);
                //SqlCommand cmd = new SqlCommand(sql, conn);
                //SqlDataReader reader = cmd.ExecuteReader();
                lst_cliente.Items.Clear();
                while(bd.Read())
                {
                    //cedula = reader["cedula"].ToString();
                    cedula = bd.leerCampo("cedula");
                    //nombre = reader["nombre"].ToString();
                    nombre = bd.leerCampo("nombre");
                    //apellido = reader["apellido"].ToString();
                    apellido = bd.leerCampo("apellido");
                    lst_cliente.Items.Add(cedula + "  " + nombre + "  " + apellido);
                }
                //conn.Close();
                bd.cerrar();
            }
            catch(Exception ex)
            {
                MessageBox.Show("error " + ex.Message);
            }
        }

        private void btn_buscar_Click(object sender, EventArgs e)
        {
            cliente.buscar(txt_cedula.Text);
            pasar_cliente_a_txt();

        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            pasar_txt_a_cliente();
            cliente.agregar();
            dgv_Cliente.DataSource = cliente.listar();
        }

        private void btn_modificar_Click(object sender, EventArgs e)
        {
            pasar_txt_a_cliente();
            cliente.modificar();

        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            pasar_txt_a_cliente();
            cliente.eliminar();
        }

        private void pasar_txt_a_cliente()
        {
            cliente.CEDULA = txt_cedula.Text;
            cliente.NOMBRE = txt_nombre.Text;
            cliente.APELLIDO = txt_apellido.Text;
            cliente.PROVINCIA = cb_provincia.SelectedValue.ToString();
        }

        private void pasar_cliente_a_txt()
        {
            txt_cedula.Text = cliente.CEDULA;
            txt_nombre.Text = cliente.NOMBRE;
            txt_apellido.Text = cliente.APELLIDO;
            cb_provincia.SelectedValue = cliente.PROVINCIA;
        }

        private void btn_listar2_Click(object sender, EventArgs e)
        {
            dgv_Cliente.DataSource = cliente.listar();
        }

        private void btn_provincia_Click(object sender, EventArgs e)
        {
            lst_cliente.Items.Add(cb_provincia.Text);
            lst_cliente.Items.Add(cb_provincia.SelectedValue);
        }

        private void btn_reporte_Click(object sender, EventArgs e)
        {
            Reporte reporte = new Reporte(cliente.listar(txt_nombre.Text));
            reporte.Show();
        }

        private void cb_provincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            cb_distrito.DataSource = cliente.listarDistrito(cb_provincia.SelectedValue.ToString());
            cb_distrito.DisplayMember = "descripcion";
            cb_distrito.ValueMember = "codigo";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}