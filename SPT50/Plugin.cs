// SPTVRAMCleaner - video memory cleanup for Single Player Tarkov
// Copyright (C) 2024-2026 matsix
//
// This program is free software: you can redistribute it and/or modify it under the terms of the GNU General Public
// License version 3 as published by the Free Software Foundation. It is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See LICENSE.txt for the full license, or <https://www.gnu.org/licenses/>.

using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTVRAMCleaner.Patches;

namespace SPTVRAMCleaner
{
    [BepInPlugin("com.matsix.sptvramcleaner", "SPTVRAMCleaner-matsix", ModVersion.Text)]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource MyLog;

        public override void Load()
        {
            MyLog = Log;

            new VRAMCleaner().Enable();
            new VRAMCleanerReset().Enable();

            MyLog.LogInfo("VRAMCleaner loaded!");
        }
    }
}
