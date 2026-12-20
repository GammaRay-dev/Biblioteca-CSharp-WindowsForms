using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace _20261026_BaseDatos
{
    internal class Distrito
    {
        private string _codigo = "", _descripcion = "", _provincia="";
        private BD bd = new BD();
        private DataTable dt = new DataTable();
        public string CODIGO
        {
            get { return _codigo; }
            set { _codigo = value; }
        }
        public string DESCRIPCION
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        public string PROVINCIA
        {
            get { return _provincia; }
            set { _provincia = value; }
        }

        public DataTable listar(string prov)
        {
            List<Parametros> lista = new List<Parametros>();
            lista.Add(new Parametros("@prov", prov));

            dt = bd.sp_Listar(lista, "distrito");
            dt.Columns.Remove("id");  // elimina una columna
            return dt;
        }

    }
}
