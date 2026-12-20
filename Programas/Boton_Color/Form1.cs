namespace _20260921_Boton_Color
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Boton1_Click(object sender, EventArgs e)
        {
            btn_Boton1.BackColor = Color.Red;
        }

        private void btn_Semaforo_Click(object sender, EventArgs e)
        {
            if (btn_Semaforo.BackColor == Color.Green)
                btn_Semaforo.BackColor = Color.Yellow;
            else if (btn_Semaforo.BackColor == Color.Yellow)
                btn_Semaforo.BackColor = Color.Red;
            else if (btn_Semaforo.BackColor == Color.Red)
                btn_Semaforo.BackColor= Color.Green;
        }

        private void btn_Boton3_Click(object sender, EventArgs e)
        {
            if (btn_Boton3.BackColor == SystemColors.Control)
                btn_Boton3.BackColor = Color.Red;
            else if (btn_Boton3.BackColor == Color.Red)
                btn_Boton3.BackColor = SystemColors.Control;
        }

        private void btn_Boton4_Click(object sender, EventArgs e)
        {
            //txt_Color.Text = btn_Boton4.BackColor.ToString();
            //txt_Color.Text = btn_Semaforo.BackColor.ToString();
            //txt_Color.Text = btn_Semaforo.BackColor.Name;
            txt_Color.Text = btn_Boton4.BackColor.Name;
            switch (btn_Boton4.BackColor.Name)
            {
                case "Control":
                    btn_Boton4.BackColor = Color.Red;
                    break;

                case "Red":
                    btn_Boton4.BackColor = Color.Azure;
                    break;
                case "Azure":
                    btn_Boton4.BackColor = SystemColors.Control;
                    break;
            }
        }
    }
}