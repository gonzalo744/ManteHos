using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ManteHos.Services;
using ManteHos.Entities;

namespace ManteHosGUI.Forms
{
    public partial class CloseWorkOrder : ManteHosFormBase
    {
        private WorkOrder _ordenSeleccionada;

        private List<(Part parte, int cantidad)> _listaPiezasUsadas;

        public CloseWorkOrder(IManteHosService s) : base(s)
        {
            InitializeComponent();
            _listaPiezasUsadas = new List<(Part, int)>();
        }

        private void CloseWorkOrder_Load(object sender, EventArgs e)
        {
            CargarComboOrdenes();
            CargarMaterialesDisponibles();
        }

        private void CargarComboOrdenes()
        {
            try
            {
                var ordenes = service.GetWorkOrdersForLoggedOperator().ToList();

                if (ordenes.Count == 0)
                {
                    MessageBox.Show("No tienes órdenes pendientes.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    return;
                }

                cmbOrdenes.DataSource = ordenes;
                cmbOrdenes.DisplayMember = "StartDate";
                cmbOrdenes.ValueMember = "Id";

                if (cmbOrdenes.Items.Count > 0)
                    cmbOrdenes.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar órdenes: " + ex.Message);
            }
        }

        private void CargarMaterialesDisponibles()
        {
            try
            {
                var piezas = service.GetAllParts().ToList();
                cmbPiezas.DataSource = piezas;
                cmbPiezas.DisplayMember = "Description"; 
                cmbPiezas.ValueMember = "Code"; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando piezas: " + ex.Message);
            }
        }

        private void cmbOrdenes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOrdenes.SelectedItem != null)
            {
                WorkOrder orden = (WorkOrder)cmbOrdenes.SelectedItem;
                CargarDatosDeOrden(orden);
            }
        }

        private void CargarDatosDeOrden(WorkOrder orden)
        {
            _ordenSeleccionada = orden;
            _listaPiezasUsadas.Clear(); // limpiamos la lista al cambiar de orden

            label2.Text = orden.Incident.Id.ToString();
            label5.Text = orden.Incident.Description;
            label6.Text = orden.StartDate.ToShortDateString();

            ActualizarTablaPiezas();
        }

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            if (cmbPiezas.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una pieza.");
                return;
            }
            if (numCantidad.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor que 0.");
                return;
            }

            Part piezaSeleccionada = (Part)cmbPiezas.SelectedItem;
            int cantidad = (int)numCantidad.Value;

            _listaPiezasUsadas.Add((piezaSeleccionada, cantidad));

            ActualizarTablaPiezas();
        }

        private void ActualizarTablaPiezas()
        {
            dataGridView1.Rows.Clear();
            double costeTotalGlobal = 0;

            foreach (var item in _listaPiezasUsadas)
            {
                // cálculo del precio por línea
                double precioUnitario = item.parte.UnitPrice;
                double subtotal = precioUnitario * item.cantidad;

                costeTotalGlobal += subtotal;

                // añadimos fila
                dataGridView1.Rows.Add(
                    item.parte.Description,
                    item.cantidad,
                    precioUnitario.ToString("C2"),
                    subtotal.ToString("C2")
                );
            }

            label8.Text = costeTotalGlobal.ToString("C2");
        }

        private void button2_Click(object sender, EventArgs e) // CERRAR ORDEN
        {
            if (_ordenSeleccionada == null)
            {
                MessageBox.Show("Selecciona una orden primero.");
                return;
            }

            Fin formularioFin = new Fin();

            if (formularioFin.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string reporte = formularioFin.TextoReporte;

                    var piezasParaServicio = _listaPiezasUsadas
                        .Select(p => (p.cantidad, p.parte.Code))
                        .ToList();

                    // llamada final al servicio
                    service.CloseWorkOrder(_ordenSeleccionada.Id, reporte, piezasParaServicio);

                    MessageBox.Show("Orden cerrada correctamente.");
                    CargarComboOrdenes(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cerrar: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}