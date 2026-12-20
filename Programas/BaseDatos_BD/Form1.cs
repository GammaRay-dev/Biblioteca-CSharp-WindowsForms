using Microsoft.Data.SqlClient;


namespace _20261026_BaseDatos
{
    public partial class Form1 : Form
    {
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
            string cedula = "", nombre = "", apellido = "";
            string sql = "", conexion = "";
            BD bd = new BD();
            try
            {
                //conexion = @"Data Source=DESKTOP-JUHQR2B\SQLEXPRESS;Initial Catalog=20262_1gs221;User=20261gs221;Password=20261gs221;Integrated Security=True;TrustServerCertificate=True;";
                //SqlConnection conn = new SqlConnection(conexion);
                //conn.Open();
                //sql = "Select * from cliente where cedula = '8-3'";
                sql = "Select * from cliente where cedula = '" + txt_cedula.Text + "'";
                bd.ExecuteReader(sql);
                //SqlCommand cmd = new SqlCommand(sql, conn);
                //SqlDataReader reader = cmd.ExecuteReader();
                if (bd.Read())
                {
                    //cedula = reader["cedula"].ToString();
                    cedula = bd.leerCampo("cedula");
                    //nombre = reader["nombre"].ToString();
                    nombre = bd.leerCampo("nombre");
                    //apellido = reader["apellido"].ToString();
                    apellido = bd.leerCampo("apellido");
                }
                else
                {
                    nombre = "";
                    apellido = "";
                }
                txt_nombre.Text = nombre;
                txt_apellido.Text = apellido;
                //conn.Close();
                bd.cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error " + ex.Message);
            }

        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            string cedula = "", nombre = "", apellido = "";
            string sql = "", conexion = "";
            BD bd = new BD();
            try
            {
                //conexion = @"Data Source=DESKTOP-JUHQR2B\SQLEXPRESS;Initial Catalog=20262_1gs221;User=20261gs221;Password=20261gs221;Integrated Security=True;TrustServerCertificate=True;";
                //SqlConnection conn = new SqlConnection(conexion);
                //conn.Open();
                //sql = "insert into cliente(cedula,nombre,apellido) values('8-8','Luis','Fernandez')";
                sql = "insert into cliente(cedula,nombre,apellido) values('" + txt_cedula.Text + "','" + txt_nombre.Text + "','" + txt_apellido.Text + "')";

                bd.ExecuteNonQuery(sql);
                //SqlCommand cmd = new SqlCommand(sql, conn);
                //cmd.ExecuteNonQuery();
                //conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error " + ex.Message);
            }

        }

        private void btn_modificar_Click(object sender, EventArgs e)
        {
            string sql;
            BD bd = new BD();
            sql = "update cliente set nombre='" + txt_nombre.Text + "', apellido = '" + txt_apellido.Text + "' where cedula = '" + txt_cedula.Text + "'";
            bd.ExecuteNonQuery(sql);

        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            string sql;
            BD bd = new BD();
            sql = "delete from cliente where cedula = '" + txt_cedula.Text + "'";
            bd.ExecuteNonQuery(sql);

        }
    }
}