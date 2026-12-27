// SPTVRAMCleaner - video memory cleanup for Single Player Tarkov
// Copyright (C) 2024-2026 matsix
//
// This program is free software: you can redistribute it and/or modify it under the terms of the GNU General Public
// License version 3 as published by the Free Software Foundation. It is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See LICENSE.txt for the full license, or <https://www.gnu.org/licenses/>.

using HarmonyLib;
using System;
using System.Reflection;
using UnityEngine;

namespace SPTVRAMCleaner.Patches
{
    // The text at the start of the raid (raid number, date, name): the map is loaded and the countdown is over.
    internal class VRAMCleaner : ModulePatch
    {
        public static bool cleanerRan = false;

        protected override MethodBase GetTargetMethod()
        {
            return GameCalls.RaidStartText();
        }

        [PatchPostfix]
        private static void Postfix()
        {
            if (cleanerRan) return;
            cleanerRan = true;

            // The mods' references to game objects first, then the game's own (5.0), then the assets nothing points to any more.
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GameCalls.CollectGameObjects();
            Resources.UnloadUnusedAssets();
            Plugin.MyLog.LogInfo("Unused Assets have been unloaded - VRAM Usage cleaned");
        }
    }

    internal class VRAMCleanerReset : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return GameCalls.FinalCountdown();
        }

        [PatchPrefix]
        private static void Prefix()
        {
            Plugin.MyLog.LogInfo("VRAMCleanerReset - Resetting cleanerRan to false");
            VRAMCleaner.cleanerRan = false;
        }
    }
}
