using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace TechAccountingApp
{
    public partial class DynamicEditForm : Form
    {
        public Dictionary<string, string> RecordData { get; private set; }
        private Dictionary<string, Control> _inputControls;

        public DynamicEditForm(DataTable table, DataRow rowToEdit = null)
        {
            this.Text = rowToEdit == null ? "Додати запис" : "Редагувати запис";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            _inputControls = new Dictionary<string, Control>();
            RecordData = new Dictionary<string, string>();

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Top;
            layout.AutoSize = true;
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layout.Padding = new Padding(10);

            int rowIndex = 0;

            foreach (DataColumn col in table.Columns)
            {
                string colName = col.ColumnName;

                // 1. ПРОПУСКАЄМО ID - Користувач його не побачить і не буде вводити вручну
                if (colName.ToUpper().Contains("ID") || colName.ToUpper().Contains("ІД"))
                    continue;

                Label lbl = new Label() { Text = colName, AutoSize = true, Anchor = AnchorStyles.Left };
                Control inputCtrl;

                // 2. КАЛЕНДАР ДЛЯ ДАТИ (якщо тип даних DateTime або назва містить слово "дата")
                if (col.DataType == typeof(DateTime) || colName.ToUpper().Contains("ДАТА") || colName.ToUpper().Contains("DATE"))
                {
                    DateTimePicker dtp = new DateTimePicker();
                    dtp.Format = DateTimePickerFormat.Short; // Показувати тільки день/місяць/рік
                    dtp.Width = 220;

                    if (rowToEdit != null && rowToEdit[colName] != DBNull.Value)
                    {
                        if (DateTime.TryParse(rowToEdit[colName].ToString(), out DateTime parsedDate))
                            dtp.Value = parsedDate;
                    }
                    inputCtrl = dtp;
                }
                else // Звичайне текстове поле для всього іншого
                {
                    TextBox txt = new TextBox() { Width = 220 };
                    if (rowToEdit != null && rowToEdit[colName] != DBNull.Value)
                        txt.Text = rowToEdit[colName].ToString();
                    inputCtrl = txt;
                }

                _inputControls.Add(colName, inputCtrl);

                layout.RowCount++;
                layout.Controls.Add(lbl, 0, rowIndex);
                layout.Controls.Add(inputCtrl, 1, rowIndex);
                rowIndex++;
            }

            this.Controls.Add(layout);

            // Кнопки збереження та скасування
            Button btnOk = new Button() { Text = "Зберегти", DialogResult = DialogResult.OK, Width = 110, Height = 40 };
            btnOk.BackColor = Color.FromArgb(0, 120, 215);
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOk.Cursor = Cursors.Hand;

            Button btnCancel = new Button() { Text = "Скасувати", DialogResult = DialogResult.Cancel, Width = 110, Height = 40 };
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.BackColor = Color.FromArgb(245, 246, 248);
            btnCancel.Cursor = Cursors.Hand;

            FlowLayoutPanel bottomPanel = new FlowLayoutPanel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.FlowDirection = FlowDirection.RightToLeft;
            bottomPanel.Height = 60;
            bottomPanel.Padding = new Padding(10);
            bottomPanel.Controls.Add(btnCancel);
            bottomPanel.Controls.Add(btnOk);

            this.Controls.Add(bottomPanel);
            this.Height = (rowIndex * 35) + 120;
            this.Width = 420;

            // Збираємо дані при натисканні "Зберегти"
            btnOk.Click += (s, e) =>
            {
                foreach (var kvp in _inputControls)
                {
                    if (kvp.Value is DateTimePicker dtp)
                        RecordData[kvp.Key] = dtp.Value.ToString("yyyy-MM-dd"); // Формат, який любить SQL Server
                    else if (kvp.Value is TextBox txt)
                        RecordData[kvp.Key] = txt.Text.Trim();
                }
            };
        }
    }
}