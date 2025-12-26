using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ManteHos.Entities;
using ManteHos.Services;

namespace ManteHosGUI.Forms
{
    public partial class AcceptIncident : ManteHosFormBase

    {

        public AcceptIncident(IManteHosService s) : base(s)
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            //comobox area con metodo servicio

            comboBox1.DataSource = Enum.GetValues(typeof(Priority));

            comboBox1.SelectedIndex = -1; //empìeza sin sleccionar nada
            comboBox1.ResetText(); //lo que sea visible sea nada tb
            try
            {
                var areas = service.GetAllAreas().ToList();

                //asignamos la lista de areas a la combobox
                comboBox2.DataSource = areas;

                comboBox2.DisplayMember = "Name";

                comboBox2.ValueMember = "Id";

                //para dejar la combobox en blanco
                comboBox2.SelectedIndex = -1;
                comboBox2.ResetText();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las áreas: " + ex.Message);
            }
        }

        public void incidente(Incident incidente)
        {

        }


        private void aceptar_Click(object sender, EventArgs e)
        {
            Area area = (Area)comboBox2.SelectedItem;
            if (area == null || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecciona un Área y una Prioridad.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //cuando le de a aceptar la incidencia se guardan los datos si todo es correcto. llamo a service


            Priority prioridad = (Priority)comboBox1.SelectedItem;

            service.acceptIncident(Id_Incidencia, area, prioridad);

            this.Close();
        }

        public int Id_Incidencia
        {
            get;
            set;
        }

        private void cancelar_Click(object sender, EventArgs e)
        {
            //cuando le de a aceptar la incidencia se guardan los datos si todo es correcto. llamo a service
            this.Close();
        }
    }
}
