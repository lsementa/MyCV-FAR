using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static MyCVToolkit.Settings;
using Excel = Microsoft.Office.Interop.Excel;

namespace MyCVToolkit
{
    public partial class SearchForm : Form
    {
        private const string BaseTitle = "Search Users";

        // A search requested before the form is on screen runs once it's shown
        private bool _shown;
        private Action _pendingSearch;

        // Multi-person mode: null = normal first/last name search
        private List<ParsedName> _multiNames;

        // ---------- send keys ----------

        // Keys to send, and how long to wait after each one (ms).
        // The long pause after Backspace gives the name field time to fetch its matches.
        private static readonly string[] SendKeysKeys = { "^v", "{BACKSPACE}", "{TAB}", "{TAB}", "{ENTER}" };
        private static readonly int[] SendKeysWait = { 300, 2000, 300, 300, 0 };

        private Timer _sendKeysTimer;
        private int _countdown;
        private int _step;                 // -1 = counting down, 0+ = index of next key to send
        private IntPtr _sendKeysTarget;
        private string _sendKeysOriginalText;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        public SearchForm()
        {
            InitializeComponent();

            // Add event handlers for enter key search
            TbFirstName.KeyDown += TbName_KeyDown;
            TbLastName.KeyDown += TbName_KeyDown;

            // Double-click a result to insert its Proprietary ID
            DGSearch.CellDoubleClick += (s, ev) => { if (ev.RowIndex >= 0) SearchForm_Insert_Click(s, ev); };

            // Delete key removes the selected row
            DGSearch.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Delete) { ev.Handled = true; SearchForm_Remove_Click(s, ev); }
            };

