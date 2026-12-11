namespace kursovaya2._0
{
    partial class Task2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Task2));
            label1 = new Label();
            dataGridViewTask2 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 12);
            label1.Name = "label1";
            label1.Size = new Size(780, 40);
            label1.TabIndex = 3;
            label1.Text = resources.GetString("label1.Text");
            // 
            // dataGridViewTask2
            // 
            dataGridViewTask2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask2.Location = new Point(52, 98);
            dataGridViewTask2.Name = "dataGridViewTask2";
            dataGridViewTask2.RowHeadersWidth = 51;
            dataGridViewTask2.Size = new Size(694, 227);
            dataGridViewTask2.TabIndex = 2;
            // 
            // Task2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(dataGridViewTask2);
            Name = "Task2";
            Text = "Task2";
            Load += Task2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridViewTask2;
    }
}