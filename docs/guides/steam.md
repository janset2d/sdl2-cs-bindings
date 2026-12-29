# Shipping a Linux game on Steam

Date: 2026-12-29

Choose **Steam Linux Runtime 4.0** for a new native Linux game. In Steamworks, add a launch
option for Linux and select **Installation → Linux Runtime → Steam Linux Runtime 4.0**.
[Valve recommends this runtime](https://github.com/ValveSoftware/steam-runtime#readme).
Check the setting even for a new game. The compatibility default is still scout.

Publish for Linux x64 and ship the contents of the publish folder together. For example,
from the folder that holds your game project, run

```sh
dotnet publish -c Release -r linux-x64 --self-contained true -o publish
```

This includes .NET and puts the native libraries beside the game. On Linux, give the game
executable permission. If you published on Windows, check this after copying the files.

## Which SDL2 runs?

The packages include `libSDL2.so`, a small library that forwards calls to
`libSDL2-2.0.so.0`. The other SDL libraries ask for that same second file. Keep both files.
In the Steam Runtime 4 and 3 (sniper) images, the game loads the copy from the packages.

The older scout launch script puts Steam's library folders on `LD_LIBRARY_PATH`.
Linux searches those folders before the locations recorded in the packaged libraries.
The game can therefore use Steam's SDL2 even with both files beside the executable.
Core and the other packages then share Steam's SDL2, whichever one you call first.

If you need the packaged SDL2 on scout, save this as `start.sh` beside the executable.
Replace `MyGame` with its file name. Use Unix line endings, run `chmod +x start.sh MyGame`
in that folder on Linux and set the Linux launch option to start the script.

```sh
#!/bin/sh
set -eu
game=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
export LD_LIBRARY_PATH="$game${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
exec "$game/MyGame" "$@"
```

This puts the game's folder first for **every** library it contains. Keep the remaining
Steam paths so the game can still find the other runtime libraries.

The search path cannot replace an SDL2 that is already loaded. SDL2 also has its own
[dynamic API](https://github.com/libsdl-org/SDL/blob/release-2.32.10/docs/README-dynapi.md).
If `SDL_DYNAMIC_API` names another compatible SDL2, SDL2 can send calls to that library
even after the loader chose the packaged file. Leave it unset to use the usual implementation.

In December 2026 we tried a package consumer once in Valve's Linux x64 images and with scout's
`run.sh` on Ubuntu 22.04. Our releases do not repeat it. We have not tested a real game
under the Steam client or on a Steam Deck.
