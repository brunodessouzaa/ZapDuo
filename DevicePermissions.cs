// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Diagnostics;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
namespace ZapDuo;
partial class MainWindow {
 const string DeviceOrigin="https://web.whatsapp.com";
 static readonly CoreWebView2PermissionKind[] DeviceKinds={CoreWebView2PermissionKind.Microphone,CoreWebView2PermissionKind.Camera};
 bool devicePromptOpen;
 int DeviceChoice(Account a,CoreWebView2PermissionKind kind){int choice=kind==CoreWebView2PermissionKind.Camera?a.CameraPermission:a.MicrophonePermission;return choice==-1?(config.AllowCallDevices?1:0):choice;}
 void SetDeviceChoice(Account a,CoreWebView2PermissionKind kind,int choice){if(kind==CoreWebView2PermissionKind.Camera)a.CameraPermission=choice;else a.MicrophonePermission=choice;}
 // 0 = perguntar, 1 = permitir, 2 = bloquear. -1 migra a preferência global antiga.
 async Task ResetBrowserDevicePermissions(CoreWebView2 core){foreach(var kind in DeviceKinds)await core.Profile.SetPermissionStateAsync(kind,DeviceOrigin,CoreWebView2PermissionState.Default);}
 bool CanPromptDevice(Account a,WebView2 v)=>!locked&&!IsDisposed&&!Disposing&&Visible&&WindowState!=FormWindowState.Minimized&&!v.IsDisposed&&v.Visible&&(a==active||split&&!focusMode&&a==second);
 void HandleDevicePermission(Account a,WebView2 v,CoreWebView2PermissionRequestedEventArgs e){
  e.State=CoreWebView2PermissionState.Deny;
  if(!Official(e.Uri))return;
  if(e.PermissionKind==CoreWebView2PermissionKind.Notifications){e.State=CoreWebView2PermissionState.Allow;return;}
  if(!DeviceKinds.Contains(e.PermissionKind))return;
  // Keep the app's per-account policy authoritative, not a cached browser grant.
  e.SavesInProfile=false;
  if(locked||IsDisposed||Disposing)return;
  int choice=DeviceChoice(a,e.PermissionKind);
  if(choice==1){e.State=CoreWebView2PermissionState.Allow;captureGranted.Add(a.Id);SignalActivity(a,true);return;}
  if(choice==2||!CanPromptDevice(a,v)||devicePromptOpen)return;
  var deferral=e.GetDeferral();devicePromptOpen=true;
  try{BeginInvoke(new Action(()=>{try{
   if(!CanPromptDevice(a,v))return;
   string device=e.PermissionKind==CoreWebView2PermissionKind.Camera?"câmera":"microfone";
   var answer=LocalMessage.Show(this,L10n.F("A conta {0} solicita acesso ao {1}.\n\nPermitir ao WhatsApp Web?\n\nSim: permitir nesta conta.\nNão: bloquear nesta conta.\nCancelar: decidir depois.",a.Name,L10n.T(device)),"Permissão de dispositivo — ZapDuo",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question,MessageBoxDefaultButton.Button3);
   if(locked||v.IsDisposed||IsDisposed)return;
   if(answer==DialogResult.Yes||answer==DialogResult.No){SetDeviceChoice(a,e.PermissionKind,answer==DialogResult.Yes?1:2);Save();}
   if(answer==DialogResult.Yes){e.State=CoreWebView2PermissionState.Allow;captureGranted.Add(a.Id);SignalActivity(a,true);}
  }catch(Exception ex){Log("Permissão de dispositivo: "+ex.GetType().Name);}finally{devicePromptOpen=false;deferral.Complete();}}));}catch{devicePromptOpen=false;deferral.Complete();}
 }
 void DevicePermissionsDialog(){if(active!=null)DevicePermissionsDialogFor(active);}
 void OpenWindowsPrivacy(string uri){try{Process.Start(new ProcessStartInfo(uri){UseShellExecute=true});}catch{LocalMessage.Show(this,"Abra Configurações do Windows > Privacidade > Câmera ou Microfone.");}}
 async void DevicePermissionsDialogFor(Account a){
  if(locked)return;
  using var f=new Form{Text="Câmera e microfone — "+a.Name,ClientSize=new Size(520,460),StartPosition=FormStartPosition.CenterParent,MinimizeBox=false,MaximizeBox=false,AutoScaleDimensions=new SizeF(96,96),AutoScaleMode=AutoScaleMode.Dpi,Icon=appIcon};
  var body=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(18)};
  var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,FlowDirection=FlowDirection.RightToLeft,Padding=new Padding(5)};
  f.Controls.Add(body);f.Controls.Add(footer);
  body.Controls.Add(new Label{Text="Permissões exclusivas do WhatsApp Web",AutoSize=true,Font=UiDesign.SectionFont});
  body.Controls.Add(new Label{Text="Escolha o acesso para esta conta. Não é necessário clicar no cadeado do navegador.",AutoSize=true,MaximumSize=new Size(410,0)});
  ComboBox AddChoice(string title,CoreWebView2PermissionKind kind){body.Controls.Add(new Label{Text=title,AutoSize=true,Margin=new Padding(3,12,3,3)});var c=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=390};c.Items.AddRange(new object[]{"Perguntar ao usar","Permitir","Bloquear acesso"});c.SelectedIndex=Math.Clamp(DeviceChoice(a,kind),0,2);body.Controls.Add(c);return c;}
  var mic=AddChoice("Microfone — áudios e chamadas",DeviceKinds[0]);var cam=AddChoice("Câmera — imagens e vídeo",DeviceKinds[1]);
  void AddButton(string text,Action action){var b=new FluentButton{Text=text,AutoSize=true,MinimumSize=new Size(0,32)};b.Click+=(_,_)=>action();body.Controls.Add(b);}
  AddButton("Redefinir permissões (perguntar novamente)",()=>{mic.SelectedIndex=0;cam.SelectedIndex=0;});
  AddButton("Permissões do microfone no Windows",()=>OpenWindowsPrivacy("ms-settings:privacy-microphone"));
  AddButton("Permissões da câmera no Windows",()=>OpenWindowsPrivacy("ms-settings:privacy-webcam"));
  var save=new FluentButton{Text="Salvar e aplicar",AutoSize=true,DialogResult=DialogResult.OK,MinimumSize=new Size(120,34)};var cancel=new FluentButton{Text="Cancelar",AutoSize=true,DialogResult=DialogResult.Cancel,MinimumSize=new Size(90,34)};footer.Controls.AddRange(new Control[]{save,cancel});f.AcceptButton=save;f.CancelButton=cancel;StyleDialog(f);
  if(f.ShowDialog(this)!=DialogResult.OK||locked)return;
  if(views.TryGetValue(a.Id,out var v)&&!v.IsDisposed&&v.CoreWebView2!=null){if(LocalMessage.Show(this,"Para aplicar as permissões, a conta será recarregada. Gravações ou chamadas em andamento podem ser interrompidas. Continuar?","Aplicar permissões",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;}
  SetDeviceChoice(a,DeviceKinds[0],mic.SelectedIndex);SetDeviceChoice(a,DeviceKinds[1],cam.SelectedIndex);Save();
  try{if(views.TryGetValue(a.Id,out var loaded)&&!loaded.IsDisposed&&loaded.CoreWebView2!=null){await ResetBrowserDevicePermissions(loaded.CoreWebView2);if(!loaded.IsDisposed)loaded.CoreWebView2.Reload();}LocalMessage.Show(this,"Permissões atualizadas. Tente gravar um áudio novamente. Se o Windows bloquear o dispositivo, use os atalhos de privacidade do Windows.","ZapDuo",MessageBoxButtons.OK,MessageBoxIcon.Information);}catch(Exception ex){Log("Aplicar permissões: "+ex.GetType().Name);LocalMessage.Show(this,"Preferências salvas. Feche completamente o ZapDuo e abra novamente para aplicar.");}
 }
}
