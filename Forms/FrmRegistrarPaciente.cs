using NeuroHealthDesktop.Servicios;
using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Enums;
using System;
using System.Windows.Forms;

namespace NeuroHealthDesktop.Forms
{
    public partial class FrmRegistrarPaciente : Form
    {
        private ServicioPacientes servicioPacientes;

        public FrmRegistrarPaciente(ServicioPacientes servicioPacientes)
        {
            InitializeComponent();
            this.servicioPacientes = servicioPacientes;
            txtDni.MaxLength = 8;
            txtNombreApellido.MaxLength = txtAdultoResponsable.MaxLength = 120;
            txtPresion.PlaceholderText = "Ej. 120/80";
            nudTemperatura.Increment = 0.1m;
            CargarCombos();
            ConfigurarEstadoInicial();
        }

        private void CargarCombos()
        {
            cmbMotivo.DataSource = Enum.GetValues(typeof(MotivoConsulta));
            cmbTipoPaciente.DataSource = Enum.GetValues(typeof(TipoPaciente));
        }

        private void ConfigurarEstadoInicial()
        {
            cmbTipoPaciente.SelectedItem = TipoPaciente.Guardia;
        }

        private void cmbTipoPaciente_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esPediatrico = cmbTipoPaciente.SelectedItem is TipoPaciente.Pediatrico;
            txtAdultoResponsable.Enabled = lblAdultoResponsable.Enabled = esPediatrico;
            chkRequiereCamilla.Enabled = !esPediatrico;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDni.Text) ||
                string.IsNullOrWhiteSpace(txtNombreApellido.Text))
            {
                MessageBox.Show("El DNI y el Nombre/Apellido son campos obligatorios.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtDni.Text.Length != 8 || !txtDni.Text.All(char.IsAsciiDigit) || txtDni.Text[0] == '0')
            {
                MessageBox.Show("El DNI debe tener exactamente 8 dígitos numéricos.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudEdad.Value <= 0)
            {
                MessageBox.Show("La edad debe ser mayor a 0.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Paciente nuevoPaciente = CrearPacienteDesdeFormulario();

                var resultado = servicioPacientes.RegistrarPaciente(nuevoPaciente);

                if (resultado.Exito)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el paciente: " + resultado.Mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                MessageBox.Show("No se pudo confirmar el registro. Actualizá el listado antes de reintentar.");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Revisá los datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Paciente CrearPacienteDesdeFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNombreApellido.Text))
                throw new ArgumentException("El nombre y apellido son obligatorios.");

            long dni = ObtenerDni();
            string nombre = txtNombreApellido.Text.Trim();
            int edad = (int)nudEdad.Value;

            TipoPaciente tipo = cmbTipoPaciente.SelectedItem != null ? (TipoPaciente)cmbTipoPaciente.SelectedItem : TipoPaciente.Guardia;
            MotivoConsulta motivo = cmbMotivo.SelectedItem != null ? (MotivoConsulta)cmbMotivo.SelectedItem : MotivoConsulta.Otro;

            SignosVitales signos = new SignosVitales(
                (int)nudPulso.Value,
                nudTemperatura.Value,
                txtPresion.Text.Trim(),
                (int)nudSaturacion.Value,
                (int)nudDolor.Value
            );

            if (tipo == TipoPaciente.Pediatrico)
            {
                string adulto = txtAdultoResponsable.Text.Trim();
                if (string.IsNullOrWhiteSpace(adulto)) throw new ArgumentException("El adulto responsable es obligatorio.");

                var pacienteP = new PacientePediatrico(dni, nombre, edad, motivo, signos, adulto);
                pacienteP.RequiereCamilla = null;

                return pacienteP;
            }
            else
            {
                var pacienteG = new PacienteGuardia(dni, nombre, edad, motivo, signos);

                pacienteG.RequiereCamilla = chkRequiereCamilla.Checked;

                pacienteG.AdultoResponsable = null;

                return pacienteG;
            }
        }

        private long ObtenerDni()
        {
            if (long.TryParse(txtDni.Text, out long dni))
            {
                return dni;
            }
            throw new ArgumentException("El DNI ingresado no es válido.");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
