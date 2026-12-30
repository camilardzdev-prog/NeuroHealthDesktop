using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Enums;
using NeuroHealthDesktop.Interfaces;
using NeuroHealthDesktop.Repositorios;
using NeuroHealthDesktop.Servicios;

namespace NeuroHealthDesktop.Forms;

public partial class FrmPrincipal : Form
{
    private readonly ServicioPacientes pacientes;
    private readonly ServicioObservaciones observaciones;
    private readonly string modo;

    public FrmPrincipal()
    {
        InitializeComponent();
        string? cadena = Environment.GetEnvironmentVariable("NEUROHEALTH_SQL");
        bool demo = string.IsNullOrWhiteSpace(cadena);
        IRepositorioPacientes repo = demo ? PacientesDemo.CrearEjemplo() : new RepositorioPacientes(cadena!);
        IRepositorioObservaciones notas = demo ? new ObservacionesDemo() : new RepositorioObservaciones(cadena!);
        pacientes = new ServicioPacientes(repo, new ServicioTriaje());
        observaciones = new ServicioObservaciones(notas, repo);
        modo = demo ? "Demo en memoria · Los cambios se pierden al cerrar" : "SQL Server · Datos de prueba";
        lblAyudaPrincipal.Text = "Simulación académica · Usá solo datos ficticios · Sin uso clínico";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScroll = true;
        BackColor = Color.FromArgb(243, 248, 250);
        ForeColor = Color.FromArgb(23, 53, 75);
        lblTitulo.ForeColor = Color.FromArgb(0, 100, 100);
        lblEstado.Top = btnSalir.Bottom + 22;
        ClientSize = new Size(ClientSize.Width, lblEstado.Bottom + 22);
        foreach (var btn in Controls.OfType<Button>())
        {
            bool principal = btn == btnNuevoPaciente || btn == btnEvaluarPaciente;
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = principal ? lblTitulo.ForeColor : Color.White;
            btn.ForeColor = principal ? Color.White : ForeColor;
            btn.FlatAppearance.BorderColor = principal ? lblTitulo.ForeColor : Color.FromArgb(180, 203, 212);
        }
        ConfigurarTabla(dgvColaEspera, false);
        ConfigurarTabla(dgvPacientesAdmitidos, true);
        dgvColaEspera.CellFormatting += FormatearNivel;
        dgvPacientesAdmitidos.CellFormatting += FormatearNivel;
        MostrarDatos();
    }

    private static void ConfigurarTabla(DataGridView tabla, bool admitidos)
    {
        tabla.ReadOnly = true;
        tabla.AllowUserToAddRows = tabla.AllowUserToDeleteRows = false;
        tabla.MultiSelect = tabla.RowHeadersVisible = tabla.AutoGenerateColumns = false;
        tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabla.BackgroundColor = Color.White;
        tabla.BorderStyle = BorderStyle.None;
        tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tabla.GridColor = Color.FromArgb(224, 234, 238);
        tabla.EnableHeadersVisualStyles = false;
        tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 53, 75);
        tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(23, 53, 75);
        tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        tabla.ColumnHeadersHeight = tabla.Font.Height + 18;
        tabla.RowTemplate.Height = tabla.Font.Height + 18;
        tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(202, 237, 234);
        tabla.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 66, 72);
        tabla.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        void Columna(string campo, string titulo, int ancho) =>
            tabla.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = campo, DataPropertyName = campo, HeaderText = titulo, FillWeight = ancho,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        Columna(nameof(Paciente.Dni), "DNI", 85);
        Columna(nameof(Paciente.Nombre), "Nombre", 128);
        Columna(nameof(Paciente.Edad), "Edad", 52);
        Columna(nameof(Paciente.Tipo), "Tipo", 90);
        if (admitidos) Columna(nameof(Paciente.NivelUrgencia), "Nivel", 85);
        else Columna(nameof(Paciente.Motivo), "Motivo", 115);
    }

    private static void FormatearNivel(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.CellStyle == null) return;
        if (e.Value is TipoPaciente.Pediatrico) { e.Value = "Pediátrico"; e.FormattingApplied = true; }
        if (e.Value is MotivoConsulta motivo)
        {
            e.Value = motivo switch
            {
                MotivoConsulta.ControlGeneral => "Control general",
                MotivoConsulta.DolorToracico => "Dolor torácico",
                MotivoConsulta.DificultadRespiratoria => "Dificultad respiratoria",
                MotivoConsulta.DolorAbdominal => "Dolor abdominal",
                MotivoConsulta.PerdidaConocimiento => "Pérdida de conocimiento",
                _ => motivo.ToString()
            };
            e.FormattingApplied = true;
        }
        if (e.Value is not NivelUrgencia nivel) return;
        e.CellStyle.ForeColor = nivel switch
        {
            NivelUrgencia.Rojo => Color.DarkRed,
            NivelUrgencia.Amarillo => Color.FromArgb(124, 80, 0),
            _ => Color.DarkGreen
        };
    }

    private void MostrarDatos()
    {
        dgvColaEspera.DataSource = pacientes.ObtenerEnEspera();
        dgvPacientesAdmitidos.DataSource = pacientes.ObtenerAdmitidos();
        btnEvaluarPaciente.Enabled = pacientes.ContarEnEspera() > 0;
        lblColaEspera.Text = $"Pacientes en espera  ·  {pacientes.ContarEnEspera()}";
        lblPacientesAdmitidos.Text = $"Pacientes admitidos  ·  {pacientes.ContarAdmitidos()}";
        lblEstado.Text = modo;
    }

    private void btnNuevoPaciente_Click(object? sender, EventArgs e)
    {
        using var form = new FrmRegistrarPaciente(pacientes);
        if (form.ShowDialog(this) == DialogResult.OK) MostrarDatos();
    }

    private void btnEvaluarPaciente_Click(object? sender, EventArgs e)
    {
        if (dgvColaEspera.CurrentRow?.DataBoundItem is not Paciente p) return;
        try
        {
            var resultado = pacientes.EvaluarPaciente(p.Dni);
            if (!resultado.Exito) { MessageBox.Show(resultado.Mensaje); return; }
            MostrarDatos();
            lblEstado.Text = $"{modo}   ·   {p.Nombre} — {p.NivelUrgencia}";
        }
        catch (Microsoft.Data.SqlClient.SqlException) { MessageBox.Show("No se pudo confirmar. Actualizá el listado."); }
    }

    private void btnObservaciones_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = new FrmObservaciones(observaciones, pacientes,
                dgvPacientesAdmitidos.CurrentRow?.DataBoundItem as Paciente);
            form.ShowDialog(this);
        }
        catch (Microsoft.Data.SqlClient.SqlException) { MessageBox.Show("No se pudieron consultar las notas."); }
    }

    private void btnEstadisticas_Click(object? sender, EventArgs e)
    {
        using var form = new FrmEstadisticas(pacientes);
        form.ShowDialog(this);
        MostrarDatos();
    }

    private void btnActualizar_Click(object? sender, EventArgs e)
    {
        try { pacientes.RecargarDesdeBaseDeDatos(); MostrarDatos(); }
        catch (Microsoft.Data.SqlClient.SqlException) { MessageBox.Show("No se pudo actualizar. Se conserva la vista anterior."); }
    }

    private void btnSalir_Click(object? sender, EventArgs e) => Close();
}
