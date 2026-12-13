// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Security.Cryptography;
using Microsoft.Web.WebView2.WinForms;
namespace ZapDuo;
partial class MainWindow {
 readonly Dictionary<string,DateTime> lastUsed=new();
 readonly List<(DateTime Time,string Account,int Count)> alertsHistory=new();
 bool locked;
 void RecordAlert(Account a,int count){alertsHistory.Insert(0,(DateTime.Now,a.Name,count));if(alertsHistory.Count>100)alertsHistory.RemoveAt(100);}
 void NotificationCenter(){using var f=new Form{Text="Central de alertas",Width=620,Height=420,StartPosition=FormStartPosition.CenterParent,Icon=appIcon};var list=new ListBox{Dock=DockStyle.Fill};foreach(var item in alertsHistory)list.Items.Add($"{item.Time:HH:mm:ss} — {item.Account}: {item.Count} {L10n.T("conversas não lidas")}");var clear=new FluentButton{Text="Limpar histórico",Dock=DockStyle.Bottom,Height=38};clear.Click+=(_,_)=>{alertsHistory.Clear();list.Items.Clear();};f.Controls.Add(list);f.Controls.Add(clear);UiDesign.AddHeader(f,"Central de alertas","Histórico de conversas não lidas das contas carregadas.");StyleDialog(f);f.ShowDialog(this);}
 void AutoSuspend(){
  if(EffectiveMemoryMode=="Alto desempenho"&&pressureBand<2)return;
  int limit=config.SuspendMinutes>0?config.SuspendMinutes:EffectiveMemoryMode=="Ultraleve"?10:0;
  if(config.AdaptiveMemory&&pressureBand==3)limit=limit>0?Math.Min(limit,5):5;
  else if(config.AdaptiveMemory&&pressureBand==2&&limit>0)limit=Math.Min(limit,10);
  if(limit<=0||initializing.Count>0)return;
  var now=DateTime.UtcNow;
  foreach(var a in config.Accounts.OrderBy(x=>lastUsed.GetValueOrDefault(x.Id,now)).ToArray()){
   if(!views.ContainsKey(a.Id)||!CanAutoUnload(a))continue;
   if(!lastUsed.TryGetValue(a.Id,out var time)){lastUsed[a.Id]=now;continue;}
   if(now-time<TimeSpan.FromMinutes(limit))continue;
   ReleaseAccountView(a.Id);RefreshButtons();UpdateCounts();break;
  }
 }
 string AvatarPath(Account a)=>Path.Combine(root,"Avatars",a.Id+".png");
 void SetAvatar(Account a){using var dlg=new OpenFileDialog{Filter=L10n.T("Imagens|*.png;*.jpg;*.jpeg;*.bmp")};if(dlg.ShowDialog(this)!=DialogResult.OK)return;try{using var img=Image.FromFile(dlg.FileName);using var resized=CropAvatar(img);Directory.CreateDirectory(Path.GetDirectoryName(AvatarPath(a))!);resized.Save(AvatarPath(a),System.Drawing.Imaging.ImageFormat.Png);a.Avatar="local";Save();Rebuild();}catch(Exception ex){LocalMessage.Show(ex.Message);}}
 void OpenNumber(){var n=Ask("Número com DDI e DDD (somente números)","55");if(n==null)return;n=n.Trim();if(n.Length<8||n.Length>15||n.Any(c=>c<'0'||c>'9')){LocalMessage.Show("Informe um número internacional válido.");return;}Current()?.CoreWebView2.Navigate(Home+"send?phone="+n);}
 string? AskPin(string title){using var f=new Form{Text=title,Width=380,Height=180,StartPosition=FormStartPosition.CenterScreen,ControlBox=false};var t=new TextBox{Dock=DockStyle.Top,UseSystemPasswordChar=true,MaxLength=32};var p=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=45};var ok=new FluentButton{Text="OK",DialogResult=DialogResult.OK};var cancel=new FluentButton{Text="Cancelar",DialogResult=DialogResult.Cancel};p.Controls.AddRange(new Control[]{ok,cancel});f.Controls.Add(t);f.Controls.Add(p);f.AcceptButton=ok;f.CancelButton=cancel;StyleDialog(f);return f.ShowDialog()==DialogResult.OK?t.Text:null;}
 static byte[] HashPin(string pin,byte[] salt)=>Rfc2898DeriveBytes.Pbkdf2(pin,salt,200000,HashAlgorithmName.SHA256,32);
 bool UnlockPrompt(){if(config.PinHash.Length==0)return true;if(DateTime.UtcNow<nextPinAttempt){LocalMessage.Show("Aguarde antes de tentar novamente.");return false;}var pin=AskPin("Desbloquear ZapDuo");if(pin==null)return false;try{if(CryptographicOperations.FixedTimeEquals(HashPin(pin,Convert.FromBase64String(config.PinSalt)),Convert.FromBase64String(config.PinHash))){pinFailures=0;nextPinAttempt=DateTime.MinValue;return true;}}catch{}pinFailures++;nextPinAttempt=DateTime.UtcNow.AddSeconds(pinFailures>=5?60:Math.Min(15,pinFailures*2));LocalMessage.Show("PIN incorreto. Aguarde antes de tentar novamente.");return false;}
 void ConfigurePin(){if(!UnlockPrompt())return;var pin=AskPin("Novo PIN (vazio remove a proteção)");if(pin==null)return;if(pin.Length==0){config.PinHash=config.PinSalt="";Save();return;}if(pin.Length<6||pin.Any(c=>c<'0'||c>'9')){LocalMessage.Show("Use ao menos seis dígitos.");return;}if(AskPin("Confirme o PIN")!=pin){LocalMessage.Show("PINs diferentes.");return;}var salt=RandomNumberGenerator.GetBytes(16);config.PinSalt=Convert.ToBase64String(salt);config.PinHash=Convert.ToBase64String(HashPin(pin,salt));Save();}
 void LockApp(){if(config.PinHash.Length==0){LocalMessage.Show("Configure um PIN em Configurações > Privacidade.");return;}locked=true;UpdateOverlay(0);UpdateTrayIcon(0);HideToTray();tray.Text=L10n.T("ZapDuo — bloqueado");}
}
