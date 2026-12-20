using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20261026_BaseDatos
{
    internal class Parametros
    {
        private string _campo, _valor;

        public Parametros(string c,string v)
        {
            _campo = c;
            _valor = v;
        }
        public string CAMPO
        {
            get { return _campo; }
            set { _campo = value; }
        }
        public string VALOR
        {
            get { return _valor; }
            set { _valor = value; }
        }
    }
}
