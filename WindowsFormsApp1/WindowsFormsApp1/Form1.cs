using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FrmSolicitud : Form
    {
        public FrmSolicitud()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = string.Empty;
            txtDNI.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            cmbTipovehiculo.Text = string.Empty;
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            string error = "Error";

            if (txtNombre.Text == string.Empty)
            {
                error += "\nEl campo nombre esta vacio.";
            }
             if (txtNombre.Text.Length < 3)
            {
                error += "\nEl nombre tiene que tener minimo 3 caracteres";
            }
             if (txtDNI.Text == string.Empty)
            {
                error += "\nEl campo DNI esta vacio.";
            }
             if (txtDNI.Text.Length != 13)
            {
                error += "\nEl campo DNI tiene que tener exactamente 13 caracteres";
            }
             if (txtTelefono.Text == string.Empty)
            {
                error += "\nEl campo telefono esta vacio.";
            }
             if (cmbTipovehiculo.Text == string.Empty)
            {
                error += "\nTipo de vehiculo esta vacio.";
            }
            if(error == "Error") 
            {
                MessageBox.Show($"Nombre: {txtNombre.Text}\n" +
                    $"DNI: {txtDNI.Text}\n" +
                    $"Telefono: {txtTelefono.Text}\n" +
                    $"Tipo de vehiculo: {cmbTipovehiculo.Text}", "Resumen");
            }
            else
                {
                    MessageBox.Show($"{error}");
                }
        }
    }
}
