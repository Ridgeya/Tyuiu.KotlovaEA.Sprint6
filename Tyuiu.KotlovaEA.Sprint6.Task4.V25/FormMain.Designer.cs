namespace Tyuiu.KotlovaEA.Sprint6.Task4.V25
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
            this.textBoxStart_KEA = new System.Windows.Forms.TextBox();
            this.labelStart = new System.Windows.Forms.Label();
            this.textBoxStop_KEA = new System.Windows.Forms.TextBox();
            this.labelStop = new System.Windows.Forms.Label();
            this.buttonDone_KEA = new System.Windows.Forms.Button();
            this.buttonSave_KEA = new System.Windows.Forms.Button();
            this.buttonHelp_KEA = new System.Windows.Forms.Button();
            this.groupBoxRes = new System.Windows.Forms.GroupBox();
            this.textBoxResult_KEA = new System.Windows.Forms.TextBox();
            this.labelRes = new System.Windows.Forms.Label();
            this.chartResult_KEA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxCondition.SuspendLayout();
            this.groupBoxEntry.SuspendLayout();
            this.groupBoxRes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartResult_KEA)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxCondition
            // 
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
            this.labelTaskText.Text = "Протабулировать функцию F(x) = cos(x) + 4x/2 - sin(x)*3x на диапазоне от -5 до 5.\r\nРезультат вывести в TextBox, построить график и сохранить в файл по нажатию кнопки.";
            // 
            // groupBoxEntry
            // 
            this.groupBoxEntry.Controls.Add(this.labelStop);
            this.groupBoxEntry.Controls.Add(this.textBoxStop_KEA);
            this.groupBoxEntry.Controls.Add(this.labelStart);
            this.groupBoxEntry.Controls.Add(this.textBoxStart_KEA);
            this.groupBoxEntry.Location = new System.Drawing.Point(12, 98);
            this.groupBoxEntry.Name = "groupBoxEntry";
            this.groupBoxEntry.Size = new System.Drawing.Size(250, 100);
            this.groupBoxEntry.TabIndex = 1;
            this.groupBoxEntry.TabStop = false;
            this.groupBoxEntry.Text = "Ввод данных";
            // 
            // textBoxStart_KEA
            // 
            this.textBoxStart_KEA.Location = new System.Drawing.Point(10, 50);
            this.textBoxStart_KEA.Name = "textBoxStart_KEA";
            this.textBoxStart_KEA.Size = new System.Drawing.Size(90, 27);
            this.textBoxStart_KEA.TabIndex = 1;
            this.textBoxStart_KEA.Text = "-5";
            // 
            // labelStart
            // 
            this.labelStart.AutoSize = true;
            this.labelStart.Location = new System.Drawing.Point(10, 25);
            this.labelStart.Name = "labelStart";
            this.labelStart.Size = new System.Drawing.Size(84, 20);
            this.labelStart.TabIndex = 0;
            this.labelStart.Text = "Старт шага:";
            // 
            // textBoxStop_KEA
            // 
            this.textBoxStop_KEA.Location = new System.Drawing.Point(130, 50);
            this.textBoxStop_KEA.Name = "textBoxStop_KEA";
            this.textBoxStop_KEA.Size = new System.Drawing.Size(90, 27);
            this.textBoxStop_KEA.TabIndex = 3;
            this.textBoxStop_KEA.Text = "5";
            // 
            // labelStop
            // 
            this.labelStop.AutoSize = true;
            this.labelStop.Location = new System.Drawing.Point(130, 25);
            this.labelStop.Name = "labelStop";
            this.labelStop.Size = new System.Drawing.Size(91, 20);
            this.labelStop.TabIndex = 2;
            this.labelStop.Text = "Конец шага:";
            // 
            // buttonDone_KEA
            // 
            this.buttonDone_KEA.BackColor = System.Drawing.Color.Green;
            this.buttonDone_KEA.ForeColor = System.Drawing.Color.White;
            this.buttonDone_KEA.Location = new System.Drawing.Point(280, 120);
            this.buttonDone_KEA.Name = "buttonDone_KEA";
            this.buttonDone_KEA.Size = new System.Drawing.Size(120, 50);
            this.buttonDone_KEA.TabIndex = 2;
            this.buttonDone_KEA.Text = "Выполнить";
            this.buttonDone_KEA.UseVisualStyleBackColor = false;
            this.buttonDone_KEA.Click += new System.EventHandler(this.buttonDone_KEA_Click);
            // 
            // buttonSave_KEA
            // 
            this.buttonSave_KEA.BackColor = System.Drawing.Color.DodgerBlue;
            this.buttonSave_KEA.ForeColor = System.Drawing.Color.White;
            this.buttonSave_KEA.Location = new System.Drawing.Point(420, 120);
            this.buttonSave_KEA.Name = "buttonSave_KEA";
            this.buttonSave_KEA.Size = new System.Drawing.Size(120, 50);
            this.buttonSave_KEA.TabIndex = 3;
            this.buttonSave_KEA.Text = "Сохранить";
            this.buttonSave_KEA.UseVisualStyleBackColor = false;
            this.buttonSave_KEA.Click += new System.EventHandler(this.buttonSave_KEA_Click);
            // 
            // buttonHelp_KEA
            // 
            this.buttonHelp_KEA.BackColor = System.Drawing.Color.DodgerBlue;
            this.buttonHelp_KEA.ForeColor = System.Drawing.Color.White;
            this.buttonHelp_KEA.Location = new System.Drawing.Point(560, 120);
            this.buttonHelp_KEA.Name = "buttonHelp_KEA";
            this.buttonHelp_KEA.Size = new System.Drawing.Size(120, 50);
            this.buttonHelp_KEA.TabIndex = 4;
            this.buttonHelp_KEA.Text = "Справка";
            this.buttonHelp_KEA.UseVisualStyleBackColor = false;
            this.buttonHelp_KEA.Click += new System.EventHandler(this.buttonHelp_KEA_Click);
            // 
            // groupBoxRes
            // 
            this.groupBoxRes.Controls.Add(this.chartResult_KEA);
            this.groupBoxRes.Controls.Add(this.textBoxResult_KEA);
            this.groupBoxRes.Controls.Add(this.labelRes);
            this.groupBoxRes.Location = new System.Drawing.Point(12, 204);
            this.groupBoxRes.Name = "groupBoxRes";
            this.groupBoxRes.Size = new System.Drawing.Size(760, 350);
            this.groupBoxRes.TabIndex = 5;
            this.groupBoxRes.TabStop = false;
            this.groupBoxRes.Text = "Вывод данных";
            // 
            // textBoxResult_KEA
            // 
            this.textBoxResult_KEA.Location = new System.Drawing.Point(15, 50);
            this.textBoxResult_KEA.Multiline = true;
            this.textBoxResult_KEA.Name = "textBoxResult_KEA";
            this.textBoxResult_KEA.ReadOnly = true;
            this.textBoxResult_KEA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult_KEA.Size = new System.Drawing.Size(200, 280);
            this.textBoxResult_KEA.TabIndex = 1;
            // 
            // labelRes
            // 
            this.labelRes.AutoSize = true;
            this.labelRes.Location = new System.Drawing.Point(15, 25);
            this.labelRes.Name = "labelRes";
            this.labelRes.Size = new System.Drawing.Size(78, 20);
            this.labelRes.TabIndex = 0;
            this.labelRes.Text = "Результат:";
            // 
            // chartResult_KEA
            // 
            chartArea1.Name = "ChartArea1";
            this.chartResult_KEA.ChartAreas.Add(chartArea1);
            this.chartResult_KEA.Location = new System.Drawing.Point(230, 25);
            this.chartResult_KEA.Name = "chartResult_KEA";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Name = "Series1";
            this.chartResult_KEA.Series.Add(series1);
            this.chartResult_KEA.Size = new System.Drawing.Size(510, 305);
            this.chartResult_KEA.TabIndex = 2;
            this.chartResult_KEA.Text = "chart1";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.groupBoxRes);
            this.Controls.Add(this.buttonHelp_KEA);
            this.Controls.Add(this.buttonSave_KEA);
            this.Controls.Add(this.buttonDone_KEA);
            this.Controls.Add(this.groupBoxEntry);
            this.Controls.Add(this.groupBoxCondition);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Задание 4 | Выполнил: Котлова Е.А. | АСОиУБ-26-1";
            this.groupBoxCondition.ResumeLayout(false);
            this.groupBoxCondition.PerformLayout();
            this.groupBoxEntry.ResumeLayout(false);
            this.groupBoxEntry.PerformLayout();
            this.groupBoxRes.ResumeLayout(false);
            this.groupBoxRes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartResult_KEA)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition;
        private System.Windows.Forms.Label labelTaskText;
        private System.Windows.Forms.GroupBox groupBoxEntry;
        private System.Windows.Forms.TextBox textBoxStart_KEA;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.TextBox textBoxStop_KEA;
        private System.Windows.Forms.Label labelStop;
        private System.Windows.Forms.Button buttonDone_KEA;
        private System.Windows.Forms.Button buttonSave_KEA;
        private System.Windows.Forms.Button buttonHelp_KEA;
        private System.Windows.Forms.GroupBox groupBoxRes;
        private System.Windows.Forms.TextBox textBoxResult_KEA;
        private System.Windows.Forms.Label labelRes;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_KEA;
    }
}