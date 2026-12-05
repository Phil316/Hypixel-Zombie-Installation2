# Animationsplan – kostenlose Mixamo-Assets für das Dead-End-Remake

Mixamo (mixamo.com, kostenlos mit Adobe-Account) liefert fertig geriggte Charaktere + Mocap-Animationen, kompatibel mit Unitys Humanoid-Rig. Das ist der mit Abstand schnellste Weg zu glaubwürdigen Animationen ohne eigenes Mocap-Studio.

## Workflow (pro Charakter)
1. Auf mixamo.com einen Basis-Charakter wählen (oder eigenes geriggtes Modell hochladen für Auto-Rigging)
2. Passende Animationen einzeln als FBX exportieren: **Format "FBX for Unity (.fbx)"**, "With Skin" nur beim allerersten Download, danach "Without Skin" für weitere Animationen auf demselben Rig (spart Dateigröße)
3. In Unity: Rig-Tab → Animation Type = "Humanoid" → Avatar erstellen/zuweisen
4. Animator Controller mit den unten genannten Parametern (Speed, Attack, Hit, Die) aufbauen, Übergänge (Transitions) zwischen Idle/Walk/Run per Speed-Blend (Blend Tree), Attack/Hit/Die als Trigger

## Zombie-Standard (für ZombieAI.cs)
| Animation | Mixamo-Suchbegriff | Verwendung |
|---|---|---|
| Idle | "Zombie Idle" | State: Idle |
| Walk | "Zombie Walk" | Blend Tree Speed low |
| Run (optional) | "Zombie Run" | Blend Tree Speed high (für schnellere Varianten) |
| Attack | "Zombie Attack" / "Zombie Punching" | Trigger "Attack" |
| Hit Reaction | "Zombie Standing Hit Reaction" | Trigger "Hit" |
| Death | "Zombie Death" / "Dying" | Trigger "Die" |

## TNT-Zombie (für TNTZombieAI.cs)
| Animation | Mixamo-Suchbegriff | Verwendung |
|---|---|---|
| Run (schnell, panisch) | "Zombie Run" (schnelleres Playback-Speed-Scaling im Animator) | Chase-Zustand |
| Idle mit Zittern | "Nervously Look Around" o.ä. | kurz vor Explosion als Zusatzschicht (Animation Layer, additive) |

## Spieler (First-Person-Arme)
| Animation | Mixamo-Suchbegriff | Verwendung |
|---|---|---|
| Pistol Idle | "Pistol Idle" | Waffe halten |
| Pistol Walk | "Walking With Pistol" | Bewegung |
| Pistol Fire | "Firing Pistol" | Schuss |
| Reload | "Reload" | Nachladen |
| Melee/Knife (optional) | "Knife Attack" | Nahkampfwaffe |

Hinweis: Für First-Person oft zusätzlich eigene Arm-Rig-Anpassung nötig (viele kostenlose "FPS Arms"-Pakete im Unity Asset Store haben eigene, bereits passende Animationen – alternativ Mixamo-Animationen auf ein FPS-Arm-Rig neu targetieren).

## Zusätzliche kostenlose Quellen für mehr Varianz
- **Unity Asset Store (kostenlose Filter)**: fertige Zombie-Modelle inkl. Animationen, FPS-Waffen-Rigs
- **Sketchfab (CC0/CC-BY)**: zusätzliche Zombie-Varianten als Meshes (ggf. in Blender neu riggen)
- **Poly Haven**: Umgebungstexturen, keine Charaktere, aber für die Gasse/Material-Qualität wichtig

## Qualitäts-Tipps für "AAA-näher wirkend"
- Root Motion deaktivieren, stattdessen Agent-Velocity steuern (vermeidet Gleiten/Rutschen)
- Übergänge mit kurzer Blend-Zeit (0.1–0.2s) statt harten Cuts
- Zusätzliche Idle-Variationen (2–3 verschiedene Idles per Random-Trigger) gegen Wiederholungs-Eindruck
- Additive Layer für Kopf-/Blickrichtung (Look-At) erhöht den "lebendigen" Eindruck stark, auch bei einfachen Mocap-Clips
