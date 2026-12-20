using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20261005_Clases
{
    internal class Operacion
    {
        private int _num1, _num2, _res;

        public int getNum1()
        {
           return _num1;
        }

        public void setNum1(int n1)
        {
            _num1 = n1;
        }

        public int NUM1
        {
            get 
            { 
                return _num1; 
            }

            set 
            { 
                _num1 = value; 
            }

        }

        public int getNum2()
        {
            return _num2;
        }
        public void setNum2(int n2)
        {
            _num2 = n2;
        }

        public int getRes()
        {
            return _res;
        }
        public void setRes(int r)
        {
            _res = r;
        }

        public int RES
        {
            get 
            { 
                return _res; 
            }
            set 
            { 
                _res = value; 
            }
        }

        public int sumar(int n1, int n2)
        { 
            return n1 + n2; 
        }
        public int sumar(string n1, string n2)
        {
            int num1, num2, res;
            num1 = int.Parse(n1);
            num2 = int.Parse(n2);
            res = num1 + num2;
            return res;
        }

        public void sumar()
        {
            //_res = _num1 + _num2;
            //_res = getNum1() + getNum2();
            setRes(getNum1() + getNum2());
            
        }
        public int restar(int n1, int n2)
        {
            return n1 - n2;
        }

    }
}
