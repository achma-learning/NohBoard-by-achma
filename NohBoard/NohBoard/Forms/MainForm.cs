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

namespace ThoNohT.NohBoard.Forms
{
    using Extra;
    using Hooking;
    using Hooking.Interop;
    using Keyboard;
    using Keyboard.ElementDefinitions;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Linq;
    using System.Net.Http;
    using System.Runtime.InteropServices;
    using System.Text.Json;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    using ThoNohT.NohBoard.Keyboard.Styles;
    using Version = NohBoard.Version;

    /// <summary>
    /// The main form.
    /// </summary>
    public partial class MainForm : Form
    {
        #region Fields

        private const double MinWindowScale = 0.3;
        private const double MaxWindowScale = 3.0;
        private const int WM_SIZING = 0x0214;
        private const int WMSZ_LEFT = 1;
        private const int WMSZ_RIGHT = 2;
        private const int WMSZ_TOP = 3;
        private const int WMSZ_TOPLEFT = 4;
        private const int WMSZ_TOPRIGHT = 5;
        private const int WMSZ_BOTTOM = 6;
        private const int WMSZ_BOTTOMLEFT = 7;
        private const int WMSZ_BOTTOMRIGHT = 8;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        /// <summary>
        /// The back-brushes used for efficient drawing.
        /// </summary>
        private readonly Dictionary<bool, Dictionary<bool, Brush>> backBrushes =
            new Dictionary<bool, Dictionary<bool, Brush>>();

        /// <summary>
        /// The element currently under the cursor.
        /// </summary>
        private ElementDefinition elementUnderCursor = null;

        /// <summary>
        /// The latest version, if it was retrieved from the update site.
        /// </summary>
        private VersionInfo latestVersion = null;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MainForm" /> class.
        /// </summary>
        public MainForm()
        {
            this.InitializeComponent();
            this.SetStyle(ControlStyles.ResizeRedraw, true);
        }

        #endregion Constructors

        #region Version check

        /// <summary>
        /// Fetches the latest GitHub release information for this repository.
        /// </summary>
        private static async Task<VersionInfo> FetchLatestReleaseAsync()
        {
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(10);
                client.DefaultRequestHeaders.UserAgent.ParseAdd($"NohBoard-by-achma/{Version.Get}");
                client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

                var json = await client.GetStringAsync(Constants.LatestReleaseApiUrl);
                using (var doc = JsonDocument.Parse(json))
                {
                    var root = doc.RootElement;
                    var tag = root.TryGetProperty("tag_name", out var tagProp) ? tagProp.GetString() : null;
                    var htmlUrl = root.TryGetProperty("html_url", out var urlProp) ? urlProp.GetString() : Constants.ReleasesUrl;

                    if (VersionInfo.TryParseTag(tag, htmlUrl, out var versionInfo))
                    {
                        return versionInfo;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Attempts to retrieve the latest version from GitHub Releases in the background.
        /// </summary>
        public Task GetLatestVersion()
        {
            return Task.Run(async () =>
            {
                try
                {
                    var versionInfo = await FetchLatestReleaseAsync();
                    if (versionInfo != null && versionInfo.IsNewerThan(Version.Major, Version.Minor, Version.Patch))
                    {
                        this.latestVersion = versionInfo;
                    }
                }
                catch
                {
                    // Ignore background update check errors (e.g. offline).
                }
            });
        }

        /// <summary>
        /// Opens the GitHub Releases page in the user's default browser.
        /// </summary>
        private static void OpenReleasesPage(string url = null)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = string.IsNullOrWhiteSpace(url) ? Constants.ReleasesUrl : url,
                UseShellExecute = true
            });
        }

