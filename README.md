# monogame-journey

Compendio de juegos sencillos hechos con [MonoGame](https://monogame.net/) para aprender C#.

Cada juego es **autocontenido**: su propio `.slnx`, `.csproj` y `Content/`, sin dependencias entre juegos. Un juego terminado queda congelado — nada de lo que haga en juegos futuros lo puede romper — y empezar el siguiente es un solo comando.

## Los juegos

| # | Juego | Estado | Qué practica | Correr |
|---|-------|--------|--------------|--------|
| 1 | [Pong](Pong/) | ✅ Terminado | Sprites, colisiones AABB, primer SceneManager | `dotnet run --project Pong/Pong` |
| 2 | [Snake](Snake/) | ✅ Terminado | Grid, movimiento por celdas, power-ups | `dotnet run --project Snake/Snake` |
| 3 | [Breakout](Breakout/) | ✅ Terminado | Niveles de ladrillos, power-ups, vidas | `dotnet run --project Breakout/Breakout` |
| 4 | [FlappyBird](FlappyBird/) | 🚧 En curso | Gravedad, obstáculos, scroll — ver su [README](FlappyBird/README.md) | `dotnet run --project FlappyBird/FlappyBird` |
| 5 | [Asteroids](Asteroids/) | 🚧 En curso | Rotación, física simple, wrap-around — ver su [README](Asteroids/README.md) | `dotnet run --project Asteroids/Asteroids` |

Comandos desde la raíz del repo. Nota: `Pong` conserva un layout interno más viejo (`Sprite.cs` en `Core/`, escenas divididas) — es el registro de cómo empezó todo, no lo ajusto a propósito.

## Empezar el siguiente juego

```bash
./create-project.sh NombreDelJuego
```

Eso crea la carpeta del juego con:

- Proyecto MonoGame (`dotnet new mgdesktopgl`) + `NombreDelJuego.slnx` + `.editorconfig` + `run.sh`
- **Mini-engine sembrado desde [`_template/`](_template/)**, la versión más evolucionada del engine: `Scene`, `SceneManager`, `Sprite` (rotación + contornos de debug), `Button`, `Panel`, `Text`, `Globals`
- 3 fuentes listas (`fonts/large`, `fonts/medium`, `fonts/small`) ya registradas en el `Content.mgcb`
- Un `Scenes/GameScene.cs` de ejemplo que **compila y corre tal cual** (dibuja un texto de bienvenida): reemplázalo por tu juego

> Si mejoraste el engine en el último juego que terminaste, copia los archivos mejorados a `_template/` para que el siguiente juego arranque desde esa versión. Ahí es donde vive "la última versión buena" del engine.

## Flujo de trabajo

1. **Terminar**: dejar sin pendientes el `TODO.md` / `REVIEW.md` del juego, apagar el debug (`Sprite.DebugMode = false`), limpiar código muerto, commit.
2. **Actualizar template** (recomendado): copiar las mejoras del engine a `_template/`.
3. **Empezar el siguiente**: `./create-project.sh NuevoJuego` y a programar.

## Convenciones

- Layout interno: `Core/` (mini-engine), `GameObjects/`, `Scenes/`, `Content/`.
- Namespaces: `<Juego>.Core`, `<Juego>.Core.Scenes`, `<Juego>.Core.UI`, `<Juego>.Graphics.Core` (Sprite — histórico), `<Juego>.Scenes`, `<Juego>.GameObjects`.
- El engine se **copia** a cada juego a propósito (no hay librería compartida): cada juego es una foto congelada de lo que sabía en ese momento.
- `TODO.md` y `REVIEW.md` son notas de trabajo **locales**: se ignoran en git a propósito, no forman parte del compendio.
- Las fuentes del template solo incluyen ASCII (32–126): sin acentos ni `¡` en los textos dibujados.

## Requisitos

- [.NET SDK](https://dotnet.microsoft.com/download)
- Templates de MonoGame: `dotnet new install MonoGame.Templates.CSharp`
- Git Bash (o WSL) para `create-project.sh` y los `run.sh`
