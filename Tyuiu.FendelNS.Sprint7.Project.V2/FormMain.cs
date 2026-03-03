using Tyuiu.FendelNS.Sprint7.Project.V2.Lib;

namespace Tyuiu.FendelNS.Sprint7.Project.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialog_FNS.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        DataService ds = new DataService();
        string openFilePath;
        int cols, rows;

        private void Openbutton_FNS_Click(object sender, EventArgs e)
        {
            openFileDialog_FNS.ShowDialog();
            openFilePath = openFileDialog_FNS.FileName;

            string[,] arrayValues = ds.LoadFromFileData(openFilePath);
            dataGridViewData_FNS.ColumnCount = cols = arrayValues.GetLength(1);
            dataGridViewData_FNS.RowCount = rows = arrayValues.GetLength(0);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewData_FNS.Rows[i].Cells[j].Value = arrayValues[i, j];
                }
            }
            if (dataGridViewData_FNS.Rows.Count != 0) { buttonDel_FNS.Enabled = true; }
        }

        private void buttonDownload_FNS_Click(object sender, EventArgs e)
        {
            saveFileDialog_FNS.FileName = "DataBase.csv";
            saveFileDialog_FNS.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialog_FNS.ShowDialog();

            string path = saveFileDialog_FNS.FileName;

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            if (fileExists)
            {
                File.Delete(path);
            }
            int rows = dataGridViewData_FNS.RowCount;
            int columns = dataGridViewData_FNS.ColumnCount;
            string str = "";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                    {
                        str = str + dataGridViewData_FNS.Rows[i].Cells[j].Value + ";";
                    }
                    else
                    {
                        str = str + dataGridViewData_FNS.Rows[i].Cells[j].Value;
                    }
                }
                File.AppendAllText(path, str + Environment.NewLine);
                str = "";
            }
        }

        private void buttonAdd_FNS_Click(object sender, EventArgs e)
        {
            try
            {
                int newRowIndex = dataGridViewData_FNS.Rows.Add();
                string numberColumnName = dataGridViewData_FNS.Columns.Count > 0 ? dataGridViewData_FNS.Columns[0].Name : null;

                if (!string.IsNullOrEmpty(numberColumnName))
                {
                    dataGridViewData_FNS.Rows[newRowIndex].Cells[numberColumnName].Value = newRowIndex + 1;
                }

                if (dataGridViewData_FNS.Rows.Count > 0)
                {
                    buttonDel_FNS.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления новой строки {ex.Message}");
            }
        }

        private void buttonInfo_FNS_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void buttonDel_FNS_Click(object sender, EventArgs e)
        {
            dataGridViewData_FNS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            if (dataGridViewData_FNS.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите строку для удаления.", "Строка не выбрана", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранные строки?", "Подтвердить удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                List<int> rowsToDelete = new List<int>();
                foreach (DataGridViewRow selectedRow in dataGridViewData_FNS.SelectedRows)
                    rowsToDelete.Add(selectedRow.Index);

                for (int i = rowsToDelete.Count - 1; i >= 0; i--)
                {
                    dataGridViewData_FNS.Rows.RemoveAt(rowsToDelete[i]);
                }

                dataGridViewData_FNS.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления строки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (dataGridViewData_FNS.Rows.Count == 0)
            {
                buttonDel_FNS.Enabled = false;
            }
        }

        private void toolStripMenuItemInstruction_FNS_Click(object sender, EventArgs e)
        {
            FormInstruction formInstruction = new FormInstruction();
            formInstruction.ShowDialog();
        }

        private void textBoxFilter_FNS_TextChanged(object sender, EventArgs e)
        {

        }

        // ✅ ИСПРАВЛЕНО - защита от null и отрицательных индексов
        private void buttonFilter_FNS_Click(object sender, EventArgs e)
        {
            // Проверяем что в ComboBox что-то выбрано
            if (comboBoxNames_FNS.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите колонку для фильтрации!");
                return;
            }

            int columnIndex = comboBoxNames_FNS.SelectedIndex - 1;

            foreach (DataGridViewRow r in dataGridViewData_FNS.Rows)
            {
                // Пропускаем новую пустую строку
                if (r.IsNewRow) continue;

                // Проверяем что индекс в допустимых пределах
                if (columnIndex >= 0 && columnIndex < r.Cells.Count)
                {
                    // Проверяем что значение не null
                    if (r.Cells[columnIndex].Value != null)
                    {
                        string cellValue = r.Cells[columnIndex].Value.ToString().ToUpper();
                        string filterText = textBoxFilter_FNS.Text.ToUpper();

                        if (cellValue.Contains(filterText))
                        {
                            r.Visible = true;
                            r.Selected = true;
                        }
                        else
                        {
                            r.Visible = false;
                        }
                    }
                    else
                    {
                        r.Visible = false;
                    }
                }
            }
        }

        private void comboBoxColsNames_KEE_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxNames_FNS.SelectedIndex != 0)
            {
                textBoxFilter_FNS.Enabled = true;
            }
            else
            {
                textBoxFilter_FNS.Enabled = false;
            }
        }

        private void buttonStats_FNS_Click(object sender, EventArgs e)
        {
            chartMoney_FNS.Series.Clear();
            var series = new System.Windows.Forms.DataVisualization.Charting.Series("Сумма выручки в месяц");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            foreach (DataGridViewRow row in this.dataGridViewData_FNS.Rows)
            {
                if (!row.IsNewRow && row.Cells[3] != null && row.Cells[3].Value != null)
                {
                    string valueStr = row.Cells[3].Value.ToString().Trim();

                    // TryParse безопасно конвертирует - вернёт false если не число
                    if (double.TryParse(valueStr, out double hours))
                    {
                        string label = row.Cells[0].Value?.ToString() ?? "";
                        series.Points.AddXY(label, hours);
                    }
                }
            }
            this.chartMoney_FNS.Series.Add(series);
        }

        private void dataGridViewData_FNS_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            int index = e.RowIndex;
            string indexStr = (index).ToString();
            object header = this.dataGridViewData_FNS.Rows[index].HeaderCell.Value;
            if (header == null || !header.Equals(indexStr))
                this.dataGridViewData_FNS.Rows[index].HeaderCell.Value = indexStr;
        }

        private void textBoxSearch_FNS_TextChanged_1(object sender, EventArgs e)
        {
            string currentText = textBoxSearch_FNS.Text;
            foreach (DataGridViewRow row in dataGridViewData_FNS.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && !string.IsNullOrEmpty(currentText) && cell.Value.ToString().ToUpper().Contains(currentText.ToUpper()))
                    {
                        cell.Style.BackColor = Color.LightGreen;
                    }
                    else
                    {
                        cell.Style.BackColor = Color.White;
                    }
                }
            }
        }
    }
}