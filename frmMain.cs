using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Plugger
{
    public partial class frmMain : Form
    {
        // Keypress delay (in milliseconds) for SendKeys operations
        private int _sendKeysDelay = 50;

        // Additional delay (in milliseconds) between rows
        private int _rowDelay = 100;

        private CancellationTokenSource? _executionCancellationTokenSource;
        private bool _isExecuting = false;

        public frmMain()
        {
            InitializeComponent();

            // Set version label
            var assembly = Assembly.GetExecutingAssembly().GetName();
            var name = assembly.Name ?? "Unknown";
            var version = assembly.Version?.ToString() ?? "Unknown";
            toolStripVersion.Text = $"{name} v{version}";

            InitializeDataView();
            LoadSettings();
            EnsureDefaultMacroPresets();
            PopulatePresetCombo();

            if (Properties.Settings.Default.WindowWidth > 0 && Properties.Settings.Default.WindowHeight > 0)
            {
                this.Width = Properties.Settings.Default.WindowWidth;
                this.Height = Properties.Settings.Default.WindowHeight;
            }
            if (Properties.Settings.Default.WindowX >= 0 && Properties.Settings.Default.WindowY >= 0)
            {
                this.StartPosition = FormStartPosition.Manual;
                this.Location = new Point(Properties.Settings.Default.WindowX, Properties.Settings.Default.WindowY);
            }
        }

        private void InitializeDataView()
        {
            dataGridMain.Columns.Clear();
            dataGridMain.Rows.Clear();
            dataGridMain.Columns.Add("Blank Sheet", "");
            dataGridMain.Rows.Add("");
        }

        private List<MacroPreset> LoadMacroPresets()
        {
            var json = Properties.Settings.Default.MacroPresetsJson;
            if (!string.IsNullOrWhiteSpace(json))
            {
                return JsonSerializer.Deserialize<List<MacroPreset>>(json) ?? new List<MacroPreset>();
            }
            return new List<MacroPreset>();
        }

        private void SaveMacroPresets(List<MacroPreset> presets)
        {
            Properties.Settings.Default.MacroPresetsJson = JsonSerializer.Serialize(presets, new JsonSerializerOptions { WriteIndented = true });
            Properties.Settings.Default.Save();
        }

        private List<MacroPreset> macroPresets = new();

        private void LoadSettings()
        {
            macroPresets = LoadMacroPresets();
        }

        private void SaveSettings()
        {
            Properties.Settings.Default.WindowWidth = this.Width;
            Properties.Settings.Default.WindowHeight = this.Height;
            Properties.Settings.Default.WindowX = this.Location.X;
            Properties.Settings.Default.WindowY = this.Location.Y;
            SaveMacroPresets(macroPresets);
            Properties.Settings.Default.Save();
        }

        private void EnsureDefaultMacroPresets()
        {
            if (macroPresets == null || macroPresets.Count == 0)
            {
                macroPresets = new List<MacroPreset>
                {
                    new MacroPreset { Name = "MotoTRBO CPS Channel Tabular Entry (Basic Mode)", Value =
@"<HOME><SHIFT END><DEL>\NAME<TAB>
<DOWN><DOWN><TAB><TAB><TAB>
<HOME><SHIFT END><DEL>\RX<TAB>
<TAB><TAB>
<HOME><SHIFT END><DEL>\TX<TAB>
<TAB><TAB><TAB><TAB>" },
                    new MacroPreset { Name = "Harris RPM Quick Entry", Value = 
@"\NAME<TAB>
\LONGNAME<TAB>
\TX<TAB>
\RX<TAB>" }
                };
                SaveMacroPresets(macroPresets);
            }
        }

        private void PopulatePresetCombo()
        {
            comboPreset.Items.Clear();
            foreach (var preset in macroPresets)
            {
                comboPreset.Items.Add(preset.Name);
            }
            if (comboPreset.Items.Count > 0)
                comboPreset.SelectedIndex = 0;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveSettings();
            base.OnFormClosing(e);
        }

        // Window selection code
        private IntPtr selectedWindowHandle = IntPtr.Zero;

        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(Point pt);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point lpPoint);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetParent(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        private const int SW_RESTORE = 9;
        private const int SW_SHOW = 5;
        private const uint GA_ROOT = 2;
        private const uint GA_ROOTOWNER = 3;
        private const int GWL_STYLE = -16;
        private const long WS_CHILD = 0x40000000L;

        private IntPtr GetTopLevelWindow(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero) return IntPtr.Zero;

            // First, try to get the root owner window (this handles cases where the window is owned by another window)
            IntPtr rootOwner = GetAncestor(hWnd, GA_ROOTOWNER);
            if (rootOwner != IntPtr.Zero && rootOwner != hWnd)
            {
                return rootOwner;
            }

            // If that doesn't work, get the root window
            IntPtr root = GetAncestor(hWnd, GA_ROOT);
            if (root != IntPtr.Zero)
            {
                return root;
            }

            // Fallback: walk up the parent chain manually
            IntPtr current = hWnd;
            IntPtr parent = GetParent(current);

            while (parent != IntPtr.Zero)
            {
                // Check if current window is a child window
                int style = GetWindowLong(current, GWL_STYLE);
                if ((style & WS_CHILD) == 0)
                {
                    // Not a child window, this might be our top-level window
                    break;
                }

                current = parent;
                parent = GetParent(current);
            }

            return current;
        }

        private void btnSelectWindow_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            lblWindowHandle.Text = "Click any window...";

            // Start a timer to poll for mouse click
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 25;
            timer.Tick += (s, args) =>
            {
                if (Control.MouseButtons == MouseButtons.Left)
                {
                    timer.Stop();
                    GetCursorPos(out Point cursorPos);
                    IntPtr hWnd = WindowFromPoint(cursorPos);

                    // Use the window directly under the mouse cursor
                    selectedWindowHandle = hWnd;

                    // Get window title
                    var windowTitle = new System.Text.StringBuilder(256);
                    GetWindowText(hWnd, windowTitle, windowTitle.Capacity);

                    // Update label with both handles and titles
                    lblWindowHandle.Text = $"Handle: {hWnd} | {windowTitle}";

                    this.WindowState = FormWindowState.Normal;
                    this.Activate();
                }
            };
            timer.Start();
        }

        private async Task<bool> EnsureWindowFocusAsync(CancellationToken cancellationToken)
        {
            toolStripStatusMain.Text = "Attempting to focus target window...";

            if (selectedWindowHandle == IntPtr.Zero)
            {
                toolStripStatusMain.Text = "Error: No window handle";
                return false;
            }

            if (!IsWindow(selectedWindowHandle))
            {
                toolStripStatusMain.Text = "Error: Window no longer exists";
                return false;
            }

            try
            {
                // Simple approach - just set foreground and verify
                toolStripStatusMain.Text = "Setting foreground window...";

                // If window is minimized, restore it
                ShowWindow(selectedWindowHandle, SW_RESTORE);
                await Task.Delay(200, cancellationToken);

                // Set foreground window
                bool focusResult = SetForegroundWindow(selectedWindowHandle);
                await Task.Delay(300, cancellationToken);

                // Verify focus
                IntPtr currentForeground = GetForegroundWindow();
                bool hasFocus = IsWindowOrOwned(selectedWindowHandle, currentForeground);

                toolStripStatusMain.Text = hasFocus ? "Window focused successfully" : $"Focus failed - Current: {currentForeground}, Target: {selectedWindowHandle}";

                return hasFocus;
            }
            catch (Exception ex)
            {
                toolStripStatusMain.Text = $"Focus error: {ex.Message}";
                return false;
            }
        }

        private void btnPaste_Click(object sender, EventArgs e)
        {
            // Clear existing data
            InitializeDataView();

            // Get clipboard text
            string clipboardText = Clipboard.GetText();
            if (string.IsNullOrWhiteSpace(clipboardText))
                return;

            // Split into lines
            var lines = clipboardText
                .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);

            // Parse rows and columns
            var rows = new List<string[]>();
            int maxCols = 0;
            foreach (var line in lines)
            {
                var cols = line.Split('\t');
                rows.Add(cols);
                if (cols.Length > maxCols)
                    maxCols = cols.Length;
            }

            // Clear and set up columns
            dataGridMain.Columns.Clear();
            for (int i = 0; i < maxCols; i++)
            {
                string colName = ((char)('A' + i)).ToString();
                dataGridMain.Columns.Add(colName, colName);
            }

            // Clear and add rows
            dataGridMain.Rows.Clear();
            foreach (var row in rows)
            {
                // Pad row if not enough columns
                var paddedRow = row.Concat(Enumerable.Repeat("", maxCols - row.Length)).ToArray();
                dataGridMain.Rows.Add(paddedRow);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            InitializeDataView();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            int idx = comboPreset.SelectedIndex;
            if (idx >= 0 && idx < macroPresets.Count)
            {
                textMacro.Text = macroPresets[idx].Value;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int idx = comboPreset.SelectedIndex;
            if (idx >= 0 && idx < macroPresets.Count)
            {
                string presetName = macroPresets[idx].Name;
                var result = MessageBox.Show(
                    $"Are you sure you want to delete the preset '{presetName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    macroPresets.RemoveAt(idx);
                    SaveMacroPresets(macroPresets);
                    PopulatePresetCombo();
                    textMacro.Clear();
                }
            }
            else
            {
                MessageBox.Show("Please select a preset to delete.", "No Preset Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSaveNew_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textMacro.Text))
            {
                MessageBox.Show("Please enter a macro before saving.", "No Macro Content", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var inputForm = new Form())
            {
                inputForm.Text = "Save New Preset";
                inputForm.Size = new Size(400, 150);
                inputForm.StartPosition = FormStartPosition.CenterParent;
                inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                inputForm.MaximizeBox = false;
                inputForm.MinimizeBox = false;

                var label = new Label()
                {
                    Text = "Enter a name for the new macro preset:",
                    Location = new Point(12, 15),
                    Size = new Size(360, 20)
                };

                var textBox = new TextBox()
                {
                    Location = new Point(12, 40),
                    Size = new Size(360, 20)
                };

                var okButton = new Button()
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Location = new Point(217, 70),
                    Size = new Size(75, 23)
                };

                var cancelButton = new Button()
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(297, 70),
                    Size = new Size(75, 23)
                };

                inputForm.Controls.AddRange(new Control[] { label, textBox, okButton, cancelButton });
                inputForm.AcceptButton = okButton;
                inputForm.CancelButton = cancelButton;

                if (inputForm.ShowDialog(this) == DialogResult.OK)
                {
                    string presetName = textBox.Text.Trim();

                    if (!string.IsNullOrWhiteSpace(presetName))
                    {
                        // Check if preset name already exists
                        if (macroPresets.Any(p => p.Name.Equals(presetName, StringComparison.OrdinalIgnoreCase)))
                        {
                            var result = MessageBox.Show(
                                $"A preset with the name '{presetName}' already exists. Do you want to overwrite it?",
                                "Preset Exists",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (result == DialogResult.Yes)
                            {
                                // Update existing preset
                                var existing = macroPresets.First(p => p.Name.Equals(presetName, StringComparison.OrdinalIgnoreCase));
                                existing.Value = textMacro.Text;
                            }
                            else
                            {
                                return;
                            }
                        }
                        else
                        {
                            // Add new preset
                            macroPresets.Add(new MacroPreset { Name = presetName, Value = textMacro.Text });
                        }

                        SaveMacroPresets(macroPresets);
                        PopulatePresetCombo();

                        // Select the newly saved/updated preset
                        comboPreset.SelectedIndex = comboPreset.Items.IndexOf(presetName);

                        MessageBox.Show($"Preset '{presetName}' saved successfully.", "Preset Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private bool IsWindowOrOwned(IntPtr target, IntPtr candidate)
        {
            if (target == IntPtr.Zero || candidate == IntPtr.Zero)
                return false;

            // Get the root owner of the candidate window
            IntPtr candidateRootOwner = GetAncestor(candidate, GA_ROOTOWNER);
            IntPtr targetRootOwner = GetAncestor(target, GA_ROOTOWNER);

            // Compare root owners
            return candidateRootOwner == targetRootOwner || candidate == target;
        }

        private async void btnExecute_Click(object sender, EventArgs e)
        {
            if (_isExecuting)
            {
                // Cancel execution
                _executionCancellationTokenSource?.Cancel();
                return;
            }

            // Validate prerequisites
            if (selectedWindowHandle == IntPtr.Zero)
            {
                MessageBox.Show("Please select a target window first.", "No Window Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textMacro.Text))
            {
                MessageBox.Show("Please enter a macro to execute.", "No Macro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridMain.Rows.Count == 0 || (dataGridMain.Rows.Count == 1 && dataGridMain.Rows[0].IsNewRow))
            {
                MessageBox.Show("Please add data to the grid first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _isExecuting = true;
                btnExecute.Text = "Cancel";
                _executionCancellationTokenSource = new CancellationTokenSource();

                toolStripStatusMain.Text = "Starting execution...";
                await ExecuteMacroAsync(_executionCancellationTokenSource.Token);
            }
            catch (OperationCanceledException ex)
            {
                // Use the exception message as the cancellation reason if available
                toolStripStatusMain.Text = !string.IsNullOrWhiteSpace(ex.Message) ? $"Cancelled: {ex.Message}" : "Cancelled";
            }
            catch (Exception ex)
            {
                toolStripStatusMain.Text = "Error occurred";
                MessageBox.Show($"Error during execution: {ex.Message}", "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isExecuting = false;
                btnExecute.Text = "E&xecute";
                toolStripProgressMain.Value = 0;
            }
        }

        private async Task ExecuteMacroAsync(CancellationToken cancellationToken)
        {
            var validRows = dataGridMain.Rows.Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow)
                .ToList();

            toolStripProgressMain.Maximum = validRows.Count;
            toolStripProgressMain.Value = 0;

            toolStripStatusMain.Text = $"Found {validRows.Count} rows to process";
            await Task.Delay(500, cancellationToken); // Brief pause to show status

            // Ensure target window is properly focused before processing each row
            if (!await EnsureWindowFocusAsync(cancellationToken))
            {
                toolStripStatusMain.Text = "Failed to focus target window - stopping";
                throw new OperationCanceledException("Could not focus target window");
            }

            for (int rowIndex = 0; rowIndex < validRows.Count; rowIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var row = validRows[rowIndex];
                toolStripStatusMain.Text = $"Processing row {rowIndex + 1} of {validRows.Count}";

                // Parse and execute macro for this row
                await ExecuteMacroForRow(row, cancellationToken);

                toolStripProgressMain.Value = rowIndex + 1;
                await Task.Delay(_rowDelay, cancellationToken); // Additional delay between rows
            }

            toolStripStatusMain.Text = $"Completed {validRows.Count} rows";
        }

        private async Task ExecuteMacroForRow(DataGridViewRow row, CancellationToken cancellationToken)
        {
            string macroText = textMacro.Text;

            toolStripStatusMain.Text = "Parsing macro commands...";

            // Remove newlines and normalize whitespace
            macroText = Regex.Replace(macroText, @"\s+", " ");

            // Parse macro commands FIRST (before substituting cell values)
            var commands = ParseMacroCommands(macroText);

            // Now substitute cell values in each command
            for (int i = 0; i < commands.Count; i++)
            {
                commands[i] = SubstituteCellValues(commands[i], row);
            }

            toolStripStatusMain.Text = $"Executing {commands.Count} commands...";

            for (int i = 0; i < commands.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var command = commands[i];
                toolStripStatusMain.Text = $"Command {i + 1}/{commands.Count}: {command}";

                // Check window focus before each command
                if (!IsWindowOrOwned(selectedWindowHandle, GetForegroundWindow()))
                {
                    toolStripStatusMain.Text = "Target window lost focus during execution";
                    throw new OperationCanceledException("Target window lost focus");
                }

                await ExecuteCommand(command, cancellationToken);
            }
        }

        private string SubstituteCellValues(string command, DataGridViewRow row)
        {
            // Replace column references (\A, \B, \C, etc.) in individual commands
            return Regex.Replace(command, @"\\([A-Z])", match =>
            {
                char columnChar = match.Groups[1].Value[0];
                int columnIndex = columnChar - 'A';

                if (columnIndex >= 0 && columnIndex < row.Cells.Count)
                {
                    string cellValue = row.Cells[columnIndex].Value?.ToString() ?? "";

                    // For TYPE commands, escape the cell value for SendKeys
                    if (command.StartsWith("TYPE:"))
                    {
                        cellValue = EscapeForSendKeys(cellValue);
                    }

                    return cellValue;
                }
                return "";
            });
        }

        private List<string> ParseMacroCommands(string macroText)
        {
            var commands = new List<string>();
            int position = 0;

            while (position < macroText.Length)
            {
                // Skip whitespace
                while (position < macroText.Length && char.IsWhiteSpace(macroText[position]))
                    position++;

                if (position >= macroText.Length)
                    break;

                if (macroText[position] == '<')
                {
                    // Find the closing >
                    int closePos = macroText.IndexOf('>', position);
                    if (closePos != -1)
                    {
                        string command = macroText.Substring(position + 1, closePos - position - 1);
                        commands.Add(command.Trim());
                        position = closePos + 1;
                    }
                    else
                    {
                        // No closing >, treat as literal text
                        string text = macroText.Substring(position);
                        commands.Add($"TYPE:{text}");
                        break;
                    }
                }
                else
                {
                    // Find the next < or end of string
                    int nextCommand = macroText.IndexOf('<', position);
                    if (nextCommand == -1)
                        nextCommand = macroText.Length;

                    string text = macroText.Substring(position, nextCommand - position).Trim();
                    if (!string.IsNullOrEmpty(text))
                    {
                        commands.Add($"TYPE:{text}");
                    }
                    position = nextCommand;
                }
            }

            return commands;
        }

        private string EscapeForSendKeys(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Escape special SendKeys characters
            return text.Replace("{", "{{")
                      .Replace("}", "}}")
                      .Replace("+", "{+}")
                      .Replace("^", "{^}")
                      .Replace("%", "{%}")
                      .Replace("~", "{~}")
                      .Replace("(", "{(}")
                      .Replace(")", "{)}");
        }

        private async Task ExecuteCommand(string command, CancellationToken cancellationToken)
        {
            if (command.StartsWith("TYPE:"))
            {
                // Type plain text - send the entire escaped text at once
                string text = command.Substring(5);

                // Additional validation to prevent malformed SendKeys syntax
                if (!string.IsNullOrEmpty(text))
                {
                    try
                    {
                        SendKeys.SendWait(text);
                        await Task.Delay(_sendKeysDelay, cancellationToken);
                    }
                    catch (ArgumentException ex)
                    {
                        // Log the problematic text for debugging
                        throw new InvalidOperationException($"SendKeys error with text: '{text}' - {ex.Message}", ex);
                    }
                }
                return;
            }

            // Handle key combinations and special keys
            var keyParts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (keyParts.Length == 1)
            {
                // Single key
                try
                {
                    SendKeys.SendWait($"{{{keyParts[0]}}}");
                    await Task.Delay(_sendKeysDelay, cancellationToken);
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidOperationException($"SendKeys error with command: '{command}' - {ex.Message}", ex);
                }
            }
            else if (keyParts.Length == 2)
            {
                // Modifier + key combination
                string modifier = keyParts[0].ToUpper();
                string key = keyParts[1].ToUpper();

                try
                {
                    switch (modifier)
                    {
                        case "CTRL":
                            // For single characters, don't use braces
                            if (key.Length == 1 && char.IsLetter(key[0]))
                            {
                                SendKeys.SendWait($"^{key}");
                            }
                            else
                            {
                                SendKeys.SendWait($"^{{{key}}}");
                            }
                            break;
                        case "ALT":
                            // For single characters, don't use braces
                            if (key.Length == 1 && char.IsLetter(key[0]))
                            {
                                SendKeys.SendWait($"%{key}");
                            }
                            else
                            {
                                SendKeys.SendWait($"%{{{key}}}");
                            }
                            break;
                        case "SHIFT":
                            // For single characters, don't use braces
                            if (key.Length == 1 && char.IsLetter(key[0]))
                            {
                                SendKeys.SendWait($"+{key}");
                            }
                            else
                            {
                                SendKeys.SendWait($"+{{{key}}}");
                            }
                            break;
                        default:
                            // Handle as separate keys
                            foreach (var part in keyParts)
                            {
                                SendKeys.SendWait($"{{{part}}}");
                                await Task.Delay(_sendKeysDelay, cancellationToken);
                            }
                            break;
                    }
                    await Task.Delay(_sendKeysDelay, cancellationToken);
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidOperationException($"SendKeys error with command: '{command}' - {ex.Message}", ex);
                }
            }
            else
            {
                // Multiple modifiers or complex combination
                string keyString = "";
                for (int i = 0; i < keyParts.Length - 1; i++)
                {
                    switch (keyParts[i].ToUpper())
                    {
                        case "CTRL":
                            keyString += "^";
                            break;
                        case "ALT":
                            keyString += "%";
                            break;
                        case "SHIFT":
                            keyString += "+";
                            break;
                    }
                }

                string finalKey = keyParts[keyParts.Length - 1].ToUpper();
                // For single characters, don't use braces
                if (finalKey.Length == 1 && char.IsLetter(finalKey[0]))
                {
                    keyString += finalKey;
                }
                else
                {
                    keyString += $"{{{finalKey}}}";
                }

                try
                {
                    SendKeys.SendWait(keyString);
                    await Task.Delay(_sendKeysDelay, cancellationToken);
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidOperationException($"SendKeys error with command: '{command}' - {ex.Message}", ex);
                }
            }
        }

        private void toolStripName_Click(object sender, EventArgs e)
        {
            OpenUrlInDefaultBrowser("http://github.com/juniberry/Plugger");
        }

        private void OpenUrlInDefaultBrowser(string url)
        {
            try
            {
                // .NET 8 and Windows: Use Process.Start with UseShellExecute = true
                var psi = new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open URL: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class MacroPreset
    {
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
    }
}
