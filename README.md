# Limpiaparabrisas del Periferico

Juego 2D hipercasual para web, hecho en Godot 4 con C#. Eres un
limpiaparabrisas en el Periferico: esquivas trafico, buscas carros
detenidos que quieran una lavada, limpias el vidrio con el mouse y
juntas dinero para mejores herramientas (o pa la coca).

**Dummy art:** por ahora todo el visual son nodos nativos de Godot
(ColorRect, circulos dibujados con `_Draw`). Nada de PNGs ni sprites.

## Requisitos

- **Godot 4.x version .NET** (la build normal NO corre C#). En Arch:
  `godot-mono-bin` desde AUR, o descarga ".NET" de godotengine.org.
- **SDK de .NET**: `sudo pacman -S dotnet-sdk`

## Correr el juego

1. Abre el proyecto con Godot .NET (`godot-mono --editor .` o desde el
   Project Manager).
2. La primera vez, Godot compila el C# solo. Dale Play (F5).
3. Muevete con WASD o flechas. Los carros con letrero verde "LAVAR"
   estan detenidos y quieren lavada: acercate y checa la consola.

## Estructura

```
scenes/
  Main.tscn     -> avenida, carriles, semaforo UI, spawner, player
  Player.tscn   -> CharacterBody2D (rectangulo amarillo con gorra)
  Car.tscn      -> Area2D (circulo de color, dibujado por codigo)
  Minigame.tscn -> parabrisas en primera persona (overlay sobre la calle)
  ShopArea.tscn -> hielera en la banqueta (abre la tienda con Espacio)
  ShopUI.tscn   -> menu modal de la tiendita (cocona y jalador pro)
scripts/
  Main.cs       -> semaforo, spawn por fase y transicion al minijuego
  Player.cs     -> movimiento 4 direcciones con Input.GetVector
  Car.cs        -> obedece el semaforo, forma cola, decide si quiere lavada
  Minigame.cs   -> herramientas (botella moja, jalador limpia lo mojado),
                   Image dinamica y % de limpieza
  GameManager.cs-> autoload: dinero y mejoras (senal MoneyChanged)
  ShopArea.cs   -> detecta al player y pide abrir la tienda
  ShopUI.cs     -> compras contra GameManager, saldo y feedback
```

## Roadmap

- [x] Sprint 1: calle top-down, trafico, deteccion de clientes
- [x] Sprint 1.5: semaforo (rojo=chambear, verde=descansar), colas de trafico
- [x] Sprint 2: minijuego del parabrisas (raspar mugre con el mouse)
- [x] Sprint 2.5: dos pasos (mojar con botella, limpiar con jalador), cursor de herramienta
- [x] Sprint 3: economia (paga por lavada, HUD de dinero, tiendita con mejoras)
- [ ] Trafico segun hora del dia, export web
