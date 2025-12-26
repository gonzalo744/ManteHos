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
    public partial class ReviewIncident : ManteHosFormBase
    {
        private AcceptIncident acceptForm;
        private RejectIncident rejectForm;
        BindingList<object> bindinglist = new BindingList<object>();

        public ReviewIncident(IManteHosService s) : base(s)
        {
            InitializeComponent();
            LoadData();
            acceptForm = new AcceptIncident(service);
            rejectForm = new RejectIncident(service);
        }

        private void LoadData()
        {
            comboBox1.Items.Clear();

            comboBox1.Items.Add("Created");
            comboBox1.Items.Add("Accepted");
            comboBox1.Items.Add("Rejected");
            comboBox1.Items.Add("InProgress");
            comboBox1.Items.Add("Completed");
            comboBox1.Items.Add("Pending");

            comboBox1.SelectedIndex = -1; // para que empiece sin seleccionar nada
            comboBox1.ResetText();
            incidentsBindingSource1.DataSource = null;
        }

        private void comboBox1_Indice(object sender, EventArgs e)
        {
            //sirve para que la lista se limpie al buscar incidencias de otro estado
            bindinglist.Clear();

            if (comboBox1.SelectedItem == null) return; 

            Status estado;
            string estado_texto = (string)comboBox1.SelectedItem;

            if (estado_texto.Equals("Created"))
            {
                estado = Status.Created;
            }
            else if (estado_texto.Equals("Accepted"))
            {
                estado = Status.Accepted;
            }
            else if (estado_texto.Equals("Rejected"))
            {
                estado = Status.Rejected;
            }
            else if (estado_texto.Equals("InProgress"))
            {
                estado = Status.InProgress;
            }
            else if (estado_texto.Equals("Completed"))
            {
                estado = Status.Completed;
            }
            else
            {
                estado = Status.Pending;
            }

            ICollection<Incident> incidencias_pendientes = service.reviewIncident(estado);

            foreach (Incident i in incidencias_pendientes)
            {
                bindinglist.Add(new
                {
                    ID = i.Id,
                    dep = i.Department,
                    desc = i.Description,
                    date = i.ReportDate,
                });
            }

            incidentsBindingSource1.DataSource = bindinglist;
            dataGridView1.Refresh();
        }

        private void boton_aceptar(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una incidencia.");
                return;
            }

            var fila_seleccionada = dataGridView1.SelectedRows[0].DataBoundItem;
            int id_seleccionado = (int)fila_seleccionada.GetType().GetProperty("ID").GetValue(fila_seleccionada);

            acceptForm.Id_Incidencia = id_seleccionado;

            acceptForm.ShowDialog();

            comboBox1_Indice(sender, e);
        }

        private void boton_rechazar(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione una incidencia.");
                return;
            }

            var fila_seleccionada = dataGridView1.SelectedRows[0].DataBoundItem;
            int id_seleccionado = (int)fila_seleccionada.GetType().GetProperty("ID").GetValue(fila_seleccionada);

            rejectForm.Id_Incidencia = id_seleccionado;
            rejectForm.ShowDialog();

            comboBox1_Indice(sender, e);
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}