// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using System.Globalization;
using System.Text.Json;

namespace ZapDuo;

// Stable Portuguese identifiers are retained in stored configuration; translation is presentation only.
internal static class L10n
{
    internal static readonly string[] Codes = { "pt-BR", "en-US", "es-ES", "de-DE", "it-IT" };
    internal static readonly string[] Names = { "Português (Brasil)", "English", "Español", "Deutsch", "Italiano" };
    private static Dictionary<string,string>? catalog;
    private static string current = "pt-BR";
    internal static string Normalize(string? code) => Codes.Contains(code) ? code! : "pt-BR";
    private const string InstallerKey = @"Software\ZapDuo";
    private const string InstallerValue = "PendingInstallerLanguage";
    private static string? pendingInstallerLanguage;
    internal static bool IsPortable => File.Exists(Path.Combine(AppContext.BaseDirectory,"portable.flag"));
    internal static string DataRoot => IsPortable ? Path.Combine(AppContext.BaseDirectory,"Data")
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),DataFolderMigration.CurrentName);
    internal static bool NeedsLanguageSelection { get; private set; }
    internal static void Initialize()
    {
        string? saved = ReadSavedLanguage();
        pendingInstallerLanguage = null;
        if (!IsPortable)
        {
            try
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(InstallerKey);
                var value = key?.GetValue(InstallerValue) as string;
                if (value != null && Codes.Contains(value)) pendingInstallerLanguage = value;
            }
            catch { }
        }
        NeedsLanguageSelection = saved == null && pendingInstallerLanguage == null;
        Set(pendingInstallerLanguage ?? saved ?? (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
            { "en" => "en-US", "es" => "es-ES", "de" => "de-DE", "it" => "it-IT", _ => "pt-BR" }));
    }
    private static string? ReadSavedLanguage()
    {
        var path = Path.Combine(DataRoot,"config.json");
        if (!File.Exists(path)) return null;
        try { return ReadLanguage(path); }
        catch { try { return ReadLanguage(path+".bak"); } catch { return null; } }
    }
    private static string? ReadLanguage(string path)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        if (doc.RootElement.ValueKind == JsonValueKind.Object &&
            doc.RootElement.TryGetProperty("Language",out var value) && value.ValueKind == JsonValueKind.String &&
            value.GetString() is string code && Codes.Contains(code)) return code;
        return null;
    }
    internal static void CompleteInstallerHandoff(string persistedLanguage)
    {
        // Only consume the installer preference after the normal atomic config save succeeds.
        if (IsPortable || pendingInstallerLanguage == null || persistedLanguage != pendingInstallerLanguage) return;
        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(InstallerKey,true);
            if (key?.GetValue(InstallerValue) as string == pendingInstallerLanguage)
                key.DeleteValue(InstallerValue,false);
            pendingInstallerLanguage = null;
        }
        catch { } // Retry on a later successful save if the registry was temporarily unavailable.
    }
    internal static void Set(string? code)
    {
        current=Normalize(code); catalog=null;
        if(current=="pt-BR")return;
        try
        {
            using var stream=typeof(L10n).Assembly.GetManifestResourceStream("ZapDuo.Languages."+current+".json");
            if(stream!=null)catalog=JsonSerializer.Deserialize<Dictionary<string,string>>(stream);
        }
        catch { catalog=null; }
    }
    internal static string Current => current;
    internal static string F(string template,params object?[] args)=>string.Format(CultureInfo.CurrentCulture,T(template),args);
    internal static string T(string? text)
    {
        if(string.IsNullOrEmpty(text)||catalog==null)return text??"";
        if(catalog.TryGetValue(text,out var exact))return exact;
        // Only explicit UI prefixes; preserve appended account names, paths and exception details.
        foreach(string prefix in Prefixes)
        {
            if(!text.StartsWith(prefix,StringComparison.Ordinal))continue;
            string key=prefix.TrimEnd(' ','—','\n');
            if(catalog.TryGetValue(key,out var translated))return translated+prefix[key.Length..]+text[prefix.Length..];
        }
        if(text.EndsWith(" — ZapDuo",StringComparison.Ordinal)&&catalog.TryGetValue(text[..^9],out var title))return title+" — ZapDuo";
        return text;
    }
    private static readonly string[] Prefixes = new[]{"Theme Studio — ","Tema do WhatsApp — ","Câmera e microfone — ","Alertas — ","Downloads — ","Diagnóstico — ZapDuo ","Versão ","Versão instalada: ","Configuração não carregada: ","Não foi possível restaurar: ","Não foi possível consultar: ","Não foi possível exportar: ","Não foi possível importar: ","Atalhos indisponíveis: ","Atalhos ocupados: ","Função CSS não permitida: ","Falha na exportação: ","Não foi possível iniciar o ZapDuo. Confira a pasta de dados e os requisitos.\n","Abrir no navegador externo?\n","Não foi possível abrir ","Remover ","Descarregar "};
    internal static void Controls(Control control)
    {
        if(catalog==null)return;
        if(control is Form or Label or ButtonBase)control.Text=T(control.Text);
        if(!string.IsNullOrEmpty(control.AccessibleName))control.AccessibleName=T(control.AccessibleName);
        if(!string.IsNullOrEmpty(control.AccessibleDescription))control.AccessibleDescription=T(control.AccessibleDescription);
        if(control is TextBox text)text.PlaceholderText=T(text.PlaceholderText);
        // Formatting translates display only. SelectedItem remains the exact original value.
        if(control is ComboBox combo && !Equals(combo.Tag,"user-data") && combo.Tag as string != "l10n-combo")
        {
            combo.Tag="l10n-combo";
            combo.Format+=(_,e)=>{if(e.ListItem is string s)e.Value=T(s);};
            combo.FormattingEnabled=true;
        }
        if(control is ListView lv)foreach(ColumnHeader col in lv.Columns)col.Text=T(col.Text);
        foreach(Control child in control.Controls)Controls(child);
    }
}

// Preserve the native dialog overloads and return values. Windows owns standard Yes/No button captions.
internal static class LocalMessage
{
    internal static DialogResult Show(string text,string caption="",MessageBoxButtons buttons=MessageBoxButtons.OK,MessageBoxIcon icon=MessageBoxIcon.None,MessageBoxDefaultButton defaultButton=MessageBoxDefaultButton.Button1)
        => MessageBox.Show(L10n.T(text),L10n.T(caption),buttons,icon,defaultButton);
    internal static DialogResult Show(IWin32Window owner,string text,string caption="",MessageBoxButtons buttons=MessageBoxButtons.OK,MessageBoxIcon icon=MessageBoxIcon.None,MessageBoxDefaultButton defaultButton=MessageBoxDefaultButton.Button1)
        => MessageBox.Show(owner,L10n.T(text),L10n.T(caption),buttons,icon,defaultButton);
}
