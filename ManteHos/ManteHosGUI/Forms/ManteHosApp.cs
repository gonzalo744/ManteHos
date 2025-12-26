using System;
using System.Windows.Forms;
using ManteHos.Services;
using ManteHos.Entities;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace ManteHosGUI.Forms
{
    public partial class ManteHosApp : ManteHosFormBase
    {
        private IManteHosService _service;

        public ManteHosApp(IManteHosService service) : base(service)
        {
            InitializeComponent();
            _service = service;
            MostrarLogin();
        }

        //para mostrar el login y ocultar el menu
        private void MostrarLogin()
        {
            if (this.panelContainer.Controls.Count > 0)
                this.panelContainer.Controls.Clear();

            //con esto ocultamos los botones del panel lateral para que no se puedan usar
            button1.Visible = false; //Agregar
            button2.Visible = false; //Revisar
            button3.Visible = false; //Asignar
            button4.Visible = false; //Cerrar Orden
            button5.Text = "Salir";

            UcLogin loginControl = new UcLogin(_service);

            loginControl.OnLoginSuccess += AlLoguearseCorrectamente;

            loginControl.Dock = DockStyle.Fill;
            this.panelContainer.Controls.Add(loginControl);
        }

        //esto hace que se muestren los menus en el panel 
        private void AlLoguearseCorrectamente(object sender, EventArgs e)
        {
            this.panelContainer.Controls.Clear();
            button1.Visible = true;
            button2.Visible = true;
            button3.Visible = true;
            button4.Visible = true;
            button5.Text = "Cerrar Sesión";
            button5.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new CreateIncident(_service));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!(_service.GetLoggedEmployee() is Head)) { ShowError("Solo Jefes"); return; }
            AbrirFormularioEnPanel(new ReviewIncident(_service));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!(_service.GetLoggedEmployee() is Master)) { ShowError("Solo Maestros"); return; }
            AbrirFormularioEnPanel(new AssignWorkOrder(_service));
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!(_service.GetLoggedEmployee() is Operator)) { ShowError("Solo Operarios"); return; }
            AbrirFormularioEnPanel(new CloseWorkOrder(_service));
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //cerramos sesion
            if (_service.GetLoggedEmployee() != null)
            {
                _service.Logout();
                MostrarLogin();
            }
            else
            {
                Application.Exit();
            }
        }

        private void ShowError(string msg)
        {
            MessageBox.Show($"No tiene permisos: {msg}", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public void AbrirFormularioEnPanel(object formHijo)
        {
            if (this.panelContainer.Controls.Count > 0)
                this.panelContainer.Controls.Clear();

            Form fh = formHijo as Form;
            if (fh != null)
            {
                fh.TopLevel = false;
                fh.FormBorderStyle = FormBorderStyle.None;
                fh.Dock = DockStyle.Fill;
                this.panelContainer.Controls.Add(fh);
                this.panelContainer.Tag = fh;
                fh.Show();
            }
        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}