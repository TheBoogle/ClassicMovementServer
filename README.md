This is the server for [Classic Movement](https://sp-mod.com/mod/1860/classic-movement), a mod for Single Player Tarkov.

Version `2.0.0` targets SPT 5.0 (SPTushonka). The `SPTarkov.*` namespaces are unchanged, only the package ids and versions moved to `SPTushonka.* 5.0.0`.

The mod loads `Config/settings.jsonc` next to the dll and exposes it on `/ClassicMovement/GetConfig`, which the client pulls on startup.

You can find the [client source code here](https://github.com/TheBoogle/ClassicMovement)

[Releases are published here](https://github.com/TheBoogle/ClassicMovement/releases/)