            // Shade "no match" rows in multi-person results
            DGSearch.DataBindingComplete += DGSearch_DataBindingComplete;
        }

        // On Load
        private void SearchForm_Load(object sender, EventArgs e)
        {
            ClearForm();

            // DataGridView configuration
            DGSearch.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGSearch.RowHeadersVisible = false;
            DGSearch.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGSearch.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            DGSearch.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
        }

        // Runs after Load, once the window is visible
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _shown = true;

            Action pending = _pendingSearch;
            _pendingSearch = null;
            pending?.Invoke();
        }

        private void RunWhenShown(Action action)
        {
            if (_shown) action();
            else _pendingSearch = action;
        }

        // ---------- public entry points (used by the ribbon) ----------

        /// <summary>Normal search: fill the boxes and run it.</summary>
        public void SearchFor(string firstName, string lastName)
        {
            RunWhenShown(() =>
            {
                SetMultiMode(null);
                TbFirstName.Text = firstName ?? "";
                TbLastName.Text = lastName ?? "";

                if (TbFirstName.Text.Length == 0 && TbLastName.Text.Length == 0)
                {
                    DGSearch.DataSource = null;
                    TbFirstName.Focus();
                    return;
                }

                SearchUser();
            });
        }

        /// <summary>Multi-person search: hides the name boxes and searches every name.</summary>
        public void SearchForMany(IEnumerable<ParsedName> names)
        {
            List<ParsedName> list = names.Where(n => !n.IsEmpty).ToList();

            RunWhenShown(() =>
            {
                SetMultiMode(list);
                SearchMany();
            });
        }

        // ---------- mode ----------

        private void SetMultiMode(List<ParsedName> names)
        {
            _multiNames = (names != null && names.Count > 0) ? names : null;
            bool multi = _multiNames != null;

            label1.Visible = !multi;
            label6.Visible = !multi;
            TbFirstName.Visible = !multi;
            TbLastName.Visible = !multi;

            if (multi)
            {
                TbFirstName.Clear();
                TbLastName.Clear();
                Text = $"{BaseTitle} - {_multiNames.Count} selected people";
            }
            else
            {
                Text = BaseTitle;
            }
        }

        // ---------- searching ----------

        // Search button
        private void SearchForm_Search_Click(object sender, EventArgs e)
        {
            if (_multiNames != null) SearchMany();
            else SearchUser();
        }

        // Single first/last name search
        private void SearchUser()
        {
            // Prevent search if both are empty
            if (string.IsNullOrEmpty(TbFirstName.Text) && string.IsNullOrEmpty(TbLastName.Text))
            {
                return;
            }

            string firstname = TbFirstName.Text.Trim();
            string lastname = TbLastName.Text.Trim();

            string query = @"
            SELECT
                [First Name],
                [Last Name],
                [Username],
                [Proprietary ID],
                [Primary Group Descriptor],
                [Computed Name Alphabetical] AS [Full Name]
            FROM [User]
            WHERE [First Name] LIKE @FirstName
              AND [Last Name] LIKE @LastName
            ORDER BY [Last Name], [First Name];
        ";

            FillGrid(query, cmd =>
            {
                // Using LIKE with wildcards for partial matching
                cmd.Parameters.AddWithValue("@FirstName", "%" + firstname + "%");
                cmd.Parameters.AddWithValue("@LastName", "%" + lastname + "%");
            });
        }

        // Several people at once. Every selected name gets at least one row;
        // names with no match show blank user columns.
        private void SearchMany()
        {
            if (_multiNames == null || _multiNames.Count == 0) return;

            var values = new StringBuilder();
            for (int i = 0; i < _multiNames.Count; i++)
            {
                if (i > 0) values.Append(",\n                ");
                values.Append($"(@o{i}, @s{i}, @f{i}, @l{i})");
            }

            string query = $@"
            SELECT
                s.[Searched For],
                u.[First Name],
                u.[Last Name],
                u.[Username],
                u.[Proprietary ID],
                u.[Primary Group Descriptor],
                u.[Computed Name Alphabetical] AS [Full Name]
            FROM (VALUES
                {values}
            ) AS s(Ord, [Searched For], FirstPattern, LastPattern)
            LEFT JOIN [User] u
                ON  u.[First Name] LIKE s.FirstPattern
                AND u.[Last Name]  LIKE s.LastPattern
            ORDER BY s.Ord, u.[Last Name], u.[First Name];
        ";

            FillGrid(query, cmd =>
            {
                for (int i = 0; i < _multiNames.Count; i++)
                {
                    ParsedName n = _multiNames[i];
                    string label = n.First.Length == 0 ? n.Last : $"{n.First} {n.Last}";

                    cmd.Parameters.Add("@o" + i, SqlDbType.Int).Value = i;
                    cmd.Parameters.Add("@s" + i, SqlDbType.NVarChar, 255).Value = label;
                    cmd.Parameters.Add("@f" + i, SqlDbType.NVarChar, 255).Value = "%" + n.First + "%";
                    cmd.Parameters.Add("@l" + i, SqlDbType.NVarChar, 255).Value = "%" + n.Last + "%";
                }
            });
        }

        // Shared: connect, run the query, bind the grid
        private void FillGrid(string query, Action<SqlCommand> addParameters)
        {
            Cursor previous = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                // Load settings
                UserSettings settings = Settings.LoadUserSettingsFromXml();
                // Decrypt password
                string password = EncryptionHelper.DecryptString(settings.Password);

                // Connection string
                string connectionString = $"Server={settings.Server};Database={settings.Database};User ID={settings.Username};Password={password};Connection Timeout=5;";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    addParameters(cmd);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    conn.Open();
                    adapter.Fill(dt);

                    DGSearch.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = previous;
            }
        }

        // Light red background for selected names that matched nobody
        private void DGSearch_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (!DGSearch.Columns.Contains("Searched For") || !DGSearch.Columns.Contains("Proprietary ID")) return;

            foreach (DataGridViewRow row in DGSearch.Rows)
            {
                object id = row.Cells["Proprietary ID"].Value;
                if (id == null || id == DBNull.Value)
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
            }
        }

        // ---------- insert into Excel ----------

        // Insert the selected row's Proprietary ID into the active Excel cell
        private void SearchForm_Insert_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = DGSearch.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Select a user in the results first.", "Insert",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = Convert.ToString(row.Cells["Proprietary ID"].Value)?.Trim();
            if (string.IsNullOrEmpty(id)) return;   // e.g. a "no match" row

            try
            {
                Excel.Range cell = Globals.ThisAddIn.Application.ActiveCell;
                if (cell == null)
                {
                    MessageBox.Show("Select a cell in the worksheet first.", "Insert",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                cell.Value2 = id;
            }
            catch (System.Runtime.InteropServices.COMException)
            {
                // Excel refuses writes while a cell is being edited or the sheet is protected
                MessageBox.Show("Excel is busy. Finish editing the cell (press Enter or Esc), " +
                                "or unprotect the sheet, then try again.", "Insert",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---------- clear / close ----------

        // Clear function
        private void ClearForm()
        {
            SetMultiMode(null);

            TbFirstName.Clear();
            TbLastName.Clear();

            // Clear DatagridView
            DGSearch.DataSource = null;
        }

        // Clear button
        private void SearchForm_Clear_Click(object sender, EventArgs e)
        {
            ClearForm();
            TbFirstName.Focus();
        }

        // Close button
        private void SearchForm_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Search user if Enter key is pressed
        private void TbName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchUser();
            }
        }

        // Insert every Proprietary ID in the results, going down from the active Excel cell
        private void SearchForm_InsertAll_Click(object sender, EventArgs e)
        {
            if (DGSearch.Rows.Count == 0 || !DGSearch.Columns.Contains("Proprietary ID"))
            {
                MessageBox.Show("There are no results to insert.", "Insert All",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // In grid order (respects any column sorting). "No match" rows stay blank so the list lines up.
            List<string> ids = DGSearch.Rows.Cast<DataGridViewRow>()
                .Select(r => Convert.ToString(r.Cells["Proprietary ID"].Value)?.Trim() ?? "")
                .ToList();

            if (ids.All(string.IsNullOrEmpty))
            {
                MessageBox.Show("None of the results have a Proprietary ID.", "Insert All",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Multi-person search: warn if someone matched more than one user (rows won't line up)
            if (DGSearch.Columns.Contains("Searched For"))
            {
                bool multipleMatches = DGSearch.Rows.Cast<DataGridViewRow>()
                    .GroupBy(r => Convert.ToString(r.Cells["Searched For"].Value))
                    .Any(g => g.Count() > 1);

                if (multipleMatches &&
                    MessageBox.Show("Some people matched more than one user, so the inserted IDs won't line up " +
                                    "one-to-one with your list.\n\nInsert all of them anyway?", "Insert All",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;
            }

            try
            {
                Excel.Application app = Globals.ThisAddIn.Application;
                Excel.Range start = app.ActiveCell;
                if (start == null)
                {
                    MessageBox.Show("Select a cell in the worksheet first.", "Insert All",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Excel.Range target = start.Resize[ids.Count, 1];

                // Don't silently overwrite existing data
                if (app.WorksheetFunction.CountA(target) > 0 &&
                    MessageBox.Show($"{target.Address[false, false]} already has data. Overwrite it?", "Insert All",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                // Write in one call (much faster than cell by cell)
                object[,] data = new object[ids.Count, 1];
                for (int i = 0; i < ids.Count; i++)
                    data[i, 0] = ids[i].Length == 0 ? null : ids[i];

                target.Value2 = data;
                target.Select();
            }
            catch (System.Runtime.InteropServices.COMException)
            {
                MessageBox.Show("Excel is busy. Finish editing the cell (press Enter or Esc), " +
                                "or unprotect the sheet, then try again.", "Insert All",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---------- search selected (shared by this button and the ribbon) ----------

        private const int MaxPeople = 500;   // keeps the SQL under the 2,100 parameter limit

        /// <summary>
        /// Reads names from the Excel selection and searches them: one name = normal search,
        /// several = multi-person search. Returns false if nothing usable was selected.
        /// </summary>
        public bool SearchSelected()
        {
            List<ParsedName> names;
            bool truncated;

            try
            {
                names = Functions.GetSelectedNames(Globals.ThisAddIn.Application, MaxPeople, out truncated);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read the selection: " + ex.Message, "Search Selected",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (names.Count == 0) return false;

            if (truncated)
            {
                MessageBox.Show($"Only the first {MaxPeople} rows will be searched.", "Search Selected",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (names.Count == 1)
                SearchFor(names[0].First, names[0].Last);
            else
                SearchForMany(names);

            return true;
        }

        // Search Selected button on the form
        private void SearchForm_SearchSelected_Click(object sender, EventArgs e)
        {
            if (!SearchSelected())
            {
                MessageBox.Show("Select one or more names in the worksheet first.", "Search Selected",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Remove the selected row from the results
        private void SearchForm_Remove_Click(object sender, EventArgs e)
        {
            if (!(DGSearch.DataSource is DataTable dt) || DGSearch.SelectedRows.Count == 0) return;

            int index = DGSearch.SelectedRows.Cast<DataGridViewRow>().Min(r => r.Index);

            List<DataRow> rows = DGSearch.SelectedRows.Cast<DataGridViewRow>()
                .Select(r => (r.DataBoundItem as DataRowView)?.Row)
                .Where(r => r != null)
                .ToList();

            foreach (DataRow row in rows)
                dt.Rows.Remove(row);

            // Select the row that moved into the removed one's place
            if (DGSearch.Rows.Count > 0)
            {
                int next = Math.Min(index, DGSearch.Rows.Count - 1);
                DGSearch.CurrentCell = DGSearch.Rows[next].Cells[0];
            }
        }

        // Copy the full name of the selected row to the clipboard
        private void BtnCopyFull_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = DGSearch.CurrentRow;
            if (row == null || !DGSearch.Columns.Contains("Full Name"))
            {
                MessageBox.Show("Select a user in the results first.", "Copy Full Name",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fullName = Convert.ToString(row.Cells["Full Name"].Value)?.Trim();
            if (string.IsNullOrEmpty(fullName)) return;   // e.g. a "no match" row

            try
            {
                Clipboard.SetText(fullName);
                FlashButton(BtnCopyFull, "Copied!");
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                // Another app is holding the clipboard
                MessageBox.Show("The clipboard is busy. Try again.", "Copy Full Name",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Briefly change a button's text as feedback, then put it back
        private static void FlashButton(Button button, string text)
        {
            string original = button.Text;
            button.Text = text;

            var timer = new Timer { Interval = 1200 };
            timer.Tick += (s, ev) =>
            {
                timer.Stop();
                timer.Dispose();
                if (!button.IsDisposed) button.Text = original;
            };
            timer.Start();
        }

        // Count down 5..1 on the button, then type into whatever window has focus.
        // Clicking again (during countdown or sending) cancels.
        private void BtnSendKeys_Click(object sender, EventArgs e)
        {
            if (_sendKeysTimer != null)
            {
                StopSendKeys();
                return;
            }

            _sendKeysOriginalText = BtnSendKeys.Text;
            _countdown = 5;
            _step = -1;
            BtnSendKeys.Text = _countdown.ToString();

            _sendKeysTimer = new Timer { Interval = 1000 };
            _sendKeysTimer.Tick += SendKeysTimer_Tick;
            _sendKeysTimer.Start();
        }

        // Always runs on the form's thread (WinForms Timer), so touching controls is safe
        private void SendKeysTimer_Tick(object sender, EventArgs e)
        {
            // Countdown phase
            if (_step < 0)
            {
                _countdown--;
                if (_countdown > 0)
                {
                    BtnSendKeys.Text = _countdown.ToString();
                    return;
                }

                // Safety: don't type into this form or Excel if you didn't switch windows
                _sendKeysTarget = GetForegroundWindow();
                if (_sendKeysTarget == this.Handle ||
                    _sendKeysTarget == new IntPtr(Globals.ThisAddIn.Application.Hwnd))
                {
                    StopSendKeys();
                    MessageBox.Show("Click into the target window before the countdown ends.", "Send Keys",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _step = 0;
                BtnSendKeys.Text = "Sending...";
            }

            // Sending phase: stop if you clicked away, so keys don't land somewhere else
            if (GetForegroundWindow() != _sendKeysTarget)
            {
                StopSendKeys();
                return;
            }

            SendKeys.SendWait(SendKeysKeys[_step]);
            int wait = SendKeysWait[_step];
            _step++;

            if (_step >= SendKeysKeys.Length)
            {
                StopSendKeys();
                return;
            }

            _sendKeysTimer.Interval = Math.Max(wait, 1);   // wait before the next key
        }

        private void StopSendKeys()
        {
            if (_sendKeysTimer == null) return;

            _sendKeysTimer.Stop();
            _sendKeysTimer.Dispose();
            _sendKeysTimer = null;
            _step = -1;
            BtnSendKeys.Text = _sendKeysOriginalText;
        }
    }
}