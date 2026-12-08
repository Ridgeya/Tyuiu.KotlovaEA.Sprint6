namespace Tyuiu.KotlovaEA.Sprint6.Task6.V18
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
            this.buttonOpenFile_KEA = new System.Windows.Forms.Button();
            this.buttonHelp_KEA = new System.Windows.Forms.Button();
            this.textBoxIn_KEA = new System.Windows.Forms.TextBox();
            this.textBoxOut_KEA = new System.Windows.Forms.TextBox();
            this.groupBoxIn = new System.Windows.Forms.GroupBox();
            this.groupBoxOut = new System.Windows.Forms.GroupBox();
            this.labelTaskText = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.groupBoxIn.SuspendLayout();
            this.groupBoxOut.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonOpenFile_KEA
            // 
            this.buttonOpenFile_KEA.BackColor = System.Drawing.Color.LightGreen;
            this.buttonOpenFile_KEA.Location = new System.Drawing.Point(15, 15);
            this.buttonOpenFile_KEA.Name = "buttonOpenFile_KEA";
            this.buttonOpenFile_KEA.Size = new System.Drawing.Size(60, 60);
            this.buttonOpenFile_KEA.TabIndex = 0;
            this.buttonOpenFile_KEA.Text = "📂";
            this.buttonOpenFile_KEA.UseVisualStyleBackColor = false;
            this.buttonOpenFile_KEA.Click += new System.EventHandler(this.buttonOpenFile_KEA_Click);
            // 
            // buttonHelp_KEA
            // 
            this.buttonHelp_KEA.BackColor = System.Drawing.Color.LightBlue;
            this.buttonHelp_KEA.Location = new System.Drawing.Point(715, 15);
            this.buttonHelp_KEA.Name = "buttonHelp_KEA";
            this.buttonHelp_KEA.Size = new System.Drawing.Size(60, 60);
            this.buttonHelp_KEA.TabIndex = 1;
            this.buttonHelp_KEA.Text = "?";
            this.buttonHelp_KEA.UseVisualStyleBackColor = false;
            this.buttonHelp_KEA.Click += new System.EventHandler(this.buttonHelp_KEA_Click);
            // 
            // textBoxIn_KEA
            // 
            this.textBoxIn_KEA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxIn_KEA.Location = new System.Drawing.Point(3, 23);
            this.textBoxIn_KEA.Multiline = true;
            this.textBoxIn_KEA.Name = "textBoxIn_KEA";
            this.textBoxIn_KEA.ReadOnly = true;
            this.textBoxIn_KEA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxIn_KEA.Size = new System.Drawing.Size(370, 330);
            this.textBoxIn_KEA.TabIndex = 2;
            // 
            // textBoxOut_KEA
            // 
            this.textBoxOut_KEA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxOut_KEA.Location = new System.Drawing.Point(3, 23);
            this.textBoxOut_KEA.Multiline = true;
            this.textBoxOut_KEA.Name = "textBoxOut_KEA";
            this.textBoxOut_KEA.ReadOnly = true;
            this.textBoxOut_KEA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOut_KEA.Size = new System.Drawing.Size(370, 330);
            this.textBoxOut_KEA.TabIndex = 3;
            // 
            // groupBoxIn
            // 
            this.groupBoxIn.Controls.Add(this.textBoxIn_KEA);
            this.groupBoxIn.Location = new System.Drawing.Point(15, 90);
            this.groupBoxIn.Name = "groupBoxIn";
            this.groupBoxIn.Size = new System.Drawing.Size(376, 356);
            this.groupBoxIn.TabIndex = 4;
            this.groupBoxIn.TabStop = false;
            this.groupBoxIn.Text = "Ввод";
            // 
            // groupBoxOut
            // 
            this.groupBoxOut.Controls.Add(this.textBoxOut_KEA);
            this.groupBoxOut.Location = new System.Drawing.Point(399, 90);
            this.groupBoxOut.Name = "groupBoxOut";
            this.groupBoxOut.Size = new System.Drawing.Size(376, 356);
            this.groupBoxOut.TabIndex = 5;
            this.groupBoxOut.TabStop = false;
            this.groupBoxOut.Text = "Вывод";
            // 
            // labelTaskText
            // 
            this.labelTaskText.AutoSize = true;
            this.labelTaskText.Location = new System.Drawing.Point(90, 15);
            this.labelTaskText.Name = "labelTaskText";
            this.labelTaskText.Size = new System.Drawing.Size(600, 60);
            this.labelTaskText.TabIndex = 6;
            this.labelTaskText.Text = "Дан файл, который может находится в любом месте на диске. Загрузить файл в textBoxIn.\r\nНайти в файле все строки, содержащие букву \'n\'. Результат вывести в textBoxOut.";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 460);
            this.Controls.Add(this.labelTaskText);
            this.Controls.Add(this.groupBoxOut);
            this.Controls.Add(this.groupBoxIn);
            this.Controls.Add(this.buttonHelp_KEA);
            this.Controls.Add(this.buttonOpenFile_KEA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Задание 6 | Выполнил: Котлова Е.А. | АСОиУБ-26-1";
            this.groupBoxIn.ResumeLayout(false);
            this.groupBoxIn.PerformLayout();
            this.groupBoxOut.ResumeLayout(false);
            this.groupBoxOut.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button buttonOpenFile_KEA;
        private System.Windows.Forms.Button buttonHelp_KEA;
        private System.Windows.Forms.TextBox textBoxIn_KEA;
        private System.Windows.Forms.TextBox textBoxOut_KEA;
        private System.Windows.Forms.GroupBox groupBoxIn;
        private System.Windows.Forms.GroupBox groupBoxOut;
        private System.Windows.Forms.Label labelTaskText;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}