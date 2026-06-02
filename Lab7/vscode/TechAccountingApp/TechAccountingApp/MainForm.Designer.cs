namespace TechAccountingApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnEdit = new Button();
            btnInsert = new Button();
            btnReport = new Button();
            btnExit = new Button();
            btnChangeUser = new Button();
            btnRefresh = new Button();
            btnDelete = new Button();
            tabControl1 = new TabControl();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnInsert);
            panel1.Controls.Add(btnReport);
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnChangeUser);
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(btnDelete);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(834, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(171, 598);
            panel1.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(27, 268);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(132, 23);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Пошук";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(27, 239);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(132, 23);
            txtSearch.TabIndex = 8;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(27, 102);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(132, 39);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "Редагувати";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(27, 12);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(132, 39);
            btnInsert.TabIndex = 6;
            btnInsert.Text = "Додати";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnReport
            // 
            btnReport.Location = new Point(27, 524);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(132, 39);
            btnReport.TabIndex = 5;
            btnReport.Text = "Звіт";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(27, 479);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(132, 39);
            btnExit.TabIndex = 4;
            btnExit.Text = "Вихід";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnChangeUser
            // 
            btnChangeUser.Location = new Point(27, 434);
            btnChangeUser.Name = "btnChangeUser";
            btnChangeUser.Size = new Size(132, 39);
            btnChangeUser.TabIndex = 3;
            btnChangeUser.Text = "Зміна користувача";
            btnChangeUser.UseVisualStyleBackColor = true;
            btnChangeUser.Click += btnChangeUser_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(27, 57);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(132, 39);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Оновити";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(27, 147);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(132, 41);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // tabControl1
            // 
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1005, 598);
            tabControl1.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1005, 598);
            Controls.Add(panel1);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "АРМ";
            Load += MainForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Button btnRefresh;
        private Button btnDelete;
        private TabControl tabControl1;
        private Button btnExit;
        private Button btnChangeUser;
        private Button btnReport;
        private Button btnEdit;
        private Button btnInsert;
        private TextBox txtSearch;
        private Button btnSearch;
    }
}