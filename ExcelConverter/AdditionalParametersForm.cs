using ExcelConverter.ExcelManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExcelConverter
{
    public partial class AdditionalParametersForm : Form
    {
        ExcelManagerParameters excelManagerParameters;
        public AdditionalParametersForm(ExcelManagerParameters parameters)
        {
            excelManagerParameters = parameters;
            InitializeComponent();
        }

        private void HandleParameterError(string paramName)
        {
            MessageBox.Show(
                $"Не удалось установить параметр \"{paramName}\"\r\nЗначение будет установлено по умолчанию.", 
                MainForm.PROGRAM_NAME, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private object GetParameterValue(NumericUpDown numericUpDown, TypeCode outputType, object defaultValue, Action errorCallback = null)
        {
            try
            {
                decimal inputValue = numericUpDown.Value;
                if (outputType == TypeCode.Int32)
                    inputValue = Math.Truncate(inputValue);

                return Convert.ChangeType(inputValue, outputType);
            }
            catch
            {
                errorCallback?.Invoke();
                return defaultValue;
            }
        }

        private void formClosing(object sender, FormClosingEventArgs args) // При закрытии формы задаются параметры из "TextBox" элементов в класс "MainForm" для конвертации файлов в формат "Excel"
        {
            excelManagerParameters.GraphicStepInRows = (int)GetParameterValue(numericUpDown_GraphicDistance, TypeCode.Int32, ExcelManagerDefaultParameters.GRAPHIC_STEP_IN_ROWS);
            excelManagerParameters.MaxReadingSizeMB = (float)GetParameterValue(numericUpDown_MaxReadingSize, TypeCode.Single, ExcelManagerDefaultParameters.MAX_READING_SIZE_MB);
            excelManagerParameters.GraphicYAxisDivider = (int)GetParameterValue(numericUpDown_GraphicYAxisDivider, TypeCode.Int32, ExcelManagerDefaultParameters.GRAPHIC_Y_AXIS_DIVIDER);

            if (radioButton1.Checked)
                excelManagerParameters.OnExistFile = ExcelManagerParameters.ActionOnExistFile.StopAll;
            else if (radioButton2.Checked)
                excelManagerParameters.OnExistFile = ExcelManagerParameters.ActionOnExistFile.Skip;
            else if (radioButton3.Checked)
                excelManagerParameters.OnExistFile = ExcelManagerParameters.ActionOnExistFile.Rewrite;

            if (radioButton4.Checked)
                excelManagerParameters.OnErrorHandling = ExcelManagerParameters.ActionOnErrorHandling.StopAll;
            else if (radioButton5.Checked)
                excelManagerParameters.OnErrorHandling = ExcelManagerParameters.ActionOnErrorHandling.Skip;
        }
        // При изменении значения в "NumericUpDown" элементе, сразу же происходит изменение соответствующего параметра в классе "MainForm"
        private void numericUpDown_GraphicDistance_ValueChanged(object sender, EventArgs e)
        {
            excelManagerParameters.GraphicStepInRows = (int)GetParameterValue(
                numericUpDown_GraphicDistance, TypeCode.Int32, ExcelManagerDefaultParameters.GRAPHIC_STEP_IN_ROWS,
                () => { HandleParameterError("Расстояние в строках от начала одного графика до другого"); });
        }

        private void numericUpDown_MaxHandlingSize_ValueChanged(object sender, EventArgs e)
        {
            excelManagerParameters.MaxReadingSizeMB = (float)GetParameterValue(
                numericUpDown_MaxReadingSize, TypeCode.Single, ExcelManagerDefaultParameters.MAX_READING_SIZE_MB,
                () => { HandleParameterError("Максимальный размер данных (МБ) для чтения файла за один цикл"); });
        }

        private void numericUpDown_GraphicYSplitter_ValueChanged(object sender, EventArgs e)
        {
            excelManagerParameters.GraphicYAxisDivider = (int)GetParameterValue(
                numericUpDown_GraphicYAxisDivider, TypeCode.Int32, ExcelManagerDefaultParameters.GRAPHIC_Y_AXIS_DIVIDER,
                () => { HandleParameterError("Количество делений по оси Y"); });
        }
        // При изменении значения в "RadioButton" элементе, сразу же происходит изменение соответствующего параметра в классе "MainForm"

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
                excelManagerParameters.OnExistFile = ExcelManagerParameters.ActionOnExistFile.StopAll;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
                excelManagerParameters.OnExistFile = ExcelManagerParameters.ActionOnExistFile.Skip;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
                excelManagerParameters.OnExistFile = ExcelManagerParameters.ActionOnExistFile.Rewrite;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
                excelManagerParameters.OnErrorHandling = ExcelManagerParameters.ActionOnErrorHandling.StopAll;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked)
                excelManagerParameters.OnErrorHandling = ExcelManagerParameters.ActionOnErrorHandling.Skip;
        }
    }
}
