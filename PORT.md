# Deep Danger: port a navegador (2026)

> **Nota del port.** Esta versión es un *port* del juego original de la Global Game Jam 2017. Lo ha hecho Juan Carlos (juank), uno de sus autores, con ayuda de inteligencia artificial (Claude Code). El juego, su diseño, el arte y la música son del equipo original. El port solo actualiza el proyecto, corrige errores y lo adapta para jugarlo en solitario y en un navegador.
>
> **Gracias** a todo el equipo que hizo Deep Danger en 48 horas en la sede Game Jam ODB de Córdoba, cuyos nombres aparecen en la pantalla de créditos del juego. Gracias también a la organización de la sede y de la Global Game Jam, que nos devolvió el proyecto en 2026.

El juego muestra la misma nota, más corta, al pie del menú principal.

## Ramas

| Rama | Contenido |
| :-- | :-- |
| `original-ggj` | El código fuente tal como se entregó a la jam, sin tocar (sin la carpeta `Library`). La *release* `original-ggj-2017` guarda los dos zips originales (fuente y ejecutable) byte a byte. |
| `main` | Proyecto recuperado y documentado, en Unity 5.4. |
| `port-web` | Este port: preparado para Unity 6 y la plataforma Web. |

## Modo un jugador

En la jam, Deep Danger era cooperativo: una persona movía el submarino y disparaba, y la otra lanzaba el sonar, lo único que deja ver a los enemigos. Para jugar solo:

| Acción | Teclas |
| :-- | :-- |
| Mover | Flechas o `WASD` (o mando) |
| Torpedo | `Espacio` o `J` |
| Sonar | `Q` o `K` (3 cargas y 3 s de recarga, como en la jam) |

Además:

- **Sonar automático:** sale solo cada 4 s, con el volumen más bajo, y no gasta cargas.
- **Lo revelado dura más:** sigue visible 1,5 s después de que pase la onda.
- **Inicio protegido:** el submarino es invulnerable durante los 3 primeros segundos y parpadea mientras tanto.
- **Ayuda en pantalla:** los controles se muestran en la pantalla de instrucciones y durante los primeros segundos de partida.
- **Sonido:** botón *Sonido: SÍ / NO* arriba a la derecha en todas las pantallas, o la tecla `M` (que no cuenta como «Press Any Key»). Se recuerda entre partidas.

Los valores se cambian en los campos nuevos del componente `PlayerController`: `invulnerabilidadInicial`, `sonarAutomatico`, `intervaloSonarAutomatico` y `volumenSonarAutomatico`.

## Errores corregidos

| Error | Arreglo |
| :-- | :-- |
| Muerte a los 2–4 s de empezar, por un enemigo invisible a la altura de salida. | Invulnerabilidad inicial y un pulso de sonar al empezar. |
| Una vez, al pulsar «Menu» en el *Game Over*, el juego se cerró. | Se ignoran cambios de escena y salidas durante 0,75 s tras cambiar de escena. En navegador el botón de salir se oculta. |
| «Press Any Key» no hacía nada. | Cualquier tecla (salvo `Esc`) empieza la partida desde el menú. |
| Un torpedo, un láser o un enemigo que tocaba la base daba la victoria. | Se ignoran proyectiles, enemigos, minas y cargas; la victoria solo se activa una vez. |
| `Visible.cs` fallaba con objetos sin `SpriteRenderer`. | Comprobación de `null`. |
| Los enemigos y proyectiles que estaban muriendo seguían recibiendo impactos y repetían sonido y animación. | Quedan marcados como muertos y se desactiva su *collider*. |
| Se podía disparar después de morir. | `Fire()` comprueba si el jugador sigue vivo. |
| `Mina`, `MostrarGameOver` y `Victory` añadían un `AudioSource` nuevo en cada llamada. | Se crea una sola vez. |
| `EnemySpawner` calculaba los límites con la posición inicial de la cámara. | Los calcula en cada fotograma (no se usa en ninguna escena). |
| En Unity 6 faltaban retratos del equipo en los créditos: retratos y fondo son sprites con la misma capa, orden y profundidad, y el orden de dibujo ya no está garantizado. | Los sprites que ocupan toda la pantalla se mandan detrás al cargar cada escena (salvo la partida). |

## Quitado

- **Fungus 3.4** no lo usaba ninguna escena y engordaba el build.
- **Standard Assets** (CrossPlatformInput, Utility, 2D) no compilan en Unity 6. `PlayerController` ya no depende de ellos.
- Ambos siguen en `main` y en `original-ggj`.

## Cómo compilar

1. Instalar **Unity Hub** y **Unity 6** con el módulo **Web Build Support** (probado con 6000.7.0f1).
2. Abrir esta carpeta con Unity 6 en la rama `port-web`. La actualización del proyecto ya está hecha y subida.
3. Menú **Port → 1. Configurar escenas y opciones Web** y después **Port → 3. Compilar para navegador**. El resultado queda en `Builds/Web` (unos 17 MB, con la música ya comprimida).

También se puede compilar sin abrir el editor:

```powershell
& "C:\Program Files\Unity\Hub\Editor\<versión>\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod PortSetup.CompilarWeb -logFile build-web.log
```

Para probarlo en local hay que servir `Builds/Web` por HTTP, por ejemplo con `python -m http.server 8081 --bind 127.0.0.1 --directory Builds/Web`.

La opción **Port → 2** reescribe en texto las escenas y prefabs, que en la jam se guardaron en binario.

## Qué se ha probado (2026-12-16)

Build Web local en el navegador integrado (Chromium): pantalla de clic, menú (nota del port visible y botón de salir oculto), *Instructions* con el panel de controles, *Credits*, empezar con START o con cualquier tecla, movimiento, torpedo, sonar automático que revela al enemigo, invulnerabilidad inicial, Game Over y vuelta al menú.

Al actualizar, el EventSystem de las escenas perdió la referencia a un script y los botones no respondían; ahora se repara al cargar cada escena.

## Qué no está comprobado

- Que el modo un jugador sea divertido y no demasiado fácil: solo se ha jugado unos minutos.
- Llegar a la victoria.
- Firefox, Safari y móviles.
- Que el botón de sonido silencie de verdad: cambia y se recuerda, pero no se ha podido escuchar.
