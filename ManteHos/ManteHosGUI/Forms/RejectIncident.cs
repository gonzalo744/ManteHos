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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ManteHosGUI.Forms
{
    public partial class RejectIncident : ManteHosFormBase
    {
        public RejectIncident(IManteHosService s) : base(s)
        {
            InitializeComponent();
        }

        public void Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void Button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Equals(""))
            {
                MessageBox.Show("Es necesario escribir la causa del rechazo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reason = textBox1.Text;

            service.rejectIncident(Id_Incidencia, reason);


            this.Close();
        }

        public int Id_Incidencia
        {
            get;
            set;
        }
    }
}
