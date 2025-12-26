using System;
using System.Windows.Forms;

namespace ManteHosGUI.Forms
{
    public partial class Fin : Form
    {
        public Fin()
        {
            InitializeComponent();
        }

        private void Fin_Load(object sender, EventArgs e)
        {
            //ponemos la fecha actual
            label4.Text = DateTime.Now.ToShortDateString();
        }

        public string TextoReporte
        {
            get { return textBox1.Text; }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //para no cerrar una incidencia sin explicar como se ha hecho
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Por favor, escriba una descripción del trabajo realizado antes de cerrar.", "Descripción requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e) { }
    }
}
