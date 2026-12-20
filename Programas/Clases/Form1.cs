namespace _20261005_Clases
{
    public partial class Form1 : Form
    {
        private Operacion operacion = new Operacion();
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Sumar_Click(object sender, EventArgs e)
        {
            
            txt_res.Text = operacion.sumar(int.Parse(txt_num1.Text), int.Parse(txt_num2.Text)).ToString();
        }

        private void btn_sumar2_Click(object sender, EventArgs e)
        {
            txt_res.Text = operacion.sumar(txt_num1.Text, txt_num2.Text).ToString();
            
        }

        private void btn_Asignar_Click(object sender, EventArgs e)
        {
            operacion.setNum1(int.Parse(txt_num1.Text));
            operacion.setNum2(int.Parse(txt_num2.Text));
        }

        private void btn_Sumar3_Click(object sender, EventArgs e)
        {
            operacion.sumar();
        }

        private void btn_Res_Click(object sender, EventArgs e)
        {
            txt_res.Text = operacion.getRes().ToString();
        }

        private void btn_res2_Click(object sender, EventArgs e)
        {
            //operacion.RES = 99;
            txt_res.Text = operacion.RES.ToString();
        }
    }
}