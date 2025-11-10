 export class M_Parametros {
    atacar(enemigo) {
        console.log(`Atacando a ${enemigo}`);
    }

    curar(jugador, cantidad) {
        console.log(`${jugador} recuperó ${cantidad} puntos de vida`);
    }

    mover(direccion) {
        console.log(`Moviéndose hacia ${direccion}`);
    }

    comprar(objeto, precio) {
        console.log(`Compró ${objeto} por $${precio}`);
    }

    equipar(objeto) {
        console.log(`Equipó ${objeto}`);
    }
}
