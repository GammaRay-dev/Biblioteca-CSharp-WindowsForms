using Microsoft.Data.SqlClient;


namespace _20261026_BaseDatos
{
    public partial class Form1 : Form
    {
        private Cliente cliente = new Cliente();
        public Form1()
        {
            InitializeComponent();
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
        }

        private void pasar_cliente_a_txt()
        {
            txt_cedula.Text = cliente.CEDULA;
            txt_nombre.Text = cliente.NOMBRE;
            txt_apellido.Text = cliente.APELLIDO;
        }

        private void btn_listar2_Click(object sender, EventArgs e)
        {
            dgv_Cliente.DataSource = cliente.listar();
        }
    }
}