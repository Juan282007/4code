export class Clases {
    constructor() {
        this.Jugador = class {
            constructor() {
                this.nombre = "Juan";
                this.nivel = 10;
            }
        };
        this.Enemigo = class {
            constructor() {
                this.tipo = "Guerrero";
                this.fuerza = 50;
            }
        };
        this.Arma = class {
            constructor() {
                this.nombre = "Espada Maestra";
                this.daño = 100;
            }
        };
        this.Mapa = class {
            constructor() {
                this.nombre = "Bosque Perdido";
                this.dificultad = "Alta";
            }
        };
        this.Pocion = class {
            constructor() {
                this.color = "Roja";
                this.cura = 25;
            }
        };
    }
}