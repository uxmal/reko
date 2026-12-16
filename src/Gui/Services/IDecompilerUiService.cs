#region License
/* 
 * Copyright (C) 1999-2026 John Källén.
 *
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation; either version 2, or (at your option)
 * any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program; see the file COPYING.  If not, write to
 * the Free Software Foundation, 675 Mass Ave, Cambridge, MA 02139, USA.
 */
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reko.Gui.Services
{
    /// <summary>
    /// Provides services for displaying items in the user interface.
    /// </summary>
    public interface IDecompilerUIService
    {
        ValueTask ShowError(Exception ex, string format, params object[] args);
        ValueTask<string?> ShowOpenFileDialog(string? fileName);
        ValueTask<string?> ShowSaveFileDialog(string? fileName);

        /// <summary>
        /// Prompts the user to select a folder.
        /// </summary>
        /// <param name="description">Text explaining to the user why a folder
        /// is being requested.</param>
        /// <param name="suggestedFolder">Absolute path of the folder to suggest
        /// to the user. The folder need not exist.</param>
        /// <returns>The absolute path of the selected folder, or null if the
        /// user cancelled the operation.</returns>
        ValueTask<string?> ShowSelectFolderDialog(string description, string? suggestedFolder);
        ValueTask<bool> Prompt(string prompt);

        ValueTask ShowMessage(string msg);
    }
}
