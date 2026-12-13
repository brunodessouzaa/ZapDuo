// SPDX-License-Identifier: GPL-3.0-only
// Copyright (c) 2026 Bruno de Souza
namespace ZapDuo;

internal static class DataFolderMigration
{
    internal const string CurrentName = "ZapDuo";
    private const string LegacyName = "MultiZap";

    // Call only while the existing cross-version application mutex is held.
    // No merging, overwriting, copying or deleting of authenticated profiles.
    internal static void Prepare(string localAppData)
    {
        string oldPath = Path.Combine(localAppData, LegacyName);
        string newPath = Path.Combine(localAppData, CurrentName);
        if (!Directory.Exists(oldPath)) return;
        if ((File.GetAttributes(oldPath) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("Legacy data folder is a junction or symbolic link: " + oldPath);
        if (Directory.Exists(newPath) || File.Exists(newPath))
        {
            // Refuse ambiguous migrations, even when the destination is empty.
            // The user can back up/rename the destination outside the application.
            if (!Directory.EnumerateFileSystemEntries(oldPath).Any()) return;
            throw new IOException("Data folder conflict. Close ZapDuo, back up both folders and resolve manually:\n" + oldPath + "\n" + newPath);
        }
        Directory.Move(oldPath, newPath);
    }
}
