using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace _20261026_BaseDatos
{
    internal class BD
    {

        private string conexion = "";
        private SqlConnection conn;
        private SqlCommand cmd;
        private SqlDataReader reader;
        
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

    }
}
