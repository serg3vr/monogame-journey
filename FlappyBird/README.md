# FlappyBird

Versión sencilla de [Flappy Bird](https://es.wikipedia.org/wiki/Flappy_Bird) hecha con [MonoGame](https://monogame.net/) y C# (.NET 9) como parte del compendio [monogame-journey](../README.md).

> Estado: **en curso** 🚧 — las mecánicas base ya funcionan, pero faltan varias características (ver [Estado del proyecto](#estado-del-proyecto)).

## Cómo correrlo

Requisitos:

- [.NET SDK](https://dotnet.microsoft.com/download) (9.0 o superior)
- [Templates de MonoGame](https://monogame.net/downloads/) para restaurar paquetes: `dotnet new install MonoGame.Templates.CSharp`

Desde la raíz del repositorio:

```bash
dotnet run --project FlappyBird/FlappyBird
```

O desde esta carpeta:

```bash
dotnet run --project FlappyBird
```

También se puede abrir y ejecutar con `F5`/`F6` desde VS Code (`.vscode/launch.json`) o Visual Studio usando `FlappyBird.slnx`.

## Controles

| Tecla / Acción | Efecto |
|----------------|--------|
| `Espacio` | Aletear: aplica un impulso hacia arriba |
| `Escape` | Salir del juego |
| Clic en **Restart** | Reiniciar la partida tras un Game Over |

## Mecánicas actuales

- **Ventana**: 360×640 px.
- **Pájaro**: cuadrado amarillo con gravedad constante (`GRAVITY = 1500`) y un impulso vertical al aletear (`IMPULSE = 480`). La velocidad vertical está limitada entre `-IMPULSE` y `1000`.
- **Tubos**: dos pares de tubos verdes que se desplazan de derecha a izquierda (`Speed = 100`). Cada par se recicla por la derecha cuando desaparece por la izquierda, con un hueco aleatorio entre 2 y 6 bloques de 64 px.
- **Colisiones**: AABB (`Rectangle.Intersects`) contra los tubos y los bordes superior/inferior de la pantalla; al chocar se activa la pantalla de **GAME OVER** con el botón **Restart**.
- **Puntuación**: se suma un punto al superar cada tubo y se muestra en el HUD (`_score / 2`, es decir, un punto por par).
- **Dibujo**: los sprites son rectángulos generados con una textura blanca de 1×1 px teñida; no hay todavía assets gráficos ni animaciones.

## Estructura

```
FlappyBird/
├── FlappyBird.slnx
├── TODO.md                    # Pendientes del juego (nota local)
└── FlappyBird/
    ├── FlappyBird.csproj
    ├── Program.cs             # Punto de entrada
    ├── Game1.cs               # Juego MonoGame: ventana, loop y SceneManager
    ├── Core/                  # Mini-engine
    │   ├── Globals.cs         # ScreenWidth / ScreenHeight / Random
    │   ├── Graphics/Sprite.cs # Base con posición, tamaño, color y Bounds
    │   ├── Scenes/Scene.cs    # Clase base de escena
    │   ├── Scenes/SceneManager.cs
    │   └── UI/                # Button, Panel, Text
    ├── GameObjects/
    │   ├── Body.cs            # Sprite del pájaro (velocidad y borde)
    │   └── Pipe.cs            # Tubo con movimiento y `IsScoreable`
    ├── Scenes/
    │   └── GameScene.cs       # Lógica, física, colisiones, puntaje y UI
    └── Content/
        └── fonts/             # hud.spritefont, ingame.spritefont
```

## Estado del proyecto

Lo que ya está implementado:

- Física del pájaro (gravedad + impulso)
- Scroll y reciclado de tubos con hueco aleatorio
- Colisiones con tubos, techo y suelo
- Pantalla de Game Over con reinicio
- Puntuación básica por par de tubos

Pendientes principales (detalle en [`TODO.md`](TODO.md), que es una nota local):

- Menú inicial, pausa y vidas
- Animación y rotación del pájaro
- Dificultad progresiva y high score persistente
- Efectos de sonido
- Limpieza de código heredado de otros juegos (`GameScene.cs` conserva variables y comentarios de Breakout/Arkanoid)

## Notas de desarrollo

- Las fuentes incluidas solo tienen glifos ASCII (32–126): evitar acentos y signos como `¡` en los textos dibujados.
- El engine vive copiado en `Core/` dentro de cada juego del compendio; las mejoras se propagan manualmente desde `../_template/`.
- Convención de estilos en `.editorconfig`: llaves en línea nueva para métodos, propiedades, accesores y tipos.
