public class Objetos
{
    public Jugador Jugador1 { get; set; } = new Jugador();
    public Arma Espada { get; set; } = new Arma();
    public Enemigo Dragon { get; set; } = new Enemigo();

    public class Jugador
    {
        public string Nombre { get; set; } = "Heroe";
        public int Nivel { get; set; } = 20;
    }

    public class Arma
    {
        public string Tipo { get; set; } = "Espada";
        public int Daño { get; set; } = 70;
    }

    public class Enemigo
    {
        public string Nombre { get; set; } = "Dragon";
        public int Salud { get; set; } = 150;
    }
}
