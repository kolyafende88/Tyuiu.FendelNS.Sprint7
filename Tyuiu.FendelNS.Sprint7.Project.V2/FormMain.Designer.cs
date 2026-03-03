using System.ComponentModel;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.FendelNS.Sprint7.Project.V2
{
    partial class FormMain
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
            components = new Container();
            toolTip_FNS = new ToolTip(components);
            buttonDel_FNS = new Button();
            buttonDownload_FNS = new Button();
            buttonAdd_FNS = new Button();
            buttonOpen_FNS = new Button();
            buttonStats_FNS = new Button();
            buttonFilter_FNS = new Button();
            openFileDialog_FNS = new OpenFileDialog();
            saveFileDialog_FNS = new SaveFileDialog();
            menuStrip1_FNS = new MenuStrip();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            оРазработчикеToolStripMenuItem = new ToolStripMenuItem();
            groupBoxData_FNS = new GroupBox();
            tabControl_FNS = new TabControl();
            tabPage2_FNS = new TabPage();
            splitter3_FNS = new Splitter();
            splitter2_FNS = new Splitter();
            splitter1_FNS = new Splitter();
            groupBoxFilter_FNS = new GroupBox();
            label3_FNS = new Label();
            textBoxSearch_FNS = new TextBox();
            label2_FNS = new Label();
            label1_FNS = new Label();
            comboBoxNames_FNS = new ComboBox();
            textBoxFilter_FNS = new TextBox();
            dataGridViewData_FNS = new DataGridView();
            Number_FNS = new DataGridViewTextBoxColumn();
            Name_FNS = new DataGridViewTextBoxColumn();
            Adress_FNS = new DataGridViewTextBoxColumn();
            Money_FNS = new DataGridViewTextBoxColumn();
            Phone_FNS = new DataGridViewTextBoxColumn();
            groupBoxWorkData_FNS = new GroupBox();
            groupBox1_FNS = new GroupBox();
            tabPage1_FNS = new TabPage();
            backgroundWorker1 = new BackgroundWorker();
            menuStrip1_FNS.SuspendLayout();
            groupBoxData_FNS.SuspendLayout();
            tabControl_FNS.SuspendLayout();
            tabPage2_FNS.SuspendLayout();
            groupBoxFilter_FNS.SuspendLayout();
            ((ISupportInitialize)dataGridViewData_FNS).BeginInit();
            groupBoxWorkData_FNS.SuspendLayout();
            groupBox1_FNS.SuspendLayout();
            tabPage1_FNS.SuspendLayout();
            SuspendLayout();
            // 
            // toolTip_FNS
            // 
            toolTip_FNS.ToolTipIcon = ToolTipIcon.Info;
            // 
            // buttonDel_FNS
            // 
            buttonDel_FNS.Image = Properties.Resources.basket_put;
            buttonDel_FNS.Location = new Point(144, 38);
            buttonDel_FNS.Name = "buttonDel_FNS";
            buttonDel_FNS.Size = new Size(72, 53);
            buttonDel_FNS.TabIndex = 4;
            toolTip_FNS.SetToolTip(buttonDel_FNS, "Удалить данные о магазине");
            buttonDel_FNS.UseVisualStyleBackColor = true;
            buttonDel_FNS.Click += buttonDel_FNS_Click;
            // 
            // buttonDownload_FNS
            // 
            buttonDownload_FNS.Image = Properties.Resources.accept;
            buttonDownload_FNS.Location = new Point(127, 38);
            buttonDownload_FNS.Name = "buttonDownload_FNS";
            buttonDownload_FNS.Size = new Size(71, 54);
            buttonDownload_FNS.TabIndex = 2;
            toolTip_FNS.SetToolTip(buttonDownload_FNS, "Сохранить изменёную базу данных\r\n");
            buttonDownload_FNS.UseVisualStyleBackColor = true;
            buttonDownload_FNS.Click += buttonDownload_FNS_Click;
            // 
            // buttonAdd_FNS
            // 
            buttonAdd_FNS.Image = Properties.Resources.add;
            buttonAdd_FNS.Location = new Point(39, 37);
            buttonAdd_FNS.Name = "buttonAdd_FNS";
            buttonAdd_FNS.Size = new Size(70, 54);
            buttonAdd_FNS.TabIndex = 3;
            toolTip_FNS.SetToolTip(buttonAdd_FNS, "Добавить данные о новом магазине");
            buttonAdd_FNS.UseVisualStyleBackColor = true;
            buttonAdd_FNS.Click += buttonAdd_FNS_Click;
            // 
            // buttonOpen_FNS
            // 
            buttonOpen_FNS.FlatAppearance.BorderColor = Color.FromArgb(192, 255, 192);
            buttonOpen_FNS.Image = Properties.Resources.database_add;
            buttonOpen_FNS.Location = new Point(26, 38);
            buttonOpen_FNS.Name = "buttonOpen_FNS";
            buttonOpen_FNS.Size = new Size(77, 54);
            buttonOpen_FNS.TabIndex = 1;
            toolTip_FNS.SetToolTip(buttonOpen_FNS, "Загрузить исходную базу данных");
            buttonOpen_FNS.UseVisualStyleBackColor = true;
            buttonOpen_FNS.Click += Openbutton_FNS_Click;
            // 
            // buttonStats_FNS
            // 
            buttonStats_FNS.Location = new Point(489, 529);
            buttonStats_FNS.Name = "buttonStats_FNS";
            buttonStats_FNS.Size = new Size(103, 33);
            buttonStats_FNS.TabIndex = 1;
            buttonStats_FNS.Text = "Рассчитать";
            toolTip_FNS.SetToolTip(buttonStats_FNS, "Нажмите, чтобы получить диаграмму размеров выручки магазинов");
            buttonStats_FNS.UseVisualStyleBackColor = true;
            buttonStats_FNS.Click += buttonStats_FNS_Click;
            // 
            // buttonFilter_FNS
            // 
            buttonFilter_FNS.BackColor = SystemColors.AppWorkspace;
            buttonFilter_FNS.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonFilter_FNS.Location = new Point(440, 47);
            buttonFilter_FNS.Name = "buttonFilter_FNS";
            buttonFilter_FNS.Size = new Size(132, 45);
            buttonFilter_FNS.TabIndex = 7;
            buttonFilter_FNS.Text = "Отфильтровать";
            toolTip_FNS.SetToolTip(buttonFilter_FNS, "Нажмите для фильтрации");
            buttonFilter_FNS.UseVisualStyleBackColor = false;
            buttonFilter_FNS.Click += buttonFilter_FNS_Click;
            // 
            // openFileDialog_FNS
            // 
            openFileDialog_FNS.FileName = "openFileDialog_FNS";
            // 
            // menuStrip1_FNS
            // 
            menuStrip1_FNS.Items.AddRange(new ToolStripItem[] { справкаToolStripMenuItem });
            menuStrip1_FNS.Location = new Point(0, 0);
            menuStrip1_FNS.Name = "menuStrip1_FNS";
            menuStrip1_FNS.Size = new Size(1123, 33);
            menuStrip1_FNS.TabIndex = 1;
            menuStrip1_FNS.Text = "menuStrip1";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оПрограммеToolStripMenuItem, оРазработчикеToolStripMenuItem });
            справкаToolStripMenuItem.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            справкаToolStripMenuItem.ImageAlign = ContentAlignment.TopCenter;
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(102, 29);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(233, 30);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += buttonInfo_FNS_Click;
            // 
            // оРазработчикеToolStripMenuItem
            // 
            оРазработчикеToolStripMenuItem.Name = "оРазработчикеToolStripMenuItem";
            оРазработчикеToolStripMenuItem.Size = new Size(233, 30);
            оРазработчикеToolStripMenuItem.Text = "О разработчике";
            оРазработчикеToolStripMenuItem.Click += toolStripMenuItemInstruction_FNS_Click;
            // 
            // groupBoxData_FNS
            // 
            groupBoxData_FNS.Controls.Add(tabControl_FNS);
            groupBoxData_FNS.Dock = DockStyle.Top;
            groupBoxData_FNS.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            groupBoxData_FNS.Location = new Point(0, 33);
            groupBoxData_FNS.Name = "groupBoxData_FNS";
            groupBoxData_FNS.Size = new Size(1123, 642);
            groupBoxData_FNS.TabIndex = 2;
            groupBoxData_FNS.TabStop = false;
            // 
            // tabControl_FNS
            // 
            tabControl_FNS.Controls.Add(tabPage2_FNS);
            tabControl_FNS.Controls.Add(tabPage1_FNS);
            tabControl_FNS.Location = new Point(6, 3);
            tabControl_FNS.Name = "tabControl_FNS";
            tabControl_FNS.SelectedIndex = 0;
            tabControl_FNS.Size = new Size(1105, 659);
            tabControl_FNS.TabIndex = 7;
            // 
            // tabPage2_FNS
            // 
            tabPage2_FNS.Controls.Add(splitter3_FNS);
            tabPage2_FNS.Controls.Add(splitter2_FNS);
            tabPage2_FNS.Controls.Add(splitter1_FNS);
            tabPage2_FNS.Controls.Add(groupBoxFilter_FNS);
            tabPage2_FNS.Controls.Add(dataGridViewData_FNS);
            tabPage2_FNS.Controls.Add(groupBoxWorkData_FNS);
            tabPage2_FNS.Controls.Add(groupBox1_FNS);
            tabPage2_FNS.Location = new Point(4, 30);
            tabPage2_FNS.Name = "tabPage2_FNS";
            tabPage2_FNS.Padding = new Padding(3);
            tabPage2_FNS.Size = new Size(1097, 625);
            tabPage2_FNS.TabIndex = 1;
            tabPage2_FNS.Text = "База данных";
            tabPage2_FNS.UseVisualStyleBackColor = true;
            // 
            // splitter3_FNS
            // 
            splitter3_FNS.Location = new Point(9, 3);
            splitter3_FNS.Name = "splitter3_FNS";
            splitter3_FNS.Size = new Size(3, 619);
            splitter3_FNS.TabIndex = 14;
            splitter3_FNS.TabStop = false;
            // 
            // splitter2_FNS
            // 
            splitter2_FNS.Location = new Point(6, 3);
            splitter2_FNS.Name = "splitter2_FNS";
            splitter2_FNS.Size = new Size(3, 619);
            splitter2_FNS.TabIndex = 13;
            splitter2_FNS.TabStop = false;
            // 
            // splitter1_FNS
            // 
            splitter1_FNS.Location = new Point(3, 3);
            splitter1_FNS.Name = "splitter1_FNS";
            splitter1_FNS.Size = new Size(3, 619);
            splitter1_FNS.TabIndex = 12;
            splitter1_FNS.TabStop = false;
            // 
            // groupBoxFilter_FNS
            // 
            groupBoxFilter_FNS.Controls.Add(label3_FNS);
            groupBoxFilter_FNS.Controls.Add(textBoxSearch_FNS);
            groupBoxFilter_FNS.Controls.Add(label2_FNS);
            groupBoxFilter_FNS.Controls.Add(label1_FNS);
            groupBoxFilter_FNS.Controls.Add(comboBoxNames_FNS);
            groupBoxFilter_FNS.Controls.Add(textBoxFilter_FNS);
            groupBoxFilter_FNS.Controls.Add(buttonFilter_FNS);
            groupBoxFilter_FNS.Location = new Point(522, 6);
            groupBoxFilter_FNS.Name = "groupBoxFilter_FNS";
            groupBoxFilter_FNS.Size = new Size(575, 113);
            groupBoxFilter_FNS.TabIndex = 11;
            groupBoxFilter_FNS.TabStop = false;
            groupBoxFilter_FNS.Text = "Фильтрация и поиск";
            // 
            // label3_FNS
            // 
            label3_FNS.AutoSize = true;
            label3_FNS.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3_FNS.Location = new Point(6, 37);
            label3_FNS.Name = "label3_FNS";
            label3_FNS.Size = new Size(120, 17);
            label3_FNS.TabIndex = 14;
            label3_FNS.Text = "Ключ для поиска:";
            // 
            // textBoxSearch_FNS
            // 
            textBoxSearch_FNS.Location = new Point(6, 63);
            textBoxSearch_FNS.Name = "textBoxSearch_FNS";
            textBoxSearch_FNS.Size = new Size(145, 29);
            textBoxSearch_FNS.TabIndex = 13;
            textBoxSearch_FNS.TextChanged += textBoxSearch_FNS_TextChanged_1;
            // 
            // label2_FNS
            // 
            label2_FNS.AutoSize = true;
            label2_FNS.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2_FNS.Location = new Point(302, 37);
            label2_FNS.Name = "label2_FNS";
            label2_FNS.Size = new Size(128, 17);
            label2_FNS.TabIndex = 12;
            label2_FNS.Text = "Ключ для фильтра:";
            // 
            // label1_FNS
            // 
            label1_FNS.AutoSize = true;
            label1_FNS.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1_FNS.Location = new Point(157, 38);
            label1_FNS.Name = "label1_FNS";
            label1_FNS.Size = new Size(127, 17);
            label1_FNS.TabIndex = 11;
            label1_FNS.Text = "Выберите столбец:";
            // 
            // comboBoxNames_FNS
            // 
            comboBoxNames_FNS.FormattingEnabled = true;
            comboBoxNames_FNS.Items.AddRange(new object[] { "", "Номер филиала", "Название магазина", "Адрес", "Капитал владельца в данной точке", "Контактный телефон" });
            comboBoxNames_FNS.Location = new Point(157, 63);
            comboBoxNames_FNS.Name = "comboBoxNames_FNS";
            comboBoxNames_FNS.Size = new Size(130, 29);
            comboBoxNames_FNS.TabIndex = 10;
            // 
            // textBoxFilter_FNS
            // 
            textBoxFilter_FNS.Location = new Point(302, 62);
            textBoxFilter_FNS.Name = "textBoxFilter_FNS";
            textBoxFilter_FNS.Size = new Size(132, 29);
            textBoxFilter_FNS.TabIndex = 9;
            textBoxFilter_FNS.TextChanged += textBoxFilter_FNS_TextChanged;
            // 
            // dataGridViewData_FNS
            // 
            dataGridViewData_FNS.AllowUserToAddRows = false;
            dataGridViewData_FNS.BackgroundColor = SystemColors.ActiveBorder;
            dataGridViewData_FNS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewData_FNS.Columns.AddRange(new DataGridViewColumn[] { Number_FNS, Name_FNS, Adress_FNS, Money_FNS, Phone_FNS });
            dataGridViewData_FNS.Location = new Point(18, 125);
            dataGridViewData_FNS.Name = "dataGridViewData_FNS";
            dataGridViewData_FNS.RowHeadersVisible = false;
            dataGridViewData_FNS.RowHeadersWidth = 50;
            dataGridViewData_FNS.RowTemplate.Height = 24;
            dataGridViewData_FNS.Size = new Size(1073, 464);
            dataGridViewData_FNS.TabIndex = 0;
            dataGridViewData_FNS.RowPrePaint += dataGridViewData_FNS_RowPrePaint;
            // 
            // Number_FNS
            // 
            Number_FNS.DataPropertyName = "1";
            Number_FNS.DividerWidth = 1;
            Number_FNS.HeaderText = "Номер филиала";
            Number_FNS.MinimumWidth = 6;
            Number_FNS.Name = "Number_FNS";
            Number_FNS.SortMode = DataGridViewColumnSortMode.Programmatic;
            Number_FNS.Width = 214;
            // 
            // Name_FNS
            // 
            Name_FNS.DataPropertyName = "2";
            Name_FNS.DividerWidth = 1;
            Name_FNS.HeaderText = "Название";
            Name_FNS.MinimumWidth = 6;
            Name_FNS.Name = "Name_FNS";
            Name_FNS.SortMode = DataGridViewColumnSortMode.NotSortable;
            Name_FNS.Width = 214;
            // 
            // Adress_FNS
            // 
            Adress_FNS.DataPropertyName = "3";
            Adress_FNS.DividerWidth = 1;
            Adress_FNS.HeaderText = "Адрес";
            Adress_FNS.MinimumWidth = 6;
            Adress_FNS.Name = "Adress_FNS";
            Adress_FNS.SortMode = DataGridViewColumnSortMode.NotSortable;
            Adress_FNS.Width = 214;
            // 
            // Money_FNS
            // 
            Money_FNS.DataPropertyName = "4";
            Money_FNS.DividerWidth = 1;
            Money_FNS.HeaderText = "Капитал владельца в данной точке";
            Money_FNS.MinimumWidth = 6;
            Money_FNS.Name = "Money_FNS";
            Money_FNS.SortMode = DataGridViewColumnSortMode.NotSortable;
            Money_FNS.Width = 214;
            // 
            // Phone_FNS
            // 
            Phone_FNS.DataPropertyName = "5";
            Phone_FNS.HeaderText = "Контактный телефон";
            Phone_FNS.MinimumWidth = 6;
            Phone_FNS.Name = "Phone_FNS";
            Phone_FNS.SortMode = DataGridViewColumnSortMode.NotSortable;
            Phone_FNS.Width = 214;
            // 
            // groupBoxWorkData_FNS
            // 
            groupBoxWorkData_FNS.Controls.Add(buttonOpen_FNS);
            groupBoxWorkData_FNS.Controls.Add(buttonDownload_FNS);
            groupBoxWorkData_FNS.Location = new Point(18, 6);
            groupBoxWorkData_FNS.Name = "groupBoxWorkData_FNS";
            groupBoxWorkData_FNS.Size = new Size(233, 113);
            groupBoxWorkData_FNS.TabIndex = 5;
            groupBoxWorkData_FNS.TabStop = false;
            groupBoxWorkData_FNS.Text = "Загрузка/Выгрузка файла";
            // 
            // groupBox1_FNS
            // 
            groupBox1_FNS.Controls.Add(buttonAdd_FNS);
            groupBox1_FNS.Controls.Add(buttonDel_FNS);
            groupBox1_FNS.Location = new Point(257, 6);
            groupBox1_FNS.Name = "groupBox1_FNS";
            groupBox1_FNS.Size = new Size(259, 113);
            groupBox1_FNS.TabIndex = 6;
            groupBox1_FNS.TabStop = false;
            groupBox1_FNS.Text = "Добавление/удаление данных";
            // 
            // chartMoney_FNS
            // 
            chartMoney_FNS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartMoney_FNS.Location = new Point(17, 20);
            chartMoney_FNS.Name = "chartMoney_FNS";
            chartMoney_FNS.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Excel;
            chartMoney_FNS.Size = new Size(1055, 486);
            chartMoney_FNS.TabIndex = 0;
            chartMoney_FNS.Text = "Сумма выручки";

            // Создаём ChartArea
            var chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            chartArea1.Name = "Размер выручки";
            chartMoney_FNS.ChartAreas.Add(chartArea1);

            // Создаём Legend
            var legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            legend1.Name = "Сумма выручек";
            chartMoney_FNS.Legends.Add(legend1);

            // Создаём Series
            var series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            series1.ChartArea = "Размер выручки";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Legend = "Сумма выручек";
            series1.Name = "Сумма выручки в месяц";
            chartMoney_FNS.Series.Add(series1);

            // Добавляем chart на форму
            tabPage1_FNS.Controls.Add(chartMoney_FNS);
            tabPage1_FNS.Controls.Add(buttonStats_FNS);
            // 
            // tabPage1_FNS
            // 
            tabPage1_FNS.Controls.Add(buttonStats_FNS);
            tabPage1_FNS.Location = new Point(4, 30);
            tabPage1_FNS.Name = "tabPage1_FNS";
            tabPage1_FNS.Padding = new Padding(3);
            tabPage1_FNS.Size = new Size(1097, 625);
            tabPage1_FNS.TabIndex = 2;
            tabPage1_FNS.Text = "Статистика";
            tabPage1_FNS.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(1123, 677);
            Controls.Add(groupBoxData_FNS);
            Controls.Add(menuStrip1_FNS);
            MainMenuStrip = menuStrip1_FNS;
            MaximumSize = new Size(1139, 720);
            MinimumSize = new Size(1139, 715);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов | Выполнил Фендель Н. C.";
            menuStrip1_FNS.ResumeLayout(false);
            menuStrip1_FNS.PerformLayout();
            groupBoxData_FNS.ResumeLayout(false);
            tabControl_FNS.ResumeLayout(false);
            tabPage2_FNS.ResumeLayout(false);
            groupBoxFilter_FNS.ResumeLayout(false);
            groupBoxFilter_FNS.PerformLayout();
            ((ISupportInitialize)dataGridViewData_FNS).EndInit();
            groupBoxWorkData_FNS.ResumeLayout(false);
            groupBox1_FNS.ResumeLayout(false);
            tabPage1_FNS.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolTip toolTip_FNS;
        private OpenFileDialog openFileDialog_FNS;
        private SaveFileDialog saveFileDialog_FNS;
        private MenuStrip menuStrip1_FNS;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private ToolStripMenuItem оРазработчикеToolStripMenuItem;
        private GroupBox groupBoxData_FNS;
        private DataGridView dataGridViewData_FNS;
        private Button buttonOpen_FNS;
        private Button buttonDownload_FNS;
        private Button buttonDel_FNS;
        private Button buttonAdd_FNS;
        private GroupBox groupBox1_FNS;
        private GroupBox groupBoxWorkData_FNS;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TabControl tabControl_FNS;
        private TabPage tabPage2_FNS;
        private TabPage tabPage1_FNS;
        private Button buttonStats_FNS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMoney_FNS;
        private ComboBox comboBoxNames_FNS;
        private TextBox textBoxFilter_FNS;
        private GroupBox groupBoxFilter_FNS;
        private Label label2_FNS;
        private Label label1_FNS;
        private Label label3_FNS;
        private TextBox textBoxSearch_FNS;
        private Splitter splitter1_FNS;
        private Button buttonFilter_FNS;
        private Splitter splitter2_FNS;
        private Splitter splitter3_FNS;
        private DataGridViewTextBoxColumn Number_FNS;
        private DataGridViewTextBoxColumn Name_FNS;
        private DataGridViewTextBoxColumn Adress_FNS;
        private DataGridViewTextBoxColumn Money_FNS;
        private DataGridViewTextBoxColumn Phone_FNS;
    }
}
