namespace ExcelConverter
{
    partial class AdditionalParametersForm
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
            this.label11 = new System.Windows.Forms.Label();
            this.numericUpDown_MaxReadingSize = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.numericUpDown_GraphicDistance = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_GraphicYAxisDivider = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MaxReadingSize)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_GraphicDistance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_GraphicYAxisDivider)).BeginInit();
            this.SuspendLayout();
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(18, 88);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(160, 13);
            this.label11.TabIndex = 26;
            this.label11.Text = "Количество делений по оси Y:";
            // 
            // numericUpDown_MaxReadingSize
            // 
            this.numericUpDown_MaxReadingSize.DecimalPlaces = 2;
            this.numericUpDown_MaxReadingSize.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numericUpDown_MaxReadingSize.Location = new System.Drawing.Point(388, 54);
            this.numericUpDown_MaxReadingSize.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numericUpDown_MaxReadingSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numericUpDown_MaxReadingSize.Name = "numericUpDown_MaxReadingSize";
            this.numericUpDown_MaxReadingSize.Size = new System.Drawing.Size(102, 20);
            this.numericUpDown_MaxReadingSize.TabIndex = 33;
            this.numericUpDown_MaxReadingSize.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericUpDown_MaxReadingSize.ValueChanged += new System.EventHandler(this.numericUpDown_MaxHandlingSize_ValueChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(18, 56);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(357, 13);
            this.label12.TabIndex = 32;
            this.label12.Text = "Максимальный размер данных (МБ) для чтения файла за один цикл:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(18, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(315, 13);
            this.label8.TabIndex = 30;
            this.label8.Text = "Расстояние в строках от начала одного графика до другого:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton3);
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Location = new System.Drawing.Point(21, 118);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(469, 109);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Действие при обнаружении существующего файла";
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(19, 76);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(127, 17);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.Text = "Перезаписать файл";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(19, 50);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(113, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "Пропустить файл";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(19, 24);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(211, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Остановить конвертацию с ошибкой";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioButton5);
            this.groupBox2.Controls.Add(this.radioButton4);
            this.groupBox2.Location = new System.Drawing.Point(21, 236);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(469, 83);
            this.groupBox2.TabIndex = 35;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Действие при ошибке конвертации файла:";
            // 
            // radioButton5
            // 
            this.radioButton5.AutoSize = true;
            this.radioButton5.Location = new System.Drawing.Point(19, 51);
            this.radioButton5.Name = "radioButton5";
            this.radioButton5.Size = new System.Drawing.Size(113, 17);
            this.radioButton5.TabIndex = 1;
            this.radioButton5.Text = "Пропустить файл";
            this.radioButton5.UseVisualStyleBackColor = true;
            this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton5_CheckedChanged);
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Checked = true;
            this.radioButton4.Location = new System.Drawing.Point(19, 25);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(211, 17);
            this.radioButton4.TabIndex = 0;
            this.radioButton4.TabStop = true;
            this.radioButton4.Text = "Остановить конвертацию с ошибкой";
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // numericUpDown_GraphicDistance
            // 
            this.numericUpDown_GraphicDistance.Location = new System.Drawing.Point(388, 22);
            this.numericUpDown_GraphicDistance.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericUpDown_GraphicDistance.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_GraphicDistance.Name = "numericUpDown_GraphicDistance";
            this.numericUpDown_GraphicDistance.Size = new System.Drawing.Size(102, 20);
            this.numericUpDown_GraphicDistance.TabIndex = 36;
            this.numericUpDown_GraphicDistance.Value = new decimal(new int[] {
            17,
            0,
            0,
            0});
            this.numericUpDown_GraphicDistance.ValueChanged += new System.EventHandler(this.numericUpDown_GraphicDistance_ValueChanged);
            // 
            // numericUpDown_GraphicYAxisDivider
            // 
            this.numericUpDown_GraphicYAxisDivider.Location = new System.Drawing.Point(388, 86);
            this.numericUpDown_GraphicYAxisDivider.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericUpDown_GraphicYAxisDivider.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_GraphicYAxisDivider.Name = "numericUpDown_GraphicYAxisDivider";
            this.numericUpDown_GraphicYAxisDivider.Size = new System.Drawing.Size(102, 20);
            this.numericUpDown_GraphicYAxisDivider.TabIndex = 37;
            this.numericUpDown_GraphicYAxisDivider.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDown_GraphicYAxisDivider.ValueChanged += new System.EventHandler(this.numericUpDown_GraphicYSplitter_ValueChanged);
            // 
            // AdditionalParametersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(511, 337);
            this.Controls.Add(this.numericUpDown_GraphicYAxisDivider);
            this.Controls.Add(this.numericUpDown_GraphicDistance);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.numericUpDown_MaxReadingSize);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label11);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.Name = "AdditionalParametersForm";
            this.Text = "Дополнительные параметры (ExcelConverter)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.formClosing);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MaxReadingSize)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_GraphicDistance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_GraphicYAxisDivider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown numericUpDown_MaxReadingSize;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioButton5;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.NumericUpDown numericUpDown_GraphicDistance;
        private System.Windows.Forms.NumericUpDown numericUpDown_GraphicYAxisDivider;
    }
}