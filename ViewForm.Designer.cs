namespace kursovaya2._0
{
    partial class ViewForm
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
            dataGridViewAllInfo = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAllInfo).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewAllInfo
            // 
            dataGridViewAllInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAllInfo.Location = new Point(12, 62);
            dataGridViewAllInfo.Name = "dataGridViewAllInfo";
            dataGridViewAllInfo.RowHeadersWidth = 51;
            dataGridViewAllInfo.Size = new Size(1081, 341);
            dataGridViewAllInfo.TabIndex = 0;
            // 
            // ViewForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 547);
            Controls.Add(dataGridViewAllInfo);
            Name = "ViewForm";
            Text = "ViewForm";
            Load += ViewForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewAllInfo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewAllInfo;
    }
}