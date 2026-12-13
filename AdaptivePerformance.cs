// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
namespace ZapDuo;
partial class MainWindow {
 Task<CoreWebView2Environment>? sharedEngine;
 readonly Dictionary<string,HashSet<CoreWebView2DownloadOperation>> activeDownloads=new();
 readonly Dictionary<CoreWebView2DownloadOperation,EventHandler<object>> downloadHandlers=new();
 DateTime nextCounts=DateTime.MinValue, nextStatus=DateTime.MinValue, nextSweep=DateTime.MinValue;
 async Task InitializeEngine(Account a,WebView2 v){
  if(!a.SharedEngine){var legacy=await CoreWebView2Environment.CreateAsync(null,Path.Combine(root,"Profiles",a.Id),new CoreWebView2EnvironmentOptions{Language="pt-BR"});if(!v.IsDisposed)await v.EnsureCoreWebView2Async(legacy);return;}
  sharedEngine??=CoreWebView2Environment.CreateAsync(null,Path.Combine(root,"SharedProfiles"),new CoreWebView2EnvironmentOptions{Language="pt-BR"});
  CoreWebView2Environment env;
  try{env=await sharedEngine;}catch{sharedEngine=null;throw;}
  if(v.IsDisposed)return;
  var options=env.CreateCoreWebView2ControllerOptions();options.ProfileName="account_"+a.Id;options.IsInPrivateModeEnabled=false;
  await v.EnsureCoreWebView2Async(env,options);
 }
 void RefreshMemoryTargets(){if(IsDisposed||Disposing)return;bool foreground=Visible&&WindowState!=FormWindowState.Minimized&&!locked;foreach(var pair in views.ToArray()){if(pair.Value.IsDisposed)continue;ApplyMemoryPolicy(pair.Value,foreground&&(pair.Key==active?.Id||(split&&!focusMode&&pair.Key==second?.Id)));}}
 void PerformanceTick(){
  if(IsDisposed||Disposing||quitting||!version2Started)return;
  IdleLock();var now=DateTime.UtcNow;bool hidden=!Visible||WindowState==FormWindowState.Minimized;
  int interval=countsPending&&now<countsDue?500:hidden&&config.BackgroundEconomy?8000:hidden?5000:1500;
  if(timer.Interval!=interval)timer.Interval=interval;
  if(now>=saveDue){saveDue=DateTime.MaxValue;Save();}
  if(now>=nextThemeCheck){nextThemeCheck=now.AddSeconds(hidden?45:10);ApplySystemTheme(true);}
  if((countsPending&&now>=countsDue)||now>=nextCounts){countsPending=false;nextCounts=now.AddSeconds(hidden&&config.BackgroundEconomy?90:hidden?45:20);UpdateCounts();}
  if(!hidden&&now>=nextStatus){nextStatus=now.AddSeconds(ReducedEffects?45:30);UpdateStatus();}
  if(now>=nextSweep){ReadMemoryPressure();UpdatePressureBand();nextSweep=now.AddSeconds(pressureBand>=2?10:HiddenEconomy?30:20);ChoosePriority();ApplyResourceEffects();RefreshMemoryTargets();AutoSuspend();_=ResumeDeferredStartup();}
  if(recoveryDue.Count>0)_=RecoverPending();Tick21(now);
 }
 void TrackDownload(Account a,CoreWebView2DownloadOperation op){
  if(!activeDownloads.TryGetValue(a.Id,out var set))activeDownloads[a.Id]=set=new();
  if(!set.Add(op))return;
  EventHandler<object> changed=(_,_)=>{try{if(op.State==CoreWebView2DownloadState.InProgress)return;}catch{}DetachDownload(a.Id,op);};
  downloadHandlers[op]=changed;op.StateChanged+=changed;SignalActivity(a);
 }
 void DetachDownload(string id,CoreWebView2DownloadOperation op){
  if(downloadHandlers.Remove(op,out var handler)){try{op.StateChanged-=handler;}catch{}}
  if(activeDownloads.TryGetValue(id,out var set)){set.Remove(op);if(set.Count==0)activeDownloads.Remove(id);}
 }
 void DetachDownloads(string id){if(activeDownloads.TryGetValue(id,out var set))foreach(var op in set.ToArray())DetachDownload(id,op);}
 bool HasActiveDownload(string id){if(!activeDownloads.TryGetValue(id,out var set))return false;foreach(var op in set){try{if(op.State==CoreWebView2DownloadState.InProgress)return true;}catch{return true;}}return false;}
}
