// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
namespace ZapDuo;

// Pure policy: independent of Windows APIs and WebView2, for deterministic tests.
internal static class SmartMemoryPolicy
{
    internal const long MiB = 1024L * 1024;
    internal static readonly string[] Modes = { "Automático", "Ultraleve", "Econômico", "Equilibrado", "Alto desempenho", "Economia máxima" };
    internal static string Resolve(string? mode, ulong total)
    {
        if (mode == "Economia máxima") return "Ultraleve"; // legacy preference
        if (mode != "Automático" && mode != null && Modes.Contains(mode)) return mode;
        if (total == 0) return "Equilibrado";
        if (total <= 4608UL * (ulong)MiB) return "Ultraleve";
        if (total <= 9216UL * (ulong)MiB) return "Econômico";
        if (total < 30UL * 1024 * (ulong)MiB) return "Equilibrado";
        return "Alto desempenho";
    }
    internal static int Target(int load, ulong available, ulong total)
    {
        if (total == 0) return 0;
        ulong mb = available / (ulong)MiB;
        if (load >= 92 || mb <= 512) return 3;
        if (load >= 85 || mb <= 1024) return 2;
        if (load >= 75 || mb <= 2048) return 1;
        return 0;
    }
    internal static bool CanRecover(int band, int load, ulong available)
    {
        ulong mb = available / (ulong)MiB;
        return band switch { 3 => load < 88 && mb > 768, 2 => load < 80 && mb > 1280, 1 => load < 70 && mb > 2304, _ => true };
    }
    internal static int StartupGap(string mode, int band, bool progressive) =>
        Math.Max(band >= 2 ? 2500 : 0, mode switch { "Ultraleve" => 2200, "Econômico" => 1200, _ => progressive ? 350 : 0 });
}
