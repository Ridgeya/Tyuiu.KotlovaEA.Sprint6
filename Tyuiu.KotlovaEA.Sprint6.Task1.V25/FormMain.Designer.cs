namespace Tyuiu.KotlovaEA.Sprint6.Task1.V25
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
            this.groupBoxEntry = new System.Windows.Forms.GroupBox();
            this.textBoxStart_KEA = new System.Windows.Forms.TextBox();
            this.textBoxStop_KEA = new System.Windows.Forms.TextBox();
            this.labelStart = new System.Windows.Forms.Label();
            this.labelStop = new System.Windows.Forms.Label();
            this.groupBoxRes = new System.Windows.Forms.GroupBox();
            this.textBoxResult_KEA = new System.Windows.Forms.TextBox();
            this.labelRes = new System.Windows.Forms.Label();
            this.buttonDone_KEA = new System.Windows.Forms.Button();
            this.buttonHelp_KEA = new System.Windows.Forms.Button();
            this.groupBoxCondition = new System.Windows.Forms.GroupBox();
            this.labelTaskText = new System.Windows.Forms.Label();
            this.groupBoxEntry.SuspendLayout();
            this.groupBoxRes.SuspendLayout();
            this.groupBoxCondition.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxEntry
            // 
            this.groupBoxEntry.Controls.Add(this.textBoxStart_KEA);
            this.groupBoxEntry.Controls.Add(this.textBoxStop_KEA);
            this.groupBoxEntry.Controls.Add(this.labelStart);
            this.groupBoxEntry.Controls.Add(this.labelStop);
            this.groupBoxEntry.Location = new System.Drawing.Point(12, 236);
            this.groupBoxEntry.Name = "groupBoxEntry";
            this.groupBoxEntry.Size = new System.Drawing.Size(480, 100);
            this.groupBoxEntry.TabIndex = 0;
            this.groupBoxEntry.TabStop = false;
            this.groupBoxEntry.Text = "Ввод данных";
            // 
            // textBoxStart_KEA
            // 
            this.textBoxStart_KEA.Location = new System.Drawing.Point(18, 53);
            this.textBoxStart_KEA.Name = "textBoxStart_KEA";
            this.textBoxStart_KEA.Size = new System.Drawing.Size(125, 27);
            this.textBoxStart_KEA.TabIndex = 3;
            this.textBoxStart_KEA.Text = "-5";
            // 
            // textBoxStop_KEA
            // 
            this.textBoxStop_KEA.Location = new System.Drawing.Point(175, 53);
            this.textBoxStop_KEA.Name = "textBoxStop_KEA";
            this.textBoxStop_KEA.Size = new System.Drawing.Size(125, 27);
            this.textBoxStop_KEA.TabIndex = 2;
            this.textBoxStop_KEA.Text = "5";
            // 
            // labelStart
            // 
            this.labelStart.AutoSize = true;
            this.labelStart.Location = new System.Drawing.Point(18, 30);
            this.labelStart.Name = "labelStart";
            this.labelStart.Size = new System.Drawing.Size(84, 20);
            this.labelStart.TabIndex = 1;
            this.labelStart.Text = "Старт шага:";
            // 
            // labelStop
            // 
            this.labelStop.AutoSize = true;
            this.labelStop.Location = new System.Drawing.Point(175, 30);
            this.labelStop.Name = "labelStop";
            this.labelStop.Size = new System.Drawing.Size(91, 20);
            this.labelStop.TabIndex = 0;
            this.labelStop.Text = "Конец шага:";
            // 
            // groupBoxRes
            // 
            this.groupBoxRes.Controls.Add(this.textBoxResult_KEA);
            this.groupBoxRes.Controls.Add(this.labelRes);
            this.groupBoxRes.Location = new System.Drawing.Point(520, 12);
            this.groupBoxRes.Name = "groupBoxRes";
            this.groupBoxRes.Size = new System.Drawing.Size(300, 380);
            this.groupBoxRes.TabIndex = 1;
            this.groupBoxRes.TabStop = false;
            this.groupBoxRes.Text = "Вывод данных";
            // 
            // textBoxResult_KEA
            // 
            this.textBoxResult_KEA.Location = new System.Drawing.Point(15, 60);
            this.textBoxResult_KEA.Multiline = true;
            this.textBoxResult_KEA.Name = "textBoxResult_KEA";
            this.textBoxResult_KEA.ReadOnly = true;
            this.textBoxResult_KEA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult_KEA.Size = new System.Drawing.Size(270, 300);
            this.textBoxResult_KEA.TabIndex = 1;
            // 
            // labelRes
            // 
            this.labelRes.AutoSize = true;
            this.labelRes.Location = new System.Drawing.Point(15, 30);
            this.labelRes.Name = "labelRes";
            this.labelRes.Size = new System.Drawing.Size(78, 20);
            this.labelRes.TabIndex = 0;
            this.labelRes.Text = "Результат:";
            // 
            // buttonDone_KEA
            // 
            this.buttonDone_KEA.BackColor = System.Drawing.Color.Green;
            this.buttonDone_KEA.ForeColor = System.Drawing.Color.White;
            this.buttonDone_KEA.Location = new System.Drawing.Point(360, 350);
            this.buttonDone_KEA.Name = "buttonDone_KEA";
            this.buttonDone_KEA.Size = new System.Drawing.Size(132, 42);
            this.buttonDone_KEA.TabIndex = 2;
            this.buttonDone_KEA.Text = "Выполнить";
            this.buttonDone_KEA.UseVisualStyleBackColor = false;
            this.buttonDone_KEA.Click += new System.EventHandler(this.buttonDone_KEA_Click);
            // 
            // buttonHelp_KEA
            // 
            this.buttonHelp_KEA.BackColor = System.Drawing.Color.DodgerBlue;
            this.buttonHelp_KEA.ForeColor = System.Drawing.Color.White;
            this.buttonHelp_KEA.Location = new System.Drawing.Point(250, 350);
            this.buttonHelp_KEA.Name = "buttonHelp_KEA";
            this.buttonHelp_KEA.Size = new System.Drawing.Size(100, 42);
            this.buttonHelp_KEA.TabIndex = 3;
            this.buttonHelp_KEA.Text = "Справка";
            this.buttonHelp_KEA.UseVisualStyleBackColor = false;
            this.buttonHelp_KEA.Click += new System.EventHandler(this.buttonHelp_KEA_Click);
            // 
            // groupBoxCondition
            // 
            this.groupBoxCondition.Controls.Add(this.labelTaskText);
            this.groupBoxCondition.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition.Name = "groupBoxCondition";
            this.groupBoxCondition.Size = new System.Drawing.Size(480, 200);
            this.groupBoxCondition.TabIndex = 4;
            this.groupBoxCondition.TabStop = false;
            this.groupBoxCondition.Text = "Условие";
            // 
            // labelTaskText
            // 
            this.labelTaskText.AutoSize = true;
            this.labelTaskText.Location = new System.Drawing.Point(18, 30);
            this.labelTaskText.Name = "labelTaskText";
            this.labelTaskText.Size = new System.Drawing.Size(436, 60);
            this.labelTaskText.TabIndex = 0;
            this.labelTaskText.Text = "Протабулировать функцию на заданном диапазоне.\r\nРезультат вывести в виде таблицы.\r\nОкруглить до двух знаков после запятой.";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 411);
            this.Controls.Add(this.groupBoxCondition);
            this.Controls.Add(this.buttonHelp_KEA);
            this.Controls.Add(this.buttonDone_KEA);
            this.Controls.Add(this.groupBoxRes);
            this.Controls.Add(this.groupBoxEntry);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Задание 1 | Выполнил: Котлова Е.А. | АСОиУБ-26-1";
            this.groupBoxEntry.ResumeLayout(false);
            this.groupBoxEntry.PerformLayout();
            this.groupBoxRes.ResumeLayout(false);
            this.groupBoxRes.PerformLayout();
            this.groupBoxCondition.ResumeLayout(false);
            this.groupBoxCondition.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxEntry;
        private System.Windows.Forms.TextBox textBoxStart_KEA;
        private System.Windows.Forms.TextBox textBoxStop_KEA;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.Label labelStop;
        private System.Windows.Forms.GroupBox groupBoxRes;
        private System.Windows.Forms.TextBox textBoxResult_KEA;
        private System.Windows.Forms.Label labelRes;
        private System.Windows.Forms.Button buttonDone_KEA;
        private System.Windows.Forms.Button buttonHelp_KEA;
        private System.Windows.Forms.GroupBox groupBoxCondition;
        private System.Windows.Forms.Label labelTaskText;
    }
}