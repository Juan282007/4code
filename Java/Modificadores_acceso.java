public class Modificadores_acceso {

    public String juego = "Aventura Épica";
    private int codigoSecreto = 1234;
    protected String servidor = "Colombia";
    String creador = "Juan";

    public void mostrarPublico() {
        System.out.println("Juego: " + juego);
    }

    private void mostrarPrivado() {
        System.out.println("Código secreto: " + codigoSecreto);
    }

    protected void mostrarProtegido() {
        System.out.println("Servidor: " + servidor);
    }

    void mostrarDefault() {
        System.out.println("Creador: " + creador);
    }
}
