namespace interpolationUpdated
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dataPointsGrid = new System.Windows.Forms.DataGridView();
            this.X = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Y = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pointsCountTextBox = new System.Windows.Forms.NumericUpDown();
            this.methodComboBox = new System.Windows.Forms.ComboBox();
            this.solveButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.resultTextBox = new System.Windows.Forms.TextBox();
            this.complexityLabel = new System.Windows.Forms.Label();
            this.interpolationChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.xValueTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.complexityValueLabel = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.simplificationLabel = new System.Windows.Forms.Label();
            this.intervalX = new System.Windows.Forms.Label();
            this.intervalY = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataPointsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pointsCountTextBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.interpolationChart)).BeginInit();
            this.SuspendLayout();
            // 
            // dataPointsGrid
            // 
            this.dataPointsGrid.AllowUserToAddRows = false;
            this.dataPointsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataPointsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.X,
            this.Y});
            this.dataPointsGrid.Location = new System.Drawing.Point(23, 96);
            this.dataPointsGrid.Name = "dataPointsGrid";
            this.dataPointsGrid.Size = new System.Drawing.Size(254, 178);
            this.dataPointsGrid.TabIndex = 0;
            // 
            // X
            // 
            this.X.HeaderText = "X";
            this.X.Name = "X";
            // 
            // Y
            // 
            this.Y.HeaderText = "Y";
            this.Y.Name = "Y";
            // 
            // pointsCountTextBox
            // 
            this.pointsCountTextBox.Location = new System.Drawing.Point(141, 56);
            this.pointsCountTextBox.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.pointsCountTextBox.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.pointsCountTextBox.Name = "pointsCountTextBox";
            this.pointsCountTextBox.Size = new System.Drawing.Size(136, 20);
            this.pointsCountTextBox.TabIndex = 1;
            this.pointsCountTextBox.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // methodComboBox
            // 
            this.methodComboBox.FormattingEnabled = true;
            this.methodComboBox.Items.AddRange(new object[] {
            "Метод Лагранжа",
            "Схема Ейткєна"});
            this.methodComboBox.Location = new System.Drawing.Point(21, 379);
            this.methodComboBox.Name = "methodComboBox";
            this.methodComboBox.Size = new System.Drawing.Size(121, 21);
            this.methodComboBox.TabIndex = 2;
            // 
            // solveButton
            // 
            this.solveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.solveButton.Location = new System.Drawing.Point(21, 437);
            this.solveButton.Name = "solveButton";
            this.solveButton.Size = new System.Drawing.Size(256, 54);
            this.solveButton.TabIndex = 3;
            this.solveButton.Text = "Розв\'язати";
            this.solveButton.UseVisualStyleBackColor = true;
            // 
            // saveButton
            // 
            this.saveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.saveButton.Image = ((System.Drawing.Image)(resources.GetObject("saveButton.Image")));
            this.saveButton.Location = new System.Drawing.Point(758, 450);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(39, 41);
            this.saveButton.TabIndex = 4;
            this.saveButton.UseVisualStyleBackColor = true;
            // 
            // resultTextBox
            // 
            this.resultTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.resultTextBox.Location = new System.Drawing.Point(411, 343);
            this.resultTextBox.Multiline = true;
            this.resultTextBox.Name = "resultTextBox";
            this.resultTextBox.ReadOnly = true;
            this.resultTextBox.Size = new System.Drawing.Size(100, 20);
            this.resultTextBox.TabIndex = 5;
            // 
            // complexityLabel
            // 
            this.complexityLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.complexityLabel.AutoSize = true;
            this.complexityLabel.Location = new System.Drawing.Point(284, 420);
            this.complexityLabel.Name = "complexityLabel";
            this.complexityLabel.Size = new System.Drawing.Size(122, 13);
            this.complexityLabel.TabIndex = 6;
            this.complexityLabel.Text = "Практична складність:";
            // 
            // interpolationChart
            // 
            this.interpolationChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "ChartArea1";
            this.interpolationChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.interpolationChart.Legends.Add(legend1);
            this.interpolationChart.Location = new System.Drawing.Point(288, 26);
            this.interpolationChart.Name = "interpolationChart";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.interpolationChart.Series.Add(series1);
            this.interpolationChart.Size = new System.Drawing.Size(509, 301);
            this.interpolationChart.TabIndex = 7;
            this.interpolationChart.Text = "chart1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label1.Location = new System.Drawing.Point(18, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Кількість точок (2-20):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(18, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 17);
            this.label2.TabIndex = 9;
            this.label2.Text = "Введення даних:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 291);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(239, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Введіть Х для інтерполяції в межах діапазону:";
            // 
            // xValueTextBox
            // 
            this.xValueTextBox.Location = new System.Drawing.Point(21, 316);
            this.xValueTextBox.Name = "xValueTextBox";
            this.xValueTextBox.Size = new System.Drawing.Size(121, 20);
            this.xValueTextBox.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 352);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Оберіть метод розв\'язання:";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(284, 346);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Результат:";
            // 
            // complexityValueLabel
            // 
            this.complexityValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.complexityValueLabel.AutoSize = true;
            this.complexityValueLabel.Location = new System.Drawing.Point(408, 420);
            this.complexityValueLabel.Name = "complexityValueLabel";
            this.complexityValueLabel.Size = new System.Drawing.Size(0, 13);
            this.complexityValueLabel.TabIndex = 14;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(284, 382);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Спрощений поліном:";
            // 
            // simplificationLabel
            // 
            this.simplificationLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.simplificationLabel.AutoSize = true;
            this.simplificationLabel.Location = new System.Drawing.Point(408, 382);
            this.simplificationLabel.Name = "simplificationLabel";
            this.simplificationLabel.Size = new System.Drawing.Size(0, 13);
            this.simplificationLabel.TabIndex = 16;
            // 
            // intervalX
            // 
            this.intervalX.AutoSize = true;
            this.intervalX.Location = new System.Drawing.Point(64, 80);
            this.intervalX.Name = "intervalX";
            this.intervalX.Size = new System.Drawing.Size(58, 13);
            this.intervalX.TabIndex = 17;
            this.intervalX.Text = "[-100; 100]";
            // 
            // intervalY
            // 
            this.intervalY.AutoSize = true;
            this.intervalY.Location = new System.Drawing.Point(164, 81);
            this.intervalY.Name = "intervalY";
            this.intervalY.Size = new System.Drawing.Size(58, 13);
            this.intervalY.TabIndex = 18;
            this.intervalY.Text = "[-100; 100]";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(809, 511);
            this.Controls.Add(this.intervalY);
            this.Controls.Add(this.intervalX);
            this.Controls.Add(this.simplificationLabel);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.complexityValueLabel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.xValueTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.interpolationChart);
            this.Controls.Add(this.complexityLabel);
            this.Controls.Add(this.resultTextBox);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.solveButton);
            this.Controls.Add(this.methodComboBox);
            this.Controls.Add(this.pointsCountTextBox);
            this.Controls.Add(this.dataPointsGrid);
            this.MinimumSize = new System.Drawing.Size(825, 550);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Розв\'язання задач інтерполяції";
            ((System.ComponentModel.ISupportInitialize)(this.dataPointsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pointsCountTextBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.interpolationChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataPointsGrid;
        private System.Windows.Forms.NumericUpDown pointsCountTextBox;
        private System.Windows.Forms.ComboBox methodComboBox;
        private System.Windows.Forms.Button solveButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.TextBox resultTextBox;
        private System.Windows.Forms.Label complexityLabel;
        private System.Windows.Forms.DataVisualization.Charting.Chart interpolationChart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox xValueTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label complexityValueLabel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label simplificationLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn X;
        private System.Windows.Forms.DataGridViewTextBoxColumn Y;
        private System.Windows.Forms.Label intervalX;
        private System.Windows.Forms.Label intervalY;
    }
}

