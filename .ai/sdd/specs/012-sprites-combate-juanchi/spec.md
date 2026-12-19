# Feature: Completar Sprites y Contrato de Juanchi

> Plan: @../../PLAN.md
> Status: Histórico — no vigente para ejecución
> La aprobación anterior correspondía al flujo `sdd-game-*` y a un alcance distinto. La feature 012 se migra al flujo SDD genérico; el estado vigente está en `.status` y los requisitos vigentes están en [requirements.md](requirements.md). Este documento se conserva únicamente como antecedente.

## 1. Overview

Esta feature completa los sprites y animaciones de Juanchi para cubrir los cinco estados comunes del contrato vigente: `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`. El ataque ligero existente se conserva; los estados faltantes se consolidan sin cambiar el diseño visual base.

## 2. Player Experience (WHAT)

### User Stories

#### US-001: Mantener la identidad visual de Juanchi

**As a** jugador  
**I want to** reconocer a Juanchi al caminar y combatir con el mismo diseño base  
**So that** la ampliación de animaciones no rompa su identidad ni proporción.

**Acceptance Criteria:**
- [ ] Juanchi conserva su silueta, paleta y diseño base.
- [ ] Las nuevas animaciones mantienen la misma altura y línea de piso.
- [ ] El ataque ligero existente conserva su lectura y respuesta.

#### US-002: Leer las acciones comunes

**As a** jugador  
**I want to** distinguir `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo`  
**So that** pueda anticipar la acción activa y cuándo vuelve al estado base.

**Acceptance Criteria:**
- [ ] `Idle` y `Walk` se diferencian claramente.
- [ ] `Ligero`, `Pesado` y `Defensivo` tienen poses inequívocas.
- [ ] Todas las acciones terminan y vuelven a `Idle`/`Walk`.

### Functional Requirements

#### FR-001: Consolidación de estados — Must Have

WHEN se revisa el arte de Juanchi  
THE SYSTEM SHALL proveer `Idle`, `Walk`, `Ligero`, `Pesado` y `Defensivo` en un archivo maestro `.aseprite` multi-tag  
SO THAT el personaje tenga una fuente visual consolidada.

#### FR-002: Conservación del ataque ligero — Must Have

WHEN se integra el arte nuevo  
THE SYSTEM SHALL conservar el ataque ligero existente de Juanchi y su compatibilidad con `ControladorAccionesJugador`  
SO THAT la mejora visual no introduzca regresiones de combate.

#### FR-003: Mapeo al contrato vigente — Must Have

WHEN `ControladorAccionesJugador` inicia una acción  
THE SYSTEM SHALL activar `Ataque`, `AtaquePesado` o `Defensivo` según `TipoAccion`  
SO THAT el Animator use el contrato común actual.

#### FR-004: Integración en prefab — Must Have

WHEN se integra el arte consolidado  
THE SYSTEM SHALL vincular los clips al `AnimatorController` de Juanchi y conservar referencias válidas en `Juancito.prefab`  
SO THAT el personaje siga ejecutándose sin `Missing Script` ni referencias rotas.

#### FR-005: Calidad visual — Should Have

WHEN se audita el arte  
THE SYSTEM SHALL superar los Quality Gates de Aseprite MCP y mantener densidad, pivote y paleta coherentes  
SO THAT la ampliación no genere mixels ni drift.

### Non-Functional Requirements

#### NFR-001: Compatibilidad
- La integración no debe alterar daño, radio, cooldown ni flujo de `CombateJugador`.
- Los eventos de finalización deben seguir usando `AnimacionJugador.FinalizarAccion(...)`.

#### NFR-002: Consistencia de densidad
- `64×64`, `Bottom Center`, arte mirando a `+X`, `Filter Mode: Point`, `Compression: None`, `MipMaps: Off`.
- No se permite ajuste mediante escala negativa o decimal.

#### NFR-003: Estabilidad
- La compilación y la escena `PruebaContratoCombate.unity` deben permanecer limpias.

### Out of Scope

- Cambios de daño, alcance, recurso, cooldown o reglas de recurso.
- Hurt, Death o expresiones adicionales.
- Ataque especial.
- Rediseño visual de Juanchi.
- Cambio de personaje (`F27`).

### Decisions

#### D-001: Conservar el ataque ligero existente

**Decision:** El ataque ligero actual de Juanchi se mantiene como base de compatibilidad.  
**Reason:** El contrato vigente ya lo verifica y la feature se centra en completar el arte faltante.  
**Source:** PLAN aprobado y `008-contrato-combate-recursos`.  
**Impacts:** FR-002, Out of Scope.

#### D-002: Archivo maestro único

**Decision:** Consolidar los cinco estados en un único `.aseprite` multi-tag.  
**Reason:** Reduce archivos dispersos y mantiene una fuente maestra coherente.  
**Source:** `.ai/steering/art-pipeline.md`.  
**Impacts:** FR-001.

