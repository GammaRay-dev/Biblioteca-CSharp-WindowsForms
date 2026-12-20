namespace _20260909_Mover1
{
    public partial class Form1 : Form
    {
        private int dirx=0, diry=0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_bajar_Click(object sender, EventArgs e)
        {
            diry++;  
        }

        private void btn_subir_Click(object sender, EventArgs e)
        {
            diry--;
        }

        private void btn_izquierda_Click(object sender, EventArgs e)
        {
            dirx--;
        }

        private void btn_derecha_Click(object sender, EventArgs e)
        {
            dirx++;
        }

        private void btn_subir2_Click(object sender, EventArgs e)
        {
            btn_boton.Top = btn_boton.Top - 1;
        }

        private void btn_bajar2_Click(object sender, EventArgs e)
        {
            btn_boton.Top = btn_boton.Top + 1;
        }

        private void btn_izquierda2_Click(object sender, EventArgs e)
        {
            btn_boton.Left = btn_boton.Left - 1;
        }

        private void tmr_boton_Tick(object sender, EventArgs e)
        {
            int x, y;
            x = btn_boton.Location.X;
            y = btn_boton.Location.Y;
            txt_y.Text = (y + btn_boton.Height).ToString();
            txt_thisheight.Text = this.Height.ToString();


            if (y <= 0)
                diry = -diry;
            //diry *= -1;
            //diry = diry * -1;
            if (y + btn_boton.Height + 40 >= this.Height)
                diry = -diry;
            if (x <= 0)
                dirx = -dirx;
            if (x + btn_boton.Width + 15>= this.Width)
                dirx = -dirx;
            if (x + dirx <= 0)
                x = -dirx;
            if (y + diry <= 0)
                y = -diry;
            if (y + btn_boton.Height + 40 + diry >= this.Height)
                y = this.Height - btn_boton.Height - 40 - diry;
            btn_boton.Location = new Point(x + dirx, y + diry);
        }

        private void btn_derecha2_Click(object sender, EventArgs e)
        {
            btn_boton.Left = btn_boton.Left + 1;
        }
    }
}