using System;
using System.Drawing;
using System.Windows.Forms;
using NeuroHealthDesktop.Servicios;
using NeuroHealthDesktop.Enums;

namespace NeuroHealthDesktop.Forms
{
    public partial class FrmEstadisticas : Form
    {
        private readonly ServicioPacientes _servicioPacientes;
        public FrmEstadisticas(ServicioPacientes servicio)
        {
            InitializeComponent();
            _servicioPacientes = servicio ?? throw new ArgumentNullException(nameof(servicio));

            CalcularEstadisticas();
        }

        private void CalcularEstadisticas()
        {
            try
            {
                lblEdadPromedioValor.Text = $"{_servicioPacientes.CalcularEdadPromedioAdmitidos():F1} años";
                lblPorcentajeCriticosValor.Text = $"{_servicioPacientes.CalcularPorcentajeCriticos():F1}%";
                lblAdmitidosValor.Text = _servicioPacientes.ContarAdmitidos().ToString();
                lblEnEsperaValor.Text = _servicioPacientes.ContarEnEspera().ToString();

                int verdes = _servicioPacientes.ContarPorNivel(NivelUrgencia.Verde);
                int amarillos = _servicioPacientes.ContarPorNivel(NivelUrgencia.Amarillo);
                int rojos = _servicioPacientes.ContarPorNivel(NivelUrgencia.Rojo);

                lblVerdesValor.Text = verdes.ToString();
                lblAmarillosValor.Text = amarillos.ToString();
                lblRojosValor.Text = rojos.ToString();

                lblAmarillosValor.ForeColor = Color.Black;
                lblRojosValor.ForeColor = Color.Black;
                lblAmarillosValor.Font = new Font(lblAmarillosValor.Font, FontStyle.Regular);
                lblRojosValor.Font = new Font(lblRojosValor.Font, FontStyle.Regular);

                if (amarillos > 0)
                {
                    lblAmarillosValor.ForeColor = Color.Orange;
                    lblAmarillosValor.Font = new Font(lblAmarillosValor.Font, FontStyle.Bold);
                }

                if (rojos > 0)
                {
                    lblRojosValor.ForeColor = Color.Red;
                    lblRojosValor.Font = new Font(lblRojosValor.Font, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al calcular estadisticas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try { _servicioPacientes.RecargarDesdeBaseDeDatos(); CalcularEstadisticas(); }
            catch (Microsoft.Data.SqlClient.SqlException) { MessageBox.Show("No se pudo actualizar."); }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