        /// <summary>
        /// Manually checks GitHub Releases for a newer version of NohBoard.
        /// </summary>
        private async void mnuCheckForUpdates_Click(object sender, EventArgs e)
        {
            this.menuOpen = false;
            this.mnuCheckForUpdates.Enabled = false;
            try
            {
                var versionInfo = await FetchLatestReleaseAsync();
                if (versionInfo == null)
                {
                    MessageBox.Show(
                        this,
                        "Could not read the latest release information from GitHub.",
                        "Check for Updates",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (versionInfo.IsNewerThan(Version.Major, Version.Minor, Version.Patch))
                {
                    this.latestVersion = versionInfo;
                    var result = MessageBox.Show(
                        this,
                        $"A new version ({versionInfo.Format()}) is available!{Environment.NewLine}" +
                        $"You are currently running {Version.Get}.{Environment.NewLine}{Environment.NewLine}" +
                        "Would you like to open the GitHub Releases page to download it?",
                        "Update Available",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        OpenReleasesPage(versionInfo.ReleaseUrl);
                    }
                }
                else
                {
                    MessageBox.Show(
                        this,
                        $"You are running the latest version ({Version.Get}).",
                        "Up to Date",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                var result = MessageBox.Show(
                    this,
                    $"Unable to check for updates right now:{Environment.NewLine}{ex.Message}{Environment.NewLine}{Environment.NewLine}" +
                    "Would you like to open the GitHub Releases page manually?",
                    "Check for Updates",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    OpenReleasesPage();
                }
            }
            finally
            {
                this.mnuCheckForUpdates.Enabled = true;
            }
        }

        /// <summary>
        /// Opens the release page for the newly detected version.
        /// </summary>
        private void mnuUpdate_Click(object sender, EventArgs e)
        {
            this.menuOpen = false;
            OpenReleasesPage(this.latestVersion?.ReleaseUrl);
        }

        #endregion Version check

        #region Keyboard loading and saving

        /// <summary>
        /// Loads the keyboard currently defined in the settings.
        /// </summary>
        /// <returns>The list of fonts that are not present on this system and might be downloaded for this keyboard.
        /// </returns>
        private List<SerializableFont> LoadKeyboard()
        {
            if (GlobalSettings.CurrentDefinition == null)
            {
                HookManager.DisableKeyboardHook();
                HookManager.DisableMouseHook();

                return new List<SerializableFont>();
            }
            // Enable the mouse hook only if there are mouse keys on the screen.
            if (GlobalSettings.CurrentDefinition.Elements.Any(x => !(x is KeyboardKeyDefinition)))
                HookManager.EnableMouseHook();
            else
                HookManager.DisableMouseHook();

            // Enable the keyboard hook only if there are keyboard keys on the screen.
            if (GlobalSettings.CurrentDefinition.Elements.Any(x => x is KeyboardKeyDefinition))
                HookManager.EnableKeyboardHook();
            else
                HookManager.DisableKeyboardHook();

            //Prompt to download any fonts we don't have yet.
            var missingFonts = this.CheckMissingFonts();

            GlobalSettings.Settings.InitUndoHistory();

            // Reset all edit mode related fields, as we should be no longer in edit mode.
            if (this.mnuToggleEditMode.Checked)
            {
                this.mnuToggleEditMode.Checked = false;
                this.mnuToggleEditMode_Click(null, null);
            }

            this.currentlyManipulating = null;
            this.highlightedDefinition = null;
            this.selectedDefinition = null;

            this.ApplyWindowScale();

            this.ResetBackBrushes();

            return missingFonts;
        }

        /// <summary>
        /// Checks if there are any fonts that are not on the system, and do have a download link in them. If this is
        /// the case, then those fonts are returned.
        /// </summary>
        /// <returns>The list of fonts that are not present and might be downloaded. Missing fonts without a download
        /// link are also returned.</returns>
        private List<SerializableFont> CheckMissingFonts()
        {
            var style = GlobalSettings.CurrentStyle;
            var usedFonts = style.ElementStyles.Values.OfType<KeyStyle>()
                .SelectMany(s => new[] { s.Loose?.Font, s.Pressed?.Font })
                .Union(new[] { style.DefaultKeyStyle?.Loose?.Font, style.DefaultKeyStyle?.Pressed?.Font })
                .Where(f => f != null).ToList();

            var installedFonts = new InstalledFontCollection();
            var installedFontFamilyNames = new HashSet<string>(installedFonts.Families.Select(f => f.Name));
            var notInstalledUsedFonts = usedFonts.Where(f => !installedFontFamilyNames.Contains(f.FontFamily)).ToList();

            foreach (var font in notInstalledUsedFonts)
            {
                // For now, update the used family to the default. Next time they could have downloaded the font.
                font.AlternateFontFamily = SystemFonts.DefaultFont.FontFamily.Name;
            }

            if (!notInstalledUsedFonts.Any()) return new List<SerializableFont>();

            return notInstalledUsedFonts.OrderBy(f => f.DownloadUrl == null).Distinct(new SerializableFont.FamilyComparer()).ToList();
        }

        /// <summary>
        /// Redraws the back-brushes. These back-brushes are drawn for all possible states of the keys when none of them
        /// are pressed. This prevents having to render each of these keys every time. However, every time anything
        /// about the definition or style changes, the back-brushes have to be re-rendered.
        /// </summary>
        private void ResetBackBrushes()
        {
            GlobalSettings.StyleDependencyCounter++;

            foreach (var brush in this.backBrushes)
            {
                foreach (var b in brush.Value)
                    b.Value.Dispose();

                brush.Value.Clear();
            }
            this.backBrushes.Clear();

            // Fill the back-brushes.
            foreach (var shift in new[] { false, true })
            {
                this.backBrushes.Add(shift, new Dictionary<bool, Brush>());

                foreach (var caps in new[] { false, true })
                {
                    var bmp = new Bitmap(
                        GlobalSettings.CurrentDefinition.Width,
                        GlobalSettings.CurrentDefinition.Height);
                    var g = Graphics.FromImage(bmp);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Render the background image if set.
                    var cs = GlobalSettings.CurrentStyle;
                    if (cs.BackgroundImageFileName != null && FileHelper.StyleImageExists(cs.BackgroundImageFileName))
                    {
                        g.DrawImage(
                            ImageCache.Get(cs.BackgroundImageFileName),
                            new Rectangle(0, 0, GlobalSettings.CurrentDefinition.Width, GlobalSettings.CurrentDefinition.Height));
                    }

                    // Render the individual keys.
                    foreach (var def in GlobalSettings.CurrentDefinition.Elements)
                    {
                        if (def is KeyboardKeyDefinition) ((KeyboardKeyDefinition)def).Render(g, false, shift, caps);

                        if (def is MouseKeyDefinition) ((MouseKeyDefinition)def).Render(g, false, shift, caps);

                        if (def is MouseScrollDefinition) ((MouseScrollDefinition)def).Render(g, 0);

                        // No need to render mouse speed indicators in backbrush.
                    }

                    this.backBrushes[shift].Add(caps, new TextureBrush(bmp));
                }
            }

            this.Refresh();
        }

        /// <summary>
        /// Opens the load keyboard form.
        /// </summary>
        private void mnuLoadKeyboard_Click(object sender, EventArgs e)
        {
            if (GlobalSettings.UnsavedDefinitionChanges || GlobalSettings.UnsavedStyleChanges)
            {
                var result = MessageBox.Show(
                    "You have unsaved changes. Loading a new keyboard will undo them. Are you sure you want to load a new keyboard?",
                    "Discard changes",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.OK) return;
            }

            this.menuOpen = false;

            using (var manageForm = new LoadKeyboardForm())
            {
                manageForm.DefinitionChanged += (kbDef, kbStyle, globalStyle) =>
                {
                    var backupDef = GlobalSettings.CurrentDefinition;
                    var backupStyle = GlobalSettings.CurrentStyle;

                    var backupCat = GlobalSettings.Settings.LoadedCategory;
                    var backupKb = GlobalSettings.Settings.LoadedKeyboard;
                    var backupKbStyle = GlobalSettings.Settings.LoadedStyle;
                    var backupkbGlobalStyle = GlobalSettings.Settings.LoadedGlobalStyle;

                    // Don't worry about undo history, it will be initialized alter in LoadKeyboard.
                    GlobalSettings.Settings.UpdateDefinition(kbDef, false);
                    GlobalSettings.Settings.UpdateStyle(kbStyle ?? new KeyboardStyle(), false);

                    GlobalSettings.Settings.LoadedCategory = kbDef.Category;
                    GlobalSettings.Settings.LoadedKeyboard = kbDef.Name;
                    GlobalSettings.Settings.LoadedStyle = kbStyle?.Name;
                    GlobalSettings.Settings.LoadedGlobalStyle = globalStyle;

                    try
                    {
                        var missingFonts = this.LoadKeyboard();
                        manageForm.ToggleFontsPanel(missingFonts);
                    }
                    catch (Exception ex)
                    {
                        GlobalSettings.Settings.UpdateDefinition(backupDef, false);
                        GlobalSettings.Settings.UpdateStyle(backupStyle, false);

                        GlobalSettings.Settings.LoadedCategory = backupCat;
                        GlobalSettings.Settings.LoadedKeyboard = backupKb;
                        GlobalSettings.Settings.LoadedStyle = backupKbStyle;
                        GlobalSettings.Settings.LoadedGlobalStyle = backupkbGlobalStyle;

                        this.LoadKeyboard();

                        MessageBox.Show(ex.Message + Environment.NewLine + "Reverted keyboard change.");
                    }
                };

                manageForm.ShowDialog(this);
            }
        }

        /// <summary>
        /// Saves the current definition under its default name.
        /// </summary>
        private void mnuSaveDefinitionAsName_Click(object sender, EventArgs e)
        {
            this.menuOpen = false;

            GlobalSettings.CurrentDefinition.Save();
            GlobalSettings.Settings.LoadedCategory = GlobalSettings.CurrentDefinition.Category;
            GlobalSettings.Settings.LoadedKeyboard = GlobalSettings.CurrentDefinition.Name;
        }

        /// <summary>
        /// Opens a form the save the current definition under a custom name.
        /// </summary>
        private void mnuSaveDefinitionAs_Click(object sender, EventArgs e)
        {
            this.menuOpen = false;

            using (var saveForm = new SaveKeyboardAsForm())
            {
                saveForm.ShowDialog(this);
            }
        }

        #endregion Keyboard loading and saving

        #region Settings

        /// <summary>
        /// Handles the loading of the form, all settings are read, hooks are created and the keyboard is initialized.
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Load the settings
            if (!GlobalSettings.Load())
            {
                MessageBox.Show(
                    this,
                    $"Failed to load the settings: {GlobalSettings.Errors}",
                    "Failed to load settings");
            }

            var savedLocation = new Point(GlobalSettings.Settings.X, GlobalSettings.Settings.Y);
            var isVisibleOnAnyScreen = Screen.AllScreens.Any(s =>
            {
                var area = s.WorkingArea;
                // Require at least a 50x50 visible anchor inside an active screen's working area.
                return area.IntersectsWith(new Rectangle(savedLocation.X, savedLocation.Y, 50, 50));
            });

            if (!isVisibleOnAnyScreen)
            {
                var primaryArea = Screen.PrimaryScreen.WorkingArea;
                savedLocation = new Point(primaryArea.Left + 25, primaryArea.Top + 25);
                GlobalSettings.Settings.X = savedLocation.X;
                GlobalSettings.Settings.Y = savedLocation.Y;
            }

            this.Location = savedLocation;
            var title = GlobalSettings.Settings.WindowTitle;

            this.Text = string.IsNullOrWhiteSpace(title) ? $"NohBoard {Version.Get}" : title;

            _ = this.GetLatestVersion();

            // Load a definition if possible.
            if (GlobalSettings.Settings.LoadedKeyboard != null && GlobalSettings.Settings.LoadedCategory != null)
            {
                try
                {
                    GlobalSettings.Settings.UpdateDefinition(KeyboardDefinition
                        .Load(GlobalSettings.Settings.LoadedCategory, GlobalSettings.Settings.LoadedKeyboard), false);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "There was an error loading the saved keyboard definition file:" +
                        $"{Environment.NewLine}{ex.Message}");
                    GlobalSettings.Settings.LoadedCategory = null;
                    GlobalSettings.Settings.LoadedKeyboard = null;
                }
            }

            // Load a style if possible.
            if (GlobalSettings.CurrentDefinition != null && GlobalSettings.Settings.LoadedStyle != null)
            {
                try
                {
                    GlobalSettings.Settings.UpdateStyle(KeyboardStyle.Load(
                        GlobalSettings.Settings.LoadedStyle,
                        GlobalSettings.Settings.LoadedGlobalStyle), false);
                    this.LoadKeyboard();
                    this.ResetBackBrushes();
                }
                catch
                {
                    var failedStyle = GlobalSettings.Settings.LoadedStyle;
                    GlobalSettings.Settings.LoadedStyle = null;
                    MessageBox.Show(
                        $"Failed to load style {failedStyle}, loading default style.",
                        "Error loading style.");
                }

                // Enable the mouse hook only if there are mouse keys on the screen.
                if (GlobalSettings.CurrentDefinition.Elements.Any(x => !(x is KeyboardKeyDefinition)))
                    HookManager.EnableMouseHook();

                // Enable the keyboard hook only if there are keyboard keys on the screen.
                if (GlobalSettings.CurrentDefinition.Elements.Any(x => x is KeyboardKeyDefinition))
                    HookManager.EnableKeyboardHook();
            }

            this.UpdateTimer.Interval = GlobalSettings.Settings.UpdateInterval;
            this.UpdateTimer.Enabled = true;
            this.KeyCheckTimer.Enabled = true;

            this.Activate();
            this.ApplySettings();
        }

        /// <summary>
        /// Handles the moving of the form. Stores the current position for future use.
        /// </summary>
        private void MainForm_Move(object sender, EventArgs e)
        {
            if (GlobalSettings.Settings != null && this.WindowState == FormWindowState.Normal)
            {
                GlobalSettings.Settings.X = this.Location.X;
                GlobalSettings.Settings.Y = this.Location.Y;
            }
        }

        /// <summary>
        /// Handles the closing of the form. Hooks are disabled and the settings are saved before closing.
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (GlobalSettings.UnsavedDefinitionChanges || GlobalSettings.UnsavedStyleChanges && !CrashHandler.Crashed)
            {
                var result = MessageBox.Show(
                    "You have unsaved changes. If you exit now you will lose them. Are you sure you want to exit?",
                    "Discard changes",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.OK)
                {
                    e.Cancel = true;
                    return;
                }
            }

            HookManager.DisableMouseHook();
            HookManager.DisableKeyboardHook();

            GlobalSettings.Save();
        }

        /// <summary>
        /// Applies the currently stored settings.
        /// </summary>
        private void ApplySettings()
        {
            HookManager.TrapKeyboard = GlobalSettings.Settings.TrapKeyboard;
            HookManager.TrapMouse = GlobalSettings.Settings.TrapMouse;
            HookManager.TrapToggleKeyCode = GlobalSettings.Settings.TrapToggleKeyCode;
            HookManager.ScrollHold = GlobalSettings.Settings.ScrollHold;
            HookManager.PressHold = GlobalSettings.Settings.PressHold;

            var title = GlobalSettings.Settings.WindowTitle;
            this.Text = string.IsNullOrWhiteSpace(title) ? $"NohBoard {Version.Get}" : title;
            this.TopMost = GlobalSettings.Settings.AlwaysOnTop;
            this.mnuAlwaysOnTop.Checked = GlobalSettings.Settings.AlwaysOnTop;

            this.LoadKeyboard();
        }

        /// <summary>
        /// Toggles whether the NohBoard window stays on top of other windows (pinned).
        /// </summary>
        private void mnuAlwaysOnTop_Click(object sender, EventArgs e)
        {
            this.menuOpen = false;
            GlobalSettings.Settings.AlwaysOnTop = this.mnuAlwaysOnTop.Checked;
            this.TopMost = GlobalSettings.Settings.AlwaysOnTop;
            GlobalSettings.Save();
        }

        /// <summary>
        /// Applies the persisted display scale to the window while preserving the keyboard aspect ratio.
        /// </summary>
        private void ApplyWindowScale()
        {
            if (GlobalSettings.CurrentDefinition == null) return;

            var scale = GlobalSettings.Settings?.WindowScale ?? 1.0;
            if (scale <= 0) scale = 1.0;
            scale = Math.Max(MinWindowScale, Math.Min(MaxWindowScale, scale));
            if (GlobalSettings.Settings != null)
            {
                GlobalSettings.Settings.WindowScale = scale;
            }

            var targetW = Math.Max(1, (int)Math.Round(GlobalSettings.CurrentDefinition.Width * scale));
            var targetH = Math.Max(1, (int)Math.Round(GlobalSettings.CurrentDefinition.Height * scale));

            // Keep the window comfortably inside the active monitor (e.g. 14" laptops at 125%-150% DPI).
            var workArea = Screen.FromControl(this).WorkingArea;
            var maxFitW = (int)(workArea.Width * 0.92);
            var maxFitH = (int)(workArea.Height * 0.85);
            if (targetW > maxFitW || targetH > maxFitH)
            {
                var fitScale = Math.Min((double)maxFitW / GlobalSettings.CurrentDefinition.Width, (double)maxFitH / GlobalSettings.CurrentDefinition.Height);
                fitScale = Math.Max(MinWindowScale, fitScale);
                targetW = Math.Max(1, (int)Math.Round(GlobalSettings.CurrentDefinition.Width * fitScale));
                targetH = Math.Max(1, (int)Math.Round(GlobalSettings.CurrentDefinition.Height * fitScale));
            }

            this.ClientSize = new Size(targetW, targetH);
            this.Invalidate();
        }

        /// <summary>
        /// Resets the window display size back to 100% of the keyboard definition size.
        /// </summary>
        private void mnuResetSize_Click(object sender, EventArgs e)
        {
            this.menuOpen = false;
            if (GlobalSettings.CurrentDefinition == null) return;

            GlobalSettings.Settings.WindowScale = 1.0;
            this.ApplyWindowScale();
            GlobalSettings.Save();
        }

        /// <summary>
        /// Keeps the keyboard's aspect ratio locked while the user drags any window corner or edge diagonally.
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SIZING &&
                GlobalSettings.CurrentDefinition != null &&
                this.mnuToggleEditMode != null &&
                !this.mnuToggleEditMode.Checked)
            {
                var def = GlobalSettings.CurrentDefinition;
                if (def.Width > 0 && def.Height > 0)
                {
                    var rect = Marshal.PtrToStructure<RECT>(m.LParam);
                    var ncW = this.Width - this.ClientSize.Width;
                    var ncH = this.Height - this.ClientSize.Height;
                    var aspect = (double)def.Width / def.Height;

                    var minCw = (int)Math.Round(def.Width * MinWindowScale);
                    var maxCw = (int)Math.Round(def.Width * MaxWindowScale);
                    var minCh = (int)Math.Round(def.Height * MinWindowScale);
                    var maxCh = (int)Math.Round(def.Height * MaxWindowScale);

                    var cw = Math.Max(minCw, Math.Min(maxCw, (rect.Right - rect.Left) - ncW));
                    var ch = Math.Max(minCh, Math.Min(maxCh, (rect.Bottom - rect.Top) - ncH));

                    var edge = m.WParam.ToInt32();
                    if (edge == WMSZ_TOP || edge == WMSZ_BOTTOM)
                    {
                        cw = Math.Max(minCw, Math.Min(maxCw, (int)Math.Round(ch * aspect)));
                        ch = (int)Math.Round(cw / aspect);
                    }
                    else
                    {
                        ch = Math.Max(minCh, Math.Min(maxCh, (int)Math.Round(cw / aspect)));
                        cw = (int)Math.Round(ch * aspect);
                    }

                    var newW = cw + ncW;
                    var newH = ch + ncH;

                    if (edge == WMSZ_LEFT || edge == WMSZ_TOPLEFT || edge == WMSZ_BOTTOMLEFT)
                        rect.Left = rect.Right - newW;
                    else
                        rect.Right = rect.Left + newW;

                    if (edge == WMSZ_TOP || edge == WMSZ_TOPLEFT || edge == WMSZ_TOPRIGHT)
                        rect.Top = rect.Bottom - newH;
                    else
                        rect.Bottom = rect.Top + newH;

                    Marshal.StructureToPtr(rect, m.LParam, true);
                    m.Result = (IntPtr)1;
                    return;
                }
            }

