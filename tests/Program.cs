// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using ZapDuo;
static ulong MB(int n) => (ulong)n * 1024 * 1024;
static void Eq<T>(T expected,T actual,string label) {
    if(!EqualityComparer<T>.Default.Equals(expected,actual)) throw new Exception(label+": expected "+expected+", actual "+actual);
    Console.WriteLine("PASS: "+label);
}
Eq("Ultraleve",SmartMemoryPolicy.Resolve("Automático",MB(4096)),"4 GiB");
Eq("Econômico",SmartMemoryPolicy.Resolve("Automático",MB(8192)),"8 GiB");
Eq("Equilibrado",SmartMemoryPolicy.Resolve("Automático",MB(16384)),"16 GiB");
Eq("Alto desempenho",SmartMemoryPolicy.Resolve("Automático",MB(32768)),"32 GiB");
Eq("Equilibrado",SmartMemoryPolicy.Resolve("Automático",0),"unknown capacity");
Eq("Ultraleve",SmartMemoryPolicy.Resolve("Economia máxima",MB(32768)),"legacy mode");
Eq("Alto desempenho",SmartMemoryPolicy.Resolve("Alto desempenho",MB(4096)),"manual override");
Eq(3,SmartMemoryPolicy.Target(50,MB(512),MB(4096)),"absolute critical pressure");
Eq(3,SmartMemoryPolicy.Target(92,MB(4096),MB(32768)),"percentage critical pressure");
Eq(2,SmartMemoryPolicy.Target(65,MB(1024),MB(4096)),"absolute high pressure");
Eq(2,SmartMemoryPolicy.Target(85,MB(4096),MB(32768)),"percentage high pressure");
Eq(1,SmartMemoryPolicy.Target(75,MB(8192),MB(32768)),"percentage moderate pressure");
Eq(1,SmartMemoryPolicy.Target(50,MB(2048),MB(8192)),"absolute moderate pressure");
Eq(0,SmartMemoryPolicy.Target(50,MB(4096),MB(8192)),"normal");
Eq(0,SmartMemoryPolicy.Target(99,0,0),"unknown measurement");
Eq(false,SmartMemoryPolicy.CanRecover(3,87,MB(768)),"critical hysteresis boundary");
Eq(true,SmartMemoryPolicy.CanRecover(3,87,MB(769)),"critical recovery");
Eq(false,SmartMemoryPolicy.CanRecover(2,80,MB(4096)),"high hysteresis boundary");
Eq(true,SmartMemoryPolicy.CanRecover(2,79,MB(1281)),"high recovery");
Eq(false,SmartMemoryPolicy.CanRecover(1,69,MB(2304)),"moderate hysteresis boundary");
Eq(true,SmartMemoryPolicy.CanRecover(1,69,MB(2305)),"moderate recovery");
Eq(2200,SmartMemoryPolicy.StartupGap("Ultraleve",0,false),"4 GB spacing");
Eq(1200,SmartMemoryPolicy.StartupGap("Econômico",0,false),"8 GB spacing");
Eq(2500,SmartMemoryPolicy.StartupGap("Alto desempenho",2,false),"pressure spacing");
Eq(350,SmartMemoryPolicy.StartupGap("Equilibrado",0,true),"progressive spacing");
Console.WriteLine("All policy checks passed.");

var sandbox = Path.Combine(Path.GetTempPath(),"ZapDuoMigrationTest-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(sandbox);
try {
    var oldPath=Path.Combine(sandbox,"MultiZap");
    var newPath=Path.Combine(sandbox,"ZapDuo");
    DataFolderMigration.Prepare(sandbox);
    Eq(false,Directory.Exists(newPath),"fresh installation: no migration");
    Directory.CreateDirectory(Path.Combine(oldPath,"SharedProfiles"));
    File.WriteAllText(Path.Combine(oldPath,"config.json"),"test settings");
    File.WriteAllText(Path.Combine(oldPath,"SharedProfiles","test.txt"),"test profile");
    DataFolderMigration.Prepare(sandbox);
    Eq(false,Directory.Exists(oldPath),"legacy folder renamed");
    Eq("test settings",File.ReadAllText(Path.Combine(newPath,"config.json")),"config preserved");
    Eq("test profile",File.ReadAllText(Path.Combine(newPath,"SharedProfiles","test.txt")),"profile preserved");
    DataFolderMigration.Prepare(sandbox);
    Eq(true,Directory.Exists(newPath),"repeat startup");
    Directory.CreateDirectory(oldPath);
    File.WriteAllText(Path.Combine(oldPath,"config.json"),"conflicting settings");
    bool conflict=false;
    try { DataFolderMigration.Prepare(sandbox); } catch(IOException) { conflict=true; }
    Eq(true,conflict,"conflict blocked");
    Eq("conflicting settings",File.ReadAllText(Path.Combine(oldPath,"config.json")),"legacy conflict preserved");
    Eq("test settings",File.ReadAllText(Path.Combine(newPath,"config.json")),"new conflict preserved");
} finally { Directory.Delete(sandbox,true); }
Console.WriteLine("All data folder migration checks passed.");