### Questions

No quedan preguntas críticas abiertas.

## 3. Technical Design (HOW)

### 3.1 Summary

Auditar los archivos existentes de Juanchi, consolidar los cinco estados en `Juanchi.aseprite`, importar clips y actualizar `Player.controller`/prefab sin modificar la lógica de combate. El Animator debe conservar `Ataque` como ligero y añadir `AtaquePesado` y `Defensivo`.

### 3.2 Requirements Mapping

| Requirement | Design Coverage |
|-------------|-----------------|
| FR-001 | Archivo maestro multi-tag |
| FR-002 | Compatibilidad del ataque ligero |
| FR-003 | Parámetros de Animator |
| FR-004 | Prefab y controller |
| FR-005 | Quality Gates |
| NFR-001 | Alcance limitado a arte/integración |
| NFR-002 | Contrato de densidad |
| NFR-003 | Verificación en Unity |

### 3.3 Component / Scene Structure

```text
Assets/Features/Player/
  Sprites/
    Juanchi.aseprite
  Animations/
    Player.controller
    Player_Idle.anim
    Player_Walk.anim
    Player_Golpe_01.anim
    Player_Golpe_02.anim
  Prefabs/
    Juancito.prefab
```

### 3.4 Asset & Animation Contract

- **Archivo destino:** `Assets/Features/Player/Sprites/Juanchi.aseprite`
- **Lienzo:** `64×64`, arte útil ~48–56 px, mirando a `+X`
- **Pivote:** `Bottom Center`
- **Paleta:** conservar la identidad visual base de Juanchi
- **Tags:** `Idle`, `Walk`, `Ligero`, `Pesado`, `Defensivo`
- **Animator:** `EstaCaminando`, `Ataque`, `AtaquePesado`, `Defensivo`
- **Compatibilidad:** el clip ligero existente se conserva o se reemplaza por una versión equivalente sin cambiar el timing observado.

### 3.5 Input / Physics / Audio / UI

- **Input:** No se modifica.
- **Physics:** No se modifica.
- **Audio:** Los eventos existentes de sonido se conservan si siguen asociados al clip ligero.
- **UI:** No se modifica.

### 3.6 Edge Cases

| Case | Expected Behavior |
|------|-------------------|
| Clip ligero sin evento de finalización | Se añade el evento equivalente antes de aprobar |
| Animator sin parámetros pesado/defensivo | Se agregan parámetros y transiciones sin cambiar input |
| Archivo legacy disperso | Se conserva sin renombrar salvo tarea dedicada |
| Prefab con referencia rota | Se corrige la referencia y se verifica `Missing Script` |

### 3.7 Technical Decisions

#### TD-001: Consolidación sin rediseño

- **Decision:** Crear un maestro único manteniendo la identidad visual existente.
- **Why:** Evita duplicar fuentes y conserva el diseño aprobado.
- **Trade-off:** Requiere auditar archivos legacy antes de consolidar.
- **Alternatives considered:** Mantener archivos separados; descartado por dispersión y riesgo de desalineación.

#### TD-002: Compatibilidad de ataque ligero

- **Decision:** Mantener el clip ligero actual o reemplazarlo por uno equivalente validado.
- **Why:** Protege la compatibilidad probada por `008-contrato-combate-recursos`.
- **Trade-off:** Puede limitar cambios de timing visual.
- **Alternatives considered:** Rediseñar todo el ataque ligero; fuera de alcance.

### 3.8 Verification Strategy

- Compilación en Unity Editor sin errores `CS0xxx`.
- Ejecutar `PruebaContratoCombate.unity` y confirmar que el validador sigue pasando.
- Revisar `Juancito.prefab` sin `Missing Script` ni referencias rotas.
- Quality Gates MCP completos.
- Revisar `Filter Mode`, `Compression`, `MipMaps`, pivote y PPU.

### 3.9 Risks

| Risk | Impact | Mitigation |
|------|--------|------------|
| Regresión del ataque ligero | Alto | Conservar clip/timing y validar `PruebaContratoCombate` |
| Referencias rotas en prefab | Alto | Abrir prefab y verificar Animator/AnimacionJugador |
| Legacy con estados duplicados | Medio | Auditar archivos antes de consolidar |
| Drift de línea de piso | Medio | Usar `get_bounds`, `compare_frames` y onion skin |

### 3.10 Implementation FAQ

**Q:** ¿Se deben cambiar los scripts de combate?  
**A:** No. Esta feature solo integra arte y Animator.

**Q:** ¿Qué pasa con los `.ase` legacy?  
**A:** Se conservan hasta una tarea dedicada de migración; no se renombran ni eliminan en esta feature.
