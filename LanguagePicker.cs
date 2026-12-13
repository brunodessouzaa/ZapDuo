// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using Microsoft.Win32;

namespace ZapDuo;

// A one-time native dialog, before any MainWindow or WebView2 is instantiated.
internal static class LanguagePicker
{
    internal static bool Choose()
    {
        bool dark = false;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            dark = key?.GetValue("AppsUseLightTheme") is int value && value == 0;
        }
        catch { }
        var palette = new UiPalette(dark);
        using var bodyFont = new Font("Segoe UI", 10F);
        using var headingFont = new Font("Segoe UI", 18F, FontStyle.Bold);
        using var form = new Form
        {
            Text = "ZapDuo — Language / Idioma", ClientSize = new Size(530, 340),
            AutoScaleDimensions = new SizeF(96, 96), AutoScaleMode = AutoScaleMode.Dpi,
            StartPosition = FormStartPosition.CenterScreen, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, Font = bodyFont,
            BackColor = palette.Background, ForeColor = palette.Foreground
        };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(24) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 4; i++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var title = new Label { AutoSize = true, Font = headingFont, Margin = new Padding(0, 0, 0, 10) };
        var description = new Label { AutoSize = true, MaximumSize = new Size(470, 0), ForeColor = palette.Muted, Margin = new Padding(0, 0, 0, 15) };
        var choice = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Top, BackColor = palette.Surface, ForeColor = palette.Foreground, Margin = new Padding(0, 0, 0, 12), AccessibleName = "Idioma / Language" };
        choice.Items.AddRange(L10n.Names);
        var note = new Label { AutoSize = true, MaximumSize = new Size(470, 0), ForeColor = palette.Muted, Margin = new Padding(0, 0, 0, 12) };
        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
        var ok = new FluentButton { DialogResult = DialogResult.OK, Size = new Size(132, 38), BackColor = palette.Accent, ForeColor = palette.AccentText };
        var cancel = new FluentButton { DialogResult = DialogResult.Cancel, Size = new Size(132, 38), BackColor = palette.Surface, ForeColor = palette.Foreground };
        footer.Controls.Add(ok); footer.Controls.Add(cancel);
        layout.Controls.Add(title, 0, 0); layout.Controls.Add(description, 0, 1); layout.Controls.Add(choice, 0, 2); layout.Controls.Add(note, 0, 3); layout.Controls.Add(footer, 0, 4);
        form.Controls.Add(layout); form.AcceptButton = ok; form.CancelButton = cancel;
        string[][] labels = {
            new[] { "Escolha seu idioma", "Selecione o idioma da interface do ZapDuo.", "Você poderá alterar esta preferência nas configurações.", "Continuar", "Cancelar" },
            new[] { "Choose your language", "Select the language of the ZapDuo interface.", "You can change this preference in Settings.", "Continue", "Cancel" },
            new[] { "Elige tu idioma", "Selecciona el idioma de la interfaz de ZapDuo.", "Puedes cambiar esta preferencia en Configuración.", "Continuar", "Cancelar" },
            new[] { "Wähle deine Sprache", "Wähle die Sprache der ZapDuo-Oberfläche.", "Diese Einstellung kannst du später in den Einstellungen ändern.", "Weiter", "Abbrechen" },
            new[] { "Scegli la tua lingua", "Seleziona la lingua dell’interfaccia di ZapDuo.", "Potrai cambiare questa preferenza nelle impostazioni.", "Continua", "Annulla" }
        };
        void RefreshText()
        {
            var strings = labels[Math.Max(0, choice.SelectedIndex)];
            title.Text = strings[0]; description.Text = strings[1]; note.Text = strings[2]; ok.Text = strings[3]; cancel.Text = strings[4];
        }
        choice.SelectedIndexChanged += (_, _) => RefreshText();
        choice.SelectedIndex = Math.Max(0, Array.IndexOf(L10n.Codes, L10n.Current));
        RefreshText(); form.ActiveControl = choice;
        if (form.ShowDialog() != DialogResult.OK) return false;
        L10n.Set(L10n.Codes[choice.SelectedIndex]);
        return true;
    }
}
