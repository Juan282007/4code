class Program
{
    static void Main()
    {
        Console.WriteLine("Atributos");
        var attr = new Atributos();
        Console.WriteLine($"Nombre: {attr.Nombre}, Salud: {attr.Salud}, Energía: {attr.Energia}, Clase: {attr.Clase}, Activo: {attr.Activo}");

        Console.WriteLine("\nClases");
        var cls = new Clases();
        Console.WriteLine($"Jugador: {cls.Jugador.Nombre}, Nivel: {cls.Jugador.Nivel}");
        Console.WriteLine($"Enemigo: {cls.Enemigo.Tipo}, Fuerza: {cls.Enemigo.Fuerza}");
        Console.WriteLine($"Arma: {cls.Arma.Nombre}, Daño: {cls.Arma.Daño}");

        Console.WriteLine("\nMétodos con parámetros");
        var mp = new MetodosConParametros();
        mp.Atacar("Dragón");
        mp.Curar("Juan", 50);
        mp.Mover("Norte");
        mp.Comprar("Poción", 25.5);
        mp.Equipar("Espada");

        Console.WriteLine("\nMétodos con retorno");
        var mr = new MetodosConRetorno();
        Console.WriteLine($"Nivel: {mr.ObtenerNivel()}");
        Console.WriteLine($"Arma: {mr.ObtenerArma()}");
        Console.WriteLine($"Daño: {mr.ObtenerDaño()}");
        Console.WriteLine($"Misión completada: {mr.MisionCompletada()}");
        Console.WriteLine($"Mapa: {mr.ObtenerMapa()}");

        Console.WriteLine("\nMétodos sin parámetros");
        var sp = new MetodosSinParametros();
        sp.IniciarJuego();
        sp.MostrarMenu();
        sp.CargarMapa();
        sp.GuardarPartida();
        sp.SalirJuego();

        Console.WriteLine("\nMétodos sin retorno");
        var sr = new MetodosSinRetorno();
        sr.MostrarJugador();
        sr.MostrarArma();
        sr.MostrarEnemigo();
        sr.MostrarMapa();
        sr.MostrarEstado();

        Console.WriteLine("\nModificadores de acceso");
        var acc = new ModificadoresAcceso();
        acc.MostrarPublico();
        acc.MostrarPrivadoProtegido();
        acc.MostrarDefault();

        Console.WriteLine("\nObjetos");
        var obj = new Objetos();
        Console.WriteLine($"Jugador: {obj.Jugador1.Nombre}, Nivel: {obj.Jugador1.Nivel}");
        Console.WriteLine($"Arma: {obj.Espada.Tipo}, Daño: {obj.Espada.Daño}");
        Console.WriteLine($"Enemigo: {obj.Dragon.Nombre}, Salud: {obj.Dragon.Salud}");

        Console.WriteLine("\nTipos de datos");
        var tipos = new TiposDeDatos();
        Console.WriteLine($"Jugador: {tipos.Jugador}, Nivel: {tipos.Nivel}, Puntos: {tipos.Puntos}, Vivo: {tipos.Vivo}");
        Console.WriteLine($"Armas: {string.Join(", ", tipos.Armas)}");
    }
}
