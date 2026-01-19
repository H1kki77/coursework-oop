using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
namespace interpolationUpdated
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pointsCountTextBox.Minimum = 2;
            pointsCountTextBox.Maximum = 20;
            pointsCountTextBox.Value = 2; 
            pointsCountTextBox.ValueChanged += (sender, e) =>
            {
                SetupDataGrid((int)pointsCountTextBox.Value);
                complexityLabel.Text = ""; 
                ClearResultsAndChart();   
            };
            dataPointsGrid.CellEndEdit += (sender, e) =>
            {
                complexityLabel.Text = "";
                ClearResultsAndChart();
            };
            xValueTextBox.TextChanged += (sender, e) =>
            {
                complexityLabel.Text = "";
            };
            methodComboBox.SelectedIndexChanged += (sender, e) =>
            {
                ClearResultsAndChart(); 
            };
            solveButton.Click += SolveButton_Click;
            saveButton.Click += SaveButton_Click;
            SetupDataGrid((int)pointsCountTextBox.Value); 
            Graph.SetupChart(this.interpolationChart); 
            simplificationLabel.Text = "---";
        }
        private void ClearResultsAndChart()
        {
            resultTextBox.Text = "";
            simplificationLabel.Text = "---";
            if (this.interpolationChart.Series != null)
            {
                this.interpolationChart.Series.Clear();
            }
        }
        private void SetupDataGrid(int rows)
        {
            dataPointsGrid.Rows.Clear(); 
            if (dataPointsGrid.Columns.Count == 0)
            {
                dataPointsGrid.Columns.Add("X", "X");
                dataPointsGrid.Columns.Add("Y", "Y");
            }
            dataPointsGrid.RowCount = rows;
            dataPointsGrid.AllowUserToAddRows = false;
        }
        private void SolveButton_Click(object sender, EventArgs e)
        {
            resultTextBox.Text = "";
            simplificationLabel.Text = "---";
            complexityLabel.Text = "";
            if (this.interpolationChart.Series != null)
            {
                this.interpolationChart.Series.Clear();
            }
            if (!DataHandler.TryGetPoints(this.dataPointsGrid, out double[] X, out double[] Y))
            {
             
                return;
            }
            if (!double.TryParse(xValueTextBox.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double xVal))
            {
                MessageBox.Show("Некоректне значення X для інтерполяції.", "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (X == null || X.Length == 0)
            {
                MessageBox.Show("Не вдалося отримати точки даних для перевірки діапазону.", "Помилка даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            double minX = X.Min();
            double maxX = X.Max();

            if (xVal < minX || xVal > maxX)
            {
                MessageBox.Show($"Значення X повинно бути в межах [{minX}; {maxX}]. Введіть коректне значення.", "Помилка діапазону", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedMethodName = methodComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedMethodName))
            {
                MessageBox.Show("Оберіть метод.", "Відсутній метод", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                Polynomial poly;
                if (selectedMethodName == "Метод Лагранжа")
                {
                    poly = InterpolationCalculator.GetLagrangePolynomial(X, Y);
                }
                else 
                {
                    poly = InterpolationCalculator.GetAitkenPolynomial(X, Y);
                }
                stopwatch.Stop();
                resultTextBox.Text = poly.Evaluate(xVal).ToString("F6", CultureInfo.InvariantCulture);

                if (selectedMethodName == "Метод Лагранжа")
                {
                    int iterations = InterpolationCalculator.LagrangeIterationCount;
                    //complexityLabel.Text += $"Практична складність: кількість ітерацій: {iterations}";
                    complexityLabel.Text += $"Час обчислення: {stopwatch.Elapsed.TotalMilliseconds.ToString("F4",CultureInfo.InvariantCulture)} мс\nПрактична складність: кількість ітерацій: {iterations}";
                    simplificationLabel.Text = poly.ToString();
                }
                else
                {
                    int depth = InterpolationCalculator.AitkenDepth;
                    int width = InterpolationCalculator.AitkenWidth;
                    //complexityLabel.Text += $"Практична складність: {depth} × {width} = {depth * width}";
                    complexityLabel.Text += $"Час обчислення: {stopwatch.Elapsed.TotalMilliseconds.ToString("F4", CultureInfo.InvariantCulture)} мс\nПрактична складність: {depth} × {width} = {depth * width}";
                    simplificationLabel.Text = "Метод Ейткєна не формує явний поліном";
                }
                Graph.DrawGraph(this.interpolationChart, X, Y, xVal, poly);
            }
            catch (ArgumentException argEx)
            {
                MessageBox.Show("Помилка вхідних даних для алгоритму: " + argEx.Message, "Помилка обчислення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                simplificationLabel.Text = "Помилка.";
                complexityLabel.Text = "Практична складність: Помилка даних";
            }
            catch (InvalidOperationException opEx)
            {
                MessageBox.Show("Помилка під час виконання операції: " + opEx.Message, "Помилка обчислення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                simplificationLabel.Text = "Помилка.";
                complexityLabel.Text = "Практична складність: Помилка операції";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Загальна помилка обчислення: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                simplificationLabel.Text = "Помилка.";
                complexityLabel.Text = "Практична складність: Помилка";
            }
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            var dialog = new SaveFileDialog() { Filter = "Text files (*.txt)|*.txt", Title = "Зберегти результати" };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (var writer = new StreamWriter(dialog.FileName))
                {
                    writer.WriteLine("Метод: " + (methodComboBox.SelectedItem?.ToString() ?? "Не обрано"));
                    writer.WriteLine("Точки:");
                    for (int i = 0; i < dataPointsGrid.RowCount; i++)
                    {
                        string x = dataPointsGrid.Rows[i].Cells[0].Value?.ToString() ?? "N/A";
                        string y = dataPointsGrid.Rows[i].Cells[1].Value?.ToString() ?? "N/A";
                        writer.WriteLine($"X: {x}, Y: {y}");
                    }
                    writer.WriteLine("X для інтерполяції: " + xValueTextBox.Text);
                    writer.WriteLine("Результат: " + resultTextBox.Text);
                    writer.WriteLine("Поліном: " + simplificationLabel.Text);
                    writer.WriteLine(complexityLabel.Text); 

                    MessageBox.Show("Збереженя успішне.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}