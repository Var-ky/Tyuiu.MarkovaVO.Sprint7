namespace Tyuiu.MarkovaVO.Sprint7.ProjectV15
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
            labelAbout_MVO = new Label();
            SuspendLayout();
            // 
            // labelAbout_MVO
            // 
            labelAbout_MVO.AutoSize = true;
            labelAbout_MVO.Location = new Point(0, 0);
            labelAbout_MVO.Name = "labelAbout_MVO";
            labelAbout_MVO.Size = new Size(236, 45);
            labelAbout_MVO.TabIndex = 0;
            labelAbout_MVO.Text = "Разработчик: Маркова Варвара Олеговна\r\nгруппа: Пинб26-1\r\nSprint7";
            labelAbout_MVO.Click += this.labelAbout_MVO_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(277, 61);
            Controls.Add(labelAbout_MVO);
            Name = "FormAbout";
            Text = "Справка";
            Load += this.FormAbout_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelAbout_MVO;

        private void FormAbout_Load(object sender, EventArgs e)
        {
        }

        private void labelAbout_MVO_Click(object sender, EventArgs e)
        {
        }
    }
}