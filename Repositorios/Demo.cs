using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Enums;
using NeuroHealthDesktop.Interfaces;

namespace NeuroHealthDesktop.Repositorios;

public sealed class PacientesDemo : IRepositorioPacientes
{
    private readonly Dictionary<long, Paciente> datos = new();

    public void Agregar(Paciente paciente) => datos.Add(paciente.Dni, paciente);
    public List<Paciente> ObtenerTodos() => datos.Values.OrderBy(p => p.FechaIngreso).ToList();
    public Paciente? BuscarPorDni(long dni) => datos.GetValueOrDefault(dni);
    public bool ExisteDni(long dni) => datos.ContainsKey(dni);
    public List<Paciente> FiltrarPorNivel(NivelUrgencia nivel) =>
        ObtenerTodos().Where(p => p.NivelUrgencia == nivel).ToList();

    public bool IntentarAdmitir(long dni, NivelUrgencia nivel)
    {
        var p = BuscarPorDni(dni);
        if (p?.NivelUrgencia != NivelUrgencia.SinEvaluar) return false;
        p.NivelUrgencia = nivel;
        return true;
    }

    public static PacientesDemo CrearEjemplo()
    {
        var datos = new PacientesDemo();
        datos.Agregar(new PacienteGuardia(90000001, "Ejemplo A", 32, MotivoConsulta.ControlGeneral,
            new SignosVitales(80, 36.5m, "120/80", 98, 1)));
        datos.Agregar(new PacientePediatrico(90000002, "Ejemplo B", 9, MotivoConsulta.Fiebre,
            new SignosVitales(95, 38.2m, "105/70", 97, 2), "Tutor de ejemplo"));
        datos.Agregar(new PacienteGuardia(90000003, "Ejemplo C", 46, MotivoConsulta.Traumatismo,
            new SignosVitales(91, 37m, "120/80", 96, 9)) { NivelUrgencia = NivelUrgencia.Rojo });
        return datos;
    }
}

public sealed class ObservacionesDemo : IRepositorioObservaciones
{
    private readonly List<Observacion> notas = new();
    public void Agregar(Observacion nota)
    {
        nota.Id = notas.Count + 1;
        notas.Add(nota);
    }

    public List<Observacion> ObtenerTodas() => notas.ToList();
    public List<Observacion> ObtenerPorDniPaciente(long dni) =>
        notas.Where(n => n.DniPaciente == dni).ToList();
}
