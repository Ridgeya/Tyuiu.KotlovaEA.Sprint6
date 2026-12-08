namespace Tyuiu.KotlovaEA.Sprint6.Task5.V13
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.groupBoxCondition = new System.Windows.Forms.GroupBox();
            this.labelTaskText = new System.Windows.Forms.Label();
            this.buttonDone_KEA = new System.Windows.Forms.Button();
            this.buttonHelp_KEA = new System.Windows.Forms.Button();
            this.groupBoxRes = new System.Windows.Forms.GroupBox();
            this.dataGridViewResult_KEA = new System.Windows.Forms.DataGridView();
            this.ColumnIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chartResult_KEA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxCondition.SuspendLayout();
            this.groupBoxRes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_KEA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartResult_KEA)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxCondition
            // 
            this.groupBoxCondition.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxCondition.Controls.Add(this.labelTaskText);
            this.groupBoxCondition.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition.Name = "groupBoxCondition";
            this.groupBoxCondition.Size = new System.Drawing.Size(760, 80);
            this.groupBoxCondition.TabIndex = 0;
            this.groupBoxCondition.TabStop = false;
            this.groupBoxCondition.Text = "Условие";
            // 
            // labelTaskText
            // 
            this.labelTaskText.AutoSize = true;
            this.labelTaskText.Location = new System.Drawing.Point(15, 25);
            this.labelTaskText.Name = "labelTaskText";
            this.labelTaskText.Size = new System.Drawing.Size(700, 40);
            this.labelTaskText.TabIndex = 0;
            this.labelTaskText.Text = "Прочитать данные из файла InPutFileTask5V13.txt. Вывести в DataGridView.\r\nВывести все числа меньше 10. Построить диаграмму по этим значениям.";
            // 
            // buttonDone_KEA
            // 
            this.buttonDone_KEA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDone_KEA.BackColor = System.Drawing.Color.Green;
            this.buttonDone_KEA.ForeColor = System.Drawing.Color.White;
            this.buttonDone_KEA.Location = new System.Drawing.Point(450, 100);
            this.buttonDone_KEA.Name = "buttonDone_KEA";
            this.buttonDone_KEA.Size = new System.Drawing.Size(150, 50);
            this.buttonDone_KEA.TabIndex = 1;
            this.buttonDone_KEA.Text = "Выполнить";
            this.buttonDone_KEA.UseVisualStyleBackColor = false;
            this.buttonDone_KEA.Click += new System.EventHandler(this.buttonDone_KEA_Click);
            // 
            // buttonHelp_KEA
            // 
            this.buttonHelp_KEA.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonHelp_KEA.BackColor = System.Drawing.Color.DodgerBlue;
            this.buttonHelp_KEA.ForeColor = System.Drawing.Color.White;
            this.buttonHelp_KEA.Location = new System.Drawing.Point(620, 100);
            this.buttonHelp_KEA.Name = "buttonHelp_KEA";
            this.buttonHelp_KEA.Size = new System.Drawing.Size(150, 50);
            this.buttonHelp_KEA.TabIndex = 2;
            this.buttonHelp_KEA.Text = "Справка";
            this.buttonHelp_KEA.UseVisualStyleBackColor = false;
            this.buttonHelp_KEA.Click += new System.EventHandler(this.buttonHelp_KEA_Click);
            // 
            // groupBoxRes
            // 
            this.groupBoxRes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxRes.Controls.Add(this.chartResult_KEA);
            this.groupBoxRes.Controls.Add(this.dataGridViewResult_KEA);
            this.groupBoxRes.Location = new System.Drawing.Point(12, 156);
            this.groupBoxRes.Name = "groupBoxRes";
            this.groupBoxRes.Size = new System.Drawing.Size(760, 350);
            this.groupBoxRes.TabIndex = 3;
            this.groupBoxRes.TabStop = false;
            this.groupBoxRes.Text = "Вывод данных";
            // 
            // dataGridViewResult_KEA
            // 
            this.dataGridViewResult_KEA.AllowUserToAddRows = false;
            this.dataGridViewResult_KEA.AllowUserToDeleteRows = false;
            this.dataGridViewResult_KEA.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridViewResult_KEA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResult_KEA.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnIndex,
            this.ColumnValue});
            this.dataGridViewResult_KEA.Location = new System.Drawing.Point(15, 25);
            this.dataGridViewResult_KEA.Name = "dataGridViewResult_KEA";
            this.dataGridViewResult_KEA.ReadOnly = true;
            this.dataGridViewResult_KEA.RowHeadersVisible = false;
            this.dataGridViewResult_KEA.Size = new System.Drawing.Size(250, 310);
            this.dataGridViewResult_KEA.TabIndex = 0;
            // 
            // ColumnIndex
            // 
            this.ColumnIndex.HeaderText = "№";
            this.ColumnIndex.Name = "ColumnIndex";
            this.ColumnIndex.ReadOnly = true;
            this.ColumnIndex.Width = 50;
            // 
            // ColumnValue
            // 
            this.ColumnValue.HeaderText = "Значение";
            this.ColumnValue.Name = "ColumnValue";
            this.ColumnValue.ReadOnly = true;
            this.ColumnValue.Width = 150;
            // 
            // chartResult_KEA
            // 
            this.chartResult_KEA.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "ChartArea1";
            this.chartResult_KEA.ChartAreas.Add(chartArea1);
            this.chartResult_KEA.Location = new System.Drawing.Point(280, 25);
            this.chartResult_KEA.Name = "chartResult_KEA";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Name = "Series1";
            this.chartResult_KEA.Series.Add(series1);
            this.chartResult_KEA.Size = new System.Drawing.Size(460, 310);
            this.chartResult_KEA.TabIndex = 1;
            this.chartResult_KEA.Text = "chart1";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 518);
            this.Controls.Add(this.groupBoxRes);
            this.Controls.Add(this.buttonHelp_KEA);
            this.Controls.Add(this.buttonDone_KEA);
            this.Controls.Add(this.groupBoxCondition);
            // Изменено: разрешаем изменять размер окна
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true; // Изменено: разрешаем разворачивать на весь экран
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Задание 5 | Выполнил: Котлова Е.А. | АСОиУБ-26-1";
            this.groupBoxCondition.ResumeLayout(false);
            this.groupBoxCondition.PerformLayout();
            this.groupBoxRes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_KEA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartResult_KEA)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition;
        private System.Windows.Forms.Label labelTaskText;
        private System.Windows.Forms.Button buttonDone_KEA;
        private System.Windows.Forms.Button buttonHelp_KEA;
        private System.Windows.Forms.GroupBox groupBoxRes;
        private System.Windows.Forms.DataGridView dataGridViewResult_KEA;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnValue;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_KEA;
    }
}