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
            
            try
            {
                conexion = @"Data Source=DESKTOP-JUHQR2B\SQLEXPRESS;Initial Catalog=20262_1gs221;User=20261gs221;Password=20261gs221;Integrated Security=True;TrustServerCertificate=True;";
                SqlConnection conn = new SqlConnection(conexion);
                conn.Open();
                sql = "Select * from cliente";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                lst_cliente.Items.Clear();
                while(reader.Read())
                {
                    cedula = reader["cedula"].ToString();
                    nombre = reader["nombre"].ToString();
                    apellido = reader["apellido"].ToString();
                    lst_cliente.Items.Add(cedula + "  " + nombre + "  " + apellido);
                }
                conn.Close();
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

            try
            {
                conexion = @"Data Source=DESKTOP-JUHQR2B\SQLEXPRESS;Initial Catalog=20262_1gs221;User=20261gs221;Password=20261gs221;Integrated Security=True;TrustServerCertificate=True;";
                SqlConnection conn = new SqlConnection(conexion);
                conn.Open();
                //sql = "Select * from cliente where cedula = '8-3'";
                sql = "Select * from cliente where cedula = '" + txt_cedula.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    cedula = reader["cedula"].ToString();
                    nombre = reader["nombre"].ToString();
                    apellido = reader["apellido"].ToString();
                }
                else
                {
                    nombre = "";
                    apellido = "";
                }
                txt_nombre.Text = nombre;
                txt_apellido.Text = apellido;
                conn.Close();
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

            try
            {
                conexion = @"Data Source=DESKTOP-JUHQR2B\SQLEXPRESS;Initial Catalog=20262_1gs221;User=20261gs221;Password=20261gs221;Integrated Security=True;TrustServerCertificate=True;";
                SqlConnection conn = new SqlConnection(conexion);
                conn.Open();
                //sql = "insert into cliente(cedula,nombre,apellido) values('8-8','Luis','Fernandez')";
                sql = "insert into cliente(cedula,nombre,apellido) values('" + txt_cedula.Text + "','" + txt_nombre.Text + "','" + txt_apellido.Text + "')";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error " + ex.Message);
            }

        }

        private void btn_modificar_Click(object sender, EventArgs e)
        {
            string cedula = "", nombre = "", apellido = "";
            string sql = "", conexion = "";

            try
            {
                conexion = @"Data Source=DESKTOP-JUHQR2B\SQLEXPRESS;Initial Catalog=20262_1gs221;User=20261gs221;Password=20261gs221;Integrated Security=True;TrustServerCertificate=True;";
                SqlConnection conn = new SqlConnection(conexion);
                conn.Open();
                //sql = "update cliente set nombre='xJosex', apellido = 'xRiverax' where cedula = '8-3'";
                sql = "update cliente set nombre='" + txt_nombre.Text + "', apellido = '" + txt_apellido.Text + "' where cedula = '" + txt_cedula.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error " + ex.Message);
            }


        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            string cedula = "", nombre = "", apellido = "";
            string sql = "", conexion = "";

            try
            {
                conexion = @"Data Source=DESKTOP-JUHQR2B\SQLEXPRESS;Initial Catalog=20262_1gs221;User=20261gs221;Password=20261gs221;Integrated Security=True;TrustServerCertificate=True;";
                SqlConnection conn = new SqlConnection(conexion);
                conn.Open();
                //sql = "delete from cliente where cedula = '8-3'";
                sql = "delete from cliente where cedula = '" + txt_cedula.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error " + ex.Message);
            }

        }
    }
}