public class Metodos_con_parametros {

    void atacar(String enemigo) {
        System.out.println("Atacando a " + enemigo);
    }

    void curar(String jugador, int cantidad) {
        System.out.println(jugador + " recuperó " + cantidad + " puntos de vida");
    }

    void mover(String direccion) {
        System.out.println("Moviéndose hacia " + direccion);
    }

    void comprar(String objeto, double precio) {
        System.out.println("Compró " + objeto + " por $" + precio);
    }

    void equipar(String objeto) {
        System.out.println("Equipó " + objeto);
    }
}
