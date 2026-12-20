using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace _20261026_BaseDatos
{
    internal class Provincia
    {
        private string _codigo="", _descripcion="";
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

        public DataTable listar()
        {
            dt = bd.sp_Listar("provincia");
            dt.Columns.Remove("id");  // elimina una columna
            return dt;
        }

    }
}
