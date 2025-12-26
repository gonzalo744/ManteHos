using ManteHos.Entities;
using ManteHos.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManteHosGUI.Forms
{
    public partial class CreateIncident : ManteHosFormBase
    {


        public CreateIncident() : base()
        {
            InitializeComponent();
        }

        public CreateIncident(IManteHosService s) : base(s)
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecciona un servicio.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime fecha = DateTime.Parse(label3.Text);
            service.addReportIncident(comboBox1.Text, textBox1.Text, fecha);
            this.Close();
        }
    }
}
