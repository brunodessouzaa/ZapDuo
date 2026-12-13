// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Drawing.Drawing2D;

namespace ZapDuo;

// Shared GDI resources are constant for the process. No images, browser or background timer.
internal static class UiDesign
{
    internal static readonly Font BodyFont = new("Segoe UI", 10F);
    internal static readonly Font TitleFont = new("Segoe UI", 19F, FontStyle.Bold);
    internal static readonly Font SectionFont = new("Segoe UI", 11F, FontStyle.Bold);
    internal static readonly Font SmallFont = new("Segoe UI", 9F);
    internal static Label Section(string text) => new() { Text = text, AutoSize = true,
        Font = SectionFont, Margin = new Padding(3, 18, 3, 5), Tag = "ui-section" };
    internal static void AddHeader(Form f, string title, string description)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 72, Padding = new Padding(4, 2, 4, 8) };
        var heading = new Label { Text = title, Font = SectionFont, Dock = DockStyle.Top, Height = 28, AutoEllipsis = true };
        var sub = new Label { Text = description, Font = SmallFont, Dock = DockStyle.Fill, Tag = "ui-muted" };
        header.Controls.Add(sub); header.Controls.Add(heading); f.Controls.Add(header); header.SendToBack();
    }
}

internal sealed class UiPalette
{
    internal readonly Color Background, Surface, Navigation, Foreground, Muted, Border, Hover, Accent, AccentText, Selected, SelectedText;
    internal UiPalette(bool dark)
    {
        if (SystemInformation.HighContrast)
        {
            Background = Surface = Navigation = SystemColors.Window; Foreground = Muted = SystemColors.WindowText;
            Border = SystemColors.WindowText; Hover = Selected = Accent = SystemColors.Highlight;
            AccentText = SelectedText = SystemColors.HighlightText; return;
        }
        Background = dark ? Color.FromArgb(32,36,40) : Color.FromArgb(245,247,248);
        Surface = dark ? Color.FromArgb(43,48,53) : Color.White;
        Navigation = dark ? Color.FromArgb(25,29,33) : Color.FromArgb(235,240,240);
        Foreground = dark ? Color.FromArgb(235,240,242) : Color.FromArgb(30,43,49);
        Muted = dark ? Color.FromArgb(176,188,194) : Color.FromArgb(82,99,107);
        Border = dark ? Color.FromArgb(63,73,80) : Color.FromArgb(211,221,222);
        Hover = dark ? Color.FromArgb(54,66,70) : Color.FromArgb(229,238,236);
        Accent = Color.FromArgb(0,112,91); AccentText = Color.White;
        Selected = dark ? Color.FromArgb(33,72,64) : Color.FromArgb(216,239,230);
        SelectedText = dark ? Color.FromArgb(177,239,218) : Color.FromArgb(0,91,73);
    }
}

