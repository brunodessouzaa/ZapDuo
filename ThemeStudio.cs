// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Text;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;

namespace ZapDuo;

partial class MainWindow
{
    static readonly string[] StudioThemes = { "Herdado", "Original", "Fluent Light", "Fluent Dark", "AMOLED", "Nord", "Catppuccin", "Personalizado" };
    static readonly string[] StudioFonts = { "Padrão", "Segoe UI", "Arial", "Tahoma", "Verdana" };
    const int MaxStudioCss = 65536;
    static string? StudioScheme(string? theme) => theme switch
    {
        "Fluent Light" => "Claro",
        "Fluent Dark" or "AMOLED" or "Nord" or "Catppuccin" => "Escuro",
        _ => null
    };
    static string StudioResource(string? theme) => theme switch
    {
        "Fluent Light" => "fluent-light", "Fluent Dark" => "fluent-dark", "AMOLED" => "amoled",
        "Nord" => "nord", "Catppuccin" => "catppuccin", _ => ""
    };
    static bool IsStudioColor(string? value) => value != null && Regex.IsMatch(value, "^#[0-9a-fA-F]{6}$");
    static string StudioDefaultAccent(string? theme) => theme switch
    {
        "Fluent Light" => "#0078d4", "Fluent Dark" => "#60a5fa", "AMOLED" => "#25d366",
        "Nord" => "#88c0d0", "Catppuccin" => "#cba6f7", _ => "#008069"
    };
    // Conservative local-CSS policy. No external resources, escapes, at-imports, or unknown functions.
    // This is not a CSS sandbox: only use trusted themes; CSS can hide/rearrange the page.
    static string? StudioCssIssue(string css)
    {
        if (css.Length > MaxStudioCss) return "O CSS deve ter no máximo 64 mil caracteres.";
        if (css.Any(c => char.IsControl(c) && c != '\r' && c != '\n' && c != '\t') || css.Contains('\\'))
            return "Escapes e caracteres de controle não são aceitos.";
        string plain = Regex.Replace(css, @"/\*[\s\S]*?\*/", "");
        if (plain.Contains("/*") || plain.Contains("*/")) return "Comentário CSS incompleto.";
        foreach (Match m in Regex.Matches(plain, @"@([-\w]+)"))
            if (!new[] { "media", "supports" }.Contains(m.Groups[1].Value, StringComparer.OrdinalIgnoreCase))
                return L10n.F("A regra @{0} não é permitida.",m.Groups[1].Value);
        if (Regex.IsMatch(plain, @"@(?![a-zA-Z-])|https?\s*:|data\s*:|file\s*:", RegexOptions.IgnoreCase))
            return "Endereços e recursos externos não são aceitos.";
        string[] allowed = { "media", "supports", "rgb", "rgba", "hsl", "hsla", "var", "calc", "min", "max", "clamp", "is", "where", "not", "has", "nth-child", "nth-of-type", "nth-last-child", "nth-last-of-type", "linear-gradient", "radial-gradient", "repeating-linear-gradient", "translate", "translatex", "translatey", "scale", "rotate", "matrix", "color-mix", "cubic-bezier", "steps" };
        foreach (Match m in Regex.Matches(plain, @"([-\w]+)\s*\("))
            if (!allowed.Contains(m.Groups[1].Value, StringComparer.OrdinalIgnoreCase))
                return "Função CSS não permitida: " + m.Groups[1].Value + ".";
        // Keep visual privacy independent. Legacy custom CSS remains supported but is suppressed in presentation.
        if (Regex.IsMatch(plain, @"(?:^|[;{])\s*(?:-webkit-)?(?:filter|backdrop-filter)\s*:", RegexOptions.IgnoreCase))
            return "Filtros de desfoque são gerenciados pela Privacidade Visual.";
        return null;
    }
    string BuildStudioCss(Account a, bool inheritedFluent, bool allowCustom = true)
    {
        string theme = StudioThemes.Contains(a.StudioTheme) ? a.StudioTheme : "Herdado";
        if (theme == "Original") return "";
        if (theme == "Herdado") return (inheritedFluent ? fluentCss + "\n" : "") + (allowCustom ? a.Css ?? "" : "");
        var css = new StringBuilder();
        string resource = StudioResource(theme);
        if (resource.Length != 0)
        {
            using var stream = typeof(MainWindow).Assembly.GetManifestResourceStream("ZapDuo.Themes." + resource + ".css");
            if (stream != null) { using var reader = new StreamReader(stream); css.AppendLine(reader.ReadToEnd()); }
        }
        string accent = IsStudioColor(a.StudioAccent) ? a.StudioAccent : StudioDefaultAccent(theme);
        int radius = Math.Clamp(a.StudioRadius, 0, 24);
        css.AppendLine($":root, body, #app, .dark {{ --zapduo-accent: {accent}; --active-tab-marker: {accent} !important; --icon-ack: {accent} !important; --WDS-color-content-action: {accent} !important; }}");
        css.AppendLine($"button, [role='button'], [role='dialog'], [role='menu'], input, textarea, #pane-side [role='row'] {{ border-radius: {radius}px !important; }}");
        css.AppendLine($"button:focus-visible, [role='button']:focus-visible {{ outline: 2px solid {accent} !important; outline-offset: -2px; }}");
        css.AppendLine($"#pane-side [aria-selected='true'] {{ box-shadow: inset 3px 0 {accent}; }}");
        if (StudioFonts.Contains(a.StudioFont) && a.StudioFont != "Padrão")
            css.AppendLine($"#app, #app input, #app textarea, #app [contenteditable='true'] {{ font-family: '{a.StudioFont}', sans-serif !important; }}");
        if (a.StudioCompact) css.AppendLine("#pane-side [role='row'] { padding-block: 2px !important; }\n#pane-side [role='row'] [role='gridcell'] { padding-block: 2px !important; }");
        if (a.StudioScroll) css.AppendLine("::-webkit-scrollbar { width: 6px !important; height: 6px !important; }\n::-webkit-scrollbar-thumb { background: #8888 !important; border-radius: 8px !important; }");
        if (allowCustom && !string.IsNullOrWhiteSpace(a.Css)) css.AppendLine(a.Css);
        return css.ToString();
    }

