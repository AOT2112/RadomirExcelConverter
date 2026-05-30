
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelConverter.ExcelManager
{
    public class ExcelManagerParameters : ICloneable
    {
        /// <summary>
        /// Перечисление действий пользователя, одно из которых он может выбрать в случае обнаружения уже сконверитрованного файла с таким же именем
        /// </summary>
        public enum ActionOnExistFile
        {
            StopAll, // Остановить конвертацию
            Skip, // Пропустить этот файл
            Rewrite, // Перезаписать уже имеющийся Excel файл
        }
        /// <summary>
        /// Перечисление действий пользователя, одно из которых он может выбрать в случае возникновения ошибки конвертации файла
        /// </summary>
        public enum ActionOnErrorHandling
        {
            StopAll, // Остановить конвертацию
            Skip, // Пропустить этот файл
        }
        /* Параметры конвертации данных */

        /// <summary>
        /// Путь к текстовому файлу или к папке с текстовыми файлами
        /// </summary>
        public string Path { get; set; } = ExcelManagerDefaultParameters.PATH;
        /// <summary>
        /// Флаг, определяющий факт того, что путь ссылается на папку с несколькими текстовыми файлами, а не на конкретный текстовый файл
        /// </summary>
        public bool IsPathToDir { get; set; } = ExcelManagerDefaultParameters.IS_PATH_TO_DIR;
        /// <summary>
        /// Разделитель типов значений для одного узла комплекса "Радомир-М" (например: ток, скорость, позиция)
        /// </summary>
        public string FieldSplitter { get; set; } = ExcelManagerDefaultParameters.FIELD_SPLITTER;
        /// <summary>
        /// Разделитель данных под каждый узел комплекса "Радомир-М" (например: R.WristF, R.ShoudlerS, L.ElbowR)
        /// </summary>
        public string NodeSplitter { get; set; } = ExcelManagerDefaultParameters.NODE_SPLITTER;
        /// <summary>
        /// Разделитель строки. Каждая строка содержит в себе все данные со всех узлов комплекса "Радомир-М", полученные в определённое время
        /// </summary>
        public string EndLine { get; set; } = ExcelManagerDefaultParameters.END_LINE;
        /// <summary>
        /// Имя страницы в Excel файле, в которой будет записана сумма конкретных параметров каждого узла
        /// </summary>
        public string SummaryWorksheetName { get; set; } = ExcelManagerDefaultParameters.SUMMARY_WORKSHEET_NAME;
        /// <summary>
        /// Индекс ячейки, в которой содержится имя узла. Это необходимо для создания страницы в Excel с данными конкретного узла. Имя страницы в Excel будет такое же, как имя узла
        /// </summary>
        public int NameIndex { get; set; } = ExcelManagerDefaultParameters.NAME_INDEX;
        public int GraphicStepInRows { get; set; } = ExcelManagerDefaultParameters.GRAPHIC_STEP_IN_ROWS;
        /// <summary>
        /// Ширина графика в пикселях
        /// </summary>
        public int GraphicWidthInPixels { get; set; } = ExcelManagerDefaultParameters.GRAPHIC_WIDTH_IN_PIXELS;
        /// <summary>
        /// Высота графика в пикселях
        /// </summary>
        public int GraphicHeightInPixels { get; set; } = ExcelManagerDefaultParameters.GRAPHIC_HEIGHT_IN_PIXELS;
        /// <summary>
        /// Делитель оси Y графика
        /// </summary>
        public double GraphicYAxisDivider { get; set; } = ExcelManagerDefaultParameters.GRAPHIC_Y_AXIS_DIVIDER;
        /// <summary>
        /// Максимальный размер входного файла (в мегабайтах). Если размер входного файла будет больше этого значения, то конвертация входного файла будет происходить по блокам, которые не будут превышать это значение.
        /// Выходные сконвертированные данные будут также разделены по блокам
        /// </summary>
        public float MaxReadingSizeMB { get; set; } = ExcelManagerDefaultParameters.MAX_READING_SIZE_MB;
        /// <summary>
        /// Параметр содержит действие, которое следует выполнить в случае обнаружения уже сконверитрованного файла с таким же именем
        /// </summary>
        public ActionOnExistFile OnExistFile { get; set; } = ExcelManagerDefaultParameters.ON_EXIST_FILE;
        /// <summary>
        /// Параметр содержит действие, которое следует выполнить в случае возникновения ошибки конвертации файла
        /// </summary>
        public ActionOnErrorHandling OnErrorHandling { get; set; } = ExcelManagerDefaultParameters.ON_ERROR_HANDLING;

        public object Clone()
        {
            return MemberwiseClone();
        }
    }
}
