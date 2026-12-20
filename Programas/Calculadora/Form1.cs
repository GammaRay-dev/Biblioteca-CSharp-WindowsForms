namespace _20280824_Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_sumar_Click(object sender, EventArgs e)
        {
            //txt_res.Text = (int.Parse(txt_num1.Text) + int.Parse(txt_num2.Text)).ToString();

            int num1, num2, res;
            num1 = int.Parse(txt_num1.Text);
            num2 = int.Parse(txt_num2.Text);
            res = num1 + num2;
            txt_res.Text = res.ToString();
        }

        private void btn_Restar_Click(object sender, EventArgs e)
        {
            int num1, num2, res;
            num1 = int.Parse(txt_num1.Text);
            num2 = int.Parse(txt_num2.Text);
            res = num1 - num2;
            txt_res.Text = res.ToString();
        }

        private void btn_Calcular_Click(object sender, EventArgs e)
        {
            if (txt_oper.Text == "+")
                sumar();
            else if (txt_oper.Text == "-")
                restar();
        }
        private void sumar()
        {
            //txt_res.Text = (int.Parse(txt_num1.Text) + int.Parse(txt_num2.Text)).ToString();

            int num1, num2, res;
            num1 = int.Parse(txt_num1.Text);
            num2 = int.Parse(txt_num2.Text);
            res = num1 + num2;
            txt_res.Text = res.ToString();
        }

        private void restar()
        {
            int num1, num2, res;
            num1 = int.Parse(txt_num1.Text);
            num2 = int.Parse(txt_num2.Text);
            res = num1 - num2;
            txt_res.Text = res.ToString();
        }

        private void btn_Calcular_CB_Click(object sender, EventArgs e)
        {
            if (cb_oper.SelectedItem.ToString() == "+")
                sumar();
            else if (cb_oper.SelectedItem.ToString() == "-")
                restar();
        }

        private void btn_Calc_SW_Click(object sender, EventArgs e)
        {
            switch(txt_oper.Text)
            {
                case "+":
                    sumar();
                    break;
                case "-":
                    restar();
                    break;
            }
        }

        private void btn_Calc_CB_SW_Click(object sender, EventArgs e)
        {
            switch(cb_oper.SelectedItem)
            {
                case "+":
                    sumar();
                    break;
                case "-":
                    restar();
                    break;
            }
        }
    }
}