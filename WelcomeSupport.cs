// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
namespace ZapDuo;
partial class MainWindow {
 const string SupportPixKey="f326b467-956e-4290-a409-13c23a222de3";
 bool welcomeShowing;
 void ShowWelcomeSupport(){
  if(welcomeShowing||config.WelcomeSupportShown||locked||!Visible||WindowState==FormWindowState.Minimized)return;
  var pending=Path.Combine(root,"welcome-pending.flag");
  if(!File.Exists(pending))return;
  welcomeShowing=true;
  try{
   using var f=new Form{Text="Apoie o projeto — ZapDuo",ClientSize=new Size(520,430),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,AutoScaleDimensions=new SizeF(96,96),AutoScaleMode=AutoScaleMode.Dpi,Font=new Font("Segoe UI",10)};
   using var headingFont=new Font("Segoe UI",17,FontStyle.Bold);
   using var keyLabelFont=new Font("Segoe UI",10,FontStyle.Bold);
   var body=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=7,Padding=new Padding(12,4,12,0),AutoScroll=true};
   body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
   for(int i=0;i<7;i++)body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
   var brandImage=new PictureBox{Image=config.Dark?darkBrand:lightBrand,SizeMode=PictureBoxSizeMode.Zoom,Size=new Size(56,56),Anchor=AnchorStyles.None,Margin=new Padding(0,0,0,5)};
   Label LabelFor(string text,Font font)=>new(){Text=text,Font=font,AutoSize=true,MaximumSize=new Size(450,0),Anchor=AnchorStyles.None,TextAlign=ContentAlignment.MiddleCenter,Margin=new Padding(0,3,0,6)};
   body.Controls.Add(brandImage,0,0);
   body.Controls.Add(LabelFor("Apoie o projeto",headingFont),0,1);
   body.Controls.Add(LabelFor("O ZapDuo é gratuito e independente. Se ele facilitar sua rotina, ajude a manter o projeto com uma contribuição de qualquer valor via Pix.",f.Font),0,2);
   body.Controls.Add(LabelFor("Chave Pix (aleatória) — Bruno de Souza",keyLabelFont),0,3);
   var key=new TextBox{Text=SupportPixKey,ReadOnly=true,Dock=DockStyle.Fill,Margin=new Padding(4,3,4,5),AccessibleName="Chave Pix"};
   key.Click+=(_,_)=>key.SelectAll();
   body.Controls.Add(key,0,4);
   var copy=new FluentButton{Text="Copiar chave Pix",Height=42,Dock=DockStyle.Top,AccessibleName="Copiar chave Pix para a área de transferência"};
   body.Controls.Add(copy,0,5);
   var feedback=LabelFor("Confira o destinatário no aplicativo do seu banco.",f.Font);body.Controls.Add(feedback,0,6);
   copy.Click+=(_,_)=>{try{Clipboard.SetText(SupportPixKey);copy.Text=L10n.T("Chave Pix copiada!");feedback.Text=L10n.T("Abra o aplicativo do seu banco e cole a chave no Pix.");}catch(System.Runtime.InteropServices.ExternalException){key.Focus();key.SelectAll();feedback.Text=L10n.T("Não foi possível copiar. Pressione Ctrl+C para copiar a chave selecionada.");}};
   var footer=new TableLayoutPanel{Dock=DockStyle.Bottom,Height=78,ColumnCount=1,RowCount=2,Padding=new Padding(4,3,4,0)};
   footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
   footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));footer.RowStyles.Add(new RowStyle(SizeType.Percent,100));
   footer.Controls.Add(LabelFor("A contribuição é opcional. Esta mensagem aparece apenas uma vez.",f.Font),0,0);
   var close=new FluentButton{Text="Fechar e não mostrar novamente",DialogResult=DialogResult.Cancel,Dock=DockStyle.Fill,AccessibleName="Fechar sem contribuir e não mostrar novamente"};
   footer.Controls.Add(close,0,1);
   f.Controls.Add(body);f.Controls.Add(footer);f.CancelButton=close;f.AcceptButton=close;
   StyleDialog(f);var palette=new UiPalette(config.Dark);copy.BackColor=palette.Accent;copy.ForeColor=palette.AccentText;f.ActiveControl=close;
   // Mark only after the invitation is actually displayed; X, Esc and the close button all dismiss it.
   f.Shown+=(_,_)=>{config.WelcomeSupportShown=true;Save();try{File.Delete(pending);}catch(Exception ex){Log("Boas-vindas: "+ex.GetType().Name);}};
   f.ShowDialog(this);
  }catch(Exception ex){Log("Boas-vindas: "+ex.GetType().Name);}
  finally{welcomeShowing=false;}
 }
}
