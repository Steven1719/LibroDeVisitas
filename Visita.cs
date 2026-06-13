public class Visita
{
    public string Autor { get; }
    public string Mensaje { get; }
    public DateTime Fecha { get; }

    public Visita(string autor, string mensaje)
    {
        Autor = string.IsNullOrWhiteSpace(autor) ? "Anónimo" : autor;
        Mensaje = string.IsNullOrWhiteSpace(mensaje) ? "Sin comentario" : mensaje;
        Fecha = DateTime.Now;
    }

    public override string ToString()
    {
        return $"{Fecha:yyyy-MM-dd HH:mm:ss} | {Autor} | {Mensaje}";
    }
}