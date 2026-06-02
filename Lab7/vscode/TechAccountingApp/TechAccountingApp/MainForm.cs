using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FastReport;

namespace TechAccountingApp
{
    public partial class MainForm : Form
    {
        private string _connString;
        private string _userRole;
        private Dictionary<string, SqlDataAdapter> _adapters = new Dictionary<string, SqlDataAdapter>();
        private DataSet _ds = new DataSet();

        private Color primaryColor = Color.FromArgb(0, 120, 215);
        private Color hoverColor = Color.FromArgb(50, 150, 250);
        private Color dangerColor = Color.FromArgb(231, 76, 60);
        private Color dangerHoverColor = Color.FromArgb(255, 107, 129);
        private Color outlineBtnColor = Color.FromArgb(245, 246, 248);

        public MainForm(string connStr, string role)
        {
            InitializeComponent();
            _connString = connStr;
            _userRole = role;
            this.WindowState = FormWindowState.Maximized;

            ApplyUserRights();
            ApplyModernStyle();

            if (this.Controls.Find("btnSearch", true).FirstOrDefault() is Button searchBtn)
            {
                searchBtn.Click += btnSearch_Click;
            }
        }

        private void ApplyUserRights()
        {
            if (_userRole != "Admin")
            {
                btnDelete.Visible = false;
                btnRefresh.Visible = false;
                btnInsert.Visible = false;
                btnEdit.Visible = false;
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadTablesFromDatabase();
        }

        private void LoadTablesFromDatabase()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    conn.Open();
                    string query = @"
                        SELECT TABLE_NAME 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_TYPE = 'BASE TABLE' 
                        AND TABLE_NAME NOT IN ('sysdiagrams')";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    List<string> tableNames = new List<string>();
                    while (reader.Read()) tableNames.Add(reader["TABLE_NAME"].ToString());
                    reader.Close();

                    tabControl1.TabPages.Clear();
                    _adapters.Clear();
                    _ds.Tables.Clear();

                    foreach (string tableName in tableNames) CreateTabPageForTable(tableName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка структури бази: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateTabPageForTable(string tableName)
        {
            TabPage page = new TabPage(tableName);
            page.BackColor = Color.White;

            DataGridView dgv = new DataGridView();
            dgv.Name = "dgv_" + tableName;
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            bool isAdmin = (_userRole == "Admin");
            dgv.AllowUserToAddRows = isAdmin;
            dgv.ReadOnly = !isAdmin;

            dgv.DataBindingComplete += (sender, e) =>
            {
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    string colName = col.Name.ToUpper();
                    string headerText = col.HeaderText.ToUpper();
                    if (colName.Contains("ID") || colName.Contains("ІД") || headerText.Contains("ID") || headerText.Contains("ІД"))
                    {
                        col.Visible = false;
                    }
                }
            };

            SqlDataAdapter adapter = new SqlDataAdapter($"SELECT * FROM {tableName}", _connString);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            DataTable dt = new DataTable(tableName);
            adapter.Fill(dt);

            _adapters.Add(tableName, adapter);
            _ds.Tables.Add(dt);

            dgv.DataSource = dt;
            StyleDataGridView(dgv);

            page.Controls.Add(dgv);
            tabControl1.TabPages.Add(page);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (tabControl1.SelectedTab == null) return;

                string currentTable = tabControl1.SelectedTab.Text;
                DataTable dt = _ds.Tables[currentTable];

                TextBox txtSearch = this.Controls.Find("txtSearch", true).FirstOrDefault() as TextBox;
                if (txtSearch == null) return;

                string searchText = txtSearch.Text.Trim();

                if (string.IsNullOrEmpty(searchText))
                {
                    dt.DefaultView.RowFilter = string.Empty;
                    return;
                }

                List<string> filters = new List<string>();
                foreach (DataColumn col in dt.Columns)
                {
                    filters.Add($"CONVERT([{col.ColumnName}], 'System.String') LIKE '%{searchText}%'");
                }

                dt.DefaultView.RowFilter = string.Join(" OR ", filters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при пошуку: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (_userRole != "Admin")
            {
                MessageBox.Show("У вас немає прав для додавання записів!", "Доступ обмежено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (tabControl1.SelectedTab == null) return;
                string currentTable = tabControl1.SelectedTab.Text;
                DataTable dt = _ds.Tables[currentTable];
                DataGridView dgv = tabControl1.SelectedTab.Controls[0] as DataGridView;

                using (Form prompt = new Form())
                {
                    prompt.Width = 350;
                    prompt.Height = 180;
                    prompt.Text = "Вибір ID";
                    prompt.StartPosition = FormStartPosition.CenterParent;
                    prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                    prompt.MaximizeBox = false;
                    prompt.MinimizeBox = false;

                    Label textLabel = new Label() { Left = 20, Top = 20, Width = 300, Text = "Оберіть тип генерації ID:" };
                    RadioButton rbAuto = new RadioButton() { Left = 20, Top = 45, Width = 140, Text = "Автоматично", Checked = true };
                    RadioButton rbManual = new RadioButton() { Left = 160, Top = 45, Width = 140, Text = "Вручну з наявних" };
                    ComboBox cmbIds = new ComboBox() { Left = 20, Top = 75, Width = 290, Visible = false };
                    Button confirmation = new Button() { Text = "ОК", Left = 210, Width = 100, Top = 75, DialogResult = DialogResult.OK };

                    rbManual.CheckedChanged += (s, ev) =>
                    {
                        cmbIds.Visible = rbManual.Checked;
                        if (rbManual.Checked)
                        {
                            cmbIds.Items.Clear();
                            foreach (DataGridViewRow r in dgv.Rows)
                            {
                                if (r.IsNewRow || r.Cells[0].Value == null) continue;
                                string idVal = r.Cells[0].Value.ToString();
                                if (!cmbIds.Items.Contains(idVal)) cmbIds.Items.Add(idVal);
                            }
                            if (cmbIds.Items.Count > 0) cmbIds.SelectedIndex = 0;
                            confirmation.Top = 110;
                            prompt.Height = 210;
                        }
                        else
                        {
                            confirmation.Top = 75;
                            prompt.Height = 180;
                        }
                    };

                    prompt.Controls.Add(textLabel);
                    prompt.Controls.Add(rbAuto);
                    prompt.Controls.Add(rbManual);
                    prompt.Controls.Add(cmbIds);
                    prompt.Controls.Add(confirmation);
                    prompt.AcceptButton = confirmation;

                    if (prompt.ShowDialog() == DialogResult.OK)
                    {
                        object selectedId = null;

                        if (rbAuto.Checked)
                        {
                            if (dt.Columns[0].DataType == typeof(string))
                                selectedId = GenerateNextStringId(dgv, 0);
                            else
                                selectedId = GenerateNextIntId(dgv, 0);
                        }
                        else
                        {
                            if (cmbIds.SelectedItem == null)
                            {
                                MessageBox.Show("ID не обрано!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            if (dt.Columns[0].DataType == typeof(int))
                                selectedId = Convert.ToInt32(cmbIds.SelectedItem);
                            else
                                selectedId = cmbIds.SelectedItem.ToString();
                        }

                        using (DynamicEditFormCustom f = new DynamicEditFormCustom(dt))
                        {
                            if (f.ShowDialog() == DialogResult.OK)
                            {
                                DataRow newRow = dt.NewRow();

                                try
                                {
                                    newRow[0] = selectedId;
                                }
                                catch { /* Пропускаємо, якщо поле є IDENTITY на стороні SQL Server */ }

                                bool conversionSuccess = true;
                                foreach (var entry in f.RecordData)
                                {
                                    if (dt.Columns.Contains(entry.Key) && dt.Columns[entry.Key] != dt.Columns[0])
                                    {
                                        if (string.IsNullOrWhiteSpace(entry.Value))
                                        {
                                            newRow[entry.Key] = DBNull.Value;
                                        }
                                        else
                                        {
                                            try
                                            {
                                                Type targetType = dt.Columns[entry.Key].DataType;
                                                if (targetType == typeof(DateTime))
                                                {
                                                    newRow[entry.Key] = DateTime.Parse(entry.Value);
                                                }
                                                else
                                                {
                                                    newRow[entry.Key] = Convert.ChangeType(entry.Value, targetType);
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                MessageBox.Show($"Некоректний формат для поля '{entry.Key}': {ex.Message}", "Помилка типізації", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                conversionSuccess = false;
                                                break;
                                            }
                                        }
                                    }
                                }

                                if (!conversionSuccess) return;

                                try
                                {
                                    dt.Rows.Add(newRow);
                                    if (_adapters.ContainsKey(currentTable))
                                    {
                                        _adapters[currentTable].Update(_ds.Tables[currentTable]);
                                        MessageBox.Show($"Запис успішно додано в '{currentTable}'!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // Обов'язковий локальний Rollback, щоб білий рядок не зависав у таблиці
                                    if (dt.Rows.Contains(newRow[0]) || dt.Rows.Cast<DataRow>().Contains(newRow))
                                    {
                                        dt.Rows.Remove(newRow);
                                    }
                                    MessageBox.Show("Помилка збереження в базу даних: " + ex.Message, "Помилка СУБД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при додаванні: " + ex.Message, "Критична помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_userRole != "Admin")
            {
                MessageBox.Show("У вас немає прав для редагування записів!", "Доступ обмежено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridView dgv = null;
                if (tabControl1.SelectedTab != null && tabControl1.SelectedTab.Controls.Count > 0)
                {
                    foreach (Control c in tabControl1.SelectedTab.Controls) if (c is DataGridView) dgv = (DataGridView)c;
                }

                if (dgv?.CurrentRow == null || dgv.CurrentRow.IsNewRow)
                {
                    MessageBox.Show("Виберіть рядок для редагування", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DataRow row = ((DataRowView)dgv.CurrentRow.DataBoundItem).Row;
                DataTable dt = row.Table;
                string currentTable = tabControl1.SelectedTab.Text;

                // Зберігаємо старі значення на випадок відкату помилки бази даних
                Dictionary<string, object> originalValues = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    originalValues[col.ColumnName] = row[col.ColumnName];
                }

                using (DynamicEditFormCustom f = new DynamicEditFormCustom(dt, row))
                {
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        bool conversionSuccess = true;
                        foreach (var entry in f.RecordData)
                        {
                            if (dt.Columns.Contains(entry.Key))
                            {
                                if (string.IsNullOrWhiteSpace(entry.Value))
                                {
                                    row[entry.Key] = DBNull.Value;
                                }
                                else
                                {
                                    try
                                    {
                                        Type targetType = dt.Columns[entry.Key].DataType;
                                        if (targetType == typeof(DateTime))
                                        {
                                            row[entry.Key] = DateTime.Parse(entry.Value);
                                        }
                                        else
                                        {
                                            row[entry.Key] = Convert.ChangeType(entry.Value, targetType);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show($"Некоректний формат для поля '{entry.Key}': {ex.Message}", "Помилка формату", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        conversionSuccess = false;
                                        break;
                                    }
                                }
                            }
                        }

                        if (!conversionSuccess)
                        {
                            // Локальний відкат до базових значень форми
                            foreach (var kvp in originalValues) row[kvp.Key] = kvp.Value;
                            return;
                        }

                        try
                        {
                            if (_adapters.ContainsKey(currentTable))
                            {
                                _adapters[currentTable].Update(_ds.Tables[currentTable]);
                                MessageBox.Show($"Дані таблиці '{currentTable}' успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception ex)
                        {
                            // Відкат назад, якщо база даних відхилила UPDATE запит
                            foreach (var kvp in originalValues) row[kvp.Key] = kvp.Value;
                            MessageBox.Show("Помилка бази даних при оновленні: " + ex.Message, "Помилка СУБД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при редагуванні: " + ex.Message, "Критична помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateNextStringId(DataGridView dgv, int colIndex)
        {
            string prefix = "ID_";
            int maxNum = 0;
            int numLength = 3;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow || row.Cells[colIndex].Value == null || row.Cells[colIndex].Value == DBNull.Value) continue;

                string val = row.Cells[colIndex].Value.ToString();
                string p = new string(val.TakeWhile(c => !char.IsDigit(c)).ToArray());
                string n = new string(val.SkipWhile(c => !char.IsDigit(c)).ToArray());

                if (!string.IsNullOrEmpty(p)) prefix = p;

                if (int.TryParse(n, out int num))
                {
                    if (num > maxNum) maxNum = num;
                    if (n.Length > 0) numLength = n.Length;
                }
            }
            return prefix + (maxNum + 1).ToString("D" + numLength);
        }

        private int GenerateNextIntId(DataGridView dgv, int colIndex)
        {
            int maxNum = 0;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow || row.Cells[colIndex].Value == null || row.Cells[colIndex].Value == DBNull.Value) continue;
                if (int.TryParse(row.Cells[colIndex].Value.ToString(), out int num))
                {
                    if (num > maxNum) maxNum = num;
                }
            }
            return maxNum + 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_userRole != "Admin") return;

            try
            {
                if (tabControl1.SelectedTab == null) return;

                string currentTable = tabControl1.SelectedTab.Text;
                if (_adapters.ContainsKey(currentTable))
                {
                    _adapters[currentTable].Update(_ds.Tables[currentTable]);
                    MessageBox.Show($"Дані таблиці '{currentTable}' успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_userRole != "Admin") return;

            if (tabControl1.SelectedTab == null) return;
            DataGridView dgv = tabControl1.SelectedTab.Controls.Count > 0 ? tabControl1.SelectedTab.Controls[0] as DataGridView : null;
            if (dgv != null && dgv.CurrentRow != null && !dgv.CurrentRow.IsNewRow)
            {
                var result = MessageBox.Show("Видалити цей рядок?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        dgv.Rows.Remove(dgv.CurrentRow);
                        string currentTable = tabControl1.SelectedTab.Text;
                        if (_adapters.ContainsKey(currentTable)) _adapters[currentTable].Update(_ds.Tables[currentTable]);
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        MessageBox.Show("Цей запис не можна видалити (існує активний зв'язок з іншою таблицею).", "Помилка цілісності", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnRefresh_Click(null, null);
                    }
                    catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _ds.Clear();
            foreach (var item in _adapters) item.Value.Fill(_ds.Tables[item.Key]);
        }

        private void btnChangeUser_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form form1 = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.Name == "Form1");
            if (form1 != null) form1.Show();
            else this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e) { Application.Exit(); }

        private void btnReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (tabControl1.SelectedTab == null) return;
                string currentTable = tabControl1.SelectedTab.Text;
                string reportFileName = $"Report_{currentTable}.frx";
                string reportPath = System.IO.Path.Combine(Application.StartupPath, reportFileName);

                using (Report report = new Report())
                {
                    if (!System.IO.File.Exists(reportPath))
                    {
                        DialogResult res = MessageBox.Show($"Шаблон звіту '{reportFileName}' не знайдено.\nБажаєте створити його зараз?", "Створення шаблону", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (res == DialogResult.Yes)
                        {
                            if (_ds.Tables.Contains(currentTable))
                            {
                                report.RegisterData(_ds.Tables[currentTable], currentTable);
                                report.GetDataSource(currentTable).Enabled = true;
                            }
                            report.FileName = reportPath;
                            report.Design();
                        }
                        return;
                    }
                    report.Load(reportPath);
                    if (_ds.Tables.Contains(currentTable))
                    {
                        report.RegisterData(_ds.Tables[currentTable], currentTable);
                        report.GetDataSource(currentTable).Enabled = true;
                    }
                    report.Show();
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка звіту: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ApplyModernStyle()
        {
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn) StyleButton(btn);
                if (ctrl is TextBox txt) StyleTextBox(txt);
                if (ctrl is Panel pnl)
                {
                    pnl.BackColor = Color.White;
                    foreach (Control pnlCtrl in pnl.Controls)
                    {
                        if (pnlCtrl is Button pnlBtn) StyleButton(pnlBtn);
                        if (pnlCtrl is TextBox pnlTxt) StyleTextBox(pnlTxt);
                    }
                }
            }

            if (tabControl1 != null)
            {
                tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
                tabControl1.ItemSize = new Size(160, 40);
                tabControl1.SizeMode = TabSizeMode.Fixed;
                tabControl1.DrawItem += TabControl1_DrawItem;
            }
        }

        private void TabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tab = sender as TabControl;
            Graphics g = e.Graphics;
            TabPage page = tab.TabPages[e.Index];
            Rectangle bounds = tab.GetTabRect(e.Index);

            bool isSelected = (e.State == DrawItemState.Selected);
            Brush bgBrush = isSelected ? new SolidBrush(Color.White) : new SolidBrush(Color.FromArgb(230, 232, 235));
            g.FillRectangle(bgBrush, bounds);

            Brush textBrush = isSelected ? new SolidBrush(primaryColor) : new SolidBrush(Color.DimGray);
            Font tabFont = new Font("Segoe UI", 11F, isSelected ? FontStyle.Bold : FontStyle.Regular);

            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(page.Text, tabFont, textBrush, bounds, sf);

            if (isSelected) g.FillRectangle(new SolidBrush(primaryColor), bounds.X, bounds.Bottom - 4, bounds.Width, 4);
        }

        private void StyleTextBox(TextBox txt)
        {
            txt.Font = new Font("Segoe UI", 12F);
            txt.BorderStyle = BorderStyle.FixedSingle;
        }

        private void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 45;

            if (btn.Name.Contains("Delete") || btn.Name.Contains("Exit"))
            {
                btn.BackColor = dangerColor;
                btn.ForeColor = Color.White;
                btn.MouseEnter += (s, e) => btn.BackColor = dangerHoverColor;
                btn.MouseLeave += (s, e) => btn.BackColor = dangerColor;
            }
            else if (btn.Name.Contains("Change") || btn.Name.Contains("Refresh"))
            {
                btn.BackColor = outlineBtnColor;
                btn.ForeColor = Color.FromArgb(64, 64, 64);
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.LightGray;
                btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(230, 230, 230);
                btn.MouseLeave += (s, e) => btn.BackColor = outlineBtnColor;
            }
            else
            {
                btn.BackColor = primaryColor;
                btn.ForeColor = Color.White;
                btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
                btn.MouseLeave += (s, e) => btn.BackColor = primaryColor;
            }
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(235, 235, 235);

            dgv.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 100, 100);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 10, 5, 10);
            dgv.ColumnHeadersHeight = 50;

            dgv.RowTemplate.Height = 40;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
        }
    }

    public class DynamicEditFormCustom : Form
    {
        public Dictionary<string, string> RecordData { get; private set; } = new Dictionary<string, string>();
        private Dictionary<string, ComboBox> _controls = new Dictionary<string, ComboBox>();

        public DynamicEditFormCustom(DataTable dt, DataRow row = null)
        {
            this.Width = 420;
            this.Text = row == null ? "Додавання запису" : "Редагування запису";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Segoe UI", 10F);

            int top = 20;
            foreach (DataColumn col in dt.Columns)
            {
                if (col == dt.Columns[0] && row == null) continue;

                string colName = col.ColumnName;
                Label lbl = new Label() { Left = 20, Top = top, Width = 150, Text = colName, AutoSize = true };
                ComboBox cmb = new ComboBox() { Left = 180, Top = top, Width = 200, DropDownStyle = ComboBoxStyle.DropDown };

                var uniqueValues = dt.AsEnumerable()
                                     .Select(r => r[colName]?.ToString())
                                     .Where(v => !string.IsNullOrEmpty(v))
                                     .Distinct()
                                     .ToArray();
                cmb.Items.AddRange(uniqueValues);

                if (row != null)
                {
                    cmb.Text = row[colName]?.ToString();
                    if (col == dt.Columns[0]) cmb.Enabled = false;
                }

                this.Controls.Add(lbl);
                this.Controls.Add(cmb);
                _controls.Add(colName, cmb);
                top += 40;
            }

            Button btnOk = new Button() { Text = "ОК", Left = 180, Top = top + 10, Width = 95, Height = 35, DialogResult = DialogResult.OK, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            Button btnCancel = new Button() { Text = "Скасувати", Left = 285, Top = top + 10, Width = 95, Height = 35, DialogResult = DialogResult.Cancel, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(245, 246, 248), ForeColor = Color.FromArgb(64, 64, 64) };

            btnOk.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.BorderColor = Color.LightGray;

            btnOk.Click += (s, e) =>
            {
                foreach (var pair in _controls)
                {
                    RecordData[pair.Key] = pair.Value.Text;
                }
            };

            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
            this.Height = top + 100;
        }
    }
}