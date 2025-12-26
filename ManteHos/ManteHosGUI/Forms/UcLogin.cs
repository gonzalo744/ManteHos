using System;
using System.Drawing; // Necesario para centrar
using System.Windows.Forms;
using ManteHos.Services;

namespace ManteHosGUI.Forms
{
    public partial class UcLogin : UserControl
    {
        private IManteHosService _service;
        public event EventHandler OnLoginSuccess;

        public UcLogin(IManteHosService service)
        {
            InitializeComponent();
            _service = service;

            // Nos suscribimos a estos eventos para centrar el panel automáticamente
            this.Load += (s, e) => CentrarPanel();
            this.Resize += (s, e) => CentrarPanel();
        }

        // Método que calcula el centro y mueve el panel
        private void CentrarPanel()
        {
            if (this.panelContainer != null)
            {
                this.panelContainer.Location = new Point(
                    (this.ClientSize.Width - this.panelContainer.Width) / 2,
                    (this.ClientSize.Height - this.panelContainer.Height) / 2
                );
            }
        }

        // ESTE NOMBRE AHORA COINCIDE CON TU DISEÑADOR
        private void button1_Click(object sender, EventArgs e)
        {
            // USAMOS TUS NOMBRES: texto_id y texto_pass
            if (string.IsNullOrWhiteSpace(texto_id.Text) || string.IsNullOrWhiteSpace(texto_pass.Text))
            {
                // Mostramos el error en el label rojo del diseño
                lblError.Text = "Por favor, introduce usuario y contraseña.";
                return;
            }

            try
            {
                _service.Login(texto_id.Text, texto_pass.Text);

                // Si el login es correcto, limpiamos...
                lblError.Text = "";
                texto_id.Clear();
                texto_pass.Clear();

                // ...y avisamos al formulario principal
                OnLoginSuccess?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                // Mostramos el mensaje de error del servicio (ej: "Contraseña incorrecta")
                lblError.Text = ex.Message;
            }
        }
    }
}