            base.WndProc(ref m);
        }

        /// <summary>
        /// Opens the settings form.
        /// </summary>
        private void mnuSettings_Click(object sender, EventArgs e)
        {
            this.menuOpen = false;

            using (var settingsForm = new SettingsForm())
            {
                var result = settingsForm.ShowDialog(this);

                if (result == DialogResult.Cancel)
                    return;

                // Re-initialize with the new settings.
                this.ApplySettings();
            }
        }

        /// <summary>
        /// Populates the main menu. Elements are visible based on which definitions and styles are loaded, and whether
        /// actions on a specifically pointed element are possible.
        /// </summary>
        private void MainMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            this.menuOpen = true;
            this.mnuAlwaysOnTop.Checked = GlobalSettings.Settings.AlwaysOnTop;
            this.mnuResetSize.Enabled = GlobalSettings.CurrentDefinition != null && !this.mnuToggleEditMode.Checked;

            this.mnuSaveDefinition.Enabled = GlobalSettings.CurrentDefinition != null;
            if (GlobalSettings.CurrentDefinition != null)
            {
                this.mnuSaveDefinitionAsName.Text =
                    $"Save &To '{GlobalSettings.CurrentDefinition.Category}/{GlobalSettings.CurrentDefinition.Name}'";

                var mousePos = this.PointToClient(Cursor.Position);
                this.elementUnderCursor =
                    GlobalSettings.CurrentDefinition.Elements.FirstOrDefault(x => x.Inside(mousePos));

                // Set the highlighted definition only if we're in edit mode, and there is not an already selected definition.
                if (this.mnuToggleEditMode.Checked && this.selectedDefinition == null)
                {
                    this.highlightedDefinition = this.elementUnderCursor;
                    this.highlightedDefinition?.StartManipulating(mousePos, false);
                }

                var relevantElement = this.selectedDefinition ?? this.elementUnderCursor;
                this.mnuEditElementStyle.Enabled = relevantElement != null;
                this.mnuElementProperties.Enabled = relevantElement != null;
            }