// Settings uses ordinary WinForms controls. All choices stay alive only for the duration of the modal.
internal sealed class SettingsLayout
{
    internal readonly TableLayoutPanel Root;
    private readonly FlowLayoutPanel navigation;
    private readonly Panel content;
    private readonly Label title, subtitle;
    private readonly TextBox search;
    private readonly UiPalette palette;
    private readonly Dictionary<string, (FlowLayoutPanel Page, FluentButton Button)> pages = new();
    private readonly Dictionary<string,string> descriptions = new() {
        ["Aparência"]="Personalize o aplicativo e suas contas.", ["Notificações"]="Escolha quando e como receber alertas.",
        ["Desempenho"]="Controle a memória e a inicialização das contas.", ["Privacidade"]="Gerencie o bloqueio e a segurança local.",
        ["Geral"]="Configure a inicialização e outras preferências." };
    internal SettingsLayout(Form owner, bool dark)
    {
        palette = new UiPalette(dark);
        Root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty, Tag="ui-root" };
        Root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 174)); Root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        navigation = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            AutoScroll = true, Padding = new Padding(8,12,8,8), Margin = new Padding(0,0,12,0), Tag="ui-nav" };
        search=new TextBox { Width=145, PlaceholderText="Buscar configuração", Margin=new Padding(2,2,2,8), AccessibleName="Buscar configurações" };
        navigation.Controls.Add(search); search.TextChanged+=(_,_)=>SearchPages();
        navigation.Controls.Add(new Label { Text="PREFERÊNCIAS", AutoSize=true, Font=UiDesign.SmallFont, Tag="ui-muted", Margin=new Padding(7,4,3,12) });
        var main = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, Tag="ui-surface" };
        var header = new Panel { Dock = DockStyle.Top, Height = 78, Padding = new Padding(18,10,12,8), Tag="ui-surface" };
        title = new Label { Dock = DockStyle.Top, Height=36, Font=UiDesign.TitleFont, AutoEllipsis=true };
        subtitle = new Label { Dock=DockStyle.Fill, Font=UiDesign.SmallFont, Tag="ui-muted", AutoEllipsis=true };
        header.Controls.Add(subtitle); header.Controls.Add(title);
        content = new Panel { Dock=DockStyle.Fill, Tag="ui-surface" };
        main.Controls.Add(content); main.Controls.Add(header);
        Root.Controls.Add(navigation,0,0); Root.Controls.Add(main,1,0);
        owner.Shown += (_,_) => { foreach(var entry in pages.Values) FitPage(entry.Page); };
    }
    internal FlowLayoutPanel AddPage(string name)
    {
        var page = new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown, WrapContents=false,
            AutoScroll=true, Padding=new Padding(18,0,18,16), Visible=false, Tag="ui-surface" };
        var button = new FluentButton { Text=name, AccessibleName=name, TextAlign=ContentAlignment.MiddleLeft,
            Width=136, Height=40, Margin=new Padding(2,2,2,4), Tag="ui-nav-button" };
        button.Click += (_,_) => Select(name);
        pages.Add(name,(page,button)); navigation.Controls.Add(button); content.Controls.Add(page);
        page.SizeChanged += (_,_) => FitPage(page);
        return page;
    }
    private static void FitPage(FlowLayoutPanel page)
    {
        if(page.ClientSize.Width<200) return;
        int width = Math.Max(100,page.ClientSize.Width-page.Padding.Horizontal-SystemInformation.VerticalScrollBarWidth-12);
        foreach(Control c in page.Controls)
        {
            if(c is Label or CheckBox or RadioButton) { var size=new Size(width,0); if(c.MaximumSize!=size)c.MaximumSize=size; }
            if(c is ComboBox) c.Width=Math.Min(width,(int)(290*page.DeviceDpi/96f));
            if(c is FluentButton) c.MaximumSize=new Size(width,0);
        }
    }
    private void SearchPages()
    {
        var query=search.Text.Trim();
        var matches=pages.Where(entry=>query.Length==0||L10n.T(entry.Key).Contains(query,StringComparison.CurrentCultureIgnoreCase)||entry.Value.Page.Controls.Cast<Control>().Any(c=>c.Text.Contains(query,StringComparison.CurrentCultureIgnoreCase))).ToArray();
        foreach(var entry in pages)entry.Value.Button.Visible=matches.Any(m=>m.Key==entry.Key);
        if(query.Length==0)return;
        if(matches.Length==0){subtitle.Text=L10n.T("Nenhuma categoria encontrada. Tente outro termo.");return;}
        Select(matches[0].Key);
        var page=matches[0].Value.Page;
        var target=page.Controls.Cast<Control>().FirstOrDefault(c=>c.Text.Contains(query,StringComparison.CurrentCultureIgnoreCase));
        if(target!=null)page.ScrollControlIntoView(target);
    }
    internal void Select(string name)
    {
        if(!pages.ContainsKey(name)) name=pages.Keys.First();
        Root.SuspendLayout();
        foreach(var entry in pages)
        {
            bool selected=entry.Key==name;
            entry.Value.Page.Visible=selected;
            entry.Value.Button.BackColor=selected?palette.Selected:palette.Navigation;
            entry.Value.Button.ForeColor=selected?palette.SelectedText:palette.Foreground;
            entry.Value.Button.AccessibleDescription=L10n.T(selected?"Categoria selecionada":"Abrir categoria");
        }
        title.Text=L10n.T(name); subtitle.Text=descriptions.TryGetValue(name,out var desc)?L10n.T(desc):"";
        pages[name].Page.BringToFront(); Root.ResumeLayout(true); FitPage(pages[name].Page);
    }
}

