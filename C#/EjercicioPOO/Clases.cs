public class Clases
{
    public JugadorClass Jugador { get; set; } = new JugadorClass();
    public EnemigoClass Enemigo { get; set; } = new EnemigoClass();
    public ArmaClass Arma { get; set; } = new ArmaClass();
    public MapaClass Mapa { get; set; } = new MapaClass();
    public PocionClass Pocion { get; set; } = new PocionClass();

    public class JugadorClass
    {
        public string Nombre { get; set; } = "Juan";
        public int Nivel { get; set; } = 10;
    }

    public class EnemigoClass
    {
        public string Tipo { get; set; } = "Guerrero";
        public int Fuerza { get; set; } = 50;
    }

    public class ArmaClass
    {
        public string Nombre { get; set; } = "Espada Maestra";
        public int Daño { get; set; } = 100;
    }

    public class MapaClass
    {
        public string Nombre { get; set; } = "Bosque Perdido";
        public string Dificultad { get; set; } = "Alta";
    }

    public class PocionClass
    {
        public string Color { get; set; } = "Roja";
        public int Cura { get; set; } = 25;
    }
}
