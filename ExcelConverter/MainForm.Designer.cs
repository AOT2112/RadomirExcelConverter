namespace ExcelConverter
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.button_run1 = new System.Windows.Forms.Button();
            this.textBox_PathToFile = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.textBox_PathToDir = new System.Windows.Forms.TextBox();
            this.button_run2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_fieldSplitter = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_nodeSplitter = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_endLineSplitter = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_summaryWorksheetName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.button_stop = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.button_additionalParameters = new System.Windows.Forms.Button();
            this.numericUpDown_nodeIndex = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_graphicWidth = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_graphicHeight = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_nodeIndex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_graphicWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_graphicHeight)).BeginInit();
            this.SuspendLayout();
            // 
            // button_run1
            // 
            this.button_run1.Location = new System.Drawing.Point(591, 165);
            this.button_run1.Name = "button_run1";
            this.button_run1.Size = new System.Drawing.Size(75, 23);
            this.button_run1.TabIndex = 0;
            this.button_run1.Text = "Запустить";
            this.button_run1.UseVisualStyleBackColor = true;
            this.button_run1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox_PathToFile
            // 
            this.textBox_PathToFile.Location = new System.Drawing.Point(192, 166);
            this.textBox_PathToFile.Name = "textBox_PathToFile";
            this.textBox_PathToFile.Size = new System.Drawing.Size(358, 20);
            this.textBox_PathToFile.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(557, 165);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(28, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "...";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(557, 200);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(28, 23);
            this.button3.TabIndex = 5;
            this.button3.Text = "...";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // textBox_PathToDir
            // 
            this.textBox_PathToDir.Location = new System.Drawing.Point(192, 201);
            this.textBox_PathToDir.Name = "textBox_PathToDir";
            this.textBox_PathToDir.Size = new System.Drawing.Size(358, 20);
            this.textBox_PathToDir.TabIndex = 4;
            // 
            // button_run2
            // 
            this.button_run2.Location = new System.Drawing.Point(591, 200);
            this.button_run2.Name = "button_run2";
            this.button_run2.Size = new System.Drawing.Size(75, 23);
            this.button_run2.TabIndex = 3;
            this.button_run2.Text = "Запустить";
            this.button_run2.UseVisualStyleBackColor = true;
            this.button_run2.Click += new System.EventHandler(this.button4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 168);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Путь к файлу:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 203);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Путь к директории с файлами:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Разделитель поля:";
            // 
            // textBox_fieldSplitter
            // 
            this.textBox_fieldSplitter.Location = new System.Drawing.Point(222, 25);
            this.textBox_fieldSplitter.Name = "textBox_fieldSplitter";
            this.textBox_fieldSplitter.Size = new System.Drawing.Size(104, 20);
            this.textBox_fieldSplitter.TabIndex = 8;
            this.textBox_fieldSplitter.Text = "\\t";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Разделитель узла:";
            // 
            // textBox_nodeSplitter
            // 
            this.textBox_nodeSplitter.Location = new System.Drawing.Point(222, 60);
            this.textBox_nodeSplitter.Name = "textBox_nodeSplitter";
            this.textBox_nodeSplitter.Size = new System.Drawing.Size(104, 20);
            this.textBox_nodeSplitter.TabIndex = 10;
            this.textBox_nodeSplitter.Text = "\\t\\t";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(23, 97);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Разделитель строки:";
            // 
            // textBox_endLineSplitter
            // 
            this.textBox_endLineSplitter.Location = new System.Drawing.Point(222, 94);
            this.textBox_endLineSplitter.Name = "textBox_endLineSplitter";
            this.textBox_endLineSplitter.Size = new System.Drawing.Size(104, 20);
            this.textBox_endLineSplitter.TabIndex = 13;
            this.textBox_endLineSplitter.Text = "\\r\\n";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(23, 132);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(179, 13);
            this.label6.TabIndex = 14;
            this.label6.Text = "Имя страницы с суммой величин:";
            // 
            // textBox_summaryWorksheetName
            // 
            this.textBox_summaryWorksheetName.Location = new System.Drawing.Point(222, 129);
            this.textBox_summaryWorksheetName.Name = "textBox_summaryWorksheetName";
            this.textBox_summaryWorksheetName.Size = new System.Drawing.Size(104, 20);
            this.textBox_summaryWorksheetName.TabIndex = 15;
            this.textBox_summaryWorksheetName.Text = "Sum";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(349, 28);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(109, 13);
            this.label7.TabIndex = 16;
            this.label7.Text = "Индекс имени узла:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(349, 64);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(154, 13);
            this.label9.TabIndex = 20;
            this.label9.Text = "Ширина графика в пикселях:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(349, 98);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(153, 13);
            this.label10.TabIndex = 22;
            this.label10.Text = "Высота графика в пикселях:";
            // 
            // button_stop
            // 
            this.button_stop.Location = new System.Drawing.Point(352, 128);
            this.button_stop.Name = "button_stop";
            this.button_stop.Size = new System.Drawing.Size(180, 23);
            this.button_stop.TabIndex = 26;
            this.button_stop.Text = "Остановить конвертацию";
            this.button_stop.UseVisualStyleBackColor = true;
            this.button_stop.Click += new System.EventHandler(this.button_stop_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(26, 235);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(639, 23);
            this.progressBar1.TabIndex = 27;
            this.progressBar1.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // button_additionalParameters
            // 
            this.button_additionalParameters.Location = new System.Drawing.Point(538, 128);
            this.button_additionalParameters.Name = "button_additionalParameters";
            this.button_additionalParameters.Size = new System.Drawing.Size(128, 23);
            this.button_additionalParameters.TabIndex = 28;
            this.button_additionalParameters.Text = "Доп. параметры";
            this.button_additionalParameters.UseVisualStyleBackColor = true;
            this.button_additionalParameters.Click += new System.EventHandler(this.button_additionalParameters_Click);
            // 
            // numericUpDown_nodeIndex
            // 
            this.numericUpDown_nodeIndex.Location = new System.Drawing.Point(538, 26);
            this.numericUpDown_nodeIndex.Maximum = new decimal(new int[] {
            16384,
            0,
            0,
            0});
            this.numericUpDown_nodeIndex.Name = "numericUpDown_nodeIndex";
            this.numericUpDown_nodeIndex.Size = new System.Drawing.Size(125, 20);
            this.numericUpDown_nodeIndex.TabIndex = 29;
            this.numericUpDown_nodeIndex.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numericUpDown_graphicWidth
            // 
            this.numericUpDown_graphicWidth.Location = new System.Drawing.Point(538, 61);
            this.numericUpDown_graphicWidth.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numericUpDown_graphicWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_graphicWidth.Name = "numericUpDown_graphicWidth";
            this.numericUpDown_graphicWidth.Size = new System.Drawing.Size(125, 20);
            this.numericUpDown_graphicWidth.TabIndex = 30;
            this.numericUpDown_graphicWidth.Value = new decimal(new int[] {
            1250,
            0,
            0,
            0});
            // 
            // numericUpDown_graphicHeight
            // 
            this.numericUpDown_graphicHeight.Location = new System.Drawing.Point(538, 95);
            this.numericUpDown_graphicHeight.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numericUpDown_graphicHeight.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_graphicHeight.Name = "numericUpDown_graphicHeight";
            this.numericUpDown_graphicHeight.Size = new System.Drawing.Size(125, 20);
            this.numericUpDown_graphicHeight.TabIndex = 31;
            this.numericUpDown_graphicHeight.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(691, 284);
            this.Controls.Add(this.numericUpDown_graphicHeight);
            this.Controls.Add(this.numericUpDown_graphicWidth);
            this.Controls.Add(this.numericUpDown_nodeIndex);
            this.Controls.Add(this.button_additionalParameters);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.button_stop);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox_summaryWorksheetName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox_endLineSplitter);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox_nodeSplitter);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox_fieldSplitter);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.textBox_PathToDir);
            this.Controls.Add(this.button_run2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.textBox_PathToFile);
            this.Controls.Add(this.button_run1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "ExcelConverter";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_nodeIndex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_graphicWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_graphicHeight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_run1;
        private System.Windows.Forms.TextBox textBox_PathToFile;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBox_PathToDir;
        private System.Windows.Forms.Button button_run2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_fieldSplitter;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_nodeSplitter;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_endLineSplitter;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_summaryWorksheetName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button_stop;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button button_additionalParameters;
        private System.Windows.Forms.NumericUpDown numericUpDown_nodeIndex;
        private System.Windows.Forms.NumericUpDown numericUpDown_graphicWidth;
        private System.Windows.Forms.NumericUpDown numericUpDown_graphicHeight;
    }
}

