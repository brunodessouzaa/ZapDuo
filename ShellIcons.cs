// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
namespace ZapDuo;
partial class MainWindow {
 // Logo 3 is the fixed Windows shell icon, regardless of theme.
 Icon ShellIcon => appIcon;
 void InitializeShellIcons(){ Icon=ShellIcon; tray.Icon=ShellIcon; }
}
