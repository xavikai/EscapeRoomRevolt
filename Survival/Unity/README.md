# Survival Revolt

Open this directory in Unity 6000.4.9f1. Keep it inside the repository: the manifest references the shared source packages with paths relative to its Packages folder.

Source code is owned by the shared packages; edit gameplay data and scenes in this project independently. Default scene: SurvivalHorrorDemo. PC release uses ProductConfiguration. A Survival Quest demo has not been validated; the Quest builder intentionally rejects this configuration.

Player settings and save slots are isolated by product name, application identifier and product data namespace. See [product configuration](docs/SEPARACIO_PROJECTES.md) and the [repository guide](../../EscapeRoom/Framework/docs/PROJECTES_INDEPENDENTS.md).

El mòdul del producte és a [Survival/SharedPackages](../SharedPackages) i la base comuna a [SharedPackages](../../SharedPackages).
