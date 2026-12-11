namespace kursovaya2._0
{
    partial class Task3_orm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Task3_orm));
            label1 = new Label();
            buttonTask3_ormExe = new Button();
            dataGridViewTask3_orm = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask3_orm).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(13, 12);
            label1.Name = "label1";
            label1.Size = new Size(738, 60);
            label1.TabIndex = 5;
            label1.Text = resources.GetString("label1.Text");
            // 
            // buttonTask3_ormExe
            // 
            buttonTask3_ormExe.Location = new Point(352, 317);
            buttonTask3_ormExe.Name = "buttonTask3_ormExe";
            buttonTask3_ormExe.Size = new Size(94, 29);
            buttonTask3_ormExe.TabIndex = 4;
            buttonTask3_ormExe.Text = "Запустить";
            buttonTask3_ormExe.UseVisualStyleBackColor = true;
            buttonTask3_ormExe.Click += buttonTask3_ormExe_Click;
            // 
            // dataGridViewTask3_orm
            // 
            dataGridViewTask3_orm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask3_orm.Location = new Point(244, 96);
            dataGridViewTask3_orm.Name = "dataGridViewTask3_orm";
            dataGridViewTask3_orm.RowHeadersWidth = 51;
            dataGridViewTask3_orm.Size = new Size(300, 188);
            dataGridViewTask3_orm.TabIndex = 3;
            // 
            // Task3_orm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(buttonTask3_ormExe);
            Controls.Add(dataGridViewTask3_orm);
            Name = "Task3_orm";
            Text = "Task3_orm";
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask3_orm).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button buttonTask3_ormExe;
        private DataGridView dataGridViewTask3_orm;
    }
}