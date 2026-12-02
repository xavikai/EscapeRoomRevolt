# Receptes pas a pas

**Idioma:** [català](RECEPTES.md) · [castellano](RECETAS.md) · [English](RECIPES.md)

Les mateixes receptes es poden seguir amb caselles de progrés a la [guia interactiva](https://github.com/xavikai/EscapeRoomRevolt/releases/download/escaperoom-v0.2.2/guia-escape-room-0.2.2.html), a *Receptes pas a pas*.

## Abans de començar a Unity

1. Obre la teva escena en mode edició. Si el botó `Play` està actiu, torna'l a prémer abans de crear o configurar res. Si no veus els panells, obre'ls des de `Window > General > Hierarchy`, `Project` i `Inspector`.
2. `Hierarchy` conté els objectes de l'escena. Selecciona-hi un objecte amb un clic i mira els seus components a `Inspector`. L'arrel del puzle és l'objecte pare que conté el controlador. Clica el triangle del seu nom per veure els fills. Després de crear un puzle, prem `F` amb el cursor a `Scene` per centrar la vista en l'objecte seleccionat.
3. `Project` conté fitxers i assets. Crea els teus dins d'una carpeta pròpia sota `Assets`. Per assignar una referència, deixa seleccionat a `Hierarchy` l'objecte que rep el valor i arrossega l'origen des de `Project` o `Hierarchy` fins al camp que diu `None` a `Inspector`. Clicar l'origen en comptes d'arrossegar-lo canvia la selecció.
4. Per a una prova de PC, la teva escena necessita terra amb collider, un `GameManager` i un jugador. Si falten, crea el gestor i el jugador amb `Escape Room Framework > Setup > Instantiate Game Manager` i `Escape Room Framework > Setup > Instantiate PC Player`. Col·loca el jugador sobre el terra, a prop del puzle. Si l'escena ja els té, fes servir els existents.
5. Quan treguis elements, revisa la llista del controlador i actualitza els textos, les pistes i la solució. Comença una partida nova per provar la configuració. Si prefereixes experimentar, duplica l'escena de prova des de `Project` abans d'editar-la.

- Puzles: [Teclat de codi](#code) · [Seqüència i melodia](#seq) · [Palanques i interruptors (StatePuzzle)](#state) · [Rodets numèrics (cadenat)](#wheels) · [Canonades](#pipe) · [Trencaclosques lliscant](#slide) · [Circuit de llums](#lights) · [Llançament a dianes](#throw) · [Col·locació de peces](#place) · [Puzles encadenats](#multi)
- Sistemes de la sala: [Clau que obre una porta](#key) · [Objectes, inventari, combinació i examen](#items) · [Llanterna](#flashlight) · [Portes, calaixos i armaris](#doors) · [Pistes i narració](#hints) · [Objectius i final de partida](#objectives) · [Temporitzador i perill mòbil](#hazard) · [Canvi de sala o d'escena](#rooms)

## Puzles

Connecta `On Solved` i `On Failed` a un llum, un so o una animació per indicar el resultat. Per fer un botó de reinici abans de resoldre el puzle, connecta el seu `On Interact Event` a `RestartAttempt()` del puzle. Si hi ha peces físiques, connecta-hi també `ReturnHome()` de cadascuna.

A les palanques, els rodets i les canonades, desmarca `Auto Check On Change` si vols que el jugador confirmi la combinació. A PC, connecta un botó a `SubmitStates()` per a palanques o rodets i a `SubmitPath()` per a canonades. El panell de rodets VR afegeix el botó de comprovació automàticament quan el mode manual és actiu.

<a id="code"></a>
### Teclat de codi

Menú: `Escape Room Framework > Create > Puzzles > Keypad Panel` · Sala del museu 2

**Passos**

1. Al menú superior executa `Escape Room Framework > Create > Puzzles > Keypad Panel`. Selecciona `NewKeypad_Logic` a `Hierarchy` i mou l'objecte sencer a la paret amb l'eina `Move`. Els botons ja estan connectats.
2. Al component `CodePanelPuzzle` de l'`Inspector`, posa `Correct Code` a `3142` i `Max Code Length` a `4`. Deixa `Auto Check When Full` activat i `Randomize Code` desactivat. Si vols un codi més curt, canvia els dos camps. Per exemple, `42` i `2`. No cal eliminar botons.
3. Per donar una pista, crea una nota amb `Escape Room Framework > Create > Interactables > Note`. Selecciona `NewNote_Logic` a `Hierarchy` i escriu la pista a `Note Content`, dins d'`InteractableNote` a l'`Inspector`. Col·loca la nota on el jugador la pugui llegir.
   Si ja tens la nota maquetada, importa el PNG o JPG com a textura i assigna'l a `Note Image`. El lector mostra el disseny sencer i en conserva les proporcions.
4. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
5. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
6. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
7. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
8. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- Un codi erroni mostra `ERR` i esborra l'intent. El correcte mostra `OK` al lector. Si has assignat el LED, parpelleja en vermell amb l'error i es posa verd amb l'encert.
- Prova-ho a Play: guarda amb F5 a mig puzle i un cop resolt, surt i carrega amb F9. L'estat ha de ser el mateix i la porta ha de continuar oberta.

**Compte amb**

- Randomize Code canvia el codi a cada partida: activa'l només si la pista també és dinàmica.
- On Solved només s'executa quan el jugador resol el puzle, no en carregar una partida: la porta recupera el seu estat pel seu propi guardat.

<a id="seq"></a>
### Seqüència i melodia

Menú: `Escape Room Framework > Create > Puzzles > Sequence Puzzle` · Sala del museu 4 · 9

**Passos**

1. Executa `Escape Room Framework > Create > Puzzles > Sequence Puzzle`. A `Hierarchy`, selecciona `NewSequencePuzzle` i obre el seu triangle per veure els tres botons. Selecciona l'arrel i desplega `SequencePuzzle > Correct Sequence` a l'`Inspector`. L'ordre inicial és `red`, `green`, `blue`.
2. Per afegir un botó, duplica un botó sencer a `Hierarchy` i edita el `Step Id` del seu `SequenceStepButton`. A l'arrel, afegeix el mateix text a la llista `Correct Sequence`. Per treure el botó verd, elimina totes les entrades `green` de la llista i el seu objecte `greenButton_Logic` de `Hierarchy`. Per escurçar només la seqüència, treu-ne passos i deixa els botons com a opcions. Conserva com a mínim un pas.
3. Si vols una melodia, assigna el clip de cada botó al seu `Audio Source`. El mateix clip sona quan el jugador prem el botó i quan es reprodueix la pista.
4. Activa `PlaySequenceClue_Logic` a la `Hierarchy`. El botó reprodueix `Correct Sequence`, incloses les repeticions i l’ordre aleatori de la partida.
5. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
6. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
7. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
8. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
9. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- Un pas equivocat reinicia l'intent i dispara On Failed.
- Guarda després del primer pas correcte i carrega: has de poder continuar pel segon.
- Prova-ho a Play: guarda amb F5 a mig puzle i un cop resolt, surt i carrega amb F9. L'estat ha de ser el mateix i la porta ha de continuar oberta.

**Compte amb**

- Si només hi ha pista sonora, afegeix-ne una de visual: no tothom pot distingir les notes.
- Randomize Order barreja l'ordre a cada partida; la pista ha de mostrar l'ordre real.

<a id="state"></a>
### Palanques i interruptors (StatePuzzle)

Menú: `Escape Room Framework > Create > Puzzles > State Puzzle` · Sala del museu 5

**Passos**

1. Executa `Escape Room Framework > Create > Puzzles > State Puzzle`. Obre `NewStatePuzzle` a `Hierarchy`. Clica `Lever1_Logic` i desplega `SteppedPositioner > Positions` a l'`Inspector`. L'entrada `Element 0` és la primera posició. `Starting Index` indica com comença la palanca.
2. Selecciona l'arrel i obre `StatePuzzle > Conditions` a l'`Inspector`. Cada fila té un `Positioner` i un `Required Index`. Si hi afegeixes una palanca, duplica el seu objecte `_Logic`, prem `+` a `Conditions` i arrossega la palanca nova de `Hierarchy` al camp `Positioner` de la fila nova. Tria la posició requerida.
3. Per deixar dues palanques, selecciona a `Conditions` la fila que referencia `Lever3_Logic` i prem `–`. Després elimina `Lever3_Logic` de `Hierarchy`. Si redueixes les posicions d'una palanca, comprova que `Starting Index` i `Required Index` continuen dins la llista. Amb dues posicions només poden ser `0` o `1`.
4. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
5. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
6. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
7. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
8. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- Només es resol quan totes les palanques són a la seva posició; l'ordre no importa.
- Guarda amb palanques a mitges i carrega: les posicions es conserven.
- Prova-ho a Play: guarda amb F5 a mig puzle i un cop resolt, surt i carrega amb F9. L'estat ha de ser el mateix i la porta ha de continuar oberta.

**Compte amb**

- Una condició sense Positioner impedeix resoldre el puzle.

<a id="wheels"></a>
### Rodets numèrics (cadenat)

Menú: `Escape Room Framework > Create > Puzzles > Number Wheels Puzzle` · Sala del museu 13

**Passos**

1. Executa `Escape Room Framework > Create > Puzzles > Number Wheels Puzzle`. A la finestra que apareix tria entre 2 i 8 rodets, posa una xifra per rodet i prem `Create puzzle`. L'objecte `NumberWheelsPuzzle` apareix a `Hierarchy` amb càmera i controls ja connectats.
2. Per afegir o treure rodets, selecciona l'arrel a `Hierarchy`. A `Inspector > NumberWheelsPuzzleAuthoring`, canvia `Wheel Count`, revisa totes les xifres i prem `Rebuild wheels and layout`. Per passar de quatre a tres, posa `Wheel Count = 3` i verifica les tres xifres abans de reconstruir. El botó refà el tauler i les seves condicions. Actualitza la pista del codi.
3. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
4. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
5. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
6. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
7. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- A PC: E per entrar a la vista d'aproximació, clic a ▲/▼ i clic dret per sortir. A VR: botons físics ▲/▼ amb el gatell.
- Prova-ho a Play: guarda amb F5 a mig puzle i un cop resolt, surt i carrega amb F9. L'estat ha de ser el mateix i la porta ha de continuar oberta.

**Compte amb**

- Després de canviar el nombre de rodets, comprova que la combinació continua sent la que vols.

<a id="pipe"></a>
### Canonades

Menú: `Escape Room Framework > Create > Puzzles > Pipe Puzzle` · Sala del museu 10

**Passos**

1. **Entén com funciona (el controlador lògic + les peces 3D).** A diferència del teclat o dels rodets, `Escape Room Framework > Create > Puzzles > Pipe Puzzle` crea **només el cervell del puzle** (`NewPipePuzzle` amb el component `PipePuzzle`). Les peces 3D que el jugador veu i clica a l'escena les crees tu a banda i les enllaces pel seu nom (`Tile Id`). El puzle imagina un **tauler o graella 2D** (com una taula o un Excel) i comprova si l'aigua pot anar des de la casella d'inici (`Source Tile Id`) fins a la casella final (`Sink Tile Id`).
2. **Què són `Row` (fila) i `Column` (columna) i com s'orienta la graella.** El puzle no mira les coordenades X/Y/Z de Unity per saber quina peça toca amb quina: **només mira els números `Row` i `Column`** de la llista `Tiles`:
   - **`Row` (Fila = vertical, de dalt a baix):** `Row = 0` és la fila de dalt de tot (`North`), `Row = 1` és la fila de sota (`South`), `Row = 2` una més avall...
   - **`Column` (Columna = horitzontal, d'esquerra a dreta):** `Column = 0` és la primera columna a l'esquerra (`West`), `Column = 1` és la columna del costat a la dreta (`East`), `Column = 2` una més a la dreta...
   - **Quan es connecten dues peces?** Dues peces són veïnes si comparteixen fila i tenen columnes seguides (ex. `(Row 0, Column 0)` i `(Row 0, Column 1)`), o si comparteixen columna i tenen files seguides (ex. `(Row 0, Column 1)` i `(Row 1, Column 1)`). Perquè l'aigua passi entre dues caselles veïnes, **totes dues s'han d'apuntar mútuament amb boques oposades**: si la peça de l'esquerra `(0,0)` té obert `East` (dreta), la peça de la dreta `(0,1)` ha de tenir obert `West` (esquerra); si la peça de dalt `(0,1)` té obert `South` (avall), la peça de sota `(1,1)` ha de tenir obert `North` (amunt).
3. **Com funcionen `Open Sides` (tipus de peça) i `Starting Rotation Steps` (gir inicial).** A cada fila de `PipePuzzle > Tiles` configures cinc camps:
   - **`Tile Id`**: el nom únic de la peça (ex. `pipe_a`). Ha de ser idèntic al `Tile Id` del seu botó 3D.
   - **`Row` i `Column`**: la casella que ocupa a la graella (sense repetir la mateixa parella `Row`/`Column` en dues peces).
   - **`Open Sides`**: les boques que té la peça **en la seva posició base (0°, pas 0)**. Al desplegable de Unity pots marcar diverses direccions alhora:
     - **Tub recte**: 2 costats oposats, `North | South` (vertical `│`) o `East | West` (horitzontal `─`).
     - **Colze (corba de 90°)**: 2 costats contigus, com `North | East` (`└`), `East | South` (`┌`), `South | West` (`┐`) o `West | North` (`┘`).
     - **Peça en T**: 3 costats, com `North | East | West` (`┴`). **Creu**: tots 4 costats (`Everything`). **Inici / tap**: 1 sol costat (`East`).
   - **`Starting Rotation Steps` (`0`, `1`, `2` o `3`)**: quants quarts de volta (90° en sentit horari) té aplicada la peça en començar la partida. Cada clic del jugador suma `+1` (de `3` torna a `0`) i fa girar les boques en sentit horari: **`North` → `East` → `South` → `West` → `North`**. *(Exemple: si `Open Sides = East` i poses `Starting Rotation Steps = 2`, la peça comença girada 180° mirant a `West`; quan el jugador la clica 2 cops, torna a `0` mirant a `East`).*
4. **Crea el controlador i revisa les 2 peces d'exemple.** Executa `Escape Room Framework > Create > Puzzles > Pipe Puzzle`. A `Hierarchy`, selecciona `NewPipePuzzle` i mira `PipePuzzle` a l'`Inspector`. Veuràs que ja porta 2 peces d'exemple a `Tiles`:
   - `Element 0`: `Tile Id = pipe_a`, `Row = 0`, `Column = 0` (esquerra), `Open Sides = East` (mira a la dreta al pas 0), `Starting Rotation Steps = 2` (comença girada 180°, mirant a l'esquerra).
   - `Element 1`: `Tile Id = pipe_b`, `Row = 0`, `Column = 1` (dreta), `Open Sides = West` (mira a l'esquerra al pas 0), `Starting Rotation Steps = 2` (comença girada 180°, mirant a la dreta).
   - `Source Tile Id = pipe_a` (on comença l'aigua) i `Sink Tile Id = pipe_b` (on ha d'arribar). Quan totes dues estiguin al pas `0`, `pipe_a` (`East`) i `pipe_b` (`West`) es miraran cara a cara i el puzle es resoldrà.
5. **Construeix la primera peça 3D (`Tram A`) i connecta-la al controlador.** Des del menú superior executa `Escape Room Framework > Create > Interactables > Generic Trigger`. Selecciona `NewTrigger_Logic` a `Hierarchy`, canvia-li el nom a `Tram A` i col·loca'l a la paret o a la taula:
   - Amb `Tram A` seleccionat, prem `Add Component` a l'`Inspector` i afegeix **`PipeTileButton`**.
   - Al component `PipeTileButton`, arrossega `NewPipePuzzle` des de `Hierarchy` al camp **`Puzzle`**, i escriu **`pipe_a`** exactament a **`Tile Id`**.
   - Al component `InteractableTrigger` del mateix `Tram A`, desplega **`On Interact Event`**, prem **`+`**, arrossega el mateix `Tram A` al camp d'objecte i, al desplegable `No Function`, tria **`PipeTileButton > Rotate ()`**.
6. **Fes que la peça 3D giri visualment en clicar-la (`SteppedPositioner`).** Perquè el model 3D de `Tram A` rodi 90° a cada clic en sincronia amb el puzle:
   - Amb `Tram A` seleccionat, prem `Add Component` i afegeix **`SteppedPositioner`**. Deixa `Movement Type = Rotate`.
   - Desplega **`Positions`** i crea **4 elements** (`Element 0` a `Element 3`, corresponents als passos `0`, `1`, `2` i `3`): si la canonada és en una paret vertical, posa les rotacions `(0, 0, 0)`, `(0, 0, -90)`, `(0, 0, -180)` i `(0, 0, -270)`; si és plana sobre una taula horitzontal, usa l'eix Y: `(0, 0, 0)`, `(0, 90, 0)`, `(0, 180, 0)` i `(0, 270, 0)`.
   - Arrossega el fill visual (`NewTrigger_Visuals`, o el model 3D de la canonada que hi posis dins) al camp **`Visual Transform`** de `SteppedPositioner` (així gira el dibuix i no el collider). **Important:** a l'escena, orienta el model 3D fill perquè a `0°` (`Element 0`) les seves boques apuntin cap als mateixos costats que has marcat a `Open Sides`.
   - Al component **`PipeTileButton`** de `Tram A`, arrossega el `SteppedPositioner` al camp **`Visual Positioner`**. Així, en començar la partida o carregar amb F9, el model es col·loca sol al gir inicial.
   - **Crea `Tram B` duplicant:** duplica `Tram A` a `Hierarchy` (`Ctrl+D`), anomena'l `Tram B`, mou-lo a la dreta de `Tram A`, canvia el seu `PipeTileButton > Tile Id` a **`pipe_b`** i comprova que el seu `Visual Transform` apunta al fill visual de `Tram B`.
7. **Exemple pràctic per ampliar el puzle (graella 2×2 de 4 peces).** Volent fer un recorregut de 4 peces en un quadrat 2×2 (com una L des de dalt a l'esquerra fins a baix a la dreta), posa a `PipePuzzle > Tiles` aquestes 4 files i duplica fins a tenir 4 trams 3D (`pipe_a`, `pipe_b`, `pipe_c`, `pipe_d`) col·locats igual a l'escena:
   - **`pipe_a` (Dalt-Esquerra, inici)**: `Row = 0, Column = 0` · `Open Sides = East` (surt cap a la dreta) · `Starting Rotation Steps = 1`.
   - **`pipe_b` (Dalt-Dreta, colze)**: `Row = 0, Column = 1` · `Open Sides = West | South` (entra per l'esquerra i baixa cap avall) · `Starting Rotation Steps = 2`.
   - **`pipe_c` (Baix-Esquerra, esquer opcional)**: `Row = 1, Column = 0` · `Open Sides = North | East` · `Starting Rotation Steps = 0`.
   - **`pipe_d` (Baix-Dreta, final)**: `Row = 1, Column = 1` · `Open Sides = North` (rep l'aigua que baixa de `pipe_b`) · `Starting Rotation Steps = 3`.
   - Posa **`Source Tile Id = pipe_a`** i **`Sink Tile Id = pipe_d`**. Quan `pipe_a`, `pipe_b` i `pipe_d` arribin al pas `0`, el camí `(0,0) → (0,1) → (1,1)` quedarà connectat i el puzle es resoldrà.
8. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
9. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
10. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
11. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
12. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- A l'exemple inicial de 2 peces (`pipe_a` i `pipe_b`), entra a Play i clica dues vegades cada peça: en arribar al pas 0 es connecten i s'obre la porta. Un cop resolt, les peces deixen de girar.
- Prova-ho a Play: guarda amb F5 a mig puzle i un cop resolt, surt i carrega amb F9. L'estat ha de ser el mateix i la porta ha de continuar oberta.

**Compte amb**

- Si una peça gira però el puzle no es resol mai, revisa 3 coses: 1) que `Source Tile Id` i `Sink Tile Id` existeixin a `Tiles`, 2) que les caselles veïnes tinguin `Row`/`Column` contigus i boques oposades (`East` amb `West`, `North` amb `South`), i 3) que el dibuix 3D al pas 0 (`Element 0` del `SteppedPositioner`) apunti realment cap als costats marcats a `Open Sides`.
- Randomize Rotations barreja els girs inicials a cada partida i s'assegura que mai no comenci ja resolt.

<a id="slide"></a>
### Trencaclosques lliscant

Menú: `Escape Room Framework > Create > Puzzles > Sliding Puzzle` · Sala del museu 8

**Passos**

1. Executa `Escape Room Framework > Create > Puzzles > Sliding Puzzle`. A `Hierarchy`, obre `NewSlidingPuzzle` i selecciona `Board`. Per posar una imatge, importa-la arrossegant el fitxer a una carpeta teva d'`Assets` dins de `Project`. Amb `Board` seleccionat, arrossega la imatge de `Project` a `SlidingBoardView > Source Image` a l'`Inspector`. Prem `Re-apply layout and image` si cal actualitzar-la.
2. Per reduir el tauler 3×3 a 2×2, selecciona `NewSlidingPuzzle` i posa `Columns = 2`, `Rows = 2` i `Hole Cell` a `X = 1`, `Y = 1`. Selecciona `Board` i prem `Rebuild board`. Obtindràs tres fitxes i un espai buit. Usa el mateix botó quan ampliïs la graella. Si has activat `Custom Target Order`, revisa l'ordre perquè encaixi amb la mida nova.
3. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
4. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
5. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
6. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
7. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- Només es mou una fitxa veïna del forat; les altres fan un petit rebot.
- Prova-ho a Play: guarda amb F5 a mig puzle i un cop resolt, surt i carrega amb F9. L'estat ha de ser el mateix i la porta ha de continuar oberta.

**Compte amb**


<a id="lights"></a>
### Circuit de llums

Menú: `Escape Room Framework > Create > Puzzles > Linked Lights Puzzle` · Sala del museu 14

**Passos**

1. Executa `Escape Room Framework > Create > Puzzles > Linked Lights Puzzle`. A `Hierarchy`, selecciona `LinkedLights_Kit`. Obre el seu triangle per trobar els cinc botons i `ResetButton`. Selecciona l'arrel i obre `LinkedLightsPuzzle > Nodes` a l'`Inspector`. Els botons es numeren des d'1 i els índexs des de 0.
2. Per afegir una llum, duplica un botó a `Hierarchy`, dona-li el nou `Index` a `LinkedLightButton` i afegeix una fila a `Nodes`. Selecciona l'arrel i arrossega el botó duplicat al camp `Indicator` de la nova fila. Revisa també `Connections` a les files que vulguis connectar-hi.
3. Per passar de cinc a quatre, treu `Element 4` de `Nodes` i elimina `LightButton_5` i `Number_5` a `Hierarchy`. A `Element 3 > Connections`, deixa `2, 3`. Si treus una llum del mig, refés els `Index` i totes les `Connections` que canviïn de número. A la configuració de quatre llums d'aquest exemple, desmarca `Initially On` a totes quatre, marca `Target On` a totes i prova els botons 1 i 4.
4. Si encara tens la 0.2.1 i no trobes el menú, obre `ShowcaseMuseum` des de `Project > Assets > _EscapeRoomTemplate > Scenes`. A `Hierarchy`, obre `Room14_LinkedLights` i arrossega `LinkedLights_Kit` a una carpeta teva de `Project` per fer-ne un prefab. Reobre la teva escena i arrossega-hi el prefab. Treu les referències de la demo que quedin a `On Solved` i al `ResetButton`. Mantén `LinkedLightsPuzzle.ResetPuzzle` al botó. Assigna una definició pròpia al circuit.
5. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
6. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
7. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
8. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
9. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- Amb la configuració de mostra es resol prement 1, 3 i 5. El botó de reinici torna a l'estat inicial.
- Prova-ho a Play: guarda amb F5 a mig puzle i un cop resolt, surt i carrega amb F9. L'estat ha de ser el mateix i la porta ha de continuar oberta.

**Compte amb**

- Assegura't que té solució: parteix de l'objectiu i aplica unes quantes pulsacions per obtenir l'estat inicial.

<a id="throw"></a>
### Llançament a dianes

Menú: `Escape Room Framework > Create > Puzzles > Throw Puzzle` · Sala del museu 6

**Passos**

1. Executa `Escape Room Framework > Create > Puzzles > Throw Puzzle`. A `Hierarchy`, obre el triangle de `NewThrowPuzzle`. Hi trobaràs `Target1_Logic`, `Target2_Logic` i `Target3_Logic`. Cada diana conté un `ThrowTarget` i un collider sòlid.
2. Per quedar-te una sola diana, selecciona `Target2_Logic` i `Target3_Logic` a `Hierarchy` i elimina'ls amb `Delete`. Deixa `Target1_Logic` i el seu fill visual. Torna a seleccionar `NewThrowPuzzle`. A `Inspector > ThrowPuzzle > Target Ids`, posa la mida de la llista a `1` o elimina les dues files sobrants amb `–`. Ha de quedar només `Element 0 = target_1`.
3. Selecciona `Target1_Logic` i comprova a l'`Inspector` que `ThrowTarget > Target Id` diu `target_1`. Si el camp `Puzzle` és buit, arrossega-hi `NewThrowPuzzle` des de `Hierarchy`. Si un altre dia vols una diana més, duplica l'objecte `_Logic`, canvia `Target Id` i afegeix el mateix ID a `Target Ids` de l'arrel.
4. Crea un objecte per llançar amb `Escape Room Framework > Create > Interactables > Physics Grabbable`. Selecciona `NewGrabbable_Logic` a `Hierarchy`. A l'`Inspector`, comprova `Can Be Thrown` a `PhysicsGrabbable` i que el collider estigui activat, amb `Is Trigger` desmarcat, i que el `Rigidbody` tingui `Is Kinematic` desmarcat. Col·loca l'objecte a l'abast. En `Play` a PC, mira'l i prem `E`, apunta a la diana i llança amb clic esquerre. Amb una sola diana, un impacte que superi `Min Impact Speed` ha de resoldre el puzle.
5. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
6. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
7. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
8. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
9. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- A PC: E per agafar, clic esquerre per llançar i Q per deixar. A VR: agafa amb el grip i deixa anar fent el gest.
- Prova-ho a Play: guarda amb F5 a mig puzle i un cop resolt, surt i carrega amb F9. L'estat ha de ser el mateix i la porta ha de continuar oberta.

**Opcional · Clavar un o diversos ganivets 3D a la diana (sense tocar la plantilla)**

1. **Prepara el ganivet (`PhysicsGrabbable` + `GrabbablePiece`).** Al teu objecte llançable (`Ganivet_Logic`), afegeix el component `GrabbablePiece` amb `Add Component`. A més de permetre clavar-lo, `GrabbablePiece` té `Return When Lost` activat per defecte: si el tir falla i el ganivet cau lluny o sota el mapa, torna sol a la posició inicial.
2. **Marca el punt i angle finals (`PuntClavat`).** Fes clic dret sobre `Target1_Logic` a `Hierarchy` → `Create Empty`, anomena'l `PuntClavat` i situa'l i gira'l amb la punta mirant cap a la diana.
3. **Connecta l'esdeveniment (`GrabbablePiece.LockInPlace`).** Per a 1 diana i 1 ganivet, a `ThrowPuzzle > On Solved` prem `+`, arrossega `Ganivet_Logic`, selecciona `GrabbablePiece > LockInPlace (Transform)` i arrossega `PuntClavat` al camp `Transform`. `LockInPlace` congela el `Rigidbody` (`isKinematic = true`), el fa fill de la diana i desactiva l'outline i l'agafada (PC i VR).
4. **Múltiples dianes i ganivets sense codi (`MultiStagePuzzle`).** Si tens 3 dianes i 3 ganivets i vols que cadascun es clavi en encertar la seva diana sense codi, agrupa 3 `ThrowPuzzle` d'1 diana dins d'un `MultiStagePuzzle` (amb `Require Order` desmarcat) i connecta l'`On Solved` de cada fill al `LockInPlace` del seu ganivet.
5. **Múltiples dianes amb qualsevol ganivet a l'instant (micro-script a la teva carpeta).** Si vols que qualsevol ganivet es clavi a l'instant a qualsevol diana en xocar-hi, afegeix a cada diana un script propi (a `Assets/ElMeuJoc/StickKnifeOnTarget.cs`) que a `OnCollisionEnter` comprovi `collision.relativeVelocity.magnitude >= _minImpactSpeed` i cridi `piece.LockInPlace(_snapPoint)`.

**Compte amb**


<a id="place"></a>
### Col·locació de peces

Menú: `Escape Room Framework > Create > Puzzles > Placement Puzzle` · Sala del museu 7

**Passos**

1. Executa `Escape Room Framework > Create > Puzzles > Placement Puzzle`. Obre `NewPlacementPuzzle` a `Hierarchy`. Els objectes `PieceA_Logic` i `PieceB_Logic` són les peces, i `SocketA_Logic`, `SocketB_Logic` i `SocketC_Logic` són els encaixos. Selecciona l'arrel i obre `PlacementPuzzle > Rules` a l'`Inspector`.
2. Per afegir una parella, duplica una peça i un encaix sencers a `Hierarchy`. Al component `GrabbablePiece` de la peça nova, escriu `Piece Id = piece_c`. Al `PieceSocketReceiver` de l'encaix nou, posa `Socket Id = socket_d`. Si falta `Puzzle`, arrossega-hi `NewPlacementPuzzle`. A l'arrel, prem `+` a `Rules` i escriu `piece_c` a `Piece Id` i `socket_d` a `Correct Socket Id`.
3. Per quedar-te la peça A, elimina de `Rules` la fila `piece_b → socket_b`. A `Hierarchy`, elimina `PieceB_Logic` i `SocketB_Logic`. Si vols treure també l'esquer, elimina `SocketC_Logic`. Com que aquest últim no té cap regla, no cal canviar la llista. Deixa `piece_a → socket_a` i col·loca tots dos objectes a l'abast.
4. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
5. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
6. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
7. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
8. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- Prova peces intercanviades, treure-les abans de resoldre i carregar un cop resolt: les peces queden fixades.
- Si guardes a mig puzle, en carregar les peces soltes tornen al seu lloc inicial.

**Compte amb**

- Randomize Mapping canvia quin suport és el correcte a cada partida: la pista ha de ser dinàmica.

<a id="multi"></a>
### Puzles encadenats

Menú: `Escape Room Framework > Create > Puzzles > Multi-Stage Puzzle` · Sala del museu 11

**Passos**

1. Executa `Escape Room Framework > Create > Puzzles > Multi-Stage Puzzle`. A `Hierarchy`, obre `MultiStageChainPuzzle` i després `MultiStage_Generated`. Hi ha un puzle de seqüència i un de palanques. Per editar-los, selecciona el fill de la fase corresponent. Per canviar l'ordre, selecciona l'arrel i obre `MultiStagePuzzle > Puzzles` a l'`Inspector`.
2. Per afegir una fase, crea un puzle amb el seu menú i situa'l a l'escena. A l'arrel del grup, prem `+` a `Puzzles` i posa un `Id` diferent de les altres fases. Arrossega l'arrel del puzle nou de `Hierarchy` a `Puzzle`. Assigna a `Interaction Root` l'objecte que conté els controls, normalment la mateixa arrel.
3. Per treure una fase, elimina la seva fila de `Puzzles` i retira el seu objecte de `Hierarchy` si no el vols a la sala. Conserva almenys un puzle al grup. Amb `Require Order` activat, les fases se segueixen en l'ordre de la llista. `Lock Future Puzzles` evita que els controls de fases posteriors responguin abans del seu torn. Connecta la porta a l'arrel del grup.
4. A `Project`, obre la carpeta d'`Assets` on guardes el teu puzle. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Puzzles > Puzzle Definition`. Anomena l'asset `Def_sala1_puzle` o posa-li un nom que reconeguis.
5. Selecciona la definició a `Project`. A `Inspector`, escriu un `Persistent Id` únic, com `sala1_teclat` si és el teclat de la sala 1. Omple `Display Name` i `Objective`. Selecciona l'arrel del puzle a `Hierarchy` i arrossega l'asset del `Project` a `Definition`, al component del puzle de l'`Inspector`.
6. Si vols pistes, a la mateixa carpeta de `Project` fes clic dret i tria `Create > Escape Room Framework > Hints > Hint Data`. Selecciona el `Hint Data` i afegeix els textos a la seva llista `Hints`. Després selecciona la `Puzzle Definition` i arrossega el `Hint Data` del `Project` al camp `Hints` de la definició.
7. Per obrir una porta en resoldre el puzle, crea-la des del menú superior `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`. A `Hierarchy`, selecciona `NewDoor_Logic` i, al component `Door` de l'`Inspector`, marca `Is Locked`. Col·loca la porta on vols que estigui a l'escena.
8. A `Hierarchy`, selecciona l'arrel del puzle. Mantén `Ctrl` a Windows o `Cmd` a Mac i clica `NewDoor_Logic` perquè quedin seleccionats tots dos. Executa `Escape Room Framework > Create > Puzzles > Link Selected Objects To Puzzle`. Torna a seleccionar només l'arrel i comprova que `On Solved` conté `Door.Unlock` i `Door.ForceOpen`. Desa l'escena amb `Ctrl+S` o `Cmd+S` i entra a `Play`.

**Com ho proves**

- La porta s'obre només quan tots els fills estan resolts.
- Prova-ho a Play: guarda amb F5 a mig puzle i un cop resolt, surt i carrega amb F9. L'estat ha de ser el mateix i la porta ha de continuar oberta.

**Compte amb**


## Sistemes de la sala

<a id="key"></a>
### Clau que obre una porta

Menú: `Create > Escape Room Framework > Inventory > Item` + `Escape Room Framework > Create > Interactables > Pickable Item · Door` · Sala del museu 1 · 3

**Passos**

1. **Crea la fitxa de la clau (`InventoryItemData`).** Al panell `Project`, entra a la teva carpeta sota `Assets`. Fes clic dret en un espai buit i tria `Create > Escape Room Framework > Inventory > Item`. Anomena l'asset `Item_ClauDespatx`. Selecciona'l i, a l'`Inspector`, escriu a `Item Id` un identificador únic en minúscules i sense espais, com `clau_despatx`. Omple `Display Name` (per exemple `Clau del despatx`) i `Description`. Si no tens cap icona pròpia per a `Icon`, pots generar-la automàticament més tard amb `Escape Room Framework > Maintenance > Generate Missing Item Icons`.
2. **Registra la clau al catàleg (`DefaultItemCatalog`).** Al panell `Project`, selecciona `Assets/_EscapeRoomTemplate/ScriptableObjects/DefaultItemCatalog.asset` (el catàleg que fa servir `InventoryManager` dins del `GameManager`). A l'`Inspector`, desplega `Items`, prem `+` i arrossega-hi el teu asset `Item_ClauDespatx` des de `Project`. Això permet que el guardat i la càrrega reconeguin la clau.
3. **Col·loca la clau a l'escena (`Pickable Item`).** Al menú superior executa `Escape Room Framework > Create > Interactables > Pickable Item`. A `Hierarchy`, selecciona `NewPickableItem_Logic` (pots anomenar-lo `ClauDespatx_Logic`) i mou-lo on el jugador l'hagi de trobar (sobre una taula, a terra o dins d'un calaix). Amb `ClauDespatx_Logic` seleccionat a `Hierarchy`, arrossega l'asset `Item_ClauDespatx` des de `Project` fins al camp `Item Data` del component `Pickable Item` a l'`Inspector`. Deixa `Quantity` a `1`.
4. **Crea la porta i tanca-la amb la clau (`Door`).** Al menú superior executa `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...` (o selecciona una porta, armari o calaix existent). A `Hierarchy`, selecciona `NewDoor_Logic` i mira el component `Door` a l'`Inspector`. Marca `Is Locked` i, al camp `Required Item Id`, escriu exactament el mateix text que has posat a `Item Id` de la clau: `clau_despatx`.
5. **Tria com s'utilitza la clau (`Item Use Policy`).** Al mateix component `Door`, deixa `Item Use Policy` a `Offer Compatible` (per defecte: en prémer `E` davant la porta tancada, s'obre un selector al HUD amb la clau per confirmar-ne l'ús, i el següent `E` obre la porta) o canvia'l a `Auto Use Single` si vols que en prémer `E` es desbloquegi i s'obri directament sense menú quan el jugador porta la clau. Marca `Consume Required Item` si la clau s'ha de gastar, o desmarca-ho si serveix per a més d'una porta.
6. **Alternativa amb pany separat (`Item Receiver`).** Si prefereixes un pany o pedestal separat on es vegi aparèixer el model 3D de la clau, executa `Escape Room Framework > Create > Interactables > Item Receiver`. Arrossega `Item_ClauDespatx` al camp `Required Item` (aquí s'arrossega l'asset, no el text) i, a `On Item Accepted`, prem `+`, arrossega la porta des de `Hierarchy` i selecciona `Door.Unlock` (i una segona fila amb `Door.ForceOpen` si vols que s'obri sola).

**Com ho proves**

- Entra a `Play`, apropa't a la porta abans d'agafar la clau i prem `E`: ha de continuar tancada i mostrar el missatge de bloqueig.
- Mira la clau i prem `E` per recollir-la (pots comprovar que és a l'inventari amb `I`). Torna a la porta i prem `E`: amb `Offer Compatible`, confirma la clau al selector i prem `E` per obrir; amb `Auto Use Single`, s'obre directament.
- Guarda amb `F5` després d'obrir la porta i carrega amb `F9`: la clau recollida no torna a aparèixer a l'escena i la porta continua desbloquejada i oberta.

**Compte amb**

- `Required Item Id` a `Door` és un text i ha de coincidir **exactament** (majúscules, minúscules i guions) amb `Item Id` de l'`InventoryItemData`, no amb el nom del fitxer ni amb `Display Name`.
- Si no afegeixes l'asset al `DefaultItemCatalog`, la clau desapareixerà de l'inventari en carregar una partida guardada.

<a id="items"></a>
### Objectes, inventari, combinació i examen

Menú: `Create > Escape Room Framework > Inventory > Item` · Sala del museu 3

**Passos**

1. Crea l'objecte: al Project, Create > Escape Room Framework > Inventory > Item. Omple Item Id (únic, en minúscules, per exemple clau_despatx), Display Name, Description i Icon.
2. Assigna World Prefab (el model 3D) i activa Can Examine si s'ha de poder examinar. Per a una nota, activa Is Readable i escriu Note Content.
   Si la nota és una imatge, assigna la textura a `Readable Note > Note Image` de la fitxa de l'inventari. Amb `Primary Action = Automatic` apareix l'acció de llegir.
3. Afegeix-lo a l'ItemCatalog que fa servir InventoryManager (al GameManager; per defecte ScriptableObjects/DefaultItemCatalog).
4. Posa'l al món: Escape Room Framework > Create > Interactables > Pickable Item i assigna'l a Item Data.
5. Combinació: a l'objecte A, afegeix una entrada a Combinations amb Combine With = B i Result Item = C (afegeix C també al catàleg). Destroy This / Destroy Other decideixen què desapareix.
6. Punts d'examen: obre el World Prefab, selecciona'l i executa Escape Room Framework > Create > Inventory > Examine Hotspot. Posa Hotspot Id, Unrevealed Prompt, Revealed Description i, si cal, Revealed Item.
7. Per fer servir l'objecte en un pany: a la porta, Is Locked + Required Item Id = l'Item Id. O bé Escape Room Framework > Create > Interactables > Item Receiver amb Required Item i On Item Accepted.

**Com ho proves**

- I obre l'inventari. Prova combinar amb l'inventari ple i amb quantitats de més d'una unitat.
- Guarda abans i després de fer servir una clau: l'objecte recollit no torna a aparèixer.

**Compte amb**

- No reutilitzis un Item Id per a objectes diferents. Per a diverses unitats del mateix objecte, fes servir el mateix asset.

<a id="flashlight"></a>
### Llanterna

Menú: `Assets/_EscapeRoomTemplate/Prefabs/Equipment/Flashlight_Modular · Add Component > Scene Feature Override`

**Passos**

1. **Activa la llanterna a l'escena.** Al perfil Escape Room la llanterna ve desactivada. A `Hierarchy`, fes clic dret > `Create Empty` i anomena l'objecte `FuncionsEscena`. A `Inspector`, `Add Component` > `Scene Feature Override` i comprova que la casella `Flashlight` està marcada. Sense aquest pas la llanterna es pot agafar, però no s'encén mai.
2. **Posa la llanterna a la sala.** A `Project`, obre `Assets/_EscapeRoomTemplate/Prefabs/Equipment/` i arrossega `Flashlight_Modular` a `Scene`, sobre una taula o un prestatge. L'escena ha de tenir el `Player_PC`: el jugador ja porta `Equipment Controller` i el punt `EquipmentSocket` on es col·loca la llanterna.
3. **Revisa `Equippable Item`.** `Equipment Id` = `flashlight` i `Fall When Dropped` activat, perquè caigui a terra quan la deixis anar. `Equipped Local Position`, `Equipped Local Euler Angles` i `Equipped Local Scale` col·loquen el model a la mà.
4. **Revisa `Flashlight Controller`.** `Battery Mode` = `Auto`: a l'Escape Room la bateria és il·limitada i no surt l'indicador. Activa `Start Enabled` si vols que s'encengui sola en agafar-la. Amb `Drains` es descarrega i es recarrega amb R si l'inventari té l'objecte de `Battery Item Id` (`batteries`).
5. **Revisa `Equipped Model Visibility`.** Amb `Hide While Equipped` activat, el model s'amaga mentre la portes i només es veu el feix de llum (la plantilla no té mans en primera persona). Desactiva'l si vols veure la llanterna a la pantalla.
6. **Ajusta la llum i el model.** Selecciona el fill `LightSocket` i canvia la `Light`: `Intensity` (75), `Range` (18) i `Spot Angle` (62). Per fer servir un model teu, substitueix les peces visuals (`MainBody`, `Head`…) i deixa a l'arrel el `Rigidbody`, el `Collider` i els components.

**Com ho proves**

- Prem Play: E per agafar-la, F per encendre-la i apagar-la, G per deixar-la anar. Amb comandament: botó oest, creu avall i prémer l'stick dret. A la VR s'encén amb el botó secundari del comandament dret.
- Desa amb F5 amb la llanterna encesa a la mà i carrega amb F9: ha de tornar a la mà i en el mateix estat.

**Compte amb**

- Fes servir una sola llanterna per escena: totes desen la partida amb el mateix identificador.
- Si s'agafa però no s'encén, falta el Scene Feature Override amb Flashlight (pas 1).
- A la VR no hi ha cap botó assignat per deixar-la anar.

<a id="doors"></a>
### Portes, calaixos i armaris

Menú: `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...` · Sala del museu 1

**Passos**

1. Executa `Escape Room Framework > Create > Interactables > Door, Cabinet or Drawer...`, tria `Door`, `Cabinet` o `Drawer` a `Shape` i prem `Create`. Assigna un model propi a `Replaceable Model Slot > Model Prefab` i ajusta el `Box Collider`.
2. Movement Type: Pivot per a portes i armaris (gira sobre Custom Pivot amb Open Angle), Slide per a calaixos (Slide Offset).
3. Per tancar-la: Is Locked. Amb clau: Required Item Id i Consume Required Item. Item Use Policy decideix com s'ofereix la clau (Offer Compatible, Selected Only o Auto Use Single).
4. Des d'un esdeveniment pots cridar Unlock, Lock, ForceOpen o ForceClose.
5. Canvia el model dins del fill visual; no toquis el collider ni els components de l'arrel.

**Com ho proves**

- La porta guarda si està tancada amb clau i quant d'oberta està.

**Compte amb**

- Si dupliques una porta, canvia'n el Save Id.

<a id="hints"></a>
### Pistes i narració

Menú: `Create > Escape Room Framework > Hints > Hint Data`

**Passos**

1. Crea un Hint Data: Delay Before First Hint (segons fins a la primera pista), Delay Between Hints i la llista Hints, de la més vaga a la solució. Cada pista pot portar àudio.
2. Assigna'l al camp Hints de la PuzzleDefinition: s'activa quan el jugador comença el puzle i s'apaga quan el resol.
3. Per a pistes per zones: Escape Room Framework > Create > Triggers > Hint Zone, assigna Puzzle Hint Data i, si vols, Clear On Exit.
4. Per a narració en entrar a un lloc: Escape Room Framework > Create > Triggers > Narrative Trigger amb Play Mode Once, Always o ProgressiveHints.
5. Si vols repetir «Necessitem una clau» fins que el jugador la trobi, posa `Play Mode = Always` i arrossega la fitxa de la clau a `Stop Condition > Stop After Item Acquired`. A partir del moment que entra a l'inventari, la pista deixa de repetir-se, fins i tot si el pany consumeix la clau. Per aturar-la quan es resol un puzle, connecta el seu `On Solved` a `NarrativeTrigger > StopRepeating()`.

**Com ho proves**

- El jugador pot demanar la pista següent amb H. Les pistes surten com a subtítols i respecten l'opció Subtítols.

**Compte amb**

- Escriu les pistes en castellà (la clau del catàleg) i tradueix-les al DefaultLocalizationCatalog si el joc és multilingüe.

<a id="objectives"></a>
### Objectius i final de partida

Menú: `Escape Room Framework > Create > Flow > Objective Manager · Game End Trigger`

**Passos**

1. Crea un Ending Definition (Create > Escape Room Framework > Ending Definition): Ending Id, Outcome (Victory o Defeat), Title i Message.
2. Crea un Objective Definition per objectiu: Objective Id, Title, Trigger (PuzzleSolved, ItemCollected, NoteRead, InteractionPerformed o Manual), Target Id (el Persistent Id del puzle, l'Item Id…) i Prerequisites.
3. Crea un Objective Set amb la llista d'objectius i el Completion Ending. Opcionalment, Next Room Scene i Next Room Spawn Id per passar a una altra sala.
4. Executa Escape Room Framework > Create > Flow > Objective Manager i assigna-hi l'Objective Set.
5. Alternativa senzilla: Escape Room Framework > Create > Flow > Game End Trigger amb un Ending. Activa Activate On Player Enter o crida Trigger des de l'On Solved de l'últim puzle.

**Com ho proves**

- La partida no acaba abans de l'últim objectiu. A la pantalla final, Reintentar torna a començar la sala.

**Compte amb**

- Evita prerequisits circulars.

<a id="hazard"></a>
### Temporitzador i perill mòbil

Menú: `Escape Room Framework > Create > Flow > Game Over Timer (HUD) · Moving Hazard (Any Direction)` · Sala del museu 12

**Passos**

1. Temporitzador: Escape Room Framework > Create > Flow > Game Over Timer (HUD). A la finestra tria durada, inici automàtic, si es veu al HUD i el text.
2. Perill: Escape Room Framework > Create > Flow > Moving Hazard (Any Direction). Tria direcció, distància, durada i mida. Després pots moure lliurement StartPoint i EndPoint (sostre, paret, terra, plataforma o aigua).
3. Per iniciar-los: un Generic Trigger amb On Interact Event → GameOverTimer.StartTimer o MovingHazard.StartHazard, o una zona Escape Room Framework > Create > Triggers > Event Trigger Zone amb On Entered.
4. Per aturar-los en resoldre: a l'On Solved del puzle, crida StopTimer o StopHazard.
5. Assigna un Ending de derrota si vols un missatge propi.

**Com ho proves**

- En pausa el temps es congela. En acabar-se, apareix la pantalla de resultats amb Reintentar.

**Compte amb**


<a id="rooms"></a>
### Canvi de sala o d'escena

Menú: `RoomPortal + RoomSpawnPoint`

**Passos**

1. A l'escena de destinació, crea un objecte buit i afegeix-hi RoomSpawnPoint amb un Spawn Id (per exemple entrada).
2. A l'escena d'origen, crea un objecte amb collider i afegeix-hi RoomPortal: Target Scene, Target Spawn Id i Load Mode (Single o Additive). Pot estar tancat (Is Locked) o demanar un objecte (Required Item Id).
3. Afegeix totes dues escenes a File > Build Profiles.
4. Un puzle pot obrir el portal amb Link Selected Objects To Puzzle (crida RoomPortal.Unlock).

**Com ho proves**

- En mode Single, l'inventari i l'estat viatgen amb el jugador. En mode Additive les escenes conviuen: no dupliquis GameManager ni jugador.

**Compte amb**

