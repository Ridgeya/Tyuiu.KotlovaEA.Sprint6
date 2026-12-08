using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Tyuiu.KotlovaEA.Sprint6.Task0.V18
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
            buttonDone = new Button();
            textBoxVarX_KEA = new TextBox();
            textBoxResult_KEA = new TextBox();
            textBoxTask = new TextBox();
            pictureBoxFormula = new PictureBox();
            buttonHelp_KEA = new Button();
            labelRes = new Label();
            groupBoxEntry = new GroupBox();
            groupBoxCondition = new GroupBox();
            groupBoxRes = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).BeginInit();
            groupBoxEntry.SuspendLayout();
            groupBoxCondition.SuspendLayout();
            groupBoxRes.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(778, 478);
            buttonDone.Margin = new Padding(4, 4, 4, 4);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(184, 55);
            buttonDone.TabIndex = 0;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_KEA_Click;
            // 
            // textBoxVarX_KEA
            // 
            textBoxVarX_KEA.Location = new Point(8, 52);
            textBoxVarX_KEA.Margin = new Padding(4, 4, 4, 4);
            textBoxVarX_KEA.Name = "textBoxVarX_KEA";
            textBoxVarX_KEA.Size = new Size(155, 31);
            textBoxVarX_KEA.TabIndex = 1;
            textBoxVarX_KEA.KeyPress += textBoxVarX_KEA_KeyPress;
            // 
            // textBoxResult_KEA
            // 
            textBoxResult_KEA.Location = new Point(8, 79);
            textBoxResult_KEA.Margin = new Padding(4, 4, 4, 4);
            textBoxResult_KEA.Name = "textBoxResult_KEA";
            textBoxResult_KEA.ReadOnly = true;
            textBoxResult_KEA.Size = new Size(155, 31);
            textBoxResult_KEA.TabIndex = 2;
            // 
            // textBoxTask
            // 
            textBoxTask.Location = new Point(9, 41);
            textBoxTask.Margin = new Padding(4, 4, 4, 4);
            textBoxTask.Multiline = true;
            textBoxTask.Name = "textBoxTask";
            textBoxTask.ReadOnly = true;
            textBoxTask.Size = new Size(418, 154);
            textBoxTask.TabIndex = 3;
            textBoxTask.Text = "Вычислить выражение по формуле";
            // 
            // pictureBoxFormula
            // 
            pictureBoxFormula.Image = Properties.Resources._123;
            pictureBoxFormula.Location = new Point(720, 32);
            pictureBoxFormula.Margin = new Padding(4, 4, 4, 4);
            pictureBoxFormula.Name = "pictureBoxFormula";
            pictureBoxFormula.Size = new Size(207, 108);
            pictureBoxFormula.TabIndex = 4;
            pictureBoxFormula.TabStop = false;
            // 
            // buttonHelp_KEA
            // 
            buttonHelp_KEA.FlatStyle = FlatStyle.Flat;
            buttonHelp_KEA.Location = new Point(701, 478);
            buttonHelp_KEA.Margin = new Padding(4, 4, 4, 4);
            buttonHelp_KEA.Name = "buttonHelp_KEA";
            buttonHelp_KEA.Size = new Size(49, 46);
            buttonHelp_KEA.TabIndex = 0;
            buttonHelp_KEA.Text = "?";
            buttonHelp_KEA.UseVisualStyleBackColor = true;
            buttonHelp_KEA.Click += buttonHelp_KEA_Click;
            // 
            // labelRes
            // 
            labelRes.AutoSize = true;
            labelRes.Location = new Point(8, 50);
            labelRes.Margin = new Padding(4, 0, 4, 0);
            labelRes.Name = "labelRes";
            labelRes.Size = new Size(93, 25);
            labelRes.TabIndex = 7;
            labelRes.Text = "Результат:";
            // 
            // groupBoxEntry
            // 
            groupBoxEntry.Controls.Add(textBoxVarX_KEA);
            groupBoxEntry.Location = new Point(35, 324);
            groupBoxEntry.Margin = new Padding(4, 4, 4, 4);
            groupBoxEntry.Name = "groupBoxEntry";
            groupBoxEntry.Padding = new Padding(4, 4, 4, 4);
            groupBoxEntry.Size = new Size(630, 135);
            groupBoxEntry.TabIndex = 9;
            groupBoxEntry.TabStop = false;
            groupBoxEntry.Text = "Ввод данных";
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(textBoxTask);
            groupBoxCondition.Controls.Add(pictureBoxFormula);
            groupBoxCondition.Location = new Point(35, 50);
            groupBoxCondition.Margin = new Padding(4, 4, 4, 4);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Padding = new Padding(4, 4, 4, 4);
            groupBoxCondition.Size = new Size(950, 240);
            groupBoxCondition.TabIndex = 10;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие";
            // 
            // groupBoxRes
            // 
            groupBoxRes.Controls.Add(textBoxResult_KEA);
            groupBoxRes.Controls.Add(labelRes);
            groupBoxRes.Location = new Point(672, 298);
            groupBoxRes.Margin = new Padding(4, 4, 4, 4);
            groupBoxRes.Name = "groupBoxRes";
            groupBoxRes.Padding = new Padding(4, 4, 4, 4);
            groupBoxRes.Size = new Size(312, 161);
            groupBoxRes.TabIndex = 11;
            groupBoxRes.TabStop = false;
            groupBoxRes.Text = "Вывод данных";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 562);
            Controls.Add(groupBoxRes);
            Controls.Add(groupBoxCondition);
            Controls.Add(groupBoxEntry);
            Controls.Add(buttonHelp_KEA);
            Controls.Add(buttonDone);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6|Таск 0|Вариант 18|Котлова Е.А.";
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).EndInit();
            groupBoxEntry.ResumeLayout(false);
            groupBoxEntry.PerformLayout();
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            groupBoxRes.ResumeLayout(false);
            groupBoxRes.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.TextBox textBoxVarX_KEA;
        private System.Windows.Forms.TextBox textBoxResult_KEA;
        private System.Windows.Forms.TextBox textBoxTask;
        private System.Windows.Forms.PictureBox pictureBoxFormula;
        private System.Windows.Forms.Button buttonHelp_KEA;
        private System.Windows.Forms.Label labelRes;
        private System.Windows.Forms.GroupBox groupBoxEntry;
        private System.Windows.Forms.GroupBox groupBoxCondition;
        private System.Windows.Forms.GroupBox groupBoxRes;
    }
}