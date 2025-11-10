export class M_Acceso {
    constructor() {
        this.juego = "Aventura Épica"; // público
        this._codigoSecreto = 1234; // privado simulado
        this._servidor = "Colombia"; // protegido simulado
        this.creador = "Juan"; // default
    }

    mostrarPublico() {
        console.log("Juego: " + this.juego);
    }

    mostrarPrivado() {
        console.log("Código secreto: " + this._codigoSecreto);
    }

    mostrarProtegido() {
        console.log("Servidor: " + this._servidor);
    }

    mostrarDefault() {
        console.log("Creador: " + this.creador);
    }
}
