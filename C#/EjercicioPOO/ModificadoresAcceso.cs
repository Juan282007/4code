public class ModificadoresAcceso
{
    public string Juego { get; set; } = "Aventura Épica";  // público
    private int CodigoSecreto { get; set; } = 1234;        // privado
    protected string Servidor { get; set; } = "Colombia";  // protegido
    internal string Creador { get; set; } = "Juan";       // default (internal)

    public void MostrarPublico() => Console.WriteLine($"Juego: {Juego}");
    private void MostrarPrivado() => Console.WriteLine($"Código secreto: {CodigoSecreto}");
    protected void MostrarProtegido() => Console.WriteLine($"Servidor: {Servidor}");
    internal void MostrarDefault() => Console.WriteLine($"Creador: {Creador}");

    // Para probar los métodos privados y protegidos desde Main
    public void MostrarPrivadoProtegido()
    {
        MostrarPrivado();
        MostrarProtegido();
    }
}
