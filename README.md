# Zome's space shooter

Shoot 'em up vertical en pixel art hecho en **Unity 6** para la Actividad 1 de *Desarrollo de Videojuegos I* (Máster en Diseño y Desarrollo de Videojuegos, UNIR). Parte del prototipo de Space Shooter que hicimos en clase y le añade niveles, enemigos nuevos, un jefe final, power-ups, menús y sonido.

**Jugar en el navegador:** [mzome.itch.io/zomes-space-shooter](https://mzome.itch.io/zomes-space-shooter)

## Cómo se juega

Pilota la nave a través de 3 niveles de 3 oleadas y derrota al jefe final. Una partida dura entre 3 y 5 minutos.

| Acción | Teclado / ratón |
|---|---|
| Mover | WASD / Flechas |
| Disparar | Espacio / Clic izquierdo |
| Bomba | B / Clic derecho |
| Pausa | Esc / P |

## Qué he añadido al prototipo de clase

- **Niveles y oleadas** configurables desde el Inspector, con anuncio animado de cada oleada.
- **3 enemigos nuevos** que heredan de `Enemy`: ZigZag, Tirador y Tanque. El básico también dispara.
- **Jefe final con dos fases**, barra de vida y música propia.
- **Power-ups**: vida, mejora de arma (doble y triple), escudo y bomba extra.
- **Bomba** que borra las balas enemigas y daña a todos los enemigos.
- **Feedback visual**: explosiones, destellos, parpadeo de invulnerabilidad, temblor de cámara y fondo con scroll.
- **Audio** con AudioMixer: música de menú, partida y jefe, y volumen de música y efectos.
- **Menús**: principal, opciones, controles, pausa, game over y victoria, con fundidos entre escenas.
- **Récord** guardado con PlayerPrefs.
- **Build WebGL** con una plantilla propia para que la pantalla completa escale el juego.

## Estructura del proyecto

```
Assets/
├── Art/              Sprites y fondos
├── Audio/            Música, efectos y AudioMixer
├── Effects/          Fondo, temblor de cámara, destello y autodestrucción
├── Enemy/            Enemy (base), ShooterEnemy, ZigZagEnemy y Boss
├── Managers/         GameManager, WaveManager y AudioManager
├── Player/           Movimiento y disparo, vida y escudo, bomba
├── PowerUps/         PowerUp (un script para los cuatro tipos)
├── Shot/             Disparos del jugador y de los enemigos
├── UI/               Menú principal, pausa, opciones, fundido y controles
├── Scenes/           MainMenu y Game
└── WebGLTemplates/   Plantilla ZomeFullscreen para la build web
```

## Créditos

- **Gráficos**: [Pixel Shmup](https://kenney.nl/assets/pixel-shmup), de Kenney (CC0).
- **Efectos de sonido**: [Sci-fi Sounds](https://kenney.nl/assets/sci-fi-sounds), de Kenney (CC0), y efectos de la asignatura.
- **Fuente**: [Press Start 2P](https://fonts.google.com/specimen/Press+Start+2P), de CodeMan38 (SIL Open Font License).
- **Música del menú**: "Chiptune Title Screen", de tomcat, en OpenGameArt (CC0).
- **Música de la partida**: "Nightmare{Chiptune}[Final]", de Centurion_of_war, en OpenGameArt (CC0).
- **Música del jefe**: ["Fast fight / battle music"](https://opengameart.org/content/fast-fight-battle-music), de Ville Nousiainen (mutkanto), en OpenGameArt (CC0).
- **Sonidos de victoria y power-up**: creados para este juego.

Made by Zome
