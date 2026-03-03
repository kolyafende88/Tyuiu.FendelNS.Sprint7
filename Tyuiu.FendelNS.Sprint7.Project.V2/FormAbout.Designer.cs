namespace Tyuiu.FendelNS.Sprint7.Project.V2
{
    partial class FormAbout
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
            labelInstruction_FNS = new Label();
            groupBoxAbout_FNS = new GroupBox();
            SuspendLayout();
            // 
            // labelInstruction_FNS
            // 
            labelInstruction_FNS.AutoSize = true;
            labelInstruction_FNS.BackColor = SystemColors.Menu;
            labelInstruction_FNS.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelInstruction_FNS.Location = new Point(12, 11);
            labelInstruction_FNS.Name = "labelInstruction_FNS";
            labelInstruction_FNS.Size = new Size(0, 17);
            labelInstruction_FNS.TabIndex = 0;
            labelInstruction_FNS.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // groupBoxAbout_FNS
            // 
            groupBoxAbout_FNS.Location = new Point(64, 12);
            groupBoxAbout_FNS.Name = "groupBoxAbout_FNS";
            groupBoxAbout_FNS.Size = new Size(162, 142);
            groupBoxAbout_FNS.TabIndex = 2;
            groupBoxAbout_FNS.TabStop = false;
            groupBoxAbout_FNS.Text = "Программа предназначена для управления базой данных филиалов сети магазинов, включая добавление, редактирование, поиск и анализ информации о торговых точках.";
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(288, 190);
            Controls.Add(groupBoxAbout_FNS);
            Controls.Add(labelInstruction_FNS);
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Руководство пользователя";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelInstruction_FNS;
        private GroupBox groupBoxAbout_FNS;
    }
}