# Clase 16 - Vigilante
**Alumno:** Federico Bazán
**Clase:** 15 y 16 (Sonidos y Cámaras)

---

## 📖 Descripción

Juego de vigilancia para 2 jugadores en el mismo teclado. Un jugador controla al infiltrado que debe cruzar el mapa sin ser detectado, mientras el otro maneja las cámaras de seguridad intentando atraparlo.

---

## 🎮 Uso

- **WASD** — Mover al jugador infiltrado.
- **Teclas 1, 2, 3, 4** — Cambiar entre cámaras de vigilancia.
- El vigilante gana si el puntaje llega a 0 (el jugador es detectado repetidamente).
- El infiltrado gana si llega a la zona meta del otro lado del mapa.
- Hay un cooldown entre cambios de cámara visible en pantalla.

---

## 🗂️ Scripts

- "PlayerMovement.cs" — Maneja el movimiento del jugador infiltrado con WASD usando Rigidbody. El jugador es una cápsula con un material de color naranja.
- "CameraManager.cs" — Maneja el array de cámaras, el input de teclas 1-4, el cooldown entre cambios y la UI de cámara activa.
- "VisibilityDetector.cs" — Detecta si el jugador está en el frustum de la cámara activa y valida visibilidad con Raycast para evitar detección a través de paredes.
- "ZonaMeta.cs" — Detecta cuando el jugador llega a la zona de llegada mediante "OnTriggerEnter".
- "GameManager.cs" — Singleton que maneja el puntaje, condiciones de victoria de ambos jugadores, el audio y el reinicio de la escena.

---