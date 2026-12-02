# Guia nova (pas a pas amb captures)

- `index.html`: la guia completa, un sol fitxer (5 idiomes: CA, ES, EN, FR, RU). Obre-la amb el navegador.
- `src/`: font per editar-la.
  - `content_ca.py` és la base (textos + quina captura va a cada pas). Els altres idiomes tenen els mateixos `id`.
  - `img/`: captures ja retallades i marcades (webp).
  - Per regenerar: `cd src && python build.py img ../index.html`

Marcatge als textos: `` `codi` `` = el que es veu a Unity, `**negreta**`, `**1**` = número de la caixa vermella, `[[Ctrl]]` = tecla.
