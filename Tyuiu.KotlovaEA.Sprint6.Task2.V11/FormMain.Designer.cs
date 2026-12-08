namespace Tyuiu.KotlovaEA.Sprint6.Task2.V11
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
            this.groupBoxEntry = new System.Windows.Forms.GroupBox();
            this.labelStart = new System.Windows.Forms.Label();
            this.textBoxStart_KEA = new System.Windows.Forms.TextBox();
            this.labelStop = new System.Windows.Forms.Label();
            this.textBoxStop_KEA = new System.Windows.Forms.TextBox();
            this.buttonHelp_KEA = new System.Windows.Forms.Button();
            this.buttonDone_KEA = new System.Windows.Forms.Button();
            this.groupBoxRes = new System.Windows.Forms.GroupBox();
            this.dataGridViewResult_KEA = new System.Windows.Forms.DataGridView();
            this.ColumnX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chartResult_KEA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxCondition.SuspendLayout();
            this.groupBoxEntry.SuspendLayout();
            this.groupBoxRes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_KEA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartResult_KEA)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxCondition
            // 
            this.groupBoxCondition.Controls.Add(this.labelTaskText);
            this.groupBoxCondition.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition.Name = "groupBoxCondition";
            this.groupBoxCondition.Size = new System.Drawing.Size(450, 150);
            this.groupBoxCondition.TabIndex = 0;
            this.groupBoxCondition.TabStop = false;
            this.groupBoxCondition.Text = "Условие";
            // 
            // labelTaskText
            // 
            this.labelTaskText.AutoSize = true;
            this.labelTaskText.Location = new System.Drawing.Point(15, 25);
            this.labelTaskText.Name = "labelTaskText";
            this.labelTaskText.Size = new System.Drawing.Size(400, 100);
            this.labelTaskText.TabIndex = 0;
            this.labelTaskText.Text = "Протабулировать функцию F(x) на заданном диапазоне.\r\nРезультат вывести в DataGridView и построить график.\r\nОкруглить до двух знаков после запятой.";
            // 
            // groupBoxEntry
            // 
            this.groupBoxEntry.Controls.Add(this.textBoxStop_KEA);
            this.groupBoxEntry.Controls.Add(this.labelStop);
            this.groupBoxEntry.Controls.Add(this.textBoxStart_KEA);
            this.groupBoxEntry.Controls.Add(this.labelStart);
            this.groupBoxEntry.Location = new System.Drawing.Point(12, 180);
            this.groupBoxEntry.Name = "groupBoxEntry";
            this.groupBoxEntry.Size = new System.Drawing.Size(450, 100);
            this.groupBoxEntry.TabIndex = 1;
            this.groupBoxEntry.TabStop = false;
            this.groupBoxEntry.Text = "Ввод данных";
            // 
            // labelStart
            // 
            this.labelStart.AutoSize = true;
            this.labelStart.Location = new System.Drawing.Point(15, 30);
            this.labelStart.Name = "labelStart";
            this.labelStart.Size = new System.Drawing.Size(84, 20);
            this.labelStart.TabIndex = 0;
            this.labelStart.Text = "Старт шага:";
            // 
            // textBoxStart_KEA
            // 
            this.textBoxStart_KEA.Location = new System.Drawing.Point(15, 55);
            this.textBoxStart_KEA.Name = "textBoxStart_KEA";
            this.textBoxStart_KEA.Size = new System.Drawing.Size(100, 27);
            this.textBoxStart_KEA.TabIndex = 1;
            this.textBoxStart_KEA.Text = "-5";
            // 
            // labelStop
            // 
            this.labelStop.AutoSize = true;
            this.labelStop.Location = new System.Drawing.Point(150, 30);
            this.labelStop.Name = "labelStop";
            this.labelStop.Size = new System.Drawing.Size(91, 20);
            this.labelStop.TabIndex = 2;
            this.labelStop.Text = "Конец шага:";
            // 
            // textBoxStop_KEA
            // 
            this.textBoxStop_KEA.Location = new System.Drawing.Point(150, 55);
            this.textBoxStop_KEA.Name = "textBoxStop_KEA";
            this.textBoxStop_KEA.Size = new System.Drawing.Size(100, 27);
            this.textBoxStop_KEA.TabIndex = 3;
            this.textBoxStop_KEA.Text = "5";
            // 
            // buttonHelp_KEA
            // 
            this.buttonHelp_KEA.BackColor = System.Drawing.Color.DodgerBlue;
            this.buttonHelp_KEA.ForeColor = System.Drawing.Color.White;
            this.buttonHelp_KEA.Location = new System.Drawing.Point(220, 300);
            this.buttonHelp_KEA.Name = "buttonHelp_KEA";
            this.buttonHelp_KEA.Size = new System.Drawing.Size(110, 40);
            this.buttonHelp_KEA.TabIndex = 2;
            this.buttonHelp_KEA.Text = "Справка";
            this.buttonHelp_KEA.UseVisualStyleBackColor = false;
            this.buttonHelp_KEA.Click += new System.EventHandler(this.buttonHelp_KEA_Click);
            // 
            // buttonDone_KEA
            // 
            this.buttonDone_KEA.BackColor = System.Drawing.Color.Green;
            this.buttonDone_KEA.ForeColor = System.Drawing.Color.White;
            this.buttonDone_KEA.Location = new System.Drawing.Point(350, 300);
            this.buttonDone_KEA.Name = "buttonDone_KEA";
            this.buttonDone_KEA.Size = new System.Drawing.Size(110, 40);
            this.buttonDone_KEA.TabIndex = 3;
            this.buttonDone_KEA.Text = "Выполнить";
            this.buttonDone_KEA.UseVisualStyleBackColor = false;
            this.buttonDone_KEA.Click += new System.EventHandler(this.buttonDone_KEA_Click);
            // 
            // groupBoxRes
            // 
            this.groupBoxRes.Controls.Add(this.chartResult_KEA);
            this.groupBoxRes.Controls.Add(this.dataGridViewResult_KEA);
            this.groupBoxRes.Location = new System.Drawing.Point(480, 12);
            this.groupBoxRes.Name = "groupBoxRes";
            this.groupBoxRes.Size = new System.Drawing.Size(480, 420);
            this.groupBoxRes.TabIndex = 4;
            this.groupBoxRes.TabStop = false;
            this.groupBoxRes.Text = "Вывод данных";
            // 
            // dataGridViewResult_KEA
            // 
            this.dataGridViewResult_KEA.AllowUserToAddRows = false;
            this.dataGridViewResult_KEA.AllowUserToDeleteRows = false;
            this.dataGridViewResult_KEA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResult_KEA.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnX,
            this.ColumnY});
            this.dataGridViewResult_KEA.Location = new System.Drawing.Point(15, 30);
            this.dataGridViewResult_KEA.Name = "dataGridViewResult_KEA";
            this.dataGridViewResult_KEA.ReadOnly = true;
            this.dataGridViewResult_KEA.RowHeadersVisible = false;
            this.dataGridViewResult_KEA.RowHeadersWidth = 51;
            this.dataGridViewResult_KEA.Size = new System.Drawing.Size(200, 370);
            this.dataGridViewResult_KEA.TabIndex = 0;
            // 
            // ColumnX
            // 
            this.ColumnX.HeaderText = "X";
            this.ColumnX.MinimumWidth = 6;
            this.ColumnX.Name = "ColumnX";
            this.ColumnX.ReadOnly = true;
            this.ColumnX.Width = 80;
            // 
            // ColumnY
            // 
            this.ColumnY.HeaderText = "F(X)";
            this.ColumnY.MinimumWidth = 6;
            this.ColumnY.Name = "ColumnY";
            this.ColumnY.ReadOnly = true;
            this.ColumnY.Width = 80;
            // 
            // chartResult_KEA
            // 
            chartArea1.Name = "ChartArea1";
            this.chartResult_KEA.ChartAreas.Add(chartArea1);
            this.chartResult_KEA.Location = new System.Drawing.Point(225, 30);
            this.chartResult_KEA.Name = "chartResult_KEA";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Name = "Series1";
            this.chartResult_KEA.Series.Add(series1);
            this.chartResult_KEA.Size = new System.Drawing.Size(240, 370);
            this.chartResult_KEA.TabIndex = 1;
            this.chartResult_KEA.Text = "chart1";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 450);
            this.Controls.Add(this.groupBoxRes);
            this.Controls.Add(this.buttonDone_KEA);
            this.Controls.Add(this.buttonHelp_KEA);
            this.Controls.Add(this.groupBoxEntry);
            this.Controls.Add(this.groupBoxCondition);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Задание 2 | Выполнил: Котлова Е.А. | АСОиУБ-26-1";
            this.groupBoxCondition.ResumeLayout(false);
            this.groupBoxCondition.PerformLayout();
            this.groupBoxEntry.ResumeLayout(false);
            this.groupBoxEntry.PerformLayout();
            this.groupBoxRes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_KEA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartResult_KEA)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition;
        private System.Windows.Forms.Label labelTaskText;
        private System.Windows.Forms.GroupBox groupBoxEntry;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.TextBox textBoxStart_KEA;
        private System.Windows.Forms.Label labelStop;
        private System.Windows.Forms.TextBox textBoxStop_KEA;
        private System.Windows.Forms.Button buttonHelp_KEA;
        private System.Windows.Forms.Button buttonDone_KEA;
        private System.Windows.Forms.GroupBox groupBoxRes;
        private System.Windows.Forms.DataGridView dataGridViewResult_KEA;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnX;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnY;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_KEA;
    }
}

