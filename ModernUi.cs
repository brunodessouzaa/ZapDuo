// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
namespace ZapDuo;
sealed class ModernMenuRenderer : ToolStripProfessionalRenderer {
 readonly UiPalette palette;
 public ModernMenuRenderer(bool dark):base(){RoundedEdges=false;palette=new UiPalette(dark);}
 protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e){using var b=new SolidBrush(e.ToolStrip is MenuStrip?palette.Background:palette.Surface);e.Graphics.FillRectangle(b,e.AffectedBounds);}
 protected override void OnRenderImageMargin(ToolStripRenderEventArgs e){}
 protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e){if(e.ToolStrip is ToolStripDropDown){using var p=new Pen(palette.Border);e.Graphics.DrawRectangle(p,0,0,e.ToolStrip.Width-1,e.ToolStrip.Height-1);}}
 protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e){
  if(!e.Item.Selected&&!e.Item.Pressed)return;
  int scale=Math.Max(1,e.ToolStrip.DeviceDpi/96);var r=new Rectangle(3*scale,2*scale,e.Item.Width-6*scale,e.Item.Height-4*scale);if(r.Width<12||r.Height<12)return;
  using var brush=new SolidBrush(palette.Selected);var state=e.Graphics.Save();
  if(SystemInformation.HighContrast)e.Graphics.FillRectangle(brush,r);else{using var path=new GraphicsPath();int d=Math.Min(10*scale,Math.Min(r.Width,r.Height));path.AddArc(r.Left,r.Top,d,d,180,90);path.AddArc(r.Right-d,r.Top,d,d,270,90);path.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);path.AddArc(r.Left,r.Bottom-d,d,d,90,90);path.CloseFigure();e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.FillPath(brush,path);}e.Graphics.Restore(state);
 }
 protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e){e.TextColor=!e.Item.Enabled?palette.Muted:e.Item.Selected||e.Item.Pressed?palette.SelectedText:e.Item.Text==L10n.T("Remover conta")&&!SystemInformation.HighContrast?(palette.Background.GetBrightness()<.5f?Color.FromArgb(255,162,162):Color.FromArgb(164,42,42)):palette.Foreground;base.OnRenderItemText(e);}
 protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e){e.ArrowColor=e.Item.Selected?palette.SelectedText:palette.Foreground;base.OnRenderArrow(e);}
 protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e){using var p=new Pen(palette.Border);e.Graphics.DrawLine(p,12,e.Item.Height/2,Math.Max(12,e.Item.Width-12),e.Item.Height/2);}
}
partial class MainWindow {
 ModernMenuRenderer? menuRenderer;
 bool menuRendererDark,menuRendererContrast;
 void StyleMenu(ToolStrip menu){
  bool contrast=SystemInformation.HighContrast;
  if(menuRenderer==null||menuRendererDark!=config.Dark||menuRendererContrast!=contrast){menuRenderer=new ModernMenuRenderer(config.Dark);menuRendererDark=config.Dark;menuRendererContrast=contrast;}
  var palette=new UiPalette(config.Dark);menu.Renderer=menuRenderer;menu.Font=UiDesign.BodyFont;menu.BackColor=menu is MenuStrip?palette.Background:palette.Surface;menu.ForeColor=palette.Foreground;
  if(menu is ToolStripDropDownMenu drop){drop.ShowImageMargin=false;drop.ShowCheckMargin=false;drop.Padding=new Padding(6);}
  foreach(ToolStripItem item in menu.Items){if(item.Tag as string!="user-data")item.Text=L10n.T(item.Text);item.BackColor=menu.BackColor;item.ForeColor=palette.Foreground;if(item is ToolStripMenuItem mi){mi.Padding=menu is MenuStrip?new Padding(11,4,11,4):new Padding(12,8,24,8);if(mi.HasDropDownItems)StyleMenu(mi.DropDown);}}
 }
 string DisplayAvatarPath(Account a)=>a.Avatar=="initials"?"":AvatarPath(a);
 static Bitmap CropAvatar(Image img){var result=new Bitmap(128,128,PixelFormat.Format32bppArgb);using var g=Graphics.FromImage(result);g.InterpolationMode=InterpolationMode.HighQualityBicubic;int d=Math.Min(img.Width,img.Height);g.DrawImage(img,new Rectangle(0,0,128,128),new Rectangle((img.Width-d)/2,(img.Height-d)/2,d,d),GraphicsUnit.Pixel);return result;}
 void ClearAvatar(Account a){a.Avatar="initials";Save();Rebuild();}
}
