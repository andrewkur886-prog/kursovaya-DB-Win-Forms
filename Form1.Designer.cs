namespace kursovaya2._0
{
    partial class Form1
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
            dataGridViewForm1Cust = new DataGridView();
            dataGridViewForm1Storehouses = new DataGridView();
            dataGridViewForm1Ship = new DataGridView();
            buttonPrev = new Button();
            buttonNext = new Button();
            buttonFirst = new Button();
            buttonLast = new Button();
            buttonSave = new Button();
            buttonResetMasterDetail = new Button();
            buttonRefresh = new Button();
            textBoxProdId = new TextBox();
            labelResultProc = new Label();
            buttonProcExe = new Button();
            menuStrip1 = new MenuStrip();
            формыToolStripMenuItem = new ToolStripMenuItem();
            альтернативнаяToolStripMenuItem = new ToolStripMenuItem();
            vIEWToolStripMenuItem = new ToolStripMenuItem();
            задание1ToolStripMenuItem = new ToolStripMenuItem();
            task1SQLToolStripMenuItem = new ToolStripMenuItem();
            task1ORMToolStripMenuItem = new ToolStripMenuItem();
            задание2ToolStripMenuItem = new ToolStripMenuItem();
            task2ToolStripMenuItem = new ToolStripMenuItem();
            задание3ToolStripMenuItem = new ToolStripMenuItem();
            task3SQLToolStripMenuItem = new ToolStripMenuItem();
            task3ORMToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewForm1Cust).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewForm1Storehouses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewForm1Ship).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewForm1Cust
            // 
            dataGridViewForm1Cust.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewForm1Cust.Location = new Point(109, 43);
            dataGridViewForm1Cust.Name = "dataGridViewForm1Cust";
            dataGridViewForm1Cust.RowHeadersWidth = 51;
            dataGridViewForm1Cust.Size = new Size(463, 148);
            dataGridViewForm1Cust.TabIndex = 0;
            dataGridViewForm1Cust.CellClick += dataGridViewForm1Cust_CellClick;
            // 
            // dataGridViewForm1Storehouses
            // 
            dataGridViewForm1Storehouses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewForm1Storehouses.Location = new Point(109, 215);
            dataGridViewForm1Storehouses.Name = "dataGridViewForm1Storehouses";
            dataGridViewForm1Storehouses.RowHeadersWidth = 51;
            dataGridViewForm1Storehouses.Size = new Size(463, 148);
            dataGridViewForm1Storehouses.TabIndex = 1;
            dataGridViewForm1Storehouses.CellClick += dataGridViewForm1Storehouses_CellClick;
            // 
            // dataGridViewForm1Ship
            // 
            dataGridViewForm1Ship.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewForm1Ship.Location = new Point(109, 388);
            dataGridViewForm1Ship.Name = "dataGridViewForm1Ship";
            dataGridViewForm1Ship.RowHeadersWidth = 51;
            dataGridViewForm1Ship.Size = new Size(1073, 184);
            dataGridViewForm1Ship.TabIndex = 2;
            dataGridViewForm1Ship.CellClick += dataGridViewForm1Ship_CellClick;
            dataGridViewForm1Ship.CurrentCellChanged += dataGridViewForm1Ship_CurrentCellChanged;
            // 
            // buttonPrev
            // 
            buttonPrev.Location = new Point(109, 590);
            buttonPrev.Name = "buttonPrev";
            buttonPrev.Size = new Size(165, 29);
            buttonPrev.TabIndex = 3;
            buttonPrev.Text = "Предыдущая";
            buttonPrev.UseVisualStyleBackColor = true;
            buttonPrev.Click += buttonPrev_Click;
            // 
            // buttonNext
            // 
            buttonNext.Location = new Point(109, 625);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(165, 29);
            buttonNext.TabIndex = 4;
            buttonNext.Text = "Следующая";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += buttonNext_Click;
            // 
            // buttonFirst
            // 
            buttonFirst.Location = new Point(323, 590);
            buttonFirst.Name = "buttonFirst";
            buttonFirst.Size = new Size(165, 29);
            buttonFirst.TabIndex = 5;
            buttonFirst.Text = "В начало";
            buttonFirst.UseVisualStyleBackColor = true;
            buttonFirst.Click += buttonFirst_Click;
            // 
            // buttonLast
            // 
            buttonLast.Location = new Point(323, 625);
            buttonLast.Name = "buttonLast";
            buttonLast.Size = new Size(165, 29);
            buttonLast.TabIndex = 6;
            buttonLast.Text = "В конец";
            buttonLast.UseVisualStyleBackColor = true;
            buttonLast.Click += buttonLast_Click;
            // 
            // buttonSave
            // 
            buttonSave.Font = new Font("Segoe UI", 16F);
            buttonSave.Location = new Point(985, 593);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(197, 61);
            buttonSave.TabIndex = 7;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonResetMasterDetail
            // 
            buttonResetMasterDetail.Location = new Point(601, 617);
            buttonResetMasterDetail.Name = "buttonResetMasterDetail";
            buttonResetMasterDetail.Size = new Size(196, 37);
            buttonResetMasterDetail.TabIndex = 8;
            buttonResetMasterDetail.Text = "Сбросить Master-Detail";
            buttonResetMasterDetail.UseVisualStyleBackColor = true;
            buttonResetMasterDetail.Click += buttonResetMasterDetail_Click;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Font = new Font("Segoe UI", 10F);
            buttonRefresh.Location = new Point(817, 617);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(152, 35);
            buttonRefresh.TabIndex = 9;
            buttonRefresh.Text = "Обновить";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // textBoxProdId
            // 
            textBoxProdId.Location = new Point(844, 175);
            textBoxProdId.Name = "textBoxProdId";
            textBoxProdId.Size = new Size(125, 27);
            textBoxProdId.TabIndex = 10;
            // 
            // labelResultProc
            // 
            labelResultProc.AutoSize = true;
            labelResultProc.Location = new Point(667, 285);
            labelResultProc.Name = "labelResultProc";
            labelResultProc.Size = new Size(0, 20);
            labelResultProc.TabIndex = 11;
            // 
            // buttonProcExe
            // 
            buttonProcExe.Location = new Point(817, 218);
            buttonProcExe.Name = "buttonProcExe";
            buttonProcExe.Size = new Size(183, 29);
            buttonProcExe.TabIndex = 12;
            buttonProcExe.Text = "Вызов процедуры";
            buttonProcExe.UseVisualStyleBackColor = true;
            buttonProcExe.Click += buttonProcExe_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { формыToolStripMenuItem, задание1ToolStripMenuItem, задание2ToolStripMenuItem, задание3ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1313, 28);
            menuStrip1.TabIndex = 13;
            menuStrip1.Text = "menuStrip1";
            // 
            // формыToolStripMenuItem
            // 
            формыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { альтернативнаяToolStripMenuItem, vIEWToolStripMenuItem });
            формыToolStripMenuItem.Name = "формыToolStripMenuItem";
            формыToolStripMenuItem.Size = new Size(74, 24);
            формыToolStripMenuItem.Text = "Формы";
            // 
            // альтернативнаяToolStripMenuItem
            // 
            альтернативнаяToolStripMenuItem.Name = "альтернативнаяToolStripMenuItem";
            альтернативнаяToolStripMenuItem.Size = new Size(206, 26);
            альтернативнаяToolStripMenuItem.Text = "Альтернативная";
            альтернативнаяToolStripMenuItem.Click += альтернативнаяToolStripMenuItem_Click;
            // 
            // vIEWToolStripMenuItem
            // 
            vIEWToolStripMenuItem.Name = "vIEWToolStripMenuItem";
            vIEWToolStripMenuItem.Size = new Size(206, 26);
            vIEWToolStripMenuItem.Text = "VIEW";
            vIEWToolStripMenuItem.Click += vIEWToolStripMenuItem_Click;
            // 
            // задание1ToolStripMenuItem
            // 
            задание1ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { task1SQLToolStripMenuItem, task1ORMToolStripMenuItem });
            задание1ToolStripMenuItem.Name = "задание1ToolStripMenuItem";
            задание1ToolStripMenuItem.Size = new Size(93, 24);
            задание1ToolStripMenuItem.Text = "Задание 1";
            // 
            // task1SQLToolStripMenuItem
            // 
            task1SQLToolStripMenuItem.Name = "task1SQLToolStripMenuItem";
            task1SQLToolStripMenuItem.Size = new Size(164, 26);
            task1SQLToolStripMenuItem.Text = "Task1 SQL";
            task1SQLToolStripMenuItem.Click += task1SQLToolStripMenuItem_Click_1;
            // 
            // task1ORMToolStripMenuItem
            // 
            task1ORMToolStripMenuItem.Name = "task1ORMToolStripMenuItem";
            task1ORMToolStripMenuItem.Size = new Size(164, 26);
            task1ORMToolStripMenuItem.Text = "Task1 ORM";
            task1ORMToolStripMenuItem.Click += task1ORMToolStripMenuItem_Click;
            // 
            // задание2ToolStripMenuItem
            // 
            задание2ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { task2ToolStripMenuItem });
            задание2ToolStripMenuItem.Name = "задание2ToolStripMenuItem";
            задание2ToolStripMenuItem.Size = new Size(93, 24);
            задание2ToolStripMenuItem.Text = "Задание 2";
            // 
            // task2ToolStripMenuItem
            // 
            task2ToolStripMenuItem.Name = "task2ToolStripMenuItem";
            task2ToolStripMenuItem.Size = new Size(127, 26);
            task2ToolStripMenuItem.Text = "Task2";
            task2ToolStripMenuItem.Click += task2ToolStripMenuItem_Click;
            // 
            // задание3ToolStripMenuItem
            // 
            задание3ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { task3SQLToolStripMenuItem, task3ORMToolStripMenuItem });
            задание3ToolStripMenuItem.Name = "задание3ToolStripMenuItem";
            задание3ToolStripMenuItem.Size = new Size(93, 24);
            задание3ToolStripMenuItem.Text = "Задание 3";
            // 
            // task3SQLToolStripMenuItem
            // 
            task3SQLToolStripMenuItem.Name = "task3SQLToolStripMenuItem";
            task3SQLToolStripMenuItem.Size = new Size(164, 26);
            task3SQLToolStripMenuItem.Text = "Task3 SQL";
            task3SQLToolStripMenuItem.Click += task3SQLToolStripMenuItem_Click;
            // 
            // task3ORMToolStripMenuItem
            // 
            task3ORMToolStripMenuItem.Name = "task3ORMToolStripMenuItem";
            task3ORMToolStripMenuItem.Size = new Size(164, 26);
            task3ORMToolStripMenuItem.Text = "Task3 ORM";
            task3ORMToolStripMenuItem.Click += task3ORMToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(807, 138);
            label1.Name = "label1";
            label1.Size = new Size(203, 20);
            label1.TabIndex = 14;
            label1.Text = "Сведения по коду продукта:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1313, 674);
            Controls.Add(label1);
            Controls.Add(buttonProcExe);
            Controls.Add(labelResultProc);
            Controls.Add(textBoxProdId);
            Controls.Add(buttonRefresh);
            Controls.Add(buttonResetMasterDetail);
            Controls.Add(buttonSave);
            Controls.Add(buttonLast);
            Controls.Add(buttonFirst);
            Controls.Add(buttonNext);
            Controls.Add(buttonPrev);
            Controls.Add(dataGridViewForm1Ship);
            Controls.Add(dataGridViewForm1Storehouses);
            Controls.Add(dataGridViewForm1Cust);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewForm1Cust).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewForm1Storehouses).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewForm1Ship).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewForm1Cust;
        private DataGridView dataGridViewForm1Storehouses;
        private DataGridView dataGridViewForm1Ship;
        private Button buttonPrev;
        private Button buttonNext;
        private Button buttonFirst;
        private Button buttonLast;
        private Button buttonSave;
        private Button buttonResetMasterDetail;
        private Button buttonRefresh;
        private TextBox textBoxProdId;
        private Label labelResultProc;
        private Button buttonProcExe;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem формыToolStripMenuItem;
        private ToolStripMenuItem альтернативнаяToolStripMenuItem;
        private ToolStripMenuItem vIEWToolStripMenuItem;
        private ToolStripMenuItem задание1ToolStripMenuItem;
        private ToolStripMenuItem task1SQLToolStripMenuItem;
        private ToolStripMenuItem task1ORMToolStripMenuItem;
        private ToolStripMenuItem задание2ToolStripMenuItem;
        private ToolStripMenuItem task2ToolStripMenuItem;
        private ToolStripMenuItem задание3ToolStripMenuItem;
        private ToolStripMenuItem task3SQLToolStripMenuItem;
        private ToolStripMenuItem task3ORMToolStripMenuItem;
        private Label label1;
    }
}
