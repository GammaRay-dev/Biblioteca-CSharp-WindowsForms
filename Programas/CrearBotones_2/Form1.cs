namespace _20260921_CrearBotones_2
{
    public partial class Form1 : Form
    {
        Button btn_creado;
        Button tmp = new Button();

        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Crear_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                btn_creado = new Button();
                btn_creado.Text = i.ToString();
                btn_creado.Size = new Size(50, 20);
                btn_creado.Location = new Point(100 + 55 * i,100);
                btn_creado.Click += btn_creado_Click;
                this.Controls.Add(btn_creado);
            }

        }

        private void btn_creado_Click(object sender, EventArgs e)
        {
            tmp = (Button)sender;
            txt_Creado.Text = tmp.Text;
            //txt_Creado.Text = btn_creado.Text;
        }
    }
}