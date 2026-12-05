# "Rotten Alley" – Dead-End-inspiriertes Remake-Konzept

Eigenständiges Leveldesign im Geist von Hypixel Zombies' "Dead End", mit eigenen Namen, eigener Architektur und eigenem visuellen Stil (keine 1:1-Kopie von Texturen, Logos oder Markennamen).

## Grundidee
Eine verregnete, von Müll und Barrikaden übersäte Hinterhofgasse zwischen verlassenen Wohnblocks. Enger Starthof, der sich in mehrere verzweigte Routen auflöst. Atmosphäre: dunkel, klaustrophobisch, flackerndes Neon- und Notlicht, Nebel (Volumetric Fog), fernes Donnergrollen.

## Struktur

### 1. Starthof (Safe Room)
- Kleiner, umzäunter Hinterhof mit einer vernagelten Tür und zwei vernagelten Fenstern als erste Barrikaden
- Zentrale "Power"-Schalttafel (noch inaktiv) – Vorbild für das Power-System
- Waffenkiste mit Start-Pistole
- Mindestens 2 Routen führen vom Hof weg → zwingt Spieler zur Entscheidung

### 2. Route A – "Laderampe" (kürzer, aber enger)
- Schmaler Gang zwischen Containern, wenig Ausweichraum
- Ein barrikadiertes Rolltor als Nadelöhr
- Erste Perk-Maschine (Speed) in einer Nische

### 3. Route B – "Hintertreppe" (länger, mehr Raum)
- Offene Feuertreppe, vertikal (mehrere Ebenen) – gut für Übersicht, aber von mehreren Seiten angreifbar
- Zweites Barrikadenfenster mit Blick auf einen kleinen Platz
- Munitionskiste

### 4. Zusammenführung – "Kreuzung"
- Beide Routen treffen sich auf einem kleinen Platz mit Brunnen/Müllcontainer als Deckung
- Zweite Perk-Maschine (Extra-Leben/Rüstung)
- Zugang zum Power-Generator-Raum (verschlossen, erfordert ersten Fortschritt)

### 5. Power-Generator-Raum
- Aktiviert Power im gesamten Level (Licht an in dunklen Zonen, elektrische Fallen, Perk-Maschinen nutzbar)
- Bewusst abgelegen und gefährlich zu erreichen (Risiko/Belohnung)

### 6. "Dead End" – Finalbereich
- Zurückgebaute Sackgasse mit massiver Barrikade (3 Fenster gleichzeitig verteidigen)
- Spawn-Punkt für TNT-Zombies und später den Boss
- Höchste Spannungsdichte im Level

## Gegnertypen (Phase 1)
- **Standard-Zombie**: langsam, hoher Schaden im Nahkampf, einfache Pathfinding-Verfolgung
- **TNT-Zombie**: trägt sichtbares TNT-Modell, blinkt vor Explosion, rennt auf Spieler/Barrikaden zu, explodiert bei Kontakt oder nach Timer, Flächenschaden
- (spätere Phase: Runner-Zombie, Brute-Zombie als eigene, nicht Hypixel-kopierte Varianten)

## Systeme
- Wellen-/Rundensystem mit steigender Zombiezahl & Geschwindigkeit
- Gold durch Kills → Waffen-Upgrades, Barrikaden-Reparatur, Perks
- Barrikaden: beschädigbar, reparierbar (Interaktion), Zombies brechen durch bei genug Schaden
- Power-System: schaltet Perk-Maschinen, Licht und Fallen frei

## Visuelles Zielbild (Triple-A-Richtung mit Gratis-Mitteln)
- HDRP, Volumetric Fog, dynamische Notlicht-Flackereffekte
- PBR-Materialien von Poly Haven / Quixel (nass, verrostet, abgenutzt)
- Partikel: Regen, Staub, Funken an kaputten Lichtern
- Sound: räumlicher Audio-Mix, Zombie-Grollen aus der Ferne vor Sichtkontakt

## Nächste Schritte
1. Zombie-KI-Skript (NavMesh + TNT-Variante) – siehe separates Skript
2. Mixamo-Animationsliste für Zombie & Spieler
3. Greybox-Blockout der oben beschriebenen Bereiche in Unity
