IVisitaRepository repository = new VisitaFileRepository(@"C:\guestbook", "visitas.txt");
VisitaService service = new VisitaService(repository);

Console.WriteLine("=== LIBRO DE VISITAS ===");
Console.Write("Tu nombre: ");
string nombre = Console.ReadLine()!;

Console.Write("Tu comentario: ");
string comentario = Console.ReadLine()!;

try
{
    service.RegistrarVisita(nombre, comentario);

    Console.WriteLine("\n--- HISTORIAL COMPLETO ---");
    Console.WriteLine(service.ConsultarHistorial());
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"\nError: Permisos insuficientes para escribir en el disco. {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"\nError de entrada/salida: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"\nError inesperado: {ex.Message}");
}

Console.WriteLine("\nGracias por su visita");