partial class MainWindow
{
    void StyleDialog(Control c)
    {
        L10n.Controls(c);
        var palette=new UiPalette(config.Dark);
        if(c is Form form)
        {
            form.ShowInTaskbar=false; form.MinimizeBox=false; form.MaximizeBox=false;
            form.Icon=config.Dark?darkIcon:appIcon;
            if(form.Padding==Padding.Empty) form.Padding=new Padding(12);
            // Keep existing layout and keyboard/default-button semantics. No new native handles until shown.
            form.Shown+=(_,_)=>{try{int dark=config.Dark&&!SystemInformation.HighContrast?1:0;DwmSetWindowAttribute(form.Handle,20,ref dark,4);}catch{}};
        }
        ApplyDialogPalette(c,palette,palette.Background);
    }
    private static void ApplyDialogPalette(Control c,UiPalette p,Color parentBackground)
    {
        var role=c.Tag as string;
        bool field=c is TextBoxBase or ListBox or ListView or ComboBox or NumericUpDown;
        c.BackColor=role=="ui-nav"?p.Navigation:role=="ui-surface"||field||c is Button?p.Surface:parentBackground;
        c.ForeColor=role=="ui-muted"?p.Muted:p.Foreground;
        if(c is Label or CheckBox or RadioButton or ComboBox or NumericUpDown or ListBox or ListView)
        {
            if(c.Font.Size<9.5f && role!="ui-muted") c.Font=UiDesign.BodyFont;
        }
        if(c is TextBoxBase text) text.BorderStyle=BorderStyle.FixedSingle;
        if(c is ListBox list) list.BorderStyle=BorderStyle.FixedSingle;
        if(c is ListView lv) { lv.BorderStyle=BorderStyle.FixedSingle; lv.HideSelection=false; }
        if(c is ComboBox combo) combo.FlatStyle=FlatStyle.Flat;
        if(c is FlowLayoutPanel flow && flow.Dock==DockStyle.Bottom)
        {
            flow.Padding=new Padding(4,6,4,4); flow.Height=Math.Max(flow.Height,54);
        }
        if(c is FluentButton button)
        {
            button.MinimumSize=new Size(Math.Max(button.MinimumSize.Width,90),Math.Max(button.MinimumSize.Height,34));
            if(role!="ui-nav-button" && button.Dock==DockStyle.None) button.Margin=new Padding(4);
            if(button.DialogResult==DialogResult.OK||button.Text==L10n.T("Salvar")) { button.BackColor=p.Accent;button.ForeColor=p.AccentText; }
        }
        foreach(Control child in c.Controls) ApplyDialogPalette(child,p,c.BackColor);
    }
}

// Native checkbox semantics (keyboard and UI Automation), custom light drawing only on repaint.
internal sealed class PreferenceToggle : CheckBox
{
    public PreferenceToggle(){FlatStyle=FlatStyle.Flat;SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint,true);}
    public override Size GetPreferredSize(Size proposedSize)
    {
        int pad=(int)(48*DeviceDpi/96f); int width=MaximumSize.Width>0?Math.Max(40,MaximumSize.Width-pad):Math.Max(100,proposedSize.Width>0?proposedSize.Width-pad:560);
        var text=TextRenderer.MeasureText(Text,Font,new Size(width,0),TextFormatFlags.WordBreak|TextFormatFlags.NoPadding);
        return new Size(text.Width+pad,Math.Max((int)(27*DeviceDpi/96f),text.Height+8));
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if(SystemInformation.HighContrast){base.OnPaint(e);return;}
        var g=e.Graphics;g.Clear(Parent?.BackColor??BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
        float scale=DeviceDpi/96f;int w=(int)(34*scale),h=(int)(18*scale),y=(Height-h)/2;
        using var brush=new SolidBrush(Checked?Color.FromArgb(0,112,91):Color.FromArgb(120,135,133));
        g.FillEllipse(brush,1,y,h,h);g.FillRectangle(brush,1+h/2,y,w-h,h);g.FillEllipse(brush,1+w-h,y,h,h);
        int dot=(int)(12*scale);g.FillEllipse(Brushes.White,Checked?1+w-dot-(h-dot)/2:1+(h-dot)/2,y+(h-dot)/2,dot,dot);
        var rect=new Rectangle(w+10,0,Math.Max(1,Width-w-10),Height);
        TextRenderer.DrawText(g,Text,Font,rect,Enabled?ForeColor:SystemColors.GrayText,TextFormatFlags.WordBreak|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);
        if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,ClientRectangle);
    }
    protected override void OnCheckedChanged(EventArgs e){base.OnCheckedChanged(e);Invalidate();}
    protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
    protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
}
