public class MainJuego {
    public static void main(String[] args) {
        // ----------- Clase atributos -----------
        Atributos atributos = new Atributos();
        System.out.println("Clase Atributos");
        System.out.println("Nombre: " + atributos.nombre);
        System.out.println("Salud: " + atributos.salud);
        System.out.println("Energía: " + atributos.energia);
        System.out.println("Clase: " + atributos.clase);
        System.out.println("Activo: " + atributos.activo);
        System.out.println();

        // ----------- Clases internas de Clases -----------
        Clases clases = new Clases();
        Clases.Jugador jugador1 = clases.new Jugador();
        Clases.Enemigo enemigo1 = clases.new Enemigo();
        Clases.Arma arma1 = clases.new Arma();
        Clases.Mapa mapa1 = clases.new Mapa();
        Clases.Pocion pocion1 = clases.new Pocion();

        System.out.println("Clases Internas");
        System.out.println("Jugador: " + jugador1.nombre + ", Nivel: " + jugador1.nivel);
        System.out.println("Enemigo: " + enemigo1.tipo + ", Fuerza: " + enemigo1.fuerza);
        System.out.println("Arma: " + arma1.nombre + ", Daño: " + arma1.daño);
        System.out.println("Mapa: " + mapa1.nombre + ", Dificultad: " + mapa1.dificultad);
        System.out.println("Poción: " + pocion1.color + ", Cura: " + pocion1.cura);
        System.out.println();

        // ----------- Métodos con parámetros -----------
        Metodos_con_parametros metodosP = new Metodos_con_parametros();
        System.out.println("Métodos con Parámetros");
        metodosP.atacar("Orco");
        metodosP.curar("Juan", 30);
        metodosP.mover("Norte");
        metodosP.comprar("Armadura", 150.0);
        metodosP.equipar("Arco");
        System.out.println();

        // ----------- Métodos con retorno -----------
        Metodos_con_retorno metodosR = new Metodos_con_retorno();
        System.out.println("Métodos con Retorno");
        System.out.println("Nivel: " + metodosR.obtenerNivel());
        System.out.println("Arma: " + metodosR.obtenerArma());
        System.out.println("Daño: " + metodosR.obtenerDaño());
        System.out.println("Misión completada: " + metodosR.misionCompletada());
        System.out.println("Mapa: " + metodosR.obtenerMapa());
        System.out.println();

        // ----------- Métodos sin parámetros -----------
        Metodos_sin_parametros metodosSP = new Metodos_sin_parametros();
        System.out.println("Métodos sin Parámetros");
        metodosSP.iniciarJuego();
        metodosSP.mostrarMenu();
        metodosSP.cargarMapa();
        metodosSP.guardarPartida();
        metodosSP.salirJuego();
        System.out.println();

        // ----------- Métodos sin retorno -----------
        Metodos_sin_retorno metodosSR = new Metodos_sin_retorno();
        System.out.println("Métodos sin Retorno");
        metodosSR.mostrarJugador();
        metodosSR.mostrarArma();
        metodosSR.mostrarEnemigo();
        metodosSR.mostrarMapa();
        metodosSR.mostrarEstado();
        System.out.println();

        // ----------- Modificadores de acceso -----------
        Modificadores_acceso acceso = new Modificadores_acceso();
        System.out.println("Modificadores de Acceso");
        acceso.mostrarPublico();
        acceso.mostrarProtegido();  // protected
        acceso.mostrarDefault();     // default
        // acceso.mostrarPrivado();   // private no se puede acceder fuera de la clase
        System.out.println();

        // ----------- Objetos -----------
        Objetos obj = new Objetos();
        Objetos.Jugador jugadorObj = obj.jugador;
        Objetos.Arma armaObj = obj.espada;
        Objetos.Enemigo enemigoObj = obj.dragon;

        System.out.println("Objetos");
        System.out.println("Jugador: " + jugadorObj.nombre + ", Nivel: " + jugadorObj.nivel);
        System.out.println("Arma: " + armaObj.tipo + ", Daño: " + armaObj.daño);
        System.out.println("Enemigo: " + enemigoObj.nombre + ", Salud: " + enemigoObj.salud);
        System.out.println();

        // ----------- Tipos de datos -----------
        Tiposdedatos tipos = new Tiposdedatos();
        System.out.println("Tipos de Datos");
        System.out.println("Jugador: " + tipos.jugador);
        System.out.println("Nivel: " + tipos.nivel);
        System.out.println("Puntos: " + tipos.puntos);
        System.out.println("Vivo: " + tipos.vivo);
        System.out.print("Armas: ");
        for (String arma : tipos.armas) {
            System.out.print(arma + " ");
        }
        System.out.println();
    }
}


