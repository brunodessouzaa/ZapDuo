// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using Microsoft.Web.WebView2.WinForms;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace ZapDuo;
partial class MainWindow {
 sealed class PrivacyRegistration { public PrivacyRegistration(){} public string? Id; }
 readonly ConditionalWeakTable<WebView2, PrivacyRegistration> privacyRegistrations = new();
 string PrivacyCss(){
  if(!config.VisualPrivacy&&!presentation)return "";
  var rules=new List<string>();
  var maskedSelectors=new List<string>();
  void Mask(string selector,int radius){
   rules.Add(selector+" { filter: blur("+(radius*Math.Clamp(config.BlurStrength,1,3)/2)+"px) !important; transition: none !important; }");
   maskedSelectors.AddRange(selector.Split(',').Select(x=>x.Trim()));
  }
  if(presentation||config.BlurAvatars)Mask("#pane-side [data-testid*='avatar'], #pane-side [data-icon='default-user'], #pane-side [data-icon='default-group'], #pane-side img, #main header img, #main header [data-testid*='avatar'], #main header [data-icon='default-user'], #main header [data-icon='default-group']", 10);
  if(presentation||config.BlurNames)Mask("#pane-side span[title], #main header span[title], #main header [data-testid='conversation-info-header-chat-title']", 9);
  if(presentation||config.BlurPreviews)Mask("#pane-side [data-testid='last-msg-status'] + span, #pane-side [data-testid*='last-msg'], #pane-side [role='row'] span[dir='ltr']:not([title]), #pane-side [role='row'] span[dir='auto']:not([title])", 8);
  if(presentation||config.BlurMessages)Mask("#main .message-in .selectable-text, #main .message-out .selectable-text, #main [data-pre-plain-text], #main [data-testid='msg-text'], #main .message-in [data-testid*='quoted'], #main .message-out [data-testid*='quoted']", 9);
  if(presentation||config.BlurMedia)Mask("#main .message-in img, #main .message-out img, #main .message-in video, #main .message-out video, #main [data-testid*='media-viewer'] img, #main [data-testid*='media-viewer'] video, [data-testid='media-viewer'] img, [data-testid='media-viewer'] video", 18);
  // Hover is automatic for every selected privacy category. One final rule
  // outranks the masking rules even when their selectors overlap. No JS polling.
  // Presentation deliberately never reveals content on hover.
  if(!presentation&&maskedSelectors.Count>0)
   rules.Add(":is("+string.Join(", ",maskedSelectors.Distinct())+"):hover { filter: none !important; }");
  return string.Join("\n",rules);
 }
 string PrivacyScript()=>"(()=>{if(location.origin!=='https://web.whatsapp.com')return;const css="+JsonSerializer.Serialize(PrivacyCss())+";const apply=()=>{let s=document.getElementById('zapduo-privacy');if(!css){if(s)s.remove();return;}if(!s){s=document.createElement('style');s.id='zapduo-privacy';(document.head||document.documentElement).appendChild(s);}s.textContent=css;};if(document.documentElement)apply();else document.addEventListener('DOMContentLoaded',apply,{once:true});})()";
 async Task RegisterPrivacy(WebView2 v){
  var core=v.CoreWebView2;if(core==null||v.IsDisposed)return;
  var state=privacyRegistrations.GetOrCreateValue(v);
  // Register before navigation so existing preferences apply as early as possible.
  var id=await core.AddScriptToExecuteOnDocumentCreatedAsync(PrivacyScript());
  if(v.IsDisposed)return;
  if(state.Id!=null)core.RemoveScriptToExecuteOnDocumentCreated(state.Id);
  state.Id=id;
  if(Official(v.Source?.AbsoluteUri))await core.ExecuteScriptAsync(PrivacyScript());
 }
 async Task ApplyPrivacy(WebView2 v){try{if(!v.IsDisposed&&v.CoreWebView2!=null&&Official(v.Source?.AbsoluteUri))await v.CoreWebView2.ExecuteScriptAsync(PrivacyScript());}catch(Exception ex){Log("Privacidade visual: "+ex.GetType().Name);}}
 async void VisualPrivacyDialog(){
  if(locked)return;
  using var f=new Form{Text="Privacidade visual",ClientSize=new Size(560,580),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,AutoScaleDimensions=new SizeF(96,96),AutoScaleMode=AutoScaleMode.Dpi};
  var body=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(8)};
  var heading=new Label{Text="Proteja suas conversas de olhares curiosos",AutoSize=true,MaximumSize=new Size(420,0),Font=UiDesign.SectionFont,Margin=new Padding(0,0,0,10)};
  body.Controls.Add(heading);
  CheckBox AddOption(string text,bool value){var c=new CheckBox{Text=text,Checked=value,AutoSize=true,Margin=new Padding(0,6,0,6)};body.Controls.Add(c);return c;}
  var enabled=AddOption("Ativar privacidade visual",config.VisualPrivacy);
  var avatars=AddOption("Borrar fotos dos contatos e grupos",config.BlurAvatars);
  var names=AddOption("Borrar nomes dos contatos e grupos",config.BlurNames);
  var previews=AddOption("Borrar prévias na lista de conversas",config.BlurPreviews);
  var messages=AddOption("Borrar textos das mensagens",config.BlurMessages);
  var media=AddOption("Borrar imagens, figurinhas e vídeos",config.BlurMedia);
  body.Controls.Add(new Label{Text="Passe o mouse sobre um conteúdo desfocado para revelá-lo. Ao retirar o mouse, o desfoque volta automaticamente.",AutoSize=true,MaximumSize=new Size(480,0),Margin=new Padding(0,8,0,8)});
  var strength=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=200};strength.Items.AddRange(new object[]{"Desfoque leve","Desfoque médio","Desfoque forte"});strength.SelectedIndex=Math.Clamp(config.BlurStrength-1,0,2);body.Controls.Add(strength);
  body.Controls.Add(new Label{Text="Aplica-se a todas as contas. No modo apresentação, a revelação pelo mouse fica desativada. O desfoque é visual, não impede cópia ou captura e pode falhar se o WhatsApp Web mudar sua interface.",AutoSize=true,MaximumSize=new Size(420,0),Margin=new Padding(0,12,0,0)});
  var footer=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=56,FlowDirection=FlowDirection.RightToLeft};
  var save=new FluentButton{Text="Salvar",DialogResult=DialogResult.OK,AutoSize=true};var cancel=new FluentButton{Text="Cancelar",DialogResult=DialogResult.Cancel,AutoSize=true};footer.Controls.AddRange(new Control[]{save,cancel});f.Controls.Add(body);f.Controls.Add(footer);f.AcceptButton=save;f.CancelButton=cancel;StyleDialog(f);
  if(f.ShowDialog(this)!=DialogResult.OK)return;
  config.VisualPrivacy=enabled.Checked;config.BlurAvatars=avatars.Checked;config.BlurNames=names.Checked;config.BlurPreviews=previews.Checked;config.BlurMessages=messages.Checked;config.BlurMedia=media.Checked;config.BlurStrength=strength.SelectedIndex+1;Save();
  foreach(var v in views.Values.ToArray())try{await RegisterPrivacy(v);}catch(Exception ex){Log("Privacidade visual: "+ex.GetType().Name);await ApplyPrivacy(v);}
 }
}
