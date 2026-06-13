public class VisitaService
{
    private readonly IVisitaRepository _repository;

    public VisitaService(IVisitaRepository repository)
    {
        _repository = repository;
    }

    public void RegistrarVisita(string autor, string mensaje)
    {
        Visita nuevaVisita = new Visita(autor, mensaje);
        _repository.Agregar(nuevaVisita);
    }

    public string ConsultarHistorial()
    {
        return _repository.ObtenerHistorial();
    }
}