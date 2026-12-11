namespace kursovaya2._0
{
    partial class Task1_sql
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
            label1 = new Label();
            dataGridViewTask1_sql = new DataGridView();
            buttonTask1_sqlExe = new Button();
            labelTask1_sql = new Label();
            dateTimePickerTask1_sql = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask1_sql).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(695, 80);
            label1.TabIndex = 5;
            label1.Text = "Сведения об отгрузке продукции после заданной даты: номер склада; наименование покупателя;\r\nадрес; код изделия. При помощи SQL-запроса:\r\n\r\n\r\n";
            // 
            // dataGridViewTask1_sql
            // 
            dataGridViewTask1_sql.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask1_sql.Location = new Point(252, 102);
            dataGridViewTask1_sql.Name = "dataGridViewTask1_sql";
            dataGridViewTask1_sql.RowHeadersWidth = 51;
            dataGridViewTask1_sql.Size = new Size(544, 188);
            dataGridViewTask1_sql.TabIndex = 6;
            // 
            // buttonTask1_sqlExe
            // 
            buttonTask1_sqlExe.Location = new Point(482, 405);
            buttonTask1_sqlExe.Name = "buttonTask1_sqlExe";
            buttonTask1_sqlExe.Size = new Size(94, 29);
            buttonTask1_sqlExe.TabIndex = 9;
            buttonTask1_sqlExe.Text = "Заполнить";
            buttonTask1_sqlExe.UseVisualStyleBackColor = true;
            buttonTask1_sqlExe.Click += buttonTask1_sqlExe_Click_1;
            // 
            // labelTask1_sql
            // 
            labelTask1_sql.AutoSize = true;
            labelTask1_sql.Location = new Point(506, 322);
            labelTask1_sql.Name = "labelTask1_sql";
            labelTask1_sql.Size = new Size(41, 20);
            labelTask1_sql.TabIndex = 8;
            labelTask1_sql.Text = "Дата";
            // 
            // dateTimePickerTask1_sql
            // 
            dateTimePickerTask1_sql.Location = new Point(398, 355);
            dateTimePickerTask1_sql.Name = "dateTimePickerTask1_sql";
            dateTimePickerTask1_sql.Size = new Size(250, 27);
            dateTimePickerTask1_sql.TabIndex = 7;
            // 
            // Task1_sql
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1047, 508);
            Controls.Add(buttonTask1_sqlExe);
            Controls.Add(labelTask1_sql);
            Controls.Add(dateTimePickerTask1_sql);
            Controls.Add(dataGridViewTask1_sql);
            Controls.Add(label1);
            Name = "Task1_sql";
            Text = "Task1_sql";
            Load += Task1_sql_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask1_sql).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridViewTask1_sql;
        private Button buttonTask1_sqlExe;
        private Label labelTask1_sql;
        private DateTimePicker dateTimePickerTask1_sql;
    }
}