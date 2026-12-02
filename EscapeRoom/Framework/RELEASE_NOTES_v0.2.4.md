# Escape Room Revolt 0.2.4 · 02/12/2026

La versió 0.2.4 porta una **guia nova, pas a pas i amb captures de Unity**. També simplifica el museu de mostra i deixa la plantilla només amb contingut d'escape room.

| Descàrrega | Com s'utilitza |
| --- | --- |
| `EscapeRoom-0.2.4-source.zip` | Extraieu el ZIP i obriu amb Unity Hub la carpeta que conté `Assets`, `Packages` i `ProjectSettings`. El paquet del framework ja hi és inclòs. |
| `EscapeRoom-0.2.4-windows.zip` | Extraieu tot el ZIP i executeu `Windows/escaperoom-revolt.exe`. |
| `guia-escape-room-0.2.4.html` | Obriu el fitxer al navegador. Funciona sense Internet: les captures hi són incrustades. |
| `UPDATE_FROM_0.2.3.ca.md` | Com actualitzar el projecte del grup sense perdre escenes, models ni configuració. |

## Guia nova

- **Un pas, una acció.** Cada pas té una frase curta i una captura real de Unity 6000.6.8f1 amb un requadre vermell on cal clicar. Si n'hi ha més d'un, els números indiquen l'ordre.
- **Menú del joc pas a pas:** crear el tema, connectar-lo al menú principal i al de pausa, i canviar colors, títol, crèdits, logo, fons, marc, botons i fonts.
- **Recorregut complet:** primera sala, primer puzle (porta + teclat + nota), portes, armaris i calaixos, objectes i inventari, tots els puzles, veus, pistes, temps, final, menú i build de Windows.
- **Casella «Fet»** a cada pas: la guia recorda on us vau quedar.
- Cerca i cinc idiomes: català, castellà, anglès, francès i rus.

## Museu de mostra

- La **seqüència i la melodia** són ara una sola sala (sala 4). Els botons vermell, verd i blau fan sonar una nota i el botó «Escuchar la melodía» toca la solució. Les sales següents pugen un número.
- La **sala 1** mostra porta, armari i calaix amb el mateix component `Door`.

## Creació

- **Portes, armaris i calaixos** es creen amb un sol assistent: `Create > Interactables > Door, Cabinet or Drawer...`.
- **Seqüència i melodia** comparteixen ordre de creació. Els botons poden tornar, quedar premuts o tornar quan l'intent falla.
- Els indicadors dels teclats poden fer servir un material concret d'un model importat. Les palanques accepten un punt de gir propi.

## Només escape room

S'han tret de la plantilla les referències a Survival Horror: el títol del museu, un activador que no feia res, i els textos del manual, la guia ràpida i la guia de proves.

## Si el grup ja té un projecte

Seguiu [UPDATE_FROM_0.2.3.ca.md](https://github.com/xavikai/EscapeRoomRevolt/releases/download/escaperoom-v0.2.4/UPDATE_FROM_0.2.3.ca.md). Cal tancar Unity, fer una còpia de seguretat i substituir la carpeta del paquet `com.xavikai.revolt.common`. Les vostres escenes no canvien.
