using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace _20261026_BaseDatos
{
    internal class BD
    {

        private string conexion = "";
        private SqlConnection conn;
        private SqlCommand cmd;
        private SqlDataReader reader;
        private SqlDataAdapter adapter;

        public BD()
        {
            try
            {
                conexion = @"Data Source=DESKTOP-JUHQR2B\SQLEXPRESS;Initial Catalog=20262_1gs221;User=20261gs221;Password=20261gs221;Integrated Security=True;TrustServerCertificate=True;";
                conn = new SqlConnection(conexion);
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
        }

        public void abrir()
        {
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
        }

        public void ExecuteReader(string sql)
        {
            try
            {
                abrir();
                cmd = new SqlCommand(sql, conn);
                reader = cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }

        }

        public void ExecuteNonQuery(string sql)
        {
            try
            {
                abrir();
                cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
        }


        public bool Read()
        {
            bool valor = false;
            try
            {
                valor = reader.Read();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
            return valor;


        }

        public string leerCampo(string campo)
        {
            string valor = "";
            try
            {
                valor = reader[campo].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
            return valor;
        }

        public void cerrar()
        {
            try
            {
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
        }

        public SqlDataReader Reader()
        {
            return reader;
        }

        /////////////
        /// PROCEDIMIENTO ALMACENADO
        /// //////////
        /// 

        public DataTable sp_Listar()
        {
            DataTable dt = new DataTable();
            try
            {
                abrir();
                cmd = new SqlCommand("sp_listar", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
                cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD SP " + ex.Message);
            }
            return dt;

        }

        public DataTable sp_Listar(string archivo)
        {
            DataTable dt = new DataTable();
            try
            {
                abrir();
                cmd = new SqlCommand("sp_" + archivo + "_listar", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
                cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD SP " + ex.Message);
            }
            return dt;

        }
        public DataTable sp_Listar(List<Parametros> lista, string archivo)
        {
            DataTable dt = new DataTable();
            try
            {
                abrir();
                cmd = new SqlCommand("sp_" + archivo + "_listar", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (Parametros o in lista)
                    cmd.Parameters.AddWithValue(o.CAMPO, o.VALOR);
                adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
                cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD SP " + ex.Message);
            }
            return dt;

        }

        public DataTable sp_Buscar(string ced)
        {
            DataTable dt = new DataTable();
            try
            {
                abrir();
                cmd = new SqlCommand("sp_buscar", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@cedula", ced);
                adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
                cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD SP " + ex.Message);
            }
            return dt;
        }

        public void sp_agregar(List<Parametros> lista, string archivo)
        {
            try
            {
                abrir();
                cmd = new SqlCommand("sp_"+archivo+"_agregar", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                foreach(Parametros o in lista)
                    cmd.Parameters.AddWithValue(o.CAMPO, o.VALOR);
                cmd.ExecuteNonQuery();
                cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD SP " + ex.Message);
            }
        }
    }
}