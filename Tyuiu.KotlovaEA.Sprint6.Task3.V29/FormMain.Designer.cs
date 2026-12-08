namespace Tyuiu.KotlovaEA.Sprint6.Task3.V29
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
            groupBoxCondition = new GroupBox();
            labelTaskText = new Label();
            groupBoxRes = new GroupBox();
            dataGridViewResult_KEA = new DataGridView();
            labelRes = new Label();
            buttonHelp_KEA = new Button();
            buttonDone_KEA = new Button();
            groupBoxCondition.SuspendLayout();
            groupBoxRes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KEA).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(labelTaskText);
            groupBoxCondition.Location = new Point(15, 15);
            groupBoxCondition.Margin = new Padding(4, 4, 4, 4);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Padding = new Padding(4, 4, 4, 4);
            groupBoxCondition.Size = new Size(500, 250);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие";
            // 
            // labelTaskText
            // 
            labelTaskText.AutoSize = true;
            labelTaskText.Location = new Point(8, 28);
            labelTaskText.Margin = new Padding(4, 0, 4, 0);
            labelTaskText.Name = "labelTaskText";
            labelTaskText.Size = new Size(486, 225);
            labelTaskText.TabIndex = 0;
            labelTaskText.Text = "Дан массив 5 на 5 элементов:\r\n\r\n-2 -13 -15 -9 -17\r\n13 -20 -15 27 18\r\n-12 -1 -20 13 0\r\n15 32 18 -12 -18\r\n16 5 3 -5 -8\r\n\r\nВыполнить сортировку по возрастанию в пятом столбце.";
            // 
            // groupBoxRes
            // 
            groupBoxRes.Controls.Add(dataGridViewResult_KEA);
            groupBoxRes.Controls.Add(labelRes);
            groupBoxRes.Location = new Point(538, 15);
            groupBoxRes.Margin = new Padding(4, 4, 4, 4);
            groupBoxRes.Name = "groupBoxRes";
            groupBoxRes.Padding = new Padding(4, 4, 4, 4);
            groupBoxRes.Size = new Size(425, 438);
            groupBoxRes.TabIndex = 1;
            groupBoxRes.TabStop = false;
            groupBoxRes.Text = "Вывод данных";
            // 
            // dataGridViewResult_KEA
            // 
            dataGridViewResult_KEA.AllowUserToAddRows = false;
            dataGridViewResult_KEA.AllowUserToDeleteRows = false;
            dataGridViewResult_KEA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_KEA.Location = new Point(19, 75);
            dataGridViewResult_KEA.Margin = new Padding(4, 4, 4, 4);
            dataGridViewResult_KEA.Name = "dataGridViewResult_KEA";
            dataGridViewResult_KEA.ReadOnly = true;
            dataGridViewResult_KEA.RowHeadersVisible = false;
            dataGridViewResult_KEA.RowHeadersWidth = 62;
            dataGridViewResult_KEA.Size = new Size(388, 338);
            dataGridViewResult_KEA.TabIndex = 1;
            // 
            // labelRes
            // 
            labelRes.AutoSize = true;
            labelRes.Location = new Point(19, 38);
            labelRes.Margin = new Padding(4, 0, 4, 0);
            labelRes.Name = "labelRes";
            labelRes.Size = new Size(93, 25);
            labelRes.TabIndex = 0;
            labelRes.Text = "Результат:";
            // 
            // buttonHelp_KEA
            // 
            buttonHelp_KEA.BackColor = Color.DodgerBlue;
            buttonHelp_KEA.ForeColor = Color.White;
            buttonHelp_KEA.Location = new Point(675, 475);
            buttonHelp_KEA.Margin = new Padding(4, 4, 4, 4);
            buttonHelp_KEA.Name = "buttonHelp_KEA";
            buttonHelp_KEA.Size = new Size(125, 50);
            buttonHelp_KEA.TabIndex = 2;
            buttonHelp_KEA.Text = "Справка";
            buttonHelp_KEA.UseVisualStyleBackColor = false;
            buttonHelp_KEA.Click += buttonHelp_KEA_Click;
            // 
            // buttonDone_KEA
            // 
            buttonDone_KEA.BackColor = Color.Green;
            buttonDone_KEA.ForeColor = Color.White;
            buttonDone_KEA.Location = new Point(825, 475);
            buttonDone_KEA.Margin = new Padding(4, 4, 4, 4);
            buttonDone_KEA.Name = "buttonDone_KEA";
            buttonDone_KEA.Size = new Size(138, 50);
            buttonDone_KEA.TabIndex = 3;
            buttonDone_KEA.Text = "Выполнить";
            buttonDone_KEA.UseVisualStyleBackColor = false;
            buttonDone_KEA.Click += buttonDone_KEA_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 551);
            Controls.Add(buttonDone_KEA);
            Controls.Add(buttonHelp_KEA);
            Controls.Add(groupBoxRes);
            Controls.Add(groupBoxCondition);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 3 | Выполнил: Котлова Е.А. | АСОиУБ-26-1";
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            groupBoxRes.ResumeLayout(false);
            groupBoxRes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KEA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition;
        private System.Windows.Forms.Label labelTaskText;
        private System.Windows.Forms.GroupBox groupBoxRes;
        private System.Windows.Forms.DataGridView dataGridViewResult_KEA;
        private System.Windows.Forms.Label labelRes;
        private System.Windows.Forms.Button buttonHelp_KEA;
        private System.Windows.Forms.Button buttonDone_KEA;
    }
}
