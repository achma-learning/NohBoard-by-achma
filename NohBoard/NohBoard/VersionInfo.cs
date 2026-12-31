/*
Copyright (C) 2016 by Eric Bataille <e.c.p.bataille@gmail.com>

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 2 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <http://www.gnu.org/licenses/>.
*/

namespace ThoNohT.NohBoard
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Contains version information.
    /// </summary>
    [DataContract(Name = "VersionInfo", Namespace = "")]
    public class VersionInfo
    {
        /// <summary>
        /// Gets the major version.
        /// </summary>
        [DataMember]
        public int Major { get; set; }

        /// <summary>
        /// Gets the minor version.
        /// </summary>
        [DataMember]
        public int Minor { get; set; }

        /// <summary>
        /// Gets the patch version.
        /// </summary>
        [DataMember]
        public int Patch { get; set; }

        /// <summary>
        /// Gets or sets the URL of the release page for this version.
        /// </summary>
        public string ReleaseUrl { get; set; }

        /// <summary>
        /// Returns a formatted string for this version.
        /// </summary>
        public string Format()
        {
            return $"v{this.Major}.{this.Minor}.{this.Patch}";
        }

        /// <summary>
        /// Determines whether this version is newer than the specified major/minor/patch version.
        /// </summary>
        public bool IsNewerThan(int major, int minor, int patch)
        {
            return (this.Major > major) ||
                   (this.Major == major && this.Minor > minor) ||
                   (this.Major == major && this.Minor == minor && this.Patch > patch);
        }

        /// <summary>
        /// Attempts to parse a GitHub release tag (e.g. "v1.5.0") into a <see cref="VersionInfo"/>.
        /// </summary>
        public static bool TryParseTag(string tag, string releaseUrl, out VersionInfo info)
        {
            info = null;
            if (string.IsNullOrWhiteSpace(tag)) return false;

            var cleaned = tag.Trim().TrimStart('v', 'V').Split('-')[0];
            var parts = cleaned.Split('.');
            if (parts.Length < 2) return false;

            if (!int.TryParse(parts[0], out var major)) return false;
            if (!int.TryParse(parts[1], out var minor)) return false;
            var patch = 0;
            if (parts.Length >= 3 && !int.TryParse(parts[2], out patch)) return false;

            info = new VersionInfo
            {
                Major = major,
                Minor = minor,
                Patch = patch,
                ReleaseUrl = string.IsNullOrWhiteSpace(releaseUrl) ? Constants.ReleasesUrl : releaseUrl
            };
            return true;
        }
    }
}