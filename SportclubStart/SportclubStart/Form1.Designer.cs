namespace SportclubStart
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tableAttendances = new TableLayoutPanel();
            comboBox1 = new ComboBox();
            tabPage2 = new TabPage();
            tableSport = new TableLayoutPanel();
            cmbFuncsSport = new ComboBox();
            tabPage3 = new TabPage();
            tableCoach = new TableLayoutPanel();
            cmbFuncsCoach = new ComboBox();
            tabPage4 = new TabPage();
            tableReports = new TableLayoutPanel();
            cmbReports = new ComboBox();
            dataGridView1 = new DataGridView();
            tableLayoutPanel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65.75F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34.25F));
            tableLayoutPanel1.Controls.Add(tabControl1, 1, 0);
            tableLayoutPanel1.Controls.Add(dataGridView1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1000, 540);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(660, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(337, 534);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tableAttendances);
            tabPage1.Controls.Add(comboBox1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(329, 506);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Занятия";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableAttendances
            // 
            tableAttendances.ColumnCount = 1;
            tableAttendances.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableAttendances.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableAttendances.Dock = DockStyle.Bottom;
            tableAttendances.Location = new Point(3, 35);
            tableAttendances.Name = "tableAttendances";
            tableAttendances.RowCount = 1;
            tableAttendances.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableAttendances.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableAttendances.Size = new Size(323, 468);
            tableAttendances.TabIndex = 1;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Добавить", "Изменить" });
            comboBox1.Location = new Point(6, 6);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tableSport);
            tabPage2.Controls.Add(cmbFuncsSport);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(329, 506);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Спортсмены";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableSport
            // 
            tableSport.ColumnCount = 1;
            tableSport.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableSport.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableSport.Dock = DockStyle.Bottom;
            tableSport.Location = new Point(3, 35);
            tableSport.Name = "tableSport";
            tableSport.RowCount = 1;
            tableSport.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableSport.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableSport.Size = new Size(323, 468);
            tableSport.TabIndex = 3;
            // 
            // cmbFuncsSport
            // 
            cmbFuncsSport.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFuncsSport.FormattingEnabled = true;
            cmbFuncsSport.Items.AddRange(new object[] { "Добавить", "Изменить" });
            cmbFuncsSport.Location = new Point(6, 5);
            cmbFuncsSport.Name = "cmbFuncsSport";
            cmbFuncsSport.Size = new Size(121, 23);
            cmbFuncsSport.TabIndex = 2;
            cmbFuncsSport.SelectedIndexChanged += cmbFuncsSport_SelectedIndexChanged;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(tableCoach);
            tabPage3.Controls.Add(cmbFuncsCoach);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(329, 506);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Тренеры";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tableCoach
            // 
            tableCoach.ColumnCount = 1;
            tableCoach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableCoach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableCoach.Dock = DockStyle.Bottom;
            tableCoach.Location = new Point(0, 38);
            tableCoach.Name = "tableCoach";
            tableCoach.RowCount = 1;
            tableCoach.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableCoach.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableCoach.Size = new Size(329, 468);
            tableCoach.TabIndex = 3;
            // 
            // cmbFuncsCoach
            // 
            cmbFuncsCoach.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFuncsCoach.FormattingEnabled = true;
            cmbFuncsCoach.Items.AddRange(new object[] { "Добавить", "Изменить" });
            cmbFuncsCoach.Location = new Point(6, 3);
            cmbFuncsCoach.Name = "cmbFuncsCoach";
            cmbFuncsCoach.Size = new Size(121, 23);
            cmbFuncsCoach.TabIndex = 2;
            cmbFuncsCoach.SelectedIndexChanged += cmbFuncsCoach_SelectedIndexChanged;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(tableReports);
            tabPage4.Controls.Add(cmbReports);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(329, 506);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Отчёты";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // tableReports
            // 
            tableReports.ColumnCount = 1;
            tableReports.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableReports.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableReports.Dock = DockStyle.Bottom;
            tableReports.Location = new Point(0, 38);
            tableReports.Name = "tableReports";
            tableReports.RowCount = 1;
            tableReports.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableReports.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableReports.Size = new Size(329, 468);
            tableReports.TabIndex = 3;
            // 
            // cmbReports
            // 
            cmbReports.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReports.FormattingEnabled = true;
            cmbReports.Items.AddRange(new object[] { "Прогульщики", "Статистика тренеров", "Активность" });
            cmbReports.Location = new Point(6, 3);
            cmbReports.Name = "cmbReports";
            cmbReports.Size = new Size(121, 23);
            cmbReports.TabIndex = 2;
            cmbReports.SelectedIndexChanged += cmbReports_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(651, 534);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 540);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            tableLayoutPanel1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private ComboBox comboBox1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private DataGridView dataGridView1;
        private TableLayoutPanel tableAttendances;
        private TableLayoutPanel tableSport;
        private ComboBox cmbFuncsSport;
        private TableLayoutPanel tableCoach;
        private ComboBox cmbFuncsCoach;
        private TabPage tabPage4;
        private TableLayoutPanel tableReports;
        private ComboBox cmbReports;
    }
}
