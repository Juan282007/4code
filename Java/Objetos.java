public class Objetos {

    Jugador jugador = new Jugador();
    Arma espada = new Arma();
    Enemigo dragon = new Enemigo();

    class Jugador {
        String nombre = "Heroe";
        int nivel = 20;
    }

    class Arma {
        String tipo = "Espada";
        int daño = 70;
    }

    class Enemigo {
        String nombre = "Dragon";
        int salud = 150;
    }
}


