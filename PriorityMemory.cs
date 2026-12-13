// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
namespace ZapDuo;
partial class MainWindow {
 readonly Dictionary<string,DateTime> recentActivity=new();
 readonly Dictionary<string,DateTime> mediaGrace=new();

 string? priorityId;
 int memoryLoad;
 [StructLayout(LayoutKind.Sequential)] struct RamState { public uint Length, Load; public ulong Total, Available, PageTotal, PageAvailable, VirtualTotal, VirtualAvailable, Extended; }
 [DllImport("kernel32.dll", SetLastError=true)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool GlobalMemoryStatusEx(ref RamState state);
 void ReadMemoryPressure(){var s=new RamState{Length=(uint)Marshal.SizeOf<RamState>()};memoryReadingValid=GlobalMemoryStatusEx(ref s);if(memoryReadingValid){memoryLoad=(int)s.Load;totalRam=s.Total;availableRam=s.Available;}}
 Account? WorkAccount()=>config.Accounts.FirstOrDefault(a=>a.Id==config.WorkPriorityId)??config.Accounts.Skip(1).FirstOrDefault();
 bool ProtectedAccount(Account a)=>config.SmartPriority&&(a==WorkAccount()||a==config.Accounts.FirstOrDefault());
 bool MediaBusy(string id){try{return (mediaGrace.TryGetValue(id,out var until)&&until>DateTime.UtcNow)||(views.TryGetValue(id,out var v)&&!v.IsDisposed&&v.CoreWebView2?.IsDocumentPlayingAudio==true);}catch{return false;}}
 bool Recent(string id)=>recentActivity.TryGetValue(id,out var until)&&until>DateTime.UtcNow;
 void SignalActivity(Account a,bool media=false){if(IsDisposed||Disposing||quitting)return;recentActivity[a.Id]=DateTime.UtcNow.AddSeconds(30);if(media)mediaGrace[a.Id]=DateTime.UtcNow.AddSeconds(90);ChoosePriority();RefreshMemoryTargets();}
 void ChoosePriority(){if(!config.SmartPriority){priorityId=null;return;}var loaded=config.Accounts.Where(a=>views.TryGetValue(a.Id,out var v)&&!v.IsDisposed&&v.CoreWebView2!=null).ToList();var work=WorkAccount();var current=loaded.FirstOrDefault(a=>a.Id==priorityId); // Preserve ongoing media before switching.
 var choice=current!=null&&(MediaBusy(current.Id)||HasActiveDownload(current.Id))?current:loaded.FirstOrDefault(a=>a==work&&(MediaBusy(a.Id)||HasActiveDownload(a.Id)))??loaded.FirstOrDefault(a=>MediaBusy(a.Id)||HasActiveDownload(a.Id))??loaded.FirstOrDefault(a=>a==work&&Recent(a.Id))??loaded.FirstOrDefault(a=>Recent(a.Id))??loaded.FirstOrDefault(a=>a==active)??loaded.FirstOrDefault(a=>a==work);priorityId=choice?.Id;
 }
 bool PriorityNormal(WebView2 view){if(!config.SmartPriority)return false;var id=views.FirstOrDefault(p=>ReferenceEquals(p.Value,view)).Key;return id!=null&&(ConservativeMediaProtection(id)||HasActiveDownload(id)||id==priorityId);}
 void AttachPriority(Account a,WebView2 view){var core=view.CoreWebView2;core.NotificationReceived+=(_,_)=>{if(!view.IsDisposed&&Official(core.Source))SignalActivity(a);};core.IsDocumentPlayingAudioChanged+=(_,_)=>{if(view.IsDisposed)return;if(core.IsDocumentPlayingAudio)SignalActivity(a,true);else {ChoosePriority();RefreshMemoryTargets();}};}
 async Task LoadPriorityAccounts(){if(!config.SmartPriority)return;foreach(var a in new[]{WorkAccount(),config.Accounts.FirstOrDefault()}.OfType<Account>().Distinct()){if(IsDisposed||Disposing||quitting)break;await Ensure(a,true);}ChoosePriority();RefreshMemoryTargets();}
}
