namespace kursovaya2._0
{
    partial class AltForm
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
            dataGridViewAltForm = new DataGridView();
            labelTableName = new Label();
            buttonAltSrths = new Button();
            buttonAltCust = new Button();
            buttonAltShip = new Button();
            buttonAltSave = new Button();
            buttonClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAltForm).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewAltForm
            // 
            dataGridViewAltForm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAltForm.Location = new Point(194, 98);
            dataGridViewAltForm.Name = "dataGridViewAltForm";
            dataGridViewAltForm.RowHeadersWidth = 51;
            dataGridViewAltForm.Size = new Size(629, 197);
            dataGridViewAltForm.TabIndex = 0;
            // 
            // labelTableName
            // 
            labelTableName.AutoSize = true;
            labelTableName.Location = new Point(491, 54);
            labelTableName.Name = "labelTableName";
            labelTableName.Size = new Size(0, 20);
            labelTableName.TabIndex = 1;
            // 
            // buttonAltSrths
            // 
            buttonAltSrths.Location = new Point(194, 330);
            buttonAltSrths.Name = "buttonAltSrths";
            buttonAltSrths.Size = new Size(148, 29);
            buttonAltSrths.TabIndex = 2;
            buttonAltSrths.Text = "Склады";
            buttonAltSrths.UseVisualStyleBackColor = true;
            buttonAltSrths.Click += buttonAltSrths_Click;
            // 
            // buttonAltCust
            // 
            buttonAltCust.Location = new Point(436, 332);
            buttonAltCust.Name = "buttonAltCust";
            buttonAltCust.Size = new Size(148, 27);
            buttonAltCust.TabIndex = 3;
            buttonAltCust.Text = "Покупатели";
            buttonAltCust.UseVisualStyleBackColor = true;
            buttonAltCust.Click += buttonAltCust_Click;
            // 
            // buttonAltShip
            // 
            buttonAltShip.Location = new Point(675, 332);
            buttonAltShip.Name = "buttonAltShip";
            buttonAltShip.Size = new Size(148, 27);
            buttonAltShip.TabIndex = 4;
            buttonAltShip.Text = "Отгрузки";
            buttonAltShip.UseVisualStyleBackColor = true;
            buttonAltShip.Click += buttonAltShip_Click;
            // 
            // buttonAltSave
            // 
            buttonAltSave.Font = new Font("Segoe UI", 12F);
            buttonAltSave.Location = new Point(648, 569);
            buttonAltSave.Name = "buttonAltSave";
            buttonAltSave.Size = new Size(150, 38);
            buttonAltSave.TabIndex = 5;
            buttonAltSave.Text = "Сохранить";
            buttonAltSave.UseVisualStyleBackColor = true;
            buttonAltSave.Click += buttonAltSave_Click;
            // 
            // buttonClose
            // 
            buttonClose.Font = new Font("Segoe UI", 12F);
            buttonClose.Location = new Point(828, 569);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(150, 38);
            buttonClose.TabIndex = 6;
            buttonClose.Text = "Закрыть";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // AltForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1016, 619);
            Controls.Add(buttonClose);
            Controls.Add(buttonAltSave);
            Controls.Add(buttonAltShip);
            Controls.Add(buttonAltCust);
            Controls.Add(buttonAltSrths);
            Controls.Add(labelTableName);
            Controls.Add(dataGridViewAltForm);
            Name = "AltForm";
            Text = "AltForm";
            Load += AltForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewAltForm).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewAltForm;
        private Label labelTableName;
        private Button buttonAltSrths;
        private Button buttonAltCust;
        private Button buttonAltShip;
        private Button buttonAltSave;
        private Button buttonClose;
    }
}