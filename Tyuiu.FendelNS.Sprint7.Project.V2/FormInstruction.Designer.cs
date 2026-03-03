using System.Windows.Forms;

namespace Tyuiu.FendelNS.Sprint7.Project.V2
{
    partial class FormInstruction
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
            pictureBoxfoto_FNS = new PictureBox();
            labelInfo_FNS = new Label();
            buttonOk_FNS = new Button();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxfoto_FNS).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxfoto_FNS
            // 
            pictureBoxfoto_FNS.Image = Properties.Resources.photo_2025_11_30_11_45_49;
            pictureBoxfoto_FNS.Location = new Point(12, 20);
            pictureBoxfoto_FNS.Name = "pictureBoxfoto_FNS";
            pictureBoxfoto_FNS.Size = new Size(105, 185);
            pictureBoxfoto_FNS.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxfoto_FNS.TabIndex = 1;
            pictureBoxfoto_FNS.TabStop = false;
            // 
            // labelInfo_FNS
            // 
            labelInfo_FNS.AutoSize = true;
            labelInfo_FNS.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 204);
            labelInfo_FNS.Location = new Point(159, 20);
            labelInfo_FNS.Name = "labelInfo_FNS";
            labelInfo_FNS.Size = new Size(0, 15);
            labelInfo_FNS.TabIndex = 2;
            // 
            // buttonOk_FNS
            // 
            buttonOk_FNS.BackColor = Color.White;
            buttonOk_FNS.FlatStyle = FlatStyle.Flat;
            buttonOk_FNS.Location = new Point(133, 172);
            buttonOk_FNS.Name = "buttonOk_FNS";
            buttonOk_FNS.Size = new Size(335, 33);
            buttonOk_FNS.TabIndex = 3;
            buttonOk_FNS.Text = "OK";
            buttonOk_FNS.UseVisualStyleBackColor = false;
            buttonOk_FNS.Click += buttonOk_NVA_Click;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(123, 38);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(345, 100);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Проект разработал студент группы СМАРТБ-24-1 Фендель Николай Сергеевич";
            // 
            // FormInstruction
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            ClientSize = new Size(480, 217);
            Controls.Add(groupBox1);
            Controls.Add(buttonOk_FNS);
            Controls.Add(labelInfo_FNS);
            Controls.Add(pictureBoxfoto_FNS);
            Name = "FormInstruction";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О разработчике";
            ((System.ComponentModel.ISupportInitialize)pictureBoxfoto_FNS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBoxfoto_FNS;
        private Label labelInfo_FNS;
        private Button buttonOk_FNS;
        private GroupBox groupBox1;
    }
}