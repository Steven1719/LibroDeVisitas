public class VisitaFileRepository : IVisitaRepository
{
    private readonly string _rutaDirectorio;
    private readonly string _rutaArchivo;

    public VisitaFileRepository(string rutaDirectorio, string nombreArchivo)
    {
        _rutaDirectorio = rutaDirectorio;
        _rutaArchivo = Path.Combine(_rutaDirectorio, nombreArchivo);

        if (!Directory.Exists(_rutaDirectorio))
        {
            Directory.CreateDirectory(_rutaDirectorio);
        }
    }

    public void Agregar(Visita visita)
    {
        using StreamWriter sw = File.AppendText(_rutaArchivo);
        sw.WriteLine(visita.ToString());
    }

    public string ObtenerHistorial()
    {
        if (!File.Exists(_rutaArchivo))
        {
            return "El historial está vacío o el archivo aún no existe.";
        }
        return File.ReadAllText(_rutaArchivo);
    }
}