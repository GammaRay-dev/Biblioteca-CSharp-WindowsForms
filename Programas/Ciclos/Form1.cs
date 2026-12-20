namespace _20260907_Ciclos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            i = 1;
            while (i <= 10)
            {
                lst_numeros.Items.Add(i);
                i++;
            }
        }

        private void btn_10_1_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            i = 10;
            while (i >= 1)
            {
                lst_numeros.Items.Add(i);
                i--;
            }
        }

        private void btn_1_10_b_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            i = 1;
            while (i <= 10)
                lst_numeros.Items.Add(i++);

        }

        private void btn_1_10c_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            i = 1;
            while (i <= 10)
                lst_numeros.Items.Add(++i);

        }

        private void btn_1_10d_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            i = 1;
            while (i++ <= 10)
                lst_numeros.Items.Add(i);
        }

        private void btn_1_10e_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            i = 1;
            while (++i <= 10)
                lst_numeros.Items.Add(i);
        }

        private void btn_2_2_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            i = 1;
            while (i <= 10)
            {
                lst_numeros.Items.Add(i);
                i += 2; // i = i + 2;
            }
        }

        private void btn_f_1_10_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            for (i = 1; i <= 10; i++)
                lst_numeros.Items.Add(i);
        }

        private void btn_f_10_1_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            for (i = 10; i >= 1; --i)
                lst_numeros.Items.Add(i);

        }

        private void btn_f_1_10b_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            for (i = 1; i <= 10; i++)
                lst_numeros.Items.Add(i++);

        }

        private void btn_f_2_2_Click(object sender, EventArgs e)
        {
            int i;
            lst_numeros.Items.Clear();
            for (i = 1; i <= 10; i += 2)
                lst_numeros.Items.Add(i);

        }

        private void btn_u_1_10_Click(object sender, EventArgs e)
        {
            int i;
            i = 1;
            lst_numeros.Items.Clear();
            do
            {
                lst_numeros.Items.Add(i);
                i++;
            }while (i <= 10);    

        }
    }
}