// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
namespace ZapDuo;

[ComImport, Guid("EA1AFB91-9E28-4B86-90E9-9E9F8A5EEFAF"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ITaskbarOverlay {
 void HrInit(); void AddTab(IntPtr hwnd); void DeleteTab(IntPtr hwnd); void ActivateTab(IntPtr hwnd); void SetActiveAlt(IntPtr hwnd);
 void MarkFullscreenWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool full);
 void SetProgressValue(IntPtr hwnd, ulong completed, ulong total); void SetProgressState(IntPtr hwnd, uint flags);
 void RegisterTab(IntPtr tab, IntPtr mdi); void UnregisterTab(IntPtr tab); void SetTabOrder(IntPtr tab, IntPtr before); void SetTabActive(IntPtr tab, IntPtr mdi, uint reserved);
 void ThumbBarAddButtons(IntPtr hwnd,uint count,IntPtr buttons); void ThumbBarUpdateButtons(IntPtr hwnd,uint count,IntPtr buttons); void ThumbBarSetImageList(IntPtr hwnd,IntPtr imageList);
 void SetOverlayIcon(IntPtr hwnd,IntPtr icon,[MarshalAs(UnmanagedType.LPWStr)] string description);
}
partial class MainWindow {
 [StructLayout(LayoutKind.Sequential)] struct LastInput {public uint Size, Time;}
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool GetLastInputInfo(ref LastInput input);
 [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr icon);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern uint RegisterWindowMessage(string message);
 readonly uint taskbarCreated=RegisterWindowMessage("TaskbarButtonCreated");
 int overlayCount=-1; bool unlocking; uint lastUnlockTick; string? alertAccountId;
 protected override void WndProc(ref Message m){
  if(HandleGlobalHotkey(ref m))return;
  base.WndProc(ref m);
  if(taskbarCreated!=0&&m.Msg==taskbarCreated)overlayCount=-1;
 }
 void UpdateOverlay(int total){if(!IsHandleCreated||!Visible||WindowState==FormWindowState.Minimized)return;total=config.TaskbarBadge&&!locked?total:0;if(total==overlayCount)return;object? obj=null;IntPtr icon=IntPtr.Zero;try{var type=Type.GetTypeFromCLSID(new Guid("56FDF344-FD6D-11D0-958A-006097C9A090"));if(type==null)return;obj=Activator.CreateInstance(type);if(obj is not ITaskbarOverlay taskbar)return;taskbar.HrInit();if(total>0){using var bmp=new Bitmap(32,32,System.Drawing.Imaging.PixelFormat.Format32bppArgb);using var g=Graphics.FromImage(bmp);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.FillEllipse(Brushes.DarkGreen,0,0,32,32);using var font=new Font("Segoe UI",total>99?9:12,FontStyle.Bold,GraphicsUnit.Pixel);TextRenderer.DrawText(g,total>99?"99+":total.ToString(),font,new Rectangle(0,0,32,32),Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);icon=bmp.GetHicon();}taskbar.SetOverlayIcon(Handle,icon,total+" conversas não lidas");overlayCount=total;}catch{}finally{if(icon!=IntPtr.Zero)DestroyIcon(icon);if(obj!=null&&Marshal.IsComObject(obj))Marshal.ReleaseComObject(obj);}}
 void IdleLock(){if(locked||unlocking||config.PinHash.Length==0||config.IdleLockMinutes<=0||Application.OpenForms.Count>1)return;var input=new LastInput{Size=(uint)Marshal.SizeOf<LastInput>()};if(!GetLastInputInfo(ref input))return;uint now=unchecked((uint)Environment.TickCount);uint limit=(uint)config.IdleLockMinutes*60000;if(unchecked(now-input.Time)>=limit&&unchecked(now-lastUnlockTick)>=limit){LockApp();tray.Text="ZapDuo — bloqueado";}}
 (long Bytes,long PrivateBytes,int Count,bool Partial) WebMemory(){var ids=new HashSet<int>();var engines=new HashSet<Microsoft.Web.WebView2.Core.CoreWebView2Environment>();bool partial=false;foreach(var view in views.Values){try{if(view.CoreWebView2 is not { } core){partial=true;continue;}if(!engines.Add(core.Environment))continue;foreach(var info in core.Environment.GetProcessInfos())ids.Add(info.ProcessId);}catch{partial=true;}}long bytes=0,privateBytes=0;int count=0;foreach(var id in ids){try{using var p=Process.GetProcessById(id);long ws=p.WorkingSet64,priv=p.PrivateMemorySize64;bytes+=ws;privateBytes+=priv;count++;}catch{partial=true;}}return(bytes,privateBytes,count,partial);}
 string MemorySummary(){var web=WebMemory();using var p=Process.GetCurrentProcess();return (memoryGrowth?L10n.T("Atenção: crescimento de memória privada")+" | ":"")+$"{L10n.T("RAM Windows:")} {memoryLoad}% | {L10n.T("Prioridade:")} {config.Accounts.FirstOrDefault(a=>a.Id==priorityId)?.Name??"—"} | {L10n.T("RAM estimada:")} {(p.WorkingSet64+web.Bytes)/1048576} MB | {L10n.T("Memória privada:")} {(p.PrivateMemorySize64+web.PrivateBytes)/1048576} MB | WebView2: {web.Bytes/1048576} MB ({web.Count} {L10n.T("processos")})"+(web.Partial?" — "+L10n.T("parcial"):"");}
 void ExportSettings(){using var dlg=new SaveFileDialog{Filter=L10n.T("Configurações JSON|*.json"),FileName="ZapDuo-configuracoes.json"};if(dlg.ShowDialog(this)!=DialogResult.OK)return;try{var data=new {Version=AppVersion,config.ThemeMode,config.PerformanceMode,config.BackgroundEconomy,config.BatteryEconomy,config.MemoryMonitor,config.ReconnectNavigation,config.RememberWindow,config.ProtectCalls,config.AdaptiveMemory,config.ProgressiveStartup,config.AutoRecovery,config.SplitHorizontal,config.SidebarWidth,config.GlobalHotkeys,config.HotkeyShow,config.HotkeySwitch,config.HotkeySplit,config.Dark,config.Mica,config.FluentWeb,config.Tray,config.Sound,config.Alerts,config.Quiet,config.Lazy,config.Silent,config.Compact,config.SplitPercent,config.SuspendMinutes,config.IdleLockMinutes,config.TaskbarBadge,Accounts=config.Accounts.Select(a=>new {a.Name,a.Zoom,a.Css}).ToArray()};File.WriteAllText(dlg.FileName,JsonSerializer.Serialize(data,new JsonSerializerOptions{WriteIndented=true}));LocalMessage.Show("Preferências exportadas. Sem sessões, PIN, respostas rápidas ou caminhos de download. O arquivo pode conter nomes e CSS personalizados.");}catch(Exception ex){LocalMessage.Show("Falha na exportação: "+ex.Message);}}
 void OpenAlert(){if(locked){Restore();if(locked)return;}else Restore();var a=config.Accounts.FirstOrDefault(x=>x.Id==alertAccountId);if(a!=null)SelectAccount(a);}
}
