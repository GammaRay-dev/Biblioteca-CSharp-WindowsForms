using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;


namespace _20261026_BaseDatos
{
    internal class Cliente
    {
        private string _cedula="", _nombre="", _apellido = "";
        private BD bd = new BD();
        private string sql = "";
        private DataTable dt = new DataTable();

        public string CEDULA
        {
            get { return _cedula; }
            set { _cedula = value; }
        }

        public string NOMBRE
        { 
            get { return _nombre; } 
            set { _nombre = value; } 
        }

        public string APELLIDO
        {
            get { return _apellido; }
            set { _apellido = value; }
        }

        public void buscar(string ced)
        {
            /*
            sql = "Select * from cliente where cedula = '" + ced + "'";
            bd.ExecuteReader(sql);
            if (bd.Read())
            {
                _cedula = bd.leerCampo("cedula");
                _nombre = bd.leerCampo("nombre");
                _apellido = bd.leerCampo("apellido");
            }
            else
            {
                _cedula = ced;
                _nombre = "";
                _apellido = "";
            }
            bd.cerrar();
            */

            dt = bd.sp_Buscar(ced);
            if (dt.Rows.Count > 0)
            {
                

            }

        }

        public void agregar()
        {
                sql = "insert into cliente(cedula,nombre,apellido) values('" + CEDULA + "','" + NOMBRE + "','" + APELLIDO + "')";
                bd.ExecuteNonQuery(sql);
        }

        public void modificar()
        {
            sql = "update cliente set nombre='" + NOMBRE + "', apellido = '" + APELLIDO + "' where cedula = '" + CEDULA + "'";
            bd.ExecuteNonQuery(sql);

        }

        public void eliminar()
        {
            sql = "delete from cliente where cedula = '" + CEDULA + "'";
            bd.ExecuteNonQuery(sql);

        }

        public DataTable listar()
        {
            /*
            DataTable dt = new DataTable();
            
            sql = "Select * from cliente order by cedula";
            bd.ExecuteReader(sql);
            dt.Load(bd.Reader());
            dt.Columns.Remove("id");  // elimina una columna
            dt.Columns["cedula"].SetOrdinal(1);
            bd.cerrar();
            return dt;
            */
            
            dt = bd.sp_Listar();
            dt.Columns.Remove("id");  // elimina una columna
            dt.Columns["cedula"].SetOrdinal(2);
            return dt;
        }
    }
}
