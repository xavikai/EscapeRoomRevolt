# Actualitzar un projecte d'alumnes de la 0.2.3 a la 0.2.4

La 0.2.4 canvia fitxers del framework: eines de creació, puzles de seqüència, notes, inventari, contorn de selecció i traduccions. Les escenes, els models, els prefabs i la configuració del grup es mantenen tal com estan. **Substituïu sencera la carpeta del paquet**: no conté res del grup. Si comenceu de zero, extraieu el ZIP 0.2.4 i obriu directament la carpeta que conté `Assets`, `Packages` i `ProjectSettings`.

## Abans de copiar

1. Deseu totes les escenes i tanqueu Unity.
2. Feu una còpia completa del projecte del grup, o un commit que inclogui també els fitxers `.meta`.
3. Extraieu `EscapeRoom-0.2.4-source.zip` en una altra carpeta.

## Substituïu el paquet

1. Al projecte del grup, esborreu la carpeta `Packages/com.xavikai.revolt.common`.
2. Copieu-hi la mateixa carpeta del ZIP 0.2.4.

Si el vostre projecte ve d'un clon del repositori, n'hi ha prou de fer pull.

Aquesta carpeta és del framework. Si algú del grup hi ha fet canvis, guardeu-los abans i torneu-los a aplicar després.

## Comproveu-ho

1. Obriu el projecte amb Unity 6000.6.8f1. Espereu que acabi de compilar i reviseu que la Console no mostri errors.
2. Executeu `Escape Room Framework > Validation > Validate Save IDs` i deseu les escenes (Ctrl+S).
3. Feu Play des de `MainMenu`, comenceu una partida nova i proveu els puzles de la vostra sala.

El museu de mostra (`ShowcaseMuseum`) no s'actualitza en copiar el paquet, perquè és dins d'`Assets`. Si el voleu igual que a la 0.2.4, executeu `Escape Room Framework > Demo > Update Both Museum Scenes (PC + VR)`. No toca les vostres escenes.

Si alguna cosa falla, tanqueu Unity i torneu a la còpia o al commit de seguretat.
