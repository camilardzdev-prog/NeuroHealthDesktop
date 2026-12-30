using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Enums;
using NeuroHealthDesktop.Forms;
using NeuroHealthDesktop.Repositorios;
using NeuroHealthDesktop.Servicios;

internal static class Program
{
    private static int total;
    private static void Verificar(bool condicion, string caso)
    {
        if (!condicion) throw new Exception(caso);
        Console.WriteLine($"OK {++total} - {caso}");
    }

    private static T Campo<T>(Form ventana, string nombre) where T : Control =>
        (T)ventana.Controls.Find(nombre, true).Single();

    private static void Abrir(Form f)
    {
        f.ShowInTaskbar = false;
        f.Opacity = 0;
        f.Show();
        Application.DoEvents();
    }

    [STAThread]
    static void Main(string[] args)
    {
        Environment.SetEnvironmentVariable("NEUROHEALTH_SQL", null);
        ApplicationConfiguration.Initialize();
        var repo = PacientesDemo.CrearEjemplo();
        var pacientes = new ServicioPacientes(repo, new ServicioTriaje());
        var notas = new ServicioObservaciones(new ObservacionesDemo(), repo);
        var a = pacientes.ObtenerEnEspera()[0];
        var b = pacientes.ObtenerEnEspera()[1];
        Verificar(pacientes.CalcularPorcentajeCriticos() == 100, "Estadística inicial");
        Verificar(!pacientes.RegistrarPaciente(a).Exito, "DNI duplicado");
        Verificar(pacientes.EvaluarPaciente(b.Dni).Dato == b && b.NivelUrgencia == NivelUrgencia.Amarillo,
            "Evaluación del segundo registro");
        Verificar(pacientes.ObtenerEnEspera().Single() == a && a.NivelUrgencia == NivelUrgencia.SinEvaluar,
            "La primera fila permanece intacta");
        Verificar(!pacientes.EvaluarPaciente(b.Dni).Exito, "Sin doble admisión");
        Verificar(pacientes.CalcularPorcentajeCriticos() == 50, "Porcentaje recalculado");
        Verificar(pacientes.EvaluarPaciente(a.Dni).Exito && a.NivelUrgencia == NivelUrgencia.Verde, "Último pendiente");
        Verificar(pacientes.ContarEnEspera() == 0 && pacientes.ContarAdmitidos() == 3, "Cola vacía");
        Verificar(!notas.AgregarObservacion(11111111, "Ejemplo").Exito, "DNI inexistente");
        Verificar(!notas.AgregarObservacion(a.Dni, "  ").Exito, "Nota vacía");
        const string texto = "Línea 1 | A\nLínea 2";
        notas.AgregarObservacion(b.Dni, texto);
        Verificar(notas.ObtenerObservacionesPorPaciente(b.Dni).Single().Texto == texto &&
            notas.ObtenerObservacionesPorPaciente(a.Dni).Count == 0, "Nota multilínea aislada por DNI");
        var nuevo = new PacienteGuardia(90000004, "Ejemplo D", 20, MotivoConsulta.Otro,
            new SignosVitales(90, 37, "texto", 95, 0));
        Verificar(!pacientes.RegistrarPaciente(nuevo).Exito, "Formato de presión");
        nuevo.Signos.Presion = "120/80";
        Verificar(pacientes.RegistrarPaciente(nuevo).Exito, "Alta válida");
        Verificar(!pacientes.RegistrarPaciente(new PacientePediatrico(90000005, "E", 8,
            MotivoConsulta.Otro, nuevo.Signos, "")).Exito, "Responsable obligatorio");
        repo.IntentarAdmitir(nuevo.Dni, NivelUrgencia.Amarillo);
        Verificar(!pacientes.EvaluarPaciente(nuevo.Dni).Exito && pacientes.ContarAdmitidos() == 3,
            "Conflicto al guardar sin mover la fila");
        pacientes.RecargarDesdeBaseDeDatos();
        Verificar(nuevo.NivelUrgencia == NivelUrgencia.Amarillo && pacientes.ContarAdmitidos() == 4,
            "La recarga conserva la clasificación guardada");

        using var principal = new FrmPrincipal();
        Abrir(principal);
        var cola = Campo<DataGridView>(principal, "dgvColaEspera");
        var admitidos = Campo<DataGridView>(principal, "dgvPacientesAdmitidos");
        Verificar(cola.Rows.Count == 2 && admitidos.Rows.Count == 1 && cola.ReadOnly, "Vista inicial");
        cola.CurrentCell = cola.Rows[1].Cells[0];
        Campo<Button>(principal, "btnEvaluarPaciente").PerformClick();
        Application.DoEvents();
        Verificar(cola.Rows.Count == 1 && ((Paciente)cola.Rows[0].DataBoundItem!).Dni == 90000001 &&
            admitidos.Rows.Count == 2, "Botón Evaluar sobre segunda fila");
        if (args is ["--captura", var ruta])
        {
            using var imagen = new Bitmap(principal.Width, principal.Height);
            principal.DrawToBitmap(imagen, principal.Bounds with { X = 0, Y = 0 });
            imagen.Save(ruta, System.Drawing.Imaging.ImageFormat.Png);
        }
        using var registro = new FrmRegistrarPaciente(pacientes);
        Abrir(registro);
        Campo<ComboBox>(registro, "cmbTipoPaciente").SelectedItem = TipoPaciente.Pediatrico;
        Verificar(Campo<TextBox>(registro, "txtAdultoResponsable").Enabled &&
            !Campo<CheckBox>(registro, "chkRequiereCamilla").Enabled, "Campos de pediatría");
        Campo<ComboBox>(registro, "cmbTipoPaciente").SelectedItem = TipoPaciente.Guardia;
        Campo<TextBox>(registro, "txtDni").Text = "90000006";
        Campo<TextBox>(registro, "txtNombreApellido").Text = "Ejemplo F";
        Campo<NumericUpDown>(registro, "nudEdad").Value = 30;
        Campo<NumericUpDown>(registro, "nudPulso").Value = 83;
        Campo<NumericUpDown>(registro, "nudTemperatura").Value = 36.5m;
        Campo<NumericUpDown>(registro, "nudSaturacion").Value = 97;
        Campo<TextBox>(registro, "txtPresion").Text = "120/80";
        Campo<CheckBox>(registro, "chkRequiereCamilla").Checked = false;
        Campo<Button>(registro, "btnGuardar").PerformClick();
        Verificar(repo.BuscarPorDni(90000006)?.RequiereCamilla == false, "Alta sin camilla desde formulario");
        using var ficha = new FrmObservaciones(notas, pacientes, a);
        Abrir(ficha);
        Campo<TextBox>(ficha, "txtObservacion").Text = "Seguimiento de ejemplo";
        Campo<Button>(ficha, "btnAgregar").PerformClick();
        Verificar(Campo<ListBox>(ficha, "lstObservaciones").Items.Count == 1, "Guardar nota desde formulario");
        Campo<TextBox>(ficha, "txtDni").Text = "90000002";
        Verificar(!Campo<Button>(ficha, "btnAgregar").Enabled, "Cambio de identidad requiere nueva búsqueda");
        using var resumen = new FrmEstadisticas(pacientes);
        Abrir(resumen);
        Verificar(Campo<Label>(resumen, "lblAdmitidosValor").Text == "4", "Estadísticas en pantalla");
    }
}
