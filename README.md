SPTVRAMCleaner

================

Have you ever wanted to play SPT at 12k resolution but your VRAM keeps maxing out?

Well, now you can! No not really, but this mod should help clear up about 1-2GB of VRAM. There will be a small lag spike right after the raid start countdown finishes.

## Installing

SPT 4.1 and SPT 5.0 each have their own download. Extract the one for your SPT version into your SPT folder. You should end up
with `BepInEx/plugins/SPTVRAMCleaner/SPTVRAMCleaner.dll`.

## Building

`dotnet build SPTVRAMCleaner.sln -c Release` builds both versions: `bin/Release/SPT41` and `bin/Release/SPT50`. `Shared` holds the code
both use, `SPT41` and `SPT50` what differs. The 4.1 project takes the DLLs it references from a local `libs/` folder, the 5.0
project from the SPT 5.0 folder set as `GameFolder` in its project file (start that game once first). Nothing is copied into a
game unless you add `-p:DeployMod=true`.

## License

Copyright (C) 2024-2026 matsix

The code in this repository is free software: you can redistribute it and/or modify it under the terms of the GNU
General Public License version 3 as published by the Free Software Foundation.

It is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.

You should have received a copy of the GNU General Public License along with it in `LICENSE.txt`. If not, see
<https://www.gnu.org/licenses/>.