    void ThemeStudio(Account account)
    {
        if (locked || quitting) return;
        using var f = new Form { Text = "Theme Studio — " + account.Name, ClientSize = new Size(780, 650), MinimumSize = new Size(570, 490),
            StartPosition = FormStartPosition.CenterParent, AutoScaleDimensions = new SizeF(96, 96), AutoScaleMode = AutoScaleMode.Dpi, Icon = appIcon };
        var body = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12) };
        f.Controls.Add(body);
        void Note(string text) => body.Controls.Add(new Label { Text = text, AutoSize = true, MaximumSize = new Size(650, 0), Tag = "ui-muted", Margin = new Padding(3, 5, 3, 8) });
        void Section(string text) => body.Controls.Add(UiDesign.Section(text));
        ComboBox ChoiceLocal(string label, string[] options, string? current)
        {
            body.Controls.Add(new Label { Text = label, AutoSize = true });
            var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280, AccessibleName = label };
            c.Items.AddRange(options); c.SelectedItem = current; if(c.SelectedIndex < 0)c.SelectedIndex=0; body.Controls.Add(c); return c;
        }
        body.Controls.Add(new Label { Text = "Personalize o WhatsApp Web", AutoSize = true, Font = UiDesign.TitleFont });
        Note("As escolhas são individuais por conta. A prévia é ilustrativa; seletores podem mudar em atualizações do WhatsApp.");
        var preset = ChoiceLocal("Tema", StudioThemes, account.StudioTheme);
        Note("Herdado mantém o estilo global e o CSS antigo. Original remove o estilo do ZapDuo (sem apagar o CSS salvo). Personalizado permite usar apenas seus ajustes e CSS.");
        var preview = new Panel { Width = 440, Height = 108, Margin = new Padding(3, 6, 3, 6), AccessibleName = "Prévia ilustrativa do tema" };
        body.Controls.Add(preview);
        Section("Ajustes visuais");
        var accent = new TextBox { Width = 120, MaxLength = 7, Text = account.StudioAccent ?? "", AccessibleName = "Cor de destaque hexadecimal" };
        var colorRow = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        var pick = new FluentButton { Text = "Escolher cor…", AutoSize = true }; var defaultColor = new FluentButton { Text = "Cor do tema", AutoSize = true };
        colorRow.Controls.AddRange(new Control[] { accent, pick, defaultColor });
        body.Controls.Add(new Label { Text = "Cor de destaque (vazio = padrão do tema)", AutoSize = true });body.Controls.Add(colorRow);
        var font = ChoiceLocal("Fonte", StudioFonts, account.StudioFont);
        var radius = new NumericUpDown { Minimum = 0, Maximum = 24, Value = Math.Clamp(account.StudioRadius,0,24), Width = 100, AccessibleName = "Cantos arredondados em pixels" };
        body.Controls.Add(new Label { Text = "Cantos arredondados (px)", AutoSize = true });body.Controls.Add(radius);
        var compact = new CheckBox { Text = "Lista de conversas compacta (experimental)", Checked = account.StudioCompact, AutoSize = true };
        var scroll = new CheckBox { Text = "Barras de rolagem minimalistas", Checked = account.StudioScroll, AutoSize = true };
        body.Controls.Add(compact);body.Controls.Add(scroll);
        Section("CSS avançado");
        Note("CSS opcional, aplicado depois do tema. Use apenas arquivos confiáveis. O modo apresentação suspende CSS personalizado. CSS não garante anonimato nem proteção de tela.");
        var editor = new TextBox { Multiline = true, AcceptsTab = true, AcceptsReturn = true, WordWrap = false, ScrollBars = ScrollBars.Both, Width = 625, Height = 145, MaxLength = MaxStudioCss, Text = account.Css ?? "", AccessibleName = "Editor CSS" };
        body.Controls.Add(editor);
        var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Width = 625 };
        FluentButton ActionButton(string text, Action action) { var b = new FluentButton { Text = text, AutoSize = true }; b.Click += (_,_) => action(); actions.Controls.Add(b); return b; }
        Account Draft() => new() { StudioTheme = preset.SelectedItem?.ToString() ?? "Herdado", StudioAccent = accent.Text.Trim(), StudioFont = font.SelectedItem?.ToString() ?? "Padrão", StudioRadius = (int)radius.Value, StudioCompact = compact.Checked, StudioScroll = scroll.Checked, Css = editor.Text };
        string? ValidateDraft(Account draft)
        {
            if (!string.IsNullOrEmpty(draft.StudioAccent) && !IsStudioColor(draft.StudioAccent)) return "Use uma cor no formato #008069 ou deixe vazio.";
            // Existing CSS remains intact if not edited; reject unsafe new CSS before enabling it in a new theme.
            if (draft.StudioTheme == "Original") return null;
            if (draft.StudioTheme == "Herdado" && draft.Css == account.Css) return null;
            return StudioCssIssue(draft.Css);
        }
        void Warn(string text) => LocalMessage.Show(f, text, "Theme Studio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        ActionButton("Importar CSS…", () => {
            using var file = new OpenFileDialog { Filter = L10n.T("Tema CSS (*.css)|*.css"), CheckFileExists = true, Multiselect = false };
            if (file.ShowDialog(f) != DialogResult.OK) return;
            try { if (new FileInfo(file.FileName).Length > MaxStudioCss*4L) { Warn("Arquivo CSS muito grande."); return; }
                string css = File.ReadAllText(file.FileName); string? issue = StudioCssIssue(css); if (issue != null) { Warn(issue); return; }
                editor.Text = css; preset.SelectedItem = "Personalizado";
            } catch (Exception ex) { Warn("Não foi possível importar: " + ex.Message); }
        });
        ActionButton("Exportar tema…", () => {
            var draft = Draft(); var issue = ValidateDraft(draft); if (issue != null) { Warn(issue); return; }
            using var file = new SaveFileDialog { Filter = L10n.T("Tema CSS (*.css)|*.css"), DefaultExt = "css", AddExtension = true, FileName = "zapduo-tema.css" };
            if (file.ShowDialog(f) != DialogResult.OK) return;
            try { File.WriteAllText(file.FileName, BuildStudioCss(draft, config.FluentWeb), new UTF8Encoding(false)); }
            catch (Exception ex) { Warn("Não foi possível exportar: " + ex.Message); }
        });
        ActionButton("Restaurar original", () => { preset.SelectedItem = "Original"; accent.Clear(); font.SelectedIndex = 0; radius.Value = 10; compact.Checked = false; scroll.Checked = true; });
        body.Controls.Add(actions);
        var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 58, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        var save = new FluentButton { Text = "Salvar e aplicar", AutoSize = true, Tag = "ui-primary" };
        var cancel = new FluentButton { Text = "Cancelar", AutoSize = true, DialogResult = DialogResult.Cancel };
        footer.Controls.AddRange(new Control[] { save, cancel });f.Controls.Add(footer);f.CancelButton=cancel;f.AcceptButton=save;
        (string, string, string, string) PreviewColors(string name) => name switch {
            "Fluent Light" => ("#edf2f6", "#ffffff", "#cde8fc", "#20354a"),
            "Fluent Dark" => ("#17191d", "#30353c", "#254b69", "#e0e8ef"),
            "AMOLED" => ("#000000", "#1b1b1b", "#143c2b", "#f0f0f0"),
            "Nord" => ("#2e3440", "#3b4252", "#426078", "#eceff4"),
            "Catppuccin" => ("#1e1e2e", "#313244", "#454064", "#cdd6f4"),
            _ => ("#e9e6df", "#ffffff", "#d9fdd3", "#23342d") };
        preview.Paint += (_, e) => {
            string name = preset.SelectedItem?.ToString() ?? "Herdado";
            var colors = PreviewColors(name);
            bool editable = name != "Original" && name != "Herdado";
            float scale=preview.DeviceDpi/96f;int margin=(int)(10*scale), h=(int)((editable&&compact.Checked?29:36)*scale);
            int width=Math.Max(40,preview.ClientSize.Width*56/100),r=(int)((editable?(int)radius.Value:5)*scale);
            string chosenFont=editable&&font.SelectedIndex>0?font.SelectedItem?.ToString()??"Segoe UI":"Segoe UI";
            using var face=new Font(chosenFont,10);var g=e.Graphics;g.Clear(ColorTranslator.FromHtml(colors.Item1));g.SmoothingMode=SmoothingMode.AntiAlias;
            void Bubble(Rectangle rect, string text, string color) {
                using var brush=new SolidBrush(ColorTranslator.FromHtml(color));int d=Math.Min(r*2,Math.Min(rect.Width,rect.Height));
                if(d<2)g.FillRectangle(brush,rect);else {using var path=new GraphicsPath();path.AddArc(rect.Left,rect.Top,d,d,180,90);path.AddArc(rect.Right-d,rect.Top,d,d,270,90);path.AddArc(rect.Right-d,rect.Bottom-d,d,d,0,90);path.AddArc(rect.Left,rect.Bottom-d,d,d,90,90);path.CloseFigure();g.FillPath(brush,path);}
                TextRenderer.DrawText(g,L10n.T(text),face,Rectangle.Inflate(rect,-margin,0),ColorTranslator.FromHtml(colors.Item4),TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPadding);
            }
            Bubble(new Rectangle(margin,margin,width,h),"Olá! Tudo bem?",colors.Item2);
            Bubble(new Rectangle(Math.Max(margin,preview.ClientSize.Width-width-margin),margin+h+(int)(8*scale),width,h),"Tudo ótimo!",colors.Item3);
            using var marker=new SolidBrush(ColorTranslator.FromHtml(editable&&IsStudioColor(accent.Text)?accent.Text:StudioDefaultAccent(name)));g.FillRectangle(marker,0,0,Math.Max(3,(int)(4*scale)),preview.ClientSize.Height);
        };
        void RefreshPreview()
        {
            var name = preset.SelectedItem?.ToString() ?? "Herdado";
            bool editable = name != "Original" && name != "Herdado";
            foreach (Control c in new Control[] { accent, pick, defaultColor, font, radius, compact, scroll }) c.Enabled = editable;
            editor.Enabled = name != "Original";
            preview.Invalidate();
        }
        pick.Click += (_,_) => { using var dialog = new ColorDialog { FullOpen = true, Color = ColorTranslator.FromHtml(IsStudioColor(accent.Text) ? accent.Text : StudioDefaultAccent(preset.SelectedItem?.ToString())) }; if(dialog.ShowDialog(f)==DialogResult.OK)accent.Text=$"#{dialog.Color.R:X2}{dialog.Color.G:X2}{dialog.Color.B:X2}"; };
        defaultColor.Click += (_,_) => accent.Clear();
        preset.SelectedIndexChanged += (_,_) => RefreshPreview();accent.TextChanged += (_,_) => RefreshPreview();font.SelectedIndexChanged += (_,_) => preview.Invalidate();radius.ValueChanged += (_,_) => preview.Invalidate();compact.CheckedChanged += (_,_) => preview.Invalidate();
        save.Click += (_,_) => { var draft=Draft();var issue=ValidateDraft(draft);if(issue!=null){Warn(issue);return;}f.DialogResult=DialogResult.OK;f.Close(); };
        StyleDialog(f);var palette=new UiPalette(config.Dark);save.BackColor=palette.Accent;save.ForeColor=palette.AccentText;RefreshPreview();
        if (f.ShowDialog(this) != DialogResult.OK) return;
        var updated = Draft();
        account.StudioTheme=updated.StudioTheme; account.StudioAccent=updated.StudioAccent; account.StudioFont=updated.StudioFont;
        account.StudioRadius=updated.StudioRadius; account.StudioCompact=updated.StudioCompact; account.StudioScroll=updated.StudioScroll; account.Css=updated.Css;
        Save();
        if (views.TryGetValue(account.Id, out var view) && !view.IsDisposed && view.CoreWebView2 != null)
        { ApplyWebTheme(account, view); _ = ApplyCss(account, view); }
    }
}
