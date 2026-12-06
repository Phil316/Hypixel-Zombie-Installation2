# Rotten Alley – Unity Zombie-Survival-Remake

Eigenständiges Remake im Geist von Hypixel Zombies' "Dead End" (dunkle Gasse, verzweigte Routen, Barrikaden, Power-System, TNT-Zombies). Kein 1:1-Klon – eigene Namen, eigene Assets.

## Struktur
- `Docs/DeadEnd_LevelDesign.md` – Leveldesign-Konzept für den ersten Bereich
- `Docs/Animationsplan_Mixamo.md` – kostenlose Mixamo-Animationen für Zombies & Spieler
- `Assets/Scripts/Enemies/ZombieAI.cs` – Basis-Zombie-KI (NavMesh, State Machine, Health)
- `Assets/Scripts/Enemies/TNTZombieAI.cs` – TNT-Zombie-Variante (Explosion, Flächenschaden)

## Status
- [x] Leveldesign-Konzept
- [x] Zombie-KI (Standard + TNT)
- [x] Animationsplan
- [x] Player-Controller (Bewegung + Schießen)
- [x] Wellen-/Spawn-System + Gold-System
- [x] Barrikaden-System (inkl. Zombie-Angriff auf Barrikaden)
- [x] Power-System + Perk-Maschine
- [x] Wand-Waffenkauf (WallBuyPoint)
- [x] Interaktions-Controller am Spieler (E-Taste für Reparieren/Kaufen/Perks/Power)
- [x] Einfaches UI (HUD: Gesundheit, Munition, Gold, Welle)
- [ ] Greybox-Blockout des Levels (Unity-Szene) – wartet auf Unity-Editor-Verbindung
- [ ] Prefabs anlegen (Zombie, TNT-Zombie, Barrikade, Spieler, Waffe)

## Alle bisherigen Skripte (Stand: siehe Commits)
`Assets/Scripts/`
- `Enemies/ZombieAI.cs`, `Enemies/TNTZombieAI.cs`
- `Player/PlayerController.cs`, `Player/WeaponController.cs`, `Player/PlayerInteractor.cs`
- `Systems/WaveManager.cs`, `Systems/GoldManager.cs`, `Systems/PowerSystem.cs`
- `Interactables/Barricade.cs`, `Interactables/PerkMachine.cs`, `Interactables/WallBuyPoint.cs`
- `UI/HUDController.cs`

Alle Skripte sind reine C#-Logik, unabhängig von einer offenen Unity-Szene geschrieben und geprüft (Referenzen zwischen Klassen auf Konsistenz kontrolliert). Sobald der Unity-Editor über die MCP-Bridge erreichbar ist, können GameObjects/Prefabs/Szene direkt damit aufgebaut werden.

## Hinweis zur Technik
Code wird teilweise über kostenlose OpenRouter-Gratismodelle generiert und anschließend geprüft/korrigiert, um Claude-Chat-Limits zu schonen. Siehe Commit-Historie für Fortschritt.
