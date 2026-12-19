# Product Steering: Juancito de Adrogué

## Product Vision

*Juancito de Adrogué* es un videojuego de acción Beat 'em up y plataformas 2D desarrollado en Unity con estética Pixel Art HD (sprites 64x64 px), ambientado en una versión fantástica y sobrenatural de Adrogué (partido de Almirante Brown, Buenos Aires, Argentina). Una noche en la **Estación de Adrogué**, Juancito se encuentra con una misteriosa criatura, el **Alma Mula**; asustado por sus gritos, huye hacia el **Castillo Castelforte** buscando refugio. Lo que comienza como una persecución pronto se convierte en una aventura sobrenatural donde deberá enfrentarse al gaucho espectral **Segundo** —quien lo confunde con un enemigo—, descubrir el origen de la maldición que amenaza a Adrogué y luchar para salvar a la ciudad.

> *"Una noche, una maldición y un héroe dispuesto a enfrentar lo desconocido."*

## Target Users / Personas

- **Público Juvenil y Jugador Casual de Acción / Beat 'em Up 2D (PC de gama media):** Jugadores de distintas edades que buscan una experiencia dinámica, amigable y accesible, con controles precisos, combate fluido y una curva de dificultad progresiva (con referentes del género como *Castle Crashers* y *Streets of Rage 4*).
- **Entusiasta de la Cultura Local y Folclore:** Personas atraídas por la narrativa de fantasía urbana, el rescate del folclore nacional (Alma Mula, gaucho Segundo y la Luz Mala —presencia + espectros— en el prototipo; otras leyendas en futuras expansiones) y la reinterpretación de espacios urbanos reales dentro de un videojuego.
- **Comunidad de Videojuegos Independientes:** Jugadores que valoran propuestas indie con identidad propia, humor cotidiano y dirección artística cuidada en Pixel Art.

## Value Proposition

- **Identidad Territorial Real como Escenario Activo:** Adrogué no es un mero fondo estático. El prototipo actual se centra en dos hitos emblemáticos (**Estación de Adrogué** y **Castillo Castelforte**), sentando las bases de un universo expandible hacia otros lugares representativos de la ciudad (Casa Municipal de la Cultura, Universidad Nacional Guillermo Brown - UNaB, Plaza Almirante Brown y Casa Borges).
- **Folclore Argentino Integrado a las Mecánicas:** Las amenazas no son monstruos genéricos, sino figuras míticas argentinas adaptadas a la experiencia jugable: la ferocidad y persecución del **Alma Mula**, la maldición del gaucho **Segundo** y la **Luz Mala** (presencia + espectros) en el prototipo (con otras leyendas reservadas para expansiones).
- **Cercanía, Identidad y Humor Cotidiano:** Elementos culturales reconocibles —recuperación de salud con mates y medialunas (proyectados a futuro en puntos de descanso ambientales como bancos de plaza, bares, panaderías o puestos callejeros) y noticias diegéticas de medios locales de Brown— que dotan de autenticidad y encanto a la experiencia.

## Product Boundaries

### In Scope (MVP y Prototipo Actual)

- **Alcance Ajustado al Equipo (3 Integrantes):** El prototipo concentra la historia y el combate en **Juanchi**, **Pachi**, **Gachi**, el **Alma Mula** y el gaucho **Segundo**, con un MVP acotado de personajes jugables y escenarios principales.
- **Elenco Jugable MVP:** **Juanchi (Juancito)** funciona como base y tanque; **Pachi** usa combo de patadas, deslizamiento bajo y dash/carrera; **Gachi** usa cartas de tarot, gato espectral y limpieza energética. Los tres comparten movimiento, ataque ligero, ataque pesado y acción defensiva, y se pueden alternar durante la partida sin modo cooperativo.
- **Mecánicas Centrales:** Desplazamiento lateral y en profundidad (belt-scroller/top-down 2D), salto, ataque melee, sistema reutilizable de proyectiles, sistema de salud con feedback visual (daño, tambaleo, hit-stop), y recolección de curaciones (mate y medialunas).
- **Progresión Narrativa y Escenarios del Prototipo:** Recorrido lineal nocturno desde la **Estación de Adrogué** (encuentro y persecución/combate con Alma Mula) hacia el exterior e interior del **Castillo Castelforte** (enfrentamiento final contra Segundo).
- **Enemigos Definidos para el Prototipo:**
  - Enemigos básicos urbanos / sobrenaturales.
  - **Alma Mula:** Criatura cuyo encuentro nocturno en la Estación de Adrogué desata la huida hacia Castelforte; implementada como enemigo/mini-jefe combatible.
  - **Segundo (Jefe Final):** Antiguo guardián del Castillo Castelforte transformado en espíritu inmortal por la energía del ritual que encerró a las criaturas; confunde a Juancito con un invasor y combate por fases de dificultad creciente.
  - **Espectros (lacayos de la Luz Mala):** enemigos simples en cantidad, con dos variantes (cuerpo a cuerpo y proyectil espectral); la Luz Mala se presenta como asset/presencia narrativa, no combatible en esta fase.
