using ExcelConverter.ExcelManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExcelConverter
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        ExcelManager.ExcelManager manager;
        Task task;
        CancellationTokenSource tokenSource;
        CancellationToken ct; // Токен для отмены операции конвертирования файлов
        public const string PROGRAM_NAME = "ExcelConverter";
        ResultForm resultForm;
        AdditionalParametersForm additionalParametersForm;
        // Локальные параметры конвертирования файлов
        ExcelManagerParameters excelManagerParameters =  new ExcelManagerParameters();
        public MainForm()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            manager = new ExcelManager.ExcelManager();
            manager.AsyncTaskCompleted += TaskCompletedCallback;
            manager.AsyncTaskFailed += TaskFailedCallback;
            resultForm = new ResultForm();
            additionalParametersForm = new AdditionalParametersForm(excelManagerParameters);
        }
        /// <summary>
        /// Запускается при успешном выполнении конвертации одного или нескольких файлов.
        /// Если есть несколько успешно сконвертированных файлов и несколько несконвертированных файлов, то процедура также запускается
        /// </summary>
        /// <param name="info">Отчёт выполнения конвертации в виде текста. Здесь записываются наименования файлов, которые удалось и не удалось сконвертировать. 
        /// Если все файлы успешно сконвертированы, то эта строка пустая</param>
        private void TaskCompletedCallback(string info)
        {
            // Активируем кнопки запуска конвертации
            button_run1.BeginInvoke(new Action(() => { button_run1.Enabled = true; }));
            button_run2.BeginInvoke(new Action(() => { button_run2.Enabled = true; }));
            timer1.Stop(); // Останавливаем таймер обновления статуса выполнения конвертации
            progressBar1.BeginInvoke(new Action(() => { progressBar1.Value = progressBar1.Maximum; }));
            if (info == "") // Если все файлы были успешно сконвертированы, то выводим сообщение об успешной конвертации
                MessageBox.Show("Выполнено", PROGRAM_NAME, MessageBoxButtons.OK, MessageBoxIcon.Information);
            else // Если несколько файлов не удалось сконвертировать, то выводим отчёт о выполнении конвертации.
            { // В отчёте содержится список успешно сконвертированных файлов и список файлов, которые не удалось сконвертировать
                ActiveForm.BeginInvoke(new Action(() => {
                    resultForm.InfoText = info; // Отображаем отчёт в отдельном окне
                    resultForm.Show(); 
                }));
                SystemSounds.Exclamation.Play(); // Воспроизводим системный звук предупреждения для привлечения внимания пользователя
            }
        }
        /// <summary>
        /// Запускается при ошибки выполнения конвертации всех файлов
        /// </summary>
        /// <param name="ex">Объект исключения с сообщением ошибки</param>
        private void TaskFailedCallback(Exception ex)
        {
            button_run1.BeginInvoke(new Action(() => { button_run1.Enabled = true; }));
            button_run2.BeginInvoke(new Action(() => { button_run2.Enabled = true; }));
            timer1.Stop();
            progressBar1.BeginInvoke(new Action(() => { 
                progressBar1.Value = 0; // Устанавливаем процент выполнения конвертации в "0"
                progressBar1.Visible = false; // Скрываем полосу с отображением процента конвертации
            }));
            if (ex is OperationCanceledException)
                MessageBox.Show("Конвертация отменена", PROGRAM_NAME, MessageBoxButtons.OK, MessageBoxIcon.Information); // Если конвертация отменена пользователем
            else
                MessageBox.Show("Ошибка конвертации.\r\n" + "Причина: " + ex.Message, PROGRAM_NAME, MessageBoxButtons.OK, MessageBoxIcon.Error); // Если произошла ошибка конвертации
        }
        /// <summary>
        /// Замена печатного символа на служебный символ. Например: символ "n" заменится на служебный символ, указывающий конец строки.
        /// </summary>
        /// <param name="symbol">Индекс печатного символа по ASCII таблице</param>
        /// <returns>Индекс служебного символа по ASCII таблице</returns>
        private byte ReplaceToESCsequence(byte symbol)
        {
            switch (symbol)
            {
                case 48: // печатный символ "0"
                    symbol = 0;
                    break;
                case 97: // печатный символ "a"
                case 98: // печатный символ "b"
                    symbol -= 90;
                    break;
                case 116: // печатный символ "t"
                    symbol = 9;
                    break;
                case 110: // печатный символ "n"
                    symbol = 10;
                    break;
                case 118: // печатный символ "v"
                    symbol = 11;
                    break;
                case 102: // печатный символ "f"
                    symbol = 12;
                    break;
                case 114: // печатный символ "r"
                    symbol = 13;
                    break;
                case 101: // печатный символ "e"
                    symbol = 27;
                    break;
                case 92: // печатный символ "\"
                    break;
                default:
                    symbol = 1;
                    break;
            }
            return symbol;
        }

        /// <summary>
        /// Выполняет одну итерацию проверки конкретного печатного символа в последовательности символов с целью его возможной замены на служебный символ.
        /// Если после символа "\" находится такой же символ "\", то удаляется первый символ "\" без замены второго символа
        /// </summary>
        /// <param name="list">Ссылка на последовательность печатных символов в виде листа</param>
        /// <param name="index">Индекс проверяемого печатного символа в последовательности</param>
        private void ChangeSymbol(ref List<byte> list, int index)
        {
            if (index < list.Count - 1) // Защита от выхода за предел строки
            {
                if (list[index] == 92) // Если обнаружен символ "\", обозначающий начало служебного символа, то заменяем его
                {
                    byte b = ReplaceToESCsequence(list[index + 1]); // Получаем служебный символ из печатного символа, который находится после "\"
                    if (b != 1) // Если получен служебный символ из печатного символа, то производим замену символа и удаляем символ "\"
                    {
                        list[index + 1] = b; // Заменяем символ в последовательности
                        list.RemoveAt(index); // Удаляем символ "\" из последовательности
                    }
                }
            }
        }
        private int GetParameterValue(NumericUpDown numericUpDown, string paramName, int defValue)
        {
            try
            {
                int val = (int)Math.Truncate(numericUpDown.Value);
                return val;
            }
            catch
            {
                MessageBox.Show($"Неверное значение параметра \"{paramName}\"\r\n" +
                    $"Значение будет установлено по умолчанию", 
                    MainForm.PROGRAM_NAME, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return defValue;
            }
        }
        private List<byte> ConvertSplitterParameter(TextBox textBox)
        {
            List<byte> result = Encoding.ASCII.GetBytes(textBox.Text).ToList();
            if (result.Count == 0)
                throw new Exception();

            return result;
        }

        /// <summary>
        /// Процедура для подготовки и запуска асинхронной операции конвертирования текстового файла в Excel файл
        /// </summary>
        /// <param name="path">Путь к текстовому файлу или к папке с текстовыми файлами</param>
        /// <param name="isDir">Флаг, определяющий факт того, что путь ссылается на папку с несколькими текстовыми файлами, а не на конкретный текстовый файл</param>
        private void RunConverting(string path, bool isDir)
        {
            List<byte> fs = null;
            List<byte> ns = null;
            List<byte> el = null;

            try
            {
                fs = ConvertSplitterParameter(textBox_fieldSplitter);
                ns = ConvertSplitterParameter(textBox_nodeSplitter);
                el = ConvertSplitterParameter(textBox_endLineSplitter);
            }
            catch
            {
                string paramName = string.Empty;

                if (fs == null)
                    paramName = "полей";
                else if (ns == null)
                    paramName = "узлов";
                else if (el == null)
                    paramName = "строк";

                MessageBox.Show($"Введён неверный разделитель {paramName}", PROGRAM_NAME, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Оптимизация кода: замена печатных символов на служебные выполняется за один цикл
            int max = Math.Max(Math.Max(fs.Count, ns.Count), el.Count); // Получаем наибольшее количество символов из всех параметров
            for (int i = 0; i < max; i++) // Выполняем один цикл замены символов для трёх параметров одновременно (разделитель полей, разделитель узлов, разделитель строк)
            {
                // Заменяем два печатных символа на один служебный при возможности для текущего индекса печатного символа в последовательности
                ChangeSymbol(ref fs, i); // Замена для последовательности символов, которые обозначают разделение полей
                ChangeSymbol(ref ns, i); // Замена для последовательности символов, которые обозначают разделение узлов
                ChangeSymbol(ref el, i); // Замена для последовательности символов, которые обозначают разделение строк
            }

            excelManagerParameters.Path = path;
            excelManagerParameters.IsPathToDir = isDir;
            excelManagerParameters.FieldSplitter = Encoding.ASCII.GetString(fs.ToArray());
            excelManagerParameters.NodeSplitter = Encoding.ASCII.GetString(ns.ToArray());
            excelManagerParameters.EndLine = Encoding.ASCII.GetString(el.ToArray());
            excelManagerParameters.SummaryWorksheetName = textBox_summaryWorksheetName.Text;

            excelManagerParameters.NameIndex = GetParameterValue(numericUpDown_nodeIndex, label7.Text, 1);

            excelManagerParameters.GraphicWidthInPixels = GetParameterValue(
                numericUpDown_graphicWidth, label9.Text, 
                ExcelManagerDefaultParameters.GRAPHIC_WIDTH_IN_PIXELS);

            excelManagerParameters.GraphicHeightInPixels = GetParameterValue(
                numericUpDown_graphicHeight, label10.Text, 
                ExcelManagerDefaultParameters.GRAPHIC_HEIGHT_IN_PIXELS);

            button_run1.Enabled = false;
            button_run2.Enabled = false;
            progressBar1.Visible = true;
            progressBar1.Value = 0;
            timer1.Start();
            tokenSource = new CancellationTokenSource();
            ct = tokenSource.Token;
            try
            {
                task = manager.RunConvertingToExcel(excelManagerParameters, ct); // Запуск конвертации текствого файла в Excel формат
            }
            catch
            {
                MessageBox.Show("Ошибка запуска конвертации!", PROGRAM_NAME, MessageBoxButtons.OK, MessageBoxIcon.Error);
                button_run1.Enabled = true;
                button_run2.Enabled = true;
                timer1.Stop();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            RunConverting(textBox_PathToFile.Text, false); // Запуск асинхронной операции конвертирования одного текстового файла в Excel файл
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK) // Выбор текстового файла
            {
                textBox_PathToFile.Text = openFileDialog1.FileName;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK) // Выбор папки с текстовыми файлами
            {
                textBox_PathToDir.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            RunConverting(textBox_PathToDir.Text, true); // Запуск асинхронной операции конвертирования нескольких текстовых файлов в Excel файлы
        }

        private void button_stop_Click(object sender, EventArgs e)
        {
            if (task != null) // Остановка конвертации файлов
            {
                if (manager.AsyncTaskRunning)
                {
                    if (ct != null && tokenSource != null)
                    { 
                        try
                        {
                            tokenSource.Cancel();
                            tokenSource.Dispose();
                        }
                        catch 
                        { 
                            MessageBox.Show("Ошибка остановки конвертации", PROGRAM_NAME, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            button_run1.Enabled = true;
                            button_run2.Enabled = true;
                            timer1.Stop();
                            progressBar1.Value = 0;
                            progressBar1.Visible = false;
                        }
                    }
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Value = manager.ProgressInPercents; // Обновление процента выполнения конвертации файлов
        }

        private void button_additionalParameters_Click(object sender, EventArgs e)
        {
            additionalParametersForm.ShowDialog(); // Открытие окна с дополнительными настройками
        }
    }
}
