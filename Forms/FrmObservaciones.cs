using NeuroHealthDesktop.Servicios;
using NeuroHealthDesktop.Dominio;
using Microsoft.Data.SqlClient;

namespace NeuroHealthDesktop.Forms;

public partial class FrmObservaciones : Form
{
    private readonly ServicioObservaciones notas;
    private readonly ServicioPacientes pacientes;
    private long? dniConfirmado;

    public FrmObservaciones(ServicioObservaciones servicioObs, ServicioPacientes servicioPac, Paciente? paciente)
    {
        InitializeComponent();
        notas = servicioObs;
        pacientes = servicioPac;
        txtDni.MaxLength = 8;
        txtObservacion.MaxLength = 2000;
        lstObservaciones.HorizontalScrollbar = true;
        btnAgregar.Enabled = false;
        txtDni.TextChanged += (_, _) =>
        {
            dniConfirmado = null;
            btnAgregar.Enabled = false;
            lblAyuda.Text = "Buscá el DNI para confirmar la identidad.";
            lstObservaciones.Items.Clear();
            txtObservacion.Clear();
        };
        if (paciente != null) Mostrar(paciente);
    }

    private void Mostrar(Paciente p)
    {
        txtDni.Text = p.Dni.ToString();
        Cargar(p.Dni);
        lblAyuda.Text = $"{p.Nombre} · {p.Edad} años · {p.NivelUrgencia}";
        dniConfirmado = p.Dni;
        btnAgregar.Enabled = true;
    }

    private void Cargar(long dni)
    {
        var lista = notas.ObtenerObservacionesPorPaciente(dni);
        lstObservaciones.Items.Clear();
        foreach (var nota in lista)
            lstObservaciones.Items.Add($"{nota.Fecha:g} — {nota.Texto.ReplaceLineEndings(" / ")}");
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        try
        {
            if (long.TryParse(txtDni.Text, out long dni) && pacientes.ObtenerPorDni(dni) is Paciente p)
                Mostrar(p);
            else MessageBox.Show("No se encontró el DNI.");
        }
        catch (SqlException) { MessageBox.Show("No se pudo consultar la base."); }
    }

    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        if (dniConfirmado is not long dni) return;
        try
        {
            var resultado = notas.AgregarObservacion(dni, txtObservacion.Text.Trim());
            if (!resultado.Exito) { MessageBox.Show(resultado.Mensaje); return; }
            txtObservacion.Clear();
        }
        catch (SqlException) { MessageBox.Show("No se confirmó la nota. Verificá el historial antes de reintentar."); return; }
        try { Cargar(dni); }
        catch (SqlException) { MessageBox.Show("Nota guardada. Volvé a buscar para actualizar el historial."); }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();
}
