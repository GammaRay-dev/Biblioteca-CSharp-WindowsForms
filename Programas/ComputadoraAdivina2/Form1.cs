namespace _20260902_ComputadoraAdivina
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
            btn_altos.Enabled = false;
            btn_Correcto.Enabled = false;  
        }

        private void btn_iniciar_Click(object sender, EventArgs e)
        {
            txt_inferior.Text = "1";
            txt_Superior.Text = "101"; // para que incluya al 100
            txt_intentos.Text = "0";
            //txt_Computadora.Text = rnd.Next(int.Parse(txt_inferior.Text), int.Parse(txt_Superior.Text)).ToString();
            generar_Numero();
            btn_Bajo.Enabled = true;
            btn_altos.Enabled = true;
            btn_Correcto.Enabled = true;
            btn_iniciar.Enabled = false;

        }

        private void btn_Bajo_Click(object sender, EventArgs e)
        {
            //txt_inferior.Text = txt_Computadora.Text;
            txt_inferior.Text = (int.Parse(txt_Computadora.Text) + 1).ToString();
            //            txt_Computadora.Text = rnd.Next(int.Parse(txt_inferior.Text), int.Parse(txt_Superior.Text)).ToString();
            generar_Numero();
        }

        private void btn_altos_Click(object sender, EventArgs e)
        {
            txt_Superior.Text = txt_Computadora.Text;
            generar_Numero();
        }

        private void generar_Numero()
        {
            // txt_Computadora.Text = rnd.Next(int.Parse(txt_inferior.Text), int.Parse(txt_Superior.Text)).ToString();
            // busqueda binaria
            txt_Computadora.Text = ((int.Parse(txt_inferior.Text) + int.Parse(txt_Superior.Text)) / 2).ToString();
            txt_intentos.Text = (int.Parse(txt_intentos.Text) + 1).ToString();
        }

        private void btn_Correcto_Click(object sender, EventArgs e)
        {
            btn_iniciar.Enabled = true;
            btn_altos.Enabled = false;
            btn_Bajo.Enabled = false;
            btn_Correcto.Enabled = false;
        }
    }
}