# Limpiaparabrisas del Periferico 🚦🧽

¿Que onda compa? Esta es la chamba: eres un morro lavavidrios en pleno
Periferico, de esos que se avientan al alto con su jalador y su botella.
Se pone el semaforo en rojo, se forma el trafico, y tu al tiro: checas
quien si quiere lavada, le echas agüita a la mugre, le pasas el jalador
con ganas, y a cobrar la feria. "¿No le da pa la coca, jefe?"

Con los varos que juntes te compras tu cocona bien muerta de frio (pa
andar mas aguila) o un jalador profesional que talla mas ancho. En verde
descansas o vas a la hielera de la banqueta a gastarte la feria. Y otra
vez al jale, no se raje.

Todo el arte es "dummy art" a proposito: puros rectangulos y bolitas de
colores hechos con nodos de Godot, ni un PNG. Primero que jale, luego
que se vea bonito.

## Como jugarlo

| Accion | Control |
|---|---|
| Moverte por la calle | WASD o flechas |
| Abrir la tiendita (sobre la hielera azul) | Espacio o Enter |
| Tallar en el minijuego | Clic izquierdo sostenido + arrastrar |
| Cambiar herramienta | Clic en botella/jalador del tablero, o teclas 1 y 2 |
| Cerrar la tienda | Boton o Esc |

El loop: espera el ROJO → acercate a un carro parado con letrero verde
"LAVAR" → moja la mugre con la botella → tallale con el jalador → cobra
→ gastate la feria en la tiendita.

## Instalacion (Linux y Windows)

Necesitas dos cosas, las dos gratis:

### 1. El SDK de .NET (8 o mas nuevo)

- **Windows:** en una terminal: `winget install Microsoft.DotNet.SDK.8`
  (o bajalo de https://dotnet.microsoft.com/download)
- **Linux (Arch):** `sudo pacman -S dotnet-sdk`
- **Linux (Ubuntu/Debian):** `sudo apt install dotnet-sdk-8.0`

Verifica con `dotnet --version` (debe salir 8.x o mas).

### 2. Godot 4 version .NET (¡OJO: la ".NET", no la normal!)

La build estandar de Godot NO corre C#. En https://godotengine.org/download
descarga la que dice **".NET"** para tu sistema (probado con Godot 4.7.1).
Descomprime donde quieras, no se instala.

### 3. Correrlo

```bash
git clone https://github.com/ValdesM25/NOMBRE-DEL-REPO.git
cd NOMBRE-DEL-REPO
```

1. Abre el ejecutable de Godot .NET y en el Project Manager dale
   "Import" → selecciona el `project.godot` de esta carpeta.
2. La primera vez Godot importa recursos y compila el C# solito
   (necesita internet un momento para bajar los paquetes NuGet).
3. Dale Play (F5) y a darle.

**¿No jala?** Casi siempre es una de dos: abriste el proyecto con el
Godot normal en vez del .NET, o no tienes el SDK de dotnet (checa
`dotnet --version`).

## ¿Como esta armado el proyecto?

```
scenes/   -> las escenas de Godot (que se ve). Tiene su propio README.
scripts/  -> el codigo C# (que hace cada cosa). Tambien tiene README.
```

Cada carpeta trae un README con el detalle de cada archivo, para que le
puedas meter mano sin perderte. Casi todo lo tuneable (precios, tiempos
del semaforo, velocidades, % de limpieza para ganar) esta en variables
`[Export]`: las cambias desde el Inspector de Godot sin tocar codigo.

## Roadmap

- [x] Sprint 1: calle top-down, trafico, deteccion de clientes
- [x] Sprint 1.5: semaforo (rojo=chambear, verde=descansar), colas de trafico
- [x] Sprint 2: minijuego del parabrisas (raspar mugre con el mouse)
- [x] Sprint 2.5: dos pasos (mojar con botella, limpiar con jalador), cursor de herramienta
- [x] Sprint 3: economia (paga por lavada, HUD de dinero, tiendita con mejoras)
- [ ] Trafico segun hora del dia
- [ ] Export web (pendiente verificar soporte C# web en Godot 4.7)
- [ ] Arte de verdad (pixel art), sonidos, y lo que se les ocurra

## ¿Quieres meterle cosas?

Fierro. El codigo esta desacoplado con senales de Godot: `LightChanged`
(semaforo), `PlayerAtWindow` (cliente listo), `WashCompleted` (lavada
terminada), `MoneyChanged` (dinero). Engánchate a una senal y tu feature
nuevo no rompe lo demas. Lee los READMEs de `scripts/` y `scenes/` y
mandale PR.
