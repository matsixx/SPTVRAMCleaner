// SPTVRAMCleaner - video memory cleanup for Single Player Tarkov
// Copyright (C) 2024-2026 matsix
//
// This program is free software: you can redistribute it and/or modify it under the terms of the GNU General Public
// License version 3 as published by the Free Software Foundation. It is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See LICENSE.txt for the full license, or <https://www.gnu.org/licenses/>.

global using SPT.Reflection.Patching;

using EFT;
using EFT.UI;
using EFT.UI.Matchmaker;
using HarmonyLib;
using System;
using System.Diagnostics;
using System.Reflection;

namespace SPTVRAMCleaner
{
    // What the shared code calls that differs between the SPT versions. SPT50 has the same methods.
    internal static class GameCalls
    {
        public static MethodBase RaidStartText() =>
            AccessTools.Method(typeof(PreloaderUI), nameof(PreloaderUI.ShowRaidStartInfo));

        public static MethodBase FinalCountdown() =>
            AccessTools.Method(typeof(MatchmakerFinalCountdown), "Show", new[] { typeof(Profile), typeof(DateTime) });

        // Mods and game share one collector here.
        [Conditional("SPT50")]
        public static void CollectGameObjects()
        {
        }
    }
}
