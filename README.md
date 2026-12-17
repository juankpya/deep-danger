# Deep Danger — Global Game Jam 2017

Juego hecho en 48 horas en la **Global Game Jam 2017** (20–22 de enero de 2017), en la sede **Game Jam ODB** de Córdoba (coSfera, Av. de Cervantes 6).

> Travel the deep sea to reach your base in a little yellow submarine. Play as the captain or the marine and work together with a friend to control the submarine! Be careful, the obstacles, traps and...
> — descripción de la ficha original en globalgamejam.org (el listado de la sede la cortaba aquí)

Cooperativo para dos jugadores que manejan juntos un pequeño submarino amarillo hasta llegar a su base, esquivando obstáculos y trampas. Es un juego 2D. (Resumen tomado de la ficha y del código; no se ha jugado.)

## Jugar en el navegador

**<https://juan-carlos-molero.itch.io/deep-danger>**

Versión para navegador publicada en itch.io en diciembre de 2026: el proyecto pasado a Unity 6 y compilado para WebGL, con un modo para una sola persona en el que el sonar se lanza solo cada pocos segundos. Se juega con teclado, así que no sirve en el móvil. Su código está en la rama [`port-web`](https://github.com/juankpya/deep-danger/tree/port-web); `main` conserva la entrega de la jam.

## Estado de este repositorio

Contiene **el proyecto Unity tal como se entregó a la jam** (`Deep Danger - Source final.zip`, subido el 22-01-2017 a las 18:23), recuperado en diciembre de 2026 de los servidores de la Global Game Jam, que ha cerrado su archivo público. El ejecutable que se publicó (`Deep Danger - Build.zip`, 22,4 MB, para Windows) no está aquí: va aparte, fuera del repositorio.

- **Unity 5.4.1f1** (`ProjectSettings/ProjectVersion.txt`).
- Sin `Library/`, `.vs/`, `.csproj` ni `.sln`: Unity los regenera al abrir el proyecto.
- **No se ha abierto ni ejecutado en Unity** tras la recuperación. Se ha comprobado el contenido, no que compile. La rama `port-web` sí se abrió y compiló, ya en Unity 6.
- Es un único commit con la fecha de la entrega (la de modificación del zip en el servidor), más el de este README.

## Cómo está montado

| Carpeta | Qué hay |
| :-- | :-- |
| `Assets/_Scenes` | `Start Menu`, `Instrucciones`, `Game`, `Victoria`, `Credits` |
| `Assets/Scripts` | 16 scripts C#. El jugador está en `PlayerController.cs` (movimiento con ejes, disparo con `Espacio`, torpedos con `Q`, munición, sonar) |
| `Assets/Sprite` | Arte 2D: submarino, enemigos, fondos, menús, botones y pantalla de victoria |
| `Assets/Animations`, `Prefabs` | Animaciones y prefabs |
| `Assets/Sounds` | Música y efectos en WAV (la música final pesa 53 MB) |
| `Assets/Fungus`, `Assets/Standard Assets` | Material de terceros (ver abajo) |

### Material de terceros

- `Assets/Fungus`: [Fungus](https://github.com/snozbot/fungus), motor de diálogos de código abierto, licencia MIT (`Assets/Fungus/Docs/LICENSE.txt`).
- `Assets/Standard Assets`: *Standard Assets* de Unity (CrossPlatformInput).

## Equipo

La pantalla de créditos del juego nombra al equipo, pero está dentro de una imagen (`Assets/Sprite/menus/creditos.png`) y no se ha transcrito. La ficha original de la GGJ, con la lista de usuarios, no se conserva.

## Enlaces

- Jugar en el navegador (itch.io): <https://juan-carlos-molero.itch.io/deep-danger>
- Ficha del proyecto en mi web: <https://juancarlosmolero.com/proyectos/deep-danger-global-game-jam-2017/>
- Ficha original (ya no funciona): `https://v3.globalgamejam.org/2017/games/deep-danger`
- Listado archivado de la sede en 2017: <http://web.archive.org/web/20221202021318/https://globalgamejam.org/2017/jam-sites/game-jam-odb/games>

## Licencia

No consta ninguna licencia. Las normas de la Global Game Jam pedían publicar los juegos bajo Creative Commons BY-NC-SA 3.0, pero ese dato no se ha verificado para este juego. El trabajo es del equipo que lo hizo; consúltalo antes de reutilizarlo. El material de terceros de arriba tiene sus propias condiciones.
