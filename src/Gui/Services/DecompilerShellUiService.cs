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

using System.IO;

namespace Reko.Gui.Services
{
    /// <summary>
    /// Utility methods shared by the platform-specific implementations of
    /// <see cref="IDecompilerUIService"/> and <see cref="IDecompilerShellUiService"/>.
    /// </summary>
    public static class DecompilerShellUiService
    {
        /// <summary>
        /// Determines the folder from which a folder picker dialog should
        /// start browsing, given a suggested folder that may not exist yet.
        /// </summary>
        /// <param name="suggestedFolder">Absolute path of the folder suggested 
        /// to the user, or null if there is no suggestion.</param>
        /// <returns>The <paramref name="suggestedFolder"/> itself if it exists,
        /// otherwise its closest existing ancestor directory. Returns null if 
        /// no suggestion was made or none of the ancestors exist.
        /// </returns>
        public static string? FindStartingFolder(string? suggestedFolder)
        {
            var dir = suggestedFolder;
            while (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                dir = Path.GetDirectoryName(dir);
            }
            return string.IsNullOrEmpty(dir) ? null : dir;
        }
    }
}
