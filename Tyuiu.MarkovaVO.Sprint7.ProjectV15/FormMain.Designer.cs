namespace Tyuiu.MarkovaVO.Sprint7.ProjectV15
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
            components = new System.ComponentModel.Container();
            groupBoxButtons_MVO = new GroupBox();
            Number_MVO = new Label();
            textBoxNumber_MVO = new TextBox();
            textBoxFilter_MVO = new TextBox();
            Search_MVO = new Label();
            buttonAbout_MVO = new Button();
            buttonStatistics_MVO = new Button();
            buttonSearch_MVO = new Button();
            buttonSave_MVO = new Button();
            buttonLoad_MVO = new Button();
            groupBoxTable_MVO = new GroupBox();
            dataGridViewContracts_MVO = new DataGridView();
            groupBoxDiagram_MVO = new GroupBox();
            toolTipMine_MVO = new ToolTip(components);
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            groupBoxButtons_MVO.SuspendLayout();
            groupBoxTable_MVO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewContracts_MVO).BeginInit();
            SuspendLayout();
            // 
            // groupBoxButtons_MVO
            // 
            groupBoxButtons_MVO.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxButtons_MVO.Controls.Add(Number_MVO);
            groupBoxButtons_MVO.Controls.Add(textBoxNumber_MVO);
            groupBoxButtons_MVO.Controls.Add(textBoxFilter_MVO);
            groupBoxButtons_MVO.Controls.Add(Search_MVO);
            groupBoxButtons_MVO.Controls.Add(buttonAbout_MVO);
            groupBoxButtons_MVO.Controls.Add(buttonStatistics_MVO);
            groupBoxButtons_MVO.Controls.Add(buttonSearch_MVO);
            groupBoxButtons_MVO.Controls.Add(buttonSave_MVO);
            groupBoxButtons_MVO.Controls.Add(buttonLoad_MVO);
            groupBoxButtons_MVO.ImeMode = ImeMode.On;
            groupBoxButtons_MVO.Location = new Point(12, 12);
            groupBoxButtons_MVO.Name = "groupBoxButtons_MVO";
            groupBoxButtons_MVO.Size = new Size(1143, 66);
            groupBoxButtons_MVO.TabIndex = 0;
            groupBoxButtons_MVO.TabStop = false;
            groupBoxButtons_MVO.Text = "Кнопки";
            // 
            // Number_MVO
            // 
            Number_MVO.AutoSize = true;
            Number_MVO.Location = new Point(191, 30);
            Number_MVO.Name = "Number_MVO";
            Number_MVO.Size = new Size(71, 15);
            Number_MVO.TabIndex = 8;
            Number_MVO.Text = "№ столбца:";
            // 
            // textBoxNumber_MVO
            // 
            textBoxNumber_MVO.Location = new Point(268, 27);
            textBoxNumber_MVO.Name = "textBoxNumber_MVO";
            textBoxNumber_MVO.Size = new Size(38, 23);
            textBoxNumber_MVO.TabIndex = 7;
            // 
            // textBoxFilter_MVO
            // 
            textBoxFilter_MVO.Location = new Point(363, 27);
            textBoxFilter_MVO.Name = "textBoxFilter_MVO";
            textBoxFilter_MVO.Size = new Size(100, 23);
            textBoxFilter_MVO.TabIndex = 6;
            // 
            // Search_MVO
            // 
            Search_MVO.AutoSize = true;
            Search_MVO.Location = new Point(312, 31);
            Search_MVO.Name = "Search_MVO";
            Search_MVO.Size = new Size(45, 15);
            Search_MVO.TabIndex = 5;
            Search_MVO.Text = "Поиск:";
            // 
            // buttonAbout_MVO
            // 
            buttonAbout_MVO.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAbout_MVO.Location = new Point(1103, 19);
            buttonAbout_MVO.Name = "buttonAbout_MVO";
            buttonAbout_MVO.Size = new Size(34, 32);
            buttonAbout_MVO.TabIndex = 4;
            buttonAbout_MVO.Text = "?";
            buttonAbout_MVO.UseVisualStyleBackColor = true;
            buttonAbout_MVO.Click += buttonAbout_MVO_Click;
            // 
            // buttonStatistics_MVO
            // 
            buttonStatistics_MVO.Location = new Point(547, 18);
            buttonStatistics_MVO.Name = "buttonStatistics_MVO";
            buttonStatistics_MVO.Size = new Size(77, 39);
            buttonStatistics_MVO.TabIndex = 3;
            buttonStatistics_MVO.Text = "Статистика";
            buttonStatistics_MVO.UseVisualStyleBackColor = true;
            buttonStatistics_MVO.Click += buttonStatistics_MVO_Click;
            // 
            // buttonSearch_MVO
            // 
            buttonSearch_MVO.Location = new Point(469, 18);
            buttonSearch_MVO.Name = "buttonSearch_MVO";
            buttonSearch_MVO.Size = new Size(72, 40);
            buttonSearch_MVO.TabIndex = 2;
            buttonSearch_MVO.Text = "Найти";
            buttonSearch_MVO.UseVisualStyleBackColor = true;
            buttonSearch_MVO.Click += buttonSearch_MVO_Click;
            // 
            // buttonSave_MVO
            // 
            buttonSave_MVO.Location = new Point(87, 20);
            buttonSave_MVO.Name = "buttonSave_MVO";
            buttonSave_MVO.Size = new Size(77, 40);
            buttonSave_MVO.TabIndex = 1;
            buttonSave_MVO.Text = "Сохранить";
            buttonSave_MVO.UseVisualStyleBackColor = true;
            buttonSave_MVO.Click += buttonSave_MVO_Click;
            // 
            // buttonLoad_MVO
            // 
            buttonLoad_MVO.Location = new Point(6, 19);
            buttonLoad_MVO.Name = "buttonLoad_MVO";
            buttonLoad_MVO.Size = new Size(75, 40);
            buttonLoad_MVO.TabIndex = 0;
            buttonLoad_MVO.Text = "Загрузить";
            buttonLoad_MVO.UseVisualStyleBackColor = true;
            buttonLoad_MVO.Click += buttonLoad_MVO_Click;
            // 
            // groupBoxTable_MVO
            // 
            groupBoxTable_MVO.Controls.Add(dataGridViewContracts_MVO);
            groupBoxTable_MVO.Location = new Point(12, 85);
            groupBoxTable_MVO.Name = "groupBoxTable_MVO";
            groupBoxTable_MVO.Size = new Size(657, 633);
            groupBoxTable_MVO.TabIndex = 0;
            groupBoxTable_MVO.TabStop = false;
            groupBoxTable_MVO.Text = "Таблица";
            // 
            // dataGridViewContracts_MVO
            // 
            dataGridViewContracts_MVO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewContracts_MVO.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewContracts_MVO.Location = new Point(15, 22);
            dataGridViewContracts_MVO.Name = "dataGridViewContracts_MVO";
            dataGridViewContracts_MVO.Size = new Size(627, 596);
            dataGridViewContracts_MVO.TabIndex = 0;
            // 
            // groupBoxDiagram_MVO
            // 
            groupBoxDiagram_MVO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBoxDiagram_MVO.Location = new Point(675, 85);
            groupBoxDiagram_MVO.Name = "groupBoxDiagram_MVO";
            groupBoxDiagram_MVO.Size = new Size(480, 633);
            groupBoxDiagram_MVO.TabIndex = 1;
            groupBoxDiagram_MVO.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1167, 730);
            Controls.Add(groupBoxDiagram_MVO);
            Controls.Add(groupBoxTable_MVO);
            Controls.Add(groupBoxButtons_MVO);
            Name = "FormMain";
            Text = "Sprint7 | V15 | Маркова В. О.";
            groupBoxButtons_MVO.ResumeLayout(false);
            groupBoxButtons_MVO.PerformLayout();
            groupBoxTable_MVO.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewContracts_MVO).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxButtons_MVO;
        private GroupBox groupBoxTable_MVO;
        private DataGridView dataGridViewContracts_MVO;
        private Button buttonStatistics_MVO;
        private Button buttonSearch_MVO;
        private Button buttonSave_MVO;
        private Button buttonLoad_MVO;
        private GroupBox groupBoxDiagram_MVO;
        private Button buttonAbout_MVO;
        private TextBox textBoxFilter_MVO;
        private Label Search_MVO;
        private TextBox textBoxNumber_MVO;
        private Label Number_MVO;
        private ToolTip toolTipMine_MVO;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}
