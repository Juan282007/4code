import { Atributos } from './Atributos.js';
import { Clases } from './Clases.js';
import { M_Parametros } from './M_Parametros.js';
import { M_Retorno } from './M_Retorno.js';
import { M_SinParametros } from './M_SinParametros.js';
import { M_SinRetorno } from './M_SinRetorno.js';
import { M_Acceso } from './M_Acceso.js';
import { Objetos } from './Objetos.js';
import { TiposDeDatos } from './TiposDeDatos.js';

// -------------------- Clase Atributos --------------------
let attr = new Atributos();
console.log("Clase Atributos");
console.log("Nombre:", attr.nombre);
console.log("Salud:", attr.salud);
console.log("Energía:", attr.energia);
console.log("Clase:", attr.clase);
console.log("Activo:", attr.activo);
console.log();

// -------------------- Clases internas --------------------
let clases = new Clases();
let jugador1 = new clases.Jugador();
let enemigo1 = new clases.Enemigo();
let arma1 = new clases.Arma();
let mapa1 = new clases.Mapa();
let pocion1 = new clases.Pocion();

console.log("Clases Internas");
console.log("Jugador:", jugador1.nombre, "Nivel:", jugador1.nivel);
console.log("Enemigo:", enemigo1.tipo, "Fuerza:", enemigo1.fuerza);
console.log("Arma:", arma1.nombre, "Daño:", arma1.daño);
console.log("Mapa:", mapa1.nombre, "Dificultad:", mapa1.dificultad);
console.log("Poción:", pocion1.color, "Cura:", pocion1.cura);
console.log();

// -------------------- Métodos con parámetros --------------------
let metodosP = new M_Parametros();
console.log("Métodos con Parámetros");
metodosP.atacar("Orco");
metodosP.curar("Link", 30);
metodosP.mover("Norte");
metodosP.comprar("Armadura", 150.0);
metodosP.equipar("Arco");
console.log();

// -------------------- Métodos con retorno --------------------
let metodosR = new M_Retorno();
console.log("Métodos con Retorno");
console.log("Nivel:", metodosR.obtenerNivel());
console.log("Arma:", metodosR.obtenerArma());
console.log("Daño:", metodosR.obtenerDaño());
console.log("Misión completada:", metodosR.misionCompletada());
console.log("Mapa:", metodosR.obtenerMapa());
console.log();

// -------------------- Métodos sin parámetros --------------------
let metodosSP = new M_SinParametros();
console.log("Métodos sin Parámetros");
metodosSP.iniciarJuego();
metodosSP.mostrarMenu();
metodosSP.cargarMapa();
metodosSP.guardarPartida();
metodosSP.salirJuego();
console.log();

// -------------------- Métodos sin retorno --------------------
let metodosSR = new M_SinRetorno();
console.log("Métodos sin Retorno");
metodosSR.mostrarJugador();
metodosSR.mostrarArma();
metodosSR.mostrarEnemigo();
metodosSR.mostrarMapa();
metodosSR.mostrarEstado();
console.log();

// -------------------- Modificadores de acceso --------------------
let acceso = new M_Acceso();
console.log("Modificadores de Acceso");
acceso.mostrarPublico();
acceso.mostrarProtegido();
acceso.mostrarDefault();
// acceso.mostrarPrivado(); // private, no se puede llamar
console.log();

// -------------------- Objetos --------------------
let obj = new Objetos();
console.log("Objetos");
console.log("Jugador:", obj.jugador.nombre, "Nivel:", obj.jugador.nivel);
console.log("Arma:", obj.espada.tipo, "Daño:", obj.espada.daño);
console.log("Enemigo:", obj.dragon.nombre, "Salud:", obj.dragon.salud);
console.log();

// -------------------- Tipos de datos --------------------
let tipos = new TiposDeDatos();
console.log("Tipos de Datos");
console.log("Jugador:", tipos.jugador);
console.log("Nivel:", tipos.nivel);
console.log("Puntos:", tipos.puntos);
console.log("Vivo:", tipos.vivo);
console.log("Armas:", tipos.armas.join(", "));
