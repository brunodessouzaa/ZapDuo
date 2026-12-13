// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace ZapDuo;

partial class MainWindow
{
    // Configuração por conta, aplicada ao perfil existente (inclusive perfis legados).
    // Não injeta CSS de tema nem modifica armazenamento interno do WhatsApp.
    bool ApplyWebTheme(Account account, WebView2 view)
    {
        try
        {
            if (view.IsDisposed || view.CoreWebView2 is not { } core) return false;
            var scheme = (StudioScheme(account.StudioTheme) ?? account.WebTheme) switch
            {
                "Claro" => CoreWebView2PreferredColorScheme.Light,
                "Escuro" => CoreWebView2PreferredColorScheme.Dark,
                _ => CoreWebView2PreferredColorScheme.Auto
            };
            if (core.Profile.PreferredColorScheme != scheme)
                core.Profile.PreferredColorScheme = scheme;
            return true;
        }
        catch (Exception ex)
        {
            // Runtime antigo ou perfil em recuperação: não impedir a abertura da conta.
            Log("Tema WebView2: " + ex.GetType().Name);
            return false;
        }
    }

    void WebThemeDialog(Account account)
    {
        if (locked || quitting) return;
        using var dialog = new Form
        {
            Text = "Tema do WhatsApp — " + account.Name,
            ClientSize = new Size(520, 365),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
            ShowInTaskbar = false, Icon = appIcon,
            AutoScaleDimensions = new SizeF(96, 96), AutoScaleMode = AutoScaleMode.Dpi
        };
        var body = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, Padding = new Padding(18)
        };
        var heading = new Label { Text = "Aparência do WhatsApp Web", AutoSize = true,
            Font = UiDesign.SectionFont, Margin = new Padding(3, 3, 3, 12) };
        var system = new RadioButton { Text = "Automático — seguir o Windows", AutoSize = true, Checked = account.WebTheme != "Claro" && account.WebTheme != "Escuro" };
        var light = new RadioButton { Text = "Claro", AutoSize = true, Checked = account.WebTheme == "Claro" };
        var dark = new RadioButton { Text = "Escuro", AutoSize = true, Checked = account.WebTheme == "Escuro" };
        var note = new Label { Tag = "ui-muted", AutoSize = true, MaximumSize = new Size(410, 0), Margin = new Padding(3, 15, 3, 8),
            Text = "A preferência é exclusiva desta conta e não altera o tema do ZapDuo. Temas claros ou escuros do Theme Studio têm prioridade enquanto estiverem ativos.\n\nNo WhatsApp Web, selecione o tema Padrão do sistema/Automático (se disponível) para respeitar a preferência do navegador. Se necessário, atualize a página após salvar." };
        body.Controls.AddRange(new Control[] { heading, system, light, dark, note });
        var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56,
            FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10), WrapContents = false };
        var save = new FluentButton { Text = "Salvar", DialogResult = DialogResult.OK, AutoSize = true, MinimumSize = new Size(100, 34) };
        var cancel = new FluentButton { Text = "Cancelar", DialogResult = DialogResult.Cancel, AutoSize = true, MinimumSize = new Size(100, 34) };
        footer.Controls.AddRange(new Control[] { save, cancel });
        dialog.Controls.Add(body); dialog.Controls.Add(footer);
        dialog.AcceptButton = save; dialog.CancelButton = cancel;
        StyleDialog(dialog);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        account.WebTheme = dark.Checked ? "Escuro" : light.Checked ? "Claro" : "Sistema";
        Save();
        // Não carrega contas descarregadas e não força reload durante chamadas.
        if (views.TryGetValue(account.Id, out var view) && !view.IsDisposed && view.CoreWebView2 != null && !ApplyWebTheme(account, view))
            LocalMessage.Show(this, "Preferência salva. Não foi possível aplicá-la agora. Atualize o WebView2 Runtime se o problema persistir.", "Tema do WhatsApp", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
