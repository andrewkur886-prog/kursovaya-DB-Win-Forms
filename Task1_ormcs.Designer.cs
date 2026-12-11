namespace kursovaya2._0
{
    partial class Task1_ormcs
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
            label2 = new Label();
            label1 = new Label();
            buttonTask1_orm = new Button();
            dateTimePickerTask1_orm = new DateTimePicker();
            dataGridViewTask1_orm = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask1_orm).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(699, 40);
            label2.TabIndex = 5;
            label2.Text = "Сведения об отгрузке продукции после заданной даты: номер склада; наименование покупателя; \r\nадрес; код изделия. При помощи обхода ORM объектов:\r\n";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(389, 299);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 9;
            label1.Text = "дата";
            // 
            // buttonTask1_orm
            // 
            buttonTask1_orm.Location = new Point(368, 381);
            buttonTask1_orm.Name = "buttonTask1_orm";
            buttonTask1_orm.Size = new Size(94, 29);
            buttonTask1_orm.TabIndex = 8;
            buttonTask1_orm.Text = "Запустить";
            buttonTask1_orm.UseVisualStyleBackColor = true;
            buttonTask1_orm.Click += buttonTask1_orm_Click;
            // 
            // dateTimePickerTask1_orm
            // 
            dateTimePickerTask1_orm.Location = new Point(287, 336);
            dateTimePickerTask1_orm.Name = "dateTimePickerTask1_orm";
            dateTimePickerTask1_orm.Size = new Size(250, 27);
            dateTimePickerTask1_orm.TabIndex = 7;
            // 
            // dataGridViewTask1_orm
            // 
            dataGridViewTask1_orm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask1_orm.Location = new Point(127, 94);
            dataGridViewTask1_orm.Name = "dataGridViewTask1_orm";
            dataGridViewTask1_orm.RowHeadersWidth = 51;
            dataGridViewTask1_orm.Size = new Size(584, 188);
            dataGridViewTask1_orm.TabIndex = 6;
            // 
            // Task1_ormcs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(848, 450);
            Controls.Add(label1);
            Controls.Add(buttonTask1_orm);
            Controls.Add(dateTimePickerTask1_orm);
            Controls.Add(dataGridViewTask1_orm);
            Controls.Add(label2);
            Name = "Task1_ormcs";
            Text = "Task1_ormcs";
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask1_orm).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Button buttonTask1_orm;
        private DateTimePicker dateTimePickerTask1_orm;
        private DataGridView dataGridViewTask1_orm;
    }
}