- **Audio y Narrativa:** Música ambiental nocturna, efectos de sonido con AudioMixers, y sistema de diálogos tipográficos (efecto máquina de escribir).

### Out of Scope (Post-MVP / Futuras Expansiones)

- **Ataque Especial:** La barra/estado de recurso queda incluida en el MVP, pero el ataque especial activable al llenarla se difiere a una fase futura.
- **Escenarios y Eventos Expandidos de Adrogué:** Casa Municipal de la Cultura (evento y combate directo contra la Luz Mala), Universidad Nacional Guillermo Brown (UNaB), Plaza Almirante Guillermo Brown, Casa Borges y otras localidades argentinas.
- **Modos Multijugador / Cooperativo:** El juego está diseñado como experiencia single-player para PC.
- **Sistemas Complejos de RPG / Inventario Extenso:** No habrá árboles de habilidades complejos, crafteo ni gestión de inventario pesado; se prioriza la inmediatez del Beat 'em up.
- **Mundo Abierto:** La progresión es por niveles y tramos lineales guiados.
- **Modelo Comercial y Expansión Transmedia (Post-MVP):** Propuesta comercial Premium (pago único sin publicidad ni compras obligatorias dentro del juego), posibles DLCs opcionales (nuevos escenarios, personajes o cosméticos) y extensión transmedia (redes sociales, ilustraciones, historietas digitales, material audiovisual y fichas históricas de Adrogué).

## Success Metrics

- **Sensación de Impacto (Game Feel):** El combate debe sentirse contundente mediante feedback inmediato (hit-stop, sacudida de pantalla, destellos de daño y efectos sonoros claros).
- **Fluidez del Ciclo Principal:** El ciclo `Explorar -> Enfrentar desafíos -> Combatir -> Superar obstáculos -> Avanzar` debe mantener un ritmo sostenido sin tiempos muertos excesivos.
- **Completitud del Recorrido:** Un jugador promedio debe poder iniciar en el menú principal, avanzar desde la Estación de Adrogué hasta completar el enfrentamiento final en Castelforte sin errores bloqueantes (`bugs` críticos o excepciones en Unity).
- **Rendimiento Estable en PC de Gama Media:** Controles precisos, animaciones fluidas y tasa de cuadros estable al ejecutarse en computadoras de gama media.
- **Originalidad e IP Propia:** Todos los personajes, escenarios, mecánicas y elementos visuales son de creación propia del equipo, sin utilizar contenidos protegidos por terceros.

## Domain Glossary

- **Juanchi (Juancito):** Protagonista del juego; joven deportista de Adrogué, valiente, decidido y de gran fuerza y resistencia física, que utiliza combate directo cuerpo a cuerpo para enfrentar lo paranormal. Viste buzo azul con capucha, pantalón gris y zapatillas blancas con detalles rojos.
- **Pachi:** Personaje jugable masculino de estilo capoeira; usa combo de patadas, deslizamiento bajo y dash/carrera, con Estamina como recurso.
- **Gachi:** Personaje jugable femenino especialista en tarot; usa cartas de tarot, gato espectral y limpieza energética, con Espíritu como recurso.
- **Segundo:** Antagonista principal y jefe final; antiguo protector del Castillo Castelforte que quedó atrapado como espíritu inmortal tras realizar el ritual que selló a las criaturas del folclore argentino. Obsesionado con preservar el sello porque cree que romperlo provocaría un desastre mayor, confunde a Juancito con un invasor. Es un gaucho espectral (sombrero de ala ancha, poncho, bombacha de campo, botas, destellos sobrenaturales y ojos brillantes) de paso lento y pesado fuera de combate pero rápido y agresivo en pelea por fases.
- **Alma Mula:** Criatura sobrenatural del folclore argentino cuyo encuentro nocturno en la Estación de Adrogué asusta a Juancito y desencadena su huida hacia Castelforte; actúa como enemigo/mini-jefe combatible.
- **Estación de Adrogué:** Punto de partida nocturno del prototipo donde ocurre el encuentro inicial con el Alma Mula.
- **Luz Mala:** Manifestación luminosa del folclore argentino; en el prototipo aparece como presencia/asset narrativo (bola de luz espectral) asociada a sus lacayos espectrales. El evento de la Casa de la Cultura y el combate directo contra ella quedan diferidos a Post-MVP / Fase 3.
- **Castillo Castelforte:** Edificación histórica icónica de Adrogué, refugio inicial de Juancito en su huida, núcleo narrativo de la maldición y escenario del combate final contra Segundo.
- **Curativo / Mate y Medialuna:** Objetos interactivos diegéticos que restauran la barra de salud del jugador.
- **Hit-stop:** Congelamiento momentáneo de fotogramas al impactar un golpe para potenciar la sensación física del impacto.