            // Only allow editing of properties/styles in edit mode.
            this.mnuKeyboardProperties.Visible = this.mnuToggleEditMode.Checked;
            this.mnuUpdateTextPosition.Visible = this.mnuToggleEditMode.Checked;
            this.mnuElementProperties.Visible = this.mnuToggleEditMode.Checked;
            this.mnuEditKeyboardStyle.Visible = this.mnuToggleEditMode.Checked;
            this.mnuEditElementStyle.Visible = this.mnuToggleEditMode.Checked;
            this.MainMenuSep1.Visible = this.mnuToggleEditMode.Checked;

            this.mnuSaveStyleToName.Text = $"Save &To '{GlobalSettings.CurrentStyle.Name}'";
            this.mnuSaveStyleToName.Visible = !GlobalSettings.Settings.LoadedGlobalStyle;
            this.mnuSaveToGlobalStyleName.Text = $"Save To &Global '{GlobalSettings.CurrentStyle.Name}'";
            this.mnuSaveToGlobalStyleName.Enabled = GlobalSettings.CurrentStyle.IsGlobal;
            this.mnuSaveToGlobalStyleName.Visible = GlobalSettings.Settings.LoadedGlobalStyle;

            this.mnuToggleEditMode.Enabled = GlobalSettings.CurrentDefinition != null;

