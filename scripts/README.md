# scripts/ — El codigo C#

Regla de oro del proyecto: los sistemas se hablan por SENALES de Godot,
no agarrandose referencias entre si. Si le vas a meter algo nuevo,
enganchate a una senal existente o emite una nueva.

## El flujo completo (quien le habla a quien)

```
Main (semaforo) --LightChanged--> Car (frena/arranca)
Car --PlayerAtWindow--> Main: pausa el arbol y abre Minigame
Minigame --WashCompleted--> Main: cierra, reanuda, paga
Main -> GameManager.AddMoney() --MoneyChanged--> HUD y ShopUI
ShopArea --OpenShopRequested--> Main: pausa y abre ShopUI
ShopUI --Closed--> Main: cierra y reanuda
```

## Archivo por archivo

- **GameManager.cs** — Autoload/singleton (registrado en project.godot).
  Estado global: `Dinero` (solo via `AddMoney`/`TrySpend`, para que
  `MoneyChanged` siempre se emita), `MultiplicadorVelocidad` (cocona) y
  `AumentoRadioLimpieza` (jalador pro). Acceso: `GameManager.Instance`.

- **Main.cs** — El director de la calle. Maquina de estados del semaforo
  (Verde 10s → Amarillo 3s → Rojo 15s, exports), spawner de carros por
  fase (rojo se llena, verde casi nada), UI del semaforo, texto flotante
  de la paga, y las transiciones a Minigame y ShopUI (pausa con
  `GetTree().Paused`; los overlays corren con ProcessMode=WhenPaused).

- **Player.cs** — Movimiento en 4 direcciones con `Input.GetVector`
  (normalizado), multiplicado por la cocona. Clamp a la pantalla.

- **Car.cs** — Cerebro de cada carro. En amarillo/rojo frena con curva
  fisica `sqrt(2*frenado*distancia)` hasta la linea de alto o detras del
  carro de adelante (cola con `MinGap`); en verde acelera a fondo y se
  va. Decide al azar si quiere lavada (`WashChance`). OJO: hay un margen
  de 4px en la linea de alto; sin el, el carro parado exactamente en la
  linea cree que ya cruzo y se fuga (bug real que ya nos paso).

- **Minigame.cs** — El parabrisas. La mugre es una `Image` de 200x230
  (baja resolucion a proposito) mostrada escalada en un TextureRect.
  Botella = moja (oscurece el pixel); Jalador = borra SOLO lo mojado.
  El estado mojado vive en un `byte[] _wet` aparte (fuente de verdad,
  no se adivina por color). Eficiencia: contadores incrementales y UN
  `ImageTexture.Update()` por frame maximo. Ganas al 90% (`WinPercent`).

- **ShopArea.cs** — La hielera. Detecta al player (BodyEntered/Exited) y
  con ui_accept (Espacio/Enter) emite `OpenShopRequested`. Como se pausa
  con el arbol, es imposible abrir la tienda a media lavada.

- **ShopUI.cs** — La tiendita. Compra contra GameManager con `TrySpend`
  (si no alcanza: "No te alcanza, primo"), refresca saldo/stats,
  deshabilita botones sin fondos, cierra con boton o Esc.

## Donde tunear sin miedo (todo es [Export], sale en el Inspector)

| Que | Donde |
|---|---|
| Tiempos del semaforo | Main: GreenTime / YellowTime / RedTime |
| Que tanto trafico | Main: SpawnInterval* |
| % de limpieza para ganar | Minigame: WinPercent (0.9 = 90%) |
| Tamano del trapo | Minigame: BrushRadius |
| Precios y boosts | ShopUI: CostCocona / CoconaBoost / CostJalador / JaladorBoost |
| Cuanto pagan | Main.OnWashCompleted (15 + rand 0-15) |
| Velocidades de los carros | Car: CruiseSpeed / RushSpeed / AccelRate / BrakeRate |
