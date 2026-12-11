namespace kursovaya2._0
{
    partial class Task3_sql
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Task3_sql));
            label1 = new Label();
            buttonTask3_sqlExe = new Button();
            dataGridViewTask3_sql = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask3_sql).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 9);
            label1.Name = "label1";
            label1.Size = new Size(738, 60);
            label1.TabIndex = 5;
            label1.Text = resources.GetString("label1.Text");
            // 
            // buttonTask3_sqlExe
            // 
            buttonTask3_sqlExe.Location = new Point(357, 352);
            buttonTask3_sqlExe.Name = "buttonTask3_sqlExe";
            buttonTask3_sqlExe.Size = new Size(94, 29);
            buttonTask3_sqlExe.TabIndex = 4;
            buttonTask3_sqlExe.Text = "Запустить";
            buttonTask3_sqlExe.UseVisualStyleBackColor = true;
            buttonTask3_sqlExe.Click += buttonTask3_sqlExe_Click;
            // 
            // dataGridViewTask3_sql
            // 
            dataGridViewTask3_sql.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask3_sql.Location = new Point(203, 105);
            dataGridViewTask3_sql.Name = "dataGridViewTask3_sql";
            dataGridViewTask3_sql.RowHeadersWidth = 51;
            dataGridViewTask3_sql.Size = new Size(404, 188);
            dataGridViewTask3_sql.TabIndex = 3;
            // 
            // Task3_sql
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(buttonTask3_sqlExe);
            Controls.Add(dataGridViewTask3_sql);
            Name = "Task3_sql";
            Text = "Task3_sql";
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask3_sql).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button buttonTask3_sqlExe;
        private DataGridView dataGridViewTask3_sql;
    }
}