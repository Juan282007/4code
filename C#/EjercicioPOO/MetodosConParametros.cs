public class MetodosConParametros
{
    public void Atacar(string enemigo)
    {
        Console.WriteLine($"Atacando a {enemigo}");
    }

    public void Curar(string jugador, int cantidad)
    {
        Console.WriteLine($"{jugador} recuperó {cantidad} puntos de vida");
    }

    public void Mover(string direccion)
    {
        Console.WriteLine($"Moviéndose hacia {direccion}");
    }

    public void Comprar(string objeto, double precio)
    {
        Console.WriteLine($"Compró {objeto} por ${precio}");
    }

    public void Equipar(string objeto)
    {
        Console.WriteLine($"Equipó {objeto}");
    }
}
