// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;
namespace ZapDuo;
partial class MainWindow {
 int pinFailures;
 DateTime nextPinAttempt=DateTime.MinValue;
 void ApplyMemoryPolicy(WebView2 view,bool foreground){
  try{if(view.IsDisposed||view.CoreWebView2 is not {} core)return;
   var id=views.FirstOrDefault(p=>ReferenceEquals(p.Value,view)).Key;
   bool busy=id!=null&&(ConservativeMediaProtection(id)||HasActiveDownload(id)||Recent(id));
   string mode=EffectiveMemoryMode;
   bool normal=foreground||busy||(!HiddenEconomy&&!BatterySaving&&pressureBand<=1&&mode=="Alto desempenho")||
     (!HiddenEconomy&&!BatterySaving&&pressureBand==0&&mode=="Equilibrado"&&PriorityNormal(view));
   var target=normal?CoreWebView2MemoryUsageTargetLevel.Normal:CoreWebView2MemoryUsageTargetLevel.Low;
   if(core.MemoryUsageTargetLevel!=target)core.MemoryUsageTargetLevel=target;
  }catch(Exception ex){Log("Política de memória: "+ex.GetType().Name);}
 }
 void OnSessionSwitch(object sender,SessionSwitchEventArgs e){if(e.Reason!=SessionSwitchReason.SessionLock||!IsHandleCreated||IsDisposed)return;try{BeginInvoke(new Action(()=>{if(!IsDisposed&&config.LockWithWindows&&config.PinHash.Length>0&&!locked)LockApp();}));}catch(InvalidOperationException){}}
 async void ClearDiskCache(){if(locked)return;if(LocalMessage.Show(this,"Limpar somente o cache de disco das contas carregadas? Cookies e dados locais não serão selecionados.","Cache",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;int ok=0,fail=0;foreach(var v in views.Values.ToArray()){try{if(v.IsDisposed||v.CoreWebView2==null)continue;await v.CoreWebView2.Profile.ClearBrowsingDataAsync(CoreWebView2BrowsingDataKinds.DiskCache);ok++;}catch(Exception ex){fail++;Log("Cache: "+ex.GetType().Name);}}LocalMessage.Show($"Cache limpo em {ok} conta(s). Falhas: {fail}.");}
}