            if (this.latestVersion != null && !this.mnuUpdate.Visible)
            {
                this.mnuUpdate.Text = $"New version available: {this.latestVersion.Format()}";
                this.mnuUpdate.Visible = true;
            }

            this.mnuMoveElement.Visible = this.relevantDefinition != null;

            var highlightedSomething = this.mnuToggleEditMode.Checked && this.relevantDefinition != null;

            // Edit mode related menu items.
            this.mnuAddBoundaryPoint.Visible = highlightedSomething &&
                this.relevantDefinition.RelevantManipulation.Type == ElementManipulationType.MoveEdge;

            this.mnuRemoveBoundaryPoint.Visible = highlightedSomething &&
                this.relevantDefinition.RelevantManipulation.Type == ElementManipulationType.MoveBoundary;

            this.mnuRemoveElement.Visible = highlightedSomething;
            this.mnuAddElement.Visible = this.mnuToggleEditMode.Checked && this.relevantDefinition == null;
        }

        /// <summary>
        /// Handles setting the menu open variable to false when the form loses focus.
        /// </summary>
        private void MainForm_Deactivate(object sender, EventArgs e)
        {
            // Deactivating the form also closes the menu.
            this.menuOpen = false;
        }

        /// <summary>
        /// Exits the application.
        /// </summary>
        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        #endregion Settings

        #region Rendering

        /// <summary>
        /// Paints the keyboard on the screen.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(GlobalSettings.CurrentStyle.BackgroundColor);

            if (GlobalSettings.CurrentDefinition == null || !this.backBrushes.Any())
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            if (!this.mnuToggleEditMode.Checked &&
                GlobalSettings.CurrentDefinition.Width > 0 &&
                GlobalSettings.CurrentDefinition.Height > 0 &&
                (this.ClientSize.Width != GlobalSettings.CurrentDefinition.Width ||
                 this.ClientSize.Height != GlobalSettings.CurrentDefinition.Height))
            {
                var scaleX = (float)this.ClientSize.Width / GlobalSettings.CurrentDefinition.Width;
                var scaleY = (float)this.ClientSize.Height / GlobalSettings.CurrentDefinition.Height;
                e.Graphics.ScaleTransform(scaleX, scaleY);
            }

            // Fill the appropriate back brush.
            e.Graphics.FillRectangle(
                this.backBrushes[KeyboardState.ShiftDown][KeyboardState.CapsActive],
                new Rectangle(0, 0, GlobalSettings.CurrentDefinition.Width, GlobalSettings.CurrentDefinition.Height));

            // Render all keys.
            KeyboardState.CheckKeyHolds(GlobalSettings.Settings.PressHold);
            var kbKeys = KeyboardState.PressedKeys;
            var mouseKeys = MouseState.PressedKeys.Select(k => (int)k).ToList();
            MouseState.CheckKeyHolds(GlobalSettings.Settings.PressHold);
            MouseState.CheckScrollAndMovement();
            var scrollCounts = MouseState.ScrollCounts;
            var allDefs = GlobalSettings.CurrentDefinition.Elements;
            foreach (var def in allDefs)
            {
                this.Render(e.Graphics, def, allDefs, kbKeys, mouseKeys, scrollCounts, false);
            }

            // Draw the element being manipulated
            if (this.currentlyManipulating == null)
            {
                if (this.highlightedDefinition != this.selectedDefinition)
                    // Draw highlighted only if it is not also selected.
                    this.highlightedDefinition?.RenderHighlight(e.Graphics);

                if (this.selectedDefinition != null)
                {
                    this.Render(e.Graphics, this.selectedDefinition, allDefs, kbKeys, mouseKeys, scrollCounts, true);
                    this.selectedDefinition.RenderSelected(e.Graphics);
                }
            }
            else
            {
                this.currentlyManipulating.Value.definition.RenderEditing(e.Graphics);
            }

            base.OnPaint(e);
        }

        /// <summary>
        /// Renders a single element definition.
        /// </summary>
        /// <param name="g">The GDI+ surface to render on.</param>
        /// <param name="def">The element definition to render.</param>
        /// <param name="allDefs">The list of all element definition.</param>
        /// <param name="kbKeys">The list of keyboard keys that are pressed.</param>
        /// <param name="mouseKeys">The list of mouse keys that are pressed.</param>
        /// <param name="scrollCounts">The list of scroll counts.</param>
        /// <param name="scrollCounts">If <c>true</c>, the key will always render, regardless of whether it is
        /// different from the background.</param>
        private void Render(
            Graphics g,
            ElementDefinition def,
            List<ElementDefinition> allDefs,
            IReadOnlyList<int> kbKeys,
            List<int> mouseKeys,
            IReadOnlyList<int> scrollCounts,
            bool alwaysRender)
        {
            if (def is KeyboardKeyDefinition kkDef)
            {
                var pressed = true;
                if (!kkDef.KeyCodes.Any() || !kkDef.KeyCodes.All(kbKeys.Contains)) pressed = false;

                if (kkDef.KeyCodes.Count == 1
                    && allDefs.OfType<KeyboardKeyDefinition>()
                        .Any(d => d.KeyCodes.Count > 1
                        && d.KeyCodes.All(kbKeys.Contains)
                        && d.KeyCodes.ContainsAll(kkDef.KeyCodes))) pressed = false;

                if (!pressed && !alwaysRender) return;

                kkDef.Render(g, pressed, KeyboardState.ShiftDown, KeyboardState.CapsActive);
            }
            if (def is MouseKeyDefinition mkDef)
            {
                var pressed = mouseKeys.Contains(mkDef.KeyCodes.Single());
                if (pressed || alwaysRender)
                    mkDef.Render(g, pressed, KeyboardState.ShiftDown, KeyboardState.CapsActive);
            }
            if (def is MouseScrollDefinition msDef)
            {
                var scrollCount = scrollCounts[msDef.KeyCodes.Single()];
                if (scrollCount > 0 || alwaysRender) msDef.Render(g, scrollCount);
            }
            if (def is MouseSpeedIndicatorDefinition)
            {
                ((MouseSpeedIndicatorDefinition)def).Render(g, MouseState.AverageSpeed);
            }
        }

        /// <summary>
        /// Forces an update if any of the key or mouse states have changed.
        /// </summary>
        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            if (KeyboardState.Updated || MouseState.Updated)
                this.Refresh();
        }

        /// <summary>
        /// Periodically checks that no keys got stuck.
        /// </summary>
        private void KeyCheckTimer_Tick(object sender, EventArgs e)
        {
            MouseState.CheckKeys(GlobalSettings.Settings.PressHold);
            KeyboardState.CheckKeys(GlobalSettings.Settings.PressHold);
        }

        #endregion Rendering

        /// <summary>
        /// Crashes NohBoard, in order to generate a crash log.
        /// This seems strange, but can be an easy way for someone to serialize all their settings into a single file
        /// to be sent for support reasons.
        /// </summary>
        private void mnuGenerateLog_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("This will crash NohBoard in order to generate a log, are you sure you want to do this?", "Generate crash log", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                throw new Exception("A crash log was requested.");
            }
        }
    }
}