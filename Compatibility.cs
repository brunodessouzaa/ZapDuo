// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
using Microsoft.Web.WebView2.Core;
using System.Diagnostics;
namespace ZapDuo;
static class Compatibility {
 public static bool SupportsMica => OperatingSystem.IsWindowsVersionAtLeast(10,0,22621);
 public static string WindowsLabel => (OperatingSystem.IsWindowsVersionAtLeast(10,0,22000)?"Windows 11":OperatingSystem.IsWindowsVersionAtLeast(10,0)?"Windows 10":"Windows")+" — build "+Environment.OSVersion.Version.Build;
 public static bool CheckRuntime(){
  try{if(!string.IsNullOrWhiteSpace(CoreWebView2Environment.GetAvailableBrowserVersionString()))return true;}catch(Exception){}
  if(LocalMessage.Show("Microsoft Edge WebView2 Runtime não encontrado ou indisponível. Abra a página oficial da Microsoft para instalar o Runtime Evergreen. Depois, execute o ZapDuo novamente.\n\nAbrir página de instalação?","ZapDuo — requisito do sistema",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes){try{Process.Start(new ProcessStartInfo("https://developer.microsoft.com/microsoft-edge/webview2/"){UseShellExecute=true});}catch{LocalMessage.Show("Acesse https://developer.microsoft.com/microsoft-edge/webview2/ no navegador.");}}
  return false;
 }
}
