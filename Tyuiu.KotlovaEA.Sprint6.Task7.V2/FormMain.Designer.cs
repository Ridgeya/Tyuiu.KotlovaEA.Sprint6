namespace Tyuiu.KotlovaEA.Sprint6.Task7.V2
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
            this.groupBoxCondition = new System.Windows.Forms.GroupBox();
            this.labelTaskText = new System.Windows.Forms.Label();
            this.buttonOpenFile_KEA = new System.Windows.Forms.Button();
            this.buttonDone_KEA = new System.Windows.Forms.Button();
            this.buttonSaveFile_KEA = new System.Windows.Forms.Button();
            this.buttonHelp_KEA = new System.Windows.Forms.Button();
            this.groupBoxIn = new System.Windows.Forms.GroupBox();
            this.dataGridViewIn_KEA = new System.Windows.Forms.DataGridView();
            this.groupBoxOut = new System.Windows.Forms.GroupBox();
            this.dataGridViewOut_KEA = new System.Windows.Forms.DataGridView();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.groupBoxCondition.SuspendLayout();
            this.groupBoxIn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_KEA)).BeginInit();
            this.groupBoxOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_KEA)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxCondition
            // 
            this.groupBoxCondition.Controls.Add(this.labelTaskText);
            this.groupBoxCondition.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition.Name = "groupBoxCondition";
            this.groupBoxCondition.Size = new System.Drawing.Size(850, 70);
            this.groupBoxCondition.TabIndex = 0;
            this.groupBoxCondition.TabStop = false;
            this.groupBoxCondition.Text = "Условие";
            // 
            // labelTaskText
            // 
            this.labelTaskText.AutoSize = true;
            this.labelTaskText.Location = new System.Drawing.Point(10, 20);
            this.labelTaskText.Name = "labelTaskText";
            this.labelTaskText.Size = new System.Drawing.Size(800, 40);
            this.labelTaskText.TabIndex = 0;
            this.labelTaskText.Text = "Дан файл InPutFileTask7V2.csv в котором хранится матрица целочисленных значений.\r\nЗагрузить файл через openFileDialog, изменить во второй строке четные числа на 555, сохранить через saveFileDialog.";
            // 
            // buttonOpenFile_KEA
            // 
            this.buttonOpenFile_KEA.Location = new System.Drawing.Point(12, 88);
            this.buttonOpenFile_KEA.Name = "buttonOpenFile_KEA";
            this.buttonOpenFile_KEA.Size = new System.Drawing.Size(60, 50);
            this.buttonOpenFile_KEA.TabIndex = 1;
            this.buttonOpenFile_KEA.Text = "📂";
            this.buttonOpenFile_KEA.UseVisualStyleBackColor = true;
            this.buttonOpenFile_KEA.Click += new System.EventHandler(this.buttonOpenFile_KEA_Click);
            // 
            // buttonDone_KEA
            // 
            this.buttonDone_KEA.Location = new System.Drawing.Point(78, 88);
            this.buttonDone_KEA.Name = "buttonDone_KEA";
            this.buttonDone_KEA.Size = new System.Drawing.Size(60, 50);
            this.buttonDone_KEA.TabIndex = 2;
            this.buttonDone_KEA.Text = "▶";
            this.buttonDone_KEA.UseVisualStyleBackColor = true;
            this.buttonDone_KEA.Click += new System.EventHandler(this.buttonDone_KEA_Click);
            // 
            // buttonSaveFile_KEA
            // 
            this.buttonSaveFile_KEA.Location = new System.Drawing.Point(144, 88);
            this.buttonSaveFile_KEA.Name = "buttonSaveFile_KEA";
            this.buttonSaveFile_KEA.Size = new System.Drawing.Size(60, 50);
            this.buttonSaveFile_KEA.TabIndex = 3;
            this.buttonSaveFile_KEA.Text = "💾";
            this.buttonSaveFile_KEA.UseVisualStyleBackColor = true;
            this.buttonSaveFile_KEA.Click += new System.EventHandler(this.buttonSaveFile_KEA_Click);
            // 
            // buttonHelp_KEA
            // 
            this.buttonHelp_KEA.Location = new System.Drawing.Point(802, 88);
            this.buttonHelp_KEA.Name = "buttonHelp_KEA";
            this.buttonHelp_KEA.Size = new System.Drawing.Size(60, 50);
            this.buttonHelp_KEA.TabIndex = 4;
            this.buttonHelp_KEA.Text = "?";
            this.buttonHelp_KEA.UseVisualStyleBackColor = true;
            this.buttonHelp_KEA.Click += new System.EventHandler(this.buttonHelp_KEA_Click);
            // 
            // groupBoxIn
            // 
            this.groupBoxIn.Controls.Add(this.dataGridViewIn_KEA);
            this.groupBoxIn.Location = new System.Drawing.Point(12, 144);
            this.groupBoxIn.Name = "groupBoxIn";
            this.groupBoxIn.Size = new System.Drawing.Size(420, 350);
            this.groupBoxIn.TabIndex = 5;
            this.groupBoxIn.TabStop = false;
            this.groupBoxIn.Text = "Ввод";
            // 
            // dataGridViewIn_KEA
            // 
            this.dataGridViewIn_KEA.AllowUserToAddRows = false;
            this.dataGridViewIn_KEA.AllowUserToDeleteRows = false;
            this.dataGridViewIn_KEA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewIn_KEA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewIn_KEA.Location = new System.Drawing.Point(3, 23);
            this.dataGridViewIn_KEA.Name = "dataGridViewIn_KEA";
            this.dataGridViewIn_KEA.ReadOnly = true;
            this.dataGridViewIn_KEA.RowHeadersVisible = false;
            this.dataGridViewIn_KEA.Size = new System.Drawing.Size(414, 324);
            this.dataGridViewIn_KEA.TabIndex = 0;
            // 
            // groupBoxOut
            // 
            this.groupBoxOut.Controls.Add(this.dataGridViewOut_KEA);
            this.groupBoxOut.Location = new System.Drawing.Point(442, 144);
            this.groupBoxOut.Name = "groupBoxOut";
            this.groupBoxOut.Size = new System.Drawing.Size(420, 350);
            this.groupBoxOut.TabIndex = 6;
            this.groupBoxOut.TabStop = false;
            this.groupBoxOut.Text = "Вывод";
            // 
            // dataGridViewOut_KEA
            // 
            this.dataGridViewOut_KEA.AllowUserToAddRows = false;
            this.dataGridViewOut_KEA.AllowUserToDeleteRows = false;
            this.dataGridViewOut_KEA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOut_KEA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewOut_KEA.Location = new System.Drawing.Point(3, 23);
            this.dataGridViewOut_KEA.Name = "dataGridViewOut_KEA";
            this.dataGridViewOut_KEA.ReadOnly = true;
            this.dataGridViewOut_KEA.RowHeadersVisible = false;
            this.dataGridViewOut_KEA.Size = new System.Drawing.Size(414, 324);
            this.dataGridViewOut_KEA.TabIndex = 0;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(874, 511);
            this.Controls.Add(this.groupBoxOut);
            this.Controls.Add(this.groupBoxIn);
            this.Controls.Add(this.buttonHelp_KEA);
            this.Controls.Add(this.buttonSaveFile_KEA);
            this.Controls.Add(this.buttonDone_KEA);
            this.Controls.Add(this.buttonOpenFile_KEA);
            this.Controls.Add(this.groupBoxCondition);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Задание 7 | Выполнил: Котлова Е.А. | АСОиУБ-26-1";
            this.groupBoxCondition.ResumeLayout(false);
            this.groupBoxCondition.PerformLayout();
            this.groupBoxIn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_KEA)).EndInit();
            this.groupBoxOut.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_KEA)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition;
        private System.Windows.Forms.Label labelTaskText;
        private System.Windows.Forms.Button buttonOpenFile_KEA;
        private System.Windows.Forms.Button buttonDone_KEA;
        private System.Windows.Forms.Button buttonSaveFile_KEA;
        private System.Windows.Forms.Button buttonHelp_KEA;
        private System.Windows.Forms.GroupBox groupBoxIn;
        private System.Windows.Forms.DataGridView dataGridViewIn_KEA;
        private System.Windows.Forms.GroupBox groupBoxOut;
        private System.Windows.Forms.DataGridView dataGridViewOut_KEA;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}