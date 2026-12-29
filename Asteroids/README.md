# Asteroids

Versión sencilla de [Asteroids](https://es.wikipedia.org/wiki/Asteroids_(videojuego)) hecha con [MonoGame](https://monogame.net/) y C# (.NET 9) como parte del compendio [monogame-journey](../README.md).

Controlás una nave que rota y se impulsa por el espacio, dispara balas y destruye asteroides que se fragmentan en pedazos más chicos al recibir impactos. Cada tamaño otorga distinto puntaje, tenés 3 vidas con invulnerabilidad temporal tras cada golpe, y la partida termina en **GAME OVER** si te quedás sin vidas o en **YOU WON** si limpiás todos los asteroides. Nave, asteroides y balas atraviesan los bordes de la pantalla, y los sprites se dibujan rotando sobre su centro.

## Controles

| Tecla / Acción | Efecto |
|----------------|--------|
| `A` / `D` | Girar la nave (izquierda / derecha) |
| `W` | Propulsar hacia adelante |
| `Espacio` | Disparar |
| `P` | Pausar / reanudar |
| `Escape` | Salir del juego |
| Clic en **Restart** | Reiniciar la partida tras un Game Over o una victoria |

## Cómo correrlo

Requisitos:

- [.NET SDK](https://dotnet.microsoft.com/download) (9.0 o superior)
- [Templates de MonoGame](https://monogame.net/downloads/) para restaurar paquetes: `dotnet new install MonoGame.Templates.CSharp`

Desde la raíz del repositorio:

```bash
dotnet run --project Asteroids/Asteroids
```

O desde esta carpeta:

```bash
dotnet run --project Asteroids
```

También se puede ejecutar con `./run.sh` (Git Bash / WSL) o con `F5`/`F6` desde VS Code (`.vscode/launch.json`) o Visual Studio usando `Asteroids.slnx`.
