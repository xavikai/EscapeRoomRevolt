# Escape Room

**Versió 0.2.4 (02/12/2026)** · [Notes de la versió](Framework/RELEASE_NOTES_v0.2.4.md) · [Actualitzar des de 0.2.3](Framework/UPDATE_FROM_0.2.3.ca.md) · [des de 0.2.2](Framework/UPDATE_FROM_0.2.2.ca.md) · [Canvis](Framework/CHANGELOG.md)

**[Consulta la guia pas a pas](https://xavikai.github.io/EscapeRoomRevolt/escape-room/)**: cada pas és una acció amb una captura de Unity que marca on cal clicar. Inclou la primera sala, tots els puzles, el menú del joc i la build, en CA/ES/EN/FR/RU.

El fitxer font i les instruccions són a [Documentacio/GuiaNova](Documentacio/GuiaNova/README.md). La guia anterior es conserva a [Documentacio/GuiaInteractiva](Documentacio/GuiaInteractiva/README.md).

- **Provar sense Unity:** [ZIP Windows](https://github.com/xavikai/EscapeRoomRevolt/releases/download/escaperoom-v0.2.4/EscapeRoom-0.2.4-windows.zip). Extreu tot el ZIP i executa `Windows/escaperoom-revolt.exe` de la carpeta extreta.
- **Editar:** obre [Unity/](Unity) amb Unity 6000.6.8f1.
- **QA manual:** [guia](Documentacio/QA_VISUAL_MANUAL_PC.md) i [registre propi](Documentacio/QA_VISUAL_MANUAL_PC_REGISTRE.md), pendent d'executar.
- **Projecte portable:** el ZIP font porta el paquet del framework embegut.
- **Projecte font:** [ZIP del projecte](https://github.com/xavikai/EscapeRoomRevolt/releases/download/escaperoom-v0.2.4/EscapeRoom-0.2.4-source.zip), amb la guia revisada i les notes de versió a `docs/release/`. Les releases anteriors continuen disponibles a GitHub.
- **Guia descarregable:** [HTML amb cerca, captures i idiomes CA/ES/EN/FR/RU](https://github.com/xavikai/EscapeRoomRevolt/releases/download/escaperoom-v0.2.4/guia-escape-room-0.2.4.html).
- **Base comuna i eines** · [Paquet comú](../SharedPackages) i [eines del repositori](Framework/README.md).

El projecte de treball `Unity/` referencia la base comuna a l’arrel del repositori. Per treballar fora del repositori, extreu el ZIP font i obre la carpeta amb `Assets`, `Packages` i `ProjectSettings`.

**[Validació històrica del ZIP portable 0.2.1](Framework/docs/validation/portable-release-0.2.1.json):** importació neta fora del repositori, auditoria de recursos sense incidències, 26/26 tests EditMode, 34/34 PlayMode i build Windows correcta, sense preinicialització XR nativa. L'informe identifica el SHA-256 exacte del ZIP validat. El QA visual manual i el maquinari VR continuen pendents. La [validació inicial de la release](Framework/docs/validation/release-0.2.1.json) es conserva com a evidència anterior.
