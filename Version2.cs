// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace ZapDuo;
partial class MainWindow {
 bool IsPortable=>File.Exists(Path.Combine(AppContext.BaseDirectory,"portable.flag"));
 int SplitExtent=>area.Orientation==Orientation.Vertical?area.ClientSize.Width:area.ClientSize.Height;
 bool forceSplitLayout, version2Started, recoveryRunning, countsPending;
 DateTime saveDue=DateTime.MaxValue, countsDue=DateTime.MaxValue, nextThemeCheck=DateTime.MinValue;
 readonly Dictionary<string,DateTime> recoveryDue=new();
 readonly Dictionary<string,(int Attempts,DateTime Start)> recoveryHistory=new();
 readonly HashSet<int> registeredHotkeys=new();
 int pressureBand;
 void QueueSave()=>saveDue=DateTime.UtcNow.AddMilliseconds(800);
 void QueueCounts(){if(quitting||IsDisposed||Disposing)return;if(!countsPending){countsPending=true;countsDue=DateTime.UtcNow.AddMilliseconds(450);if(timer.Interval>500)timer.Interval=500;}}
 void StartVersion2(){version2Started=true;ReadMemoryPressure();UpdatePressureBand();ApplySystemTheme(true);RegisterShortcuts(false);}
 void StopVersion2(){version2Started=false;UnregisterShortcuts();recoveryDue.Clear();}
 void ApplySystemTheme(bool repaint){bool dark=config.Dark;switch(config.ThemeMode){case "Claro":dark=false;break;case "Escuro":dark=true;break;default:try{using var key=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");dark=Convert.ToInt32(key?.GetValue("AppsUseLightTheme",1)??1)==0;}catch{}break;}if(dark!=config.Dark){config.Dark=dark;if(repaint)Theme();}}
 async Task StartAccountsProgressively(){try{
  var first=config.Accounts.FirstOrDefault(a=>a.Id==config.LastAccount)??config.Accounts.First();active=first;lastUsed[first.Id]=DateTime.UtcNow;
  var other=config.RestoreSplit?config.Accounts.FirstOrDefault(a=>a!=first&&a.Id==config.SecondAccount):null;second=other;split=other!=null;
  LayoutViews();await Task.Yield();await Ensure(first);
  if(IsDisposed||Disposing||quitting)return;
  if(other!=null&&config.Accounts.Contains(other))await Ensure(other);
  if(IsDisposed||Disposing||quitting)return;
  await LoadPriorityAccounts();
  if(!config.Lazy)foreach(var a in config.Accounts.ToArray()){
   if(IsDisposed||Disposing||quitting)break;if(views.ContainsKey(a.Id))continue;
   ReadMemoryPressure();UpdatePressureBand();
   if(!CanPreloadExtra){deferredStartup.Add(a.Id);continue;}await Ensure(a,true);
  }
  if(!IsDisposed&&!quitting){LayoutViews();UpdateStatus();}
 }catch(Exception ex){Log("Inicialização: "+ex.GetType().Name);}}
 void UpdatePressureBand(){
  if(!config.AdaptiveMemory){pressureBand=0;recoveryStableSince=DateTime.MinValue;return;}
  if(!memoryReadingValid)return;
  int target=SmartMemoryPolicy.Target(memoryLoad,availableRam,totalRam);
  if(target>pressureBand){pressureBand=target;recoveryStableSince=DateTime.MinValue;return;}
  if(target>=pressureBand||!SmartMemoryPolicy.CanRecover(pressureBand,memoryLoad,availableRam)){recoveryStableSince=DateTime.MinValue;return;}
  var now=DateTime.UtcNow;if(recoveryStableSince==DateTime.MinValue)recoveryStableSince=now;
  else if(now-recoveryStableSince>=TimeSpan.FromSeconds(45)){pressureBand--;recoveryStableSince=DateTime.MinValue;}
 }
 void HandleBrowserFailure(Account a,WebView2 v,CoreWebView2ProcessFailedKind kind){Log("WebView falhou: "+kind);if(kind!=CoreWebView2ProcessFailedKind.BrowserProcessExited&&kind!=CoreWebView2ProcessFailedKind.RenderProcessExited)return;if(IsDisposed||Disposing||quitting||!IsHandleCreated)return;try{BeginInvoke(new Action(()=>{if(IsDisposed||quitting||!views.TryGetValue(a.Id,out var current)||current!=v)return;var affected=kind==CoreWebView2ProcessFailedKind.BrowserProcessExited&&a.SharedEngine?config.Accounts.Where(x=>x.SharedEngine&&views.ContainsKey(x.Id)).ToArray():new[]{a};if(a.SharedEngine&&kind==CoreWebView2ProcessFailedKind.BrowserProcessExited)sharedEngine=null;foreach(var item in affected){ReleaseAccountView(item.Id);if(config.AutoRecovery)ScheduleRecovery(item);}RefreshButtons();QueueCounts();if(!config.AutoRecovery)status.Text="Conta interrompida. Selecione novamente para recuperar.";}));}catch(InvalidOperationException){}}
 void ScheduleRecovery(Account a){if(!config.AutoRecovery||quitting||!config.Accounts.Contains(a)||recoveryDue.ContainsKey(a.Id))return;var now=DateTime.UtcNow;if(!recoveryHistory.TryGetValue(a.Id,out var h)||now-h.Start>TimeSpan.FromMinutes(5))h=(0,now);if(h.Attempts>=3){Log("Recuperação automática: limite atingido para "+a.Id);return;}h.Attempts++;recoveryHistory[a.Id]=h;recoveryDue[a.Id]=now.AddSeconds(2*Math.Pow(2,h.Attempts-1));}
 async Task RecoverPending(){if(recoveryRunning||quitting||IsDisposed)return;recoveryRunning=true;try{foreach(var id in recoveryDue.Where(p=>p.Value<=DateTime.UtcNow).Select(p=>p.Key).ToArray()){if(quitting||IsDisposed)break;if(initializing.Contains(id))continue;var a=config.Accounts.FirstOrDefault(x=>x.Id==id);if(a!=null&&pressureBand>=2&&CanAutoUnload(a)){recoveryDue[id]=DateTime.UtcNow.AddSeconds(30);continue;}recoveryDue.Remove(id);if(a!=null&&config.AutoRecovery&&!views.ContainsKey(id))await Ensure(a,true);}}catch(Exception ex){Log("Recuperação: "+ex.GetType().Name);}finally{recoveryRunning=false;}}
 void NotifyAccount(Account a){if(config.Sound&&a.AlertSound)System.Media.SystemSounds.Asterisk.Play();if(!config.Alerts)return;alertAccountId=a.Id;tray.ShowBalloonTip(4000,"ZapDuo — "+a.Name,L10n.T("Novas conversas não lidas"),ToolTipIcon.Info);}
 void SplitOptions(){if(locked)return;using var f=Dialog2("Divisão de tela",480,370,out var body);var direction=Choice(body,"Orientação",new[]{"Lado a lado","Uma acima da outra"},config.SplitHorizontal?1:0);var ratio=Choice(body,"Proporção",new[]{"50 / 50","60 / 40","70 / 30","40 / 60","30 / 70","Manter atual"},5);var swap=new CheckBox{Text="Inverter posição das contas",AutoSize=true};body.Controls.Add(swap);if(!Accept2(f))return;config.SplitHorizontal=direction.SelectedIndex==1;int[] ratios={50,60,70,40,30};if(ratio.SelectedIndex>=0&&ratio.SelectedIndex<ratios.Length)config.SplitPercent=ratios[ratio.SelectedIndex];if(swap.Checked&&second!=null){(active,second)=(second,active);config.LastAccount=active?.Id??"";config.SecondAccount=second?.Id??"";}forceSplitLayout=true;Save();LayoutViews();}
 void SidebarOptions(){if(locked)return;using var f=Dialog2("Barra lateral",450,280,out var body);var size=Choice(body,"Largura",new[]{"Compacta","Normal","Expandida"},config.Compact?0:config.SidebarWidth>=250?2:1);if(!Accept2(f))return;config.Compact=size.SelectedIndex==0;config.SidebarWidth=size.SelectedIndex==2?270:210;sidebar.Width=config.Compact?80:config.SidebarWidth;Save();Rebuild();}
 Form Dialog2(string title,int width,int height,out FlowLayoutPanel body){var f=new Form{Text=title+" — ZapDuo",ClientSize=new Size(width,height),StartPosition=FormStartPosition.CenterParent,AutoScaleDimensions=new SizeF(96,96),AutoScaleMode=AutoScaleMode.Dpi,Icon=appIcon};body=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(12)};f.Controls.Add(body);body.Controls.Add(new Label{Text=title,Font=UiDesign.TitleFont,AutoSize=true,Margin=new Padding(3,3,3,12)});return f;}
 ComboBox Choice(FlowLayoutPanel p,string title,string[] options,int selected){p.Controls.Add(new Label{Text=title,AutoSize=true,Margin=new Padding(3,10,3,3)});var c=new ComboBox{Width=280,DropDownStyle=ComboBoxStyle.DropDownList};c.Items.AddRange(options);c.SelectedIndex=Math.Clamp(selected,0,options.Length-1);p.Controls.Add(c);return c;}
 bool Accept2(Form f){var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=54,FlowDirection=FlowDirection.RightToLeft};var ok=new FluentButton{Text="Salvar",DialogResult=DialogResult.OK,AutoSize=true};var cancel=new FluentButton{Text="Cancelar",DialogResult=DialogResult.Cancel,AutoSize=true};footer.Controls.AddRange(new Control[]{ok,cancel});f.Controls.Add(footer);footer.SendToBack();f.AcceptButton=ok;f.CancelButton=cancel;StyleDialog(f);return f.ShowDialog(this)==DialogResult.OK;}
 void PermissionsCenter(){if(locked)return;using var f=Dialog2("Central de permissões",620,480,out var body);var list=new ListView{View=View.Details,FullRowSelect=true,MultiSelect=false,Width=495,Height=210};list.Columns.Add("Conta",180);list.Columns.Add("Microfone",130);list.Columns.Add("Câmera",130);string[] states={"Perguntar","Permitir","Bloquear acesso"};void RefreshList(){list.Items.Clear();foreach(var a in config.Accounts){var row=new ListViewItem(a.Name){Tag=a};row.SubItems.Add(L10n.T(states[Math.Clamp(DeviceChoice(a,DeviceKinds[0]),0,2)]));row.SubItems.Add(L10n.T(states[Math.Clamp(DeviceChoice(a,DeviceKinds[1]),0,2)]));list.Items.Add(row);}}RefreshList();if(list.Items.Count>0)list.Items[0].Selected=true;body.Controls.Add(UiDesign.Section("Acesso por conta"));body.Controls.Add(list);var edit=new FluentButton{Text="Editar conta selecionada",AutoSize=true};edit.Click+=(_,_)=>{if(list.SelectedItems.Count==1&&list.SelectedItems[0].Tag is Account a){f.Close();DevicePermissionsDialogFor(a);}};body.Controls.Add(edit);foreach(var item in new[]{("Privacidade do microfone no Windows","ms-settings:privacy-microphone"),("Privacidade da câmera no Windows","ms-settings:privacy-webcam")}){var b=new FluentButton{Text=item.Item1,AutoSize=true};b.Click+=(_,_)=>OpenWindowsPrivacy(item.Item2);body.Controls.Add(b);}StyleDialog(f);f.ShowDialog(this);}
 void PerformanceCenter(){if(locked)return;using var f=Dialog2("Central de desempenho",650,570,out var body);var summary=new Label{AutoSize=true,Font=UiDesign.TitleFont};var app=new Label{AutoSize=true};var web=new Label{AutoSize=true};var cpu=new Label{AutoSize=true};var pressure=new Label{AutoSize=true};var bar=new ProgressBar{Width=485,Height=18,Maximum=100};var accountsInfo=new Label{AutoSize=true,MaximumSize=new Size(490,0)};var note=new Label{AutoSize=true,MaximumSize=new Size(490,0),Text="RAM residente: soma de working sets, com possível duplicação de páginas compartilhadas. Memória privada: memória comprometida, não necessariamente residente. CPU: somente aplicativo."};body.Controls.Add(UiDesign.Section("Consumo de recursos"));body.Controls.AddRange(new Control[]{summary,app,web,cpu});body.Controls.Add(UiDesign.Section("Memória do Windows"));body.Controls.AddRange(new Control[]{pressure,bar});body.Controls.Add(UiDesign.Section("Contas e distribuição"));body.Controls.Add(accountsInfo);note.Tag="ui-muted";body.Controls.Add(note);using var p=Process.GetCurrentProcess();var prevCpu=p.TotalProcessorTime;var prevTime=Stopwatch.GetTimestamp();void Sample(){try{ReadMemoryPressure();UpdatePressureBand();var w=WebMemory();p.Refresh();var now=Stopwatch.GetTimestamp();var current=p.TotalProcessorTime;var elapsed=Stopwatch.GetElapsedTime(prevTime,now).TotalMilliseconds;summary.Text=$"{L10n.T("RAM estimada:")} {(p.WorkingSet64+w.Bytes)/1048576} MB";app.Text=$"ZapDuo: {p.WorkingSet64/1048576} MB · {L10n.T("Memória privada:")} {p.PrivateMemorySize64/1048576} MB";web.Text=$"WebView2: {w.Bytes/1048576} MB · {L10n.T("Memória privada:")} {w.PrivateBytes/1048576} MB · {w.Count} {L10n.T("processos")}"+(w.Partial?L10n.T(" (parcial)"):"");cpu.Text=elapsed>=500?$"{L10n.T("CPU do aplicativo:")} {Math.Clamp((current-prevCpu).TotalMilliseconds/elapsed/Environment.ProcessorCount*100,0,100):F1}%":L10n.T("CPU do aplicativo: calculando…");prevCpu=current;prevTime=now;pressure.Text=$"{RamCapacityText()}\n{L10n.T("RAM Windows:")} {memoryLoad}% · {L10n.T("Economia:")} {L10n.T(new[]{"Normal","Leve","Alta","Crítica"}[pressureBand])}";bar.Value=Math.Clamp(memoryLoad,0,100);accountsInfo.Text=$"{L10n.T("Contas carregadas:")} {views.Count}/{config.Accounts.Count}\n{L10n.T("Modo:")} {L10n.T(config.PerformanceMode)} → {L10n.T(EffectiveMemoryMode)}\n{L10n.T("Prioridade:")} {config.Accounts.FirstOrDefault(a=>a.Id==priorityId)?.Name??"—"}\n{L10n.T("Recuperações pendentes:")} {recoveryDue.Count}\n{L10n.T("Monitor de memória:")} {L10n.T(memoryGrowth?"crescimento sustentado (investigar)":config.MemoryMonitor?"ativo":"desativado")}\n{L10n.T("Economia de bateria:")} {L10n.T(BatterySaving?"ativa":"inativa")}\n{L10n.T("Distribuição:")} {L10n.T(IsPortable?"Portátil":"Instalada")}";}catch(Exception ex){Log("Central: "+ex.GetType().Name);}}using var sampler=new System.Windows.Forms.Timer{Interval=5000};sampler.Tick+=(_,_)=>Sample();Sample();sampler.Start();StyleDialog(f);f.ShowDialog(this);sampler.Stop();}
 [DllImport("user32.dll",SetLastError=true)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool RegisterHotKey(IntPtr hWnd,int id,uint modifiers,uint key);
 [DllImport("user32.dll",SetLastError=true)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool UnregisterHotKey(IntPtr hWnd,int id);
 void UnregisterShortcuts(){if(IsHandleCreated)foreach(var id in registeredHotkeys)UnregisterHotKey(Handle,id);registeredHotkeys.Clear();}
 void RegisterShortcuts(bool report){UnregisterShortcuts();if(!config.GlobalHotkeys||!IsHandleCreated)return;var failures=new List<string>();var keys=new[]{config.HotkeyShow,config.HotkeySwitch,config.HotkeySplit};for(int i=0;i<keys.Length;i++){if(keys[i]<(int)Keys.F1||keys[i]>(int)Keys.F11)continue;int id=0x5A20+i;if(RegisterHotKey(Handle,id,0x4003,(uint)keys[i]))registeredHotkeys.Add(id);else failures.Add("Ctrl+Alt+"+(Keys)keys[i]);}if(failures.Count>0){Log("Atalhos ocupados: "+string.Join(", ",failures));if(report)LocalMessage.Show(this,"Atalhos indisponíveis: "+string.Join(", ",failures));}}
 // Called by the single MainWindow.WndProc in Improvements.cs.
 bool HandleGlobalHotkey(ref Message m){
  if(m.Msg!=0x0312||registeredHotkeys==null||!registeredHotkeys.Contains(m.WParam.ToInt32()))return false;
  if(!version2Started||quitting||Application.OpenForms.Count>1)return true;
  int id=m.WParam.ToInt32()-0x5A20;
  if(id==0){if(Visible&&!locked&&WindowState!=FormWindowState.Minimized)HideToTray();else Restore();}
  else if(!locked){
   if(!Visible||WindowState==FormWindowState.Minimized)Restore();
   if(!locked){
    if(id==1&&config.Accounts.Count>0){int next=(active==null?0:config.Accounts.IndexOf(active)+1)%config.Accounts.Count;SelectAccount(config.Accounts[next]);}
    else if(id==2)ToggleSplit();
   }
  }
  return true;
 }
 void HotkeySettings(){if(locked)return;using var f=Dialog2("Atalhos globais",490,440,out var body);var enabled=new CheckBox{Text="Ativar atalhos (Ctrl + Alt + tecla)",Checked=config.GlobalHotkeys,AutoSize=true};body.Controls.Add(enabled);var opts=Enumerable.Range(1,11).Select(i=>"F"+i).Prepend("Desativado").ToArray();int Index(int k)=>k>=(int)Keys.F1&&k<=(int)Keys.F11?k-(int)Keys.F1+1:0;int Key(ComboBox c)=>c.SelectedIndex==0?0:(int)Keys.F1+c.SelectedIndex-1;var show=Choice(body,"Abrir / ocultar",opts,Index(config.HotkeyShow));var next=Choice(body,"Alternar conta",opts,Index(config.HotkeySwitch));var splitKey=Choice(body,"Alternar divisão",opts,Index(config.HotkeySplit));if(!Accept2(f))return;var assigned=new[]{Key(show),Key(next),Key(splitKey)}.Where(k=>k!=0).ToArray();if(assigned.Distinct().Count()!=assigned.Length){LocalMessage.Show(this,"Escolha teclas diferentes para cada ação.");return;}config.GlobalHotkeys=enabled.Checked;config.HotkeyShow=Key(show);config.HotkeySwitch=Key(next);config.HotkeySplit=Key(splitKey);Save();RegisterShortcuts(true);}
}
