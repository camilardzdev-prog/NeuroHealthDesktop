using NeuroHealthDesktop.Forms;

namespace NeuroHealthDesktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Application.Run(new FrmPrincipal());
        }
        catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or InvalidOperationException
            or ArgumentException or FormatException)
        {
            MessageBox.Show("No se pudo iniciar. Revisá NEUROHEALTH_SQL y el esquema de la base. " +
                "Quitá la variable para abrir la demostración en memoria.", "NeuroHealth");
        }
    }
}
