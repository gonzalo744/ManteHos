using ManteHos.Entities;
using ManteHos.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ManteHosGUI.Forms
{
    public partial class AssignWorkOrder : ManteHosFormBase
    {
        BindingList<IncidenciaFila> bindinglist = new BindingList<IncidenciaFila>();

        public AssignWorkOrder(IManteHosService s) : base(s)
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;

            LoadData_isa();
        }

        private void LoadData_isa()
        {
            try
            {
                //para que master vea solo su area
                var todasLasIncidencias = service.GetIncidentsForMasterArea();

                dataGridView1.DataSource = null;
                bindinglist.Clear();

                //para mostrar en la lista las incidencias con estado aceptado
                var listaPendientes = todasLasIncidencias.Where(i => i.Status == Status.Accepted);

                foreach (Incident i in listaPendientes)
                {
                    bindinglist.Add(new IncidenciaFila
                    {
                        ID = i.Id,
                        reportDate = i.ReportDate.ToShortDateString(),
                        prioridad = i.Priority,
                        dep = i.Department,
                        desc = i.Description
                    });
                }
                dataGridView1.DataSource = bindinglist;
                dataGridView1.ClearSelection();
                dataGridView2.Rows.Clear();

                //lo mismo q antes pero con estado InProgress
                var listaAsignadas = todasLasIncidencias.Where(i => i.Status == Status.InProgress);

                foreach (Incident i in listaAsignadas)
                {
                    if (i.WorkOrder != null)
                    {
                        string operariosStr = "Sin Operarios";
                        if (i.WorkOrder.Operators != null && i.WorkOrder.Operators.Any())
                        {
                            operariosStr = string.Join(", ", i.WorkOrder.Operators.Select(op => op.FullName));
                        }

                        dataGridView2.Rows.Add(
                            i.WorkOrder.Id,
                            i.WorkOrder.StartDate,
                            i.WorkOrder.EndDate,
                            i.WorkOrder.RepairReport,
                            operariosStr
                        );
                    }
                }

                if (listBox1.Items.Count == 0)
                {
                    listBox1.DataSource = null;
                    listBox1.Items.Clear();
                    IEnumerable<Operator> ops = service.GetOperatorsAvailable();
                    if (ops != null)
                    {
                        listBox1.DisplayMember = "FullName";
                        listBox1.ValueMember = "Id";
                        listBox1.DataSource = ops.ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un operario.");
                return;
            }
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una incidencia de la tabla superior.");
                return;
            }

            try
            {
                Operator operador = (Operator)listBox1.SelectedItem;
                var row = dataGridView1.SelectedRows[0];
                var fila = row.DataBoundItem as IncidenciaFila;

                if (fila != null)
                {
                    service.AssignOperatorToIncident(fila.ID, operador.Id);

                    LoadData_isa();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void AssignWorkOrder_Load(object sender, EventArgs e) { }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void bindingStatus_CurrentChanged(object sender, EventArgs e) { }
        private void comboBox2_Indice(object sender, EventArgs e) { }
    }

    public class IncidenciaFila
    {
        public int ID { get; set; }
        public string reportDate { get; set; }
        public Priority prioridad { get; set; }
        public string dep { get; set; }
        public string desc { get; set; }
    }
}