namespace _20261123_Menu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void contabilidadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cerrarVentanas();
            Contabilidad contabilidad = new Contabilidad();
            contabilidad.MdiParent = this;
            contabilidad.Show();
        }

        private void inventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cerrarVentanas();
            Inventario inventario = new Inventario();
            inventario.MdiParent = this;
            inventario.WindowState = FormWindowState.Maximized;
            inventario.Show();
        }

        private void cerrarVentanas()
        {
            foreach (Form f in this.MdiChildren)
                f.Close();
        }
    }
}