// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Diagnostics;
using Microsoft.Web.WebView2.Core;
namespace ZapDuo;
partial class MainWindow
{
    ulong totalRam, availableRam;
    bool memoryReadingValid;
    DateTime recoveryStableSince = DateTime.MinValue;
    readonly SemaphoreSlim engineGate = new(1, 1);
    DateTime nextEngineStart = DateTime.MinValue;
    readonly HashSet<string> captureGranted = new();
    readonly HashSet<string> deferredStartup = new();
    bool deferredRunning;
    bool? lastReducedEffects;
    string EffectiveMemoryMode => SmartMemoryPolicy.Resolve(config.PerformanceMode, totalRam);
    bool ReducedEffects => EffectiveMemoryMode is "Ultraleve" or "Econômico" || (config.AdaptiveMemory && pressureBand >= 2);
    bool ConservativeMediaProtection(string id) => MediaBusy(id) || captureGranted.Contains(id);
    bool IsPriorityAccount(Account a) => a == config.Accounts.FirstOrDefault() || a == WorkAccount();
    // Never automatically discard accounts that may deliver notifications or accept calls.
    bool CanAutoUnload(Account a) => !IsPriorityAccount(a) && a != active && !(split && a == second)
        && !initializing.Contains(a.Id) && a.MuteAlerts
        && DeviceChoice(a, DeviceKinds[0]) == 2 && DeviceChoice(a, DeviceKinds[1]) == 2
        && !ConservativeMediaProtection(a.Id) && !HasActiveDownload(a.Id) && !Recent(a.Id);
    void InitializeSmartMemory()
    {
        // Existing explicit legacy modes remain available. Balanced users get the new automatic default once.
        if (!config.SmartMemoryConfigured)
        {
            if (config.PerformanceMode == "Equilibrado") config.PerformanceMode = "Automático";
            config.SmartMemoryConfigured = true;
        }
        if (!SmartMemoryPolicy.Modes.Contains(config.PerformanceMode)) config.PerformanceMode = "Automático";
        ReadMemoryPressure(); UpdatePressureBand();
    }
    void ApplyResourceEffects()
    {
        bool reduce = ReducedEffects;
        if (lastReducedEffects == reduce) return;
        lastReducedEffects = reduce;
        WindowStyle();
    }
    bool CanPreloadExtra => !config.Lazy && pressureBand < 2 && (EffectiveMemoryMode != "Ultraleve" || (memoryReadingValid && availableRam > 2304UL * 1024 * 1024 && pressureBand == 0));
    async Task ResumeDeferredStartup()
    {
        if (deferredRunning || quitting || IsDisposed || Disposing || initializing.Count != 0 || deferredStartup.Count == 0) return;
        if (!CanPreloadExtra || pressureBand != 0 || HiddenEconomy) return;
        var a = config.Accounts.FirstOrDefault(x => deferredStartup.Contains(x.Id));
        if (a == null) { deferredStartup.Clear(); return; }
        deferredRunning = true;
        try { deferredStartup.Remove(a.Id); await Ensure(a, true); }
        catch (Exception ex) { Log("Carregamento adiado: " + ex.GetType().Name); }
        finally { deferredRunning = false; }
    }
    // Dispose only this account's controller; never terminate a shared browser process or remove its profile.
    void ReleaseAccountView(string id)
    {
        DetachDownloads(id);
        captureGranted.Remove(id); mediaGrace.Remove(id); recentActivity.Remove(id);
        navigationRetry.Remove(id); connectionState.Remove(id);
        counts.Remove(id); deferredStartup.Remove(id); lastUsed.Remove(id);
        if (views.Remove(id, out var v)) { try { v.Dispose(); } catch (Exception ex) { Log("Descarte: " + ex.GetType().Name); } }
    }
    string RamCapacityText() => !memoryReadingValid || totalRam == 0 ? L10n.T("RAM indisponível") :
        $"{L10n.T("RAM física:")} {totalRam / (double)SmartMemoryPolicy.MiB / 1024:F1} GB · {L10n.T("Disponível:")} {availableRam / (ulong)SmartMemoryPolicy.MiB} MB";
}
