using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExcelConverter.ExcelManager.ExcelManagerParameters;

namespace ExcelConverter.ExcelManager
{
    public static class ExcelManagerDefaultParameters
    {
        public const string PATH  = "";
        /// <summary>
        /// Флаг, определяющий факт того, что путь ссылается на папку с несколькими текстовыми файлами, а не на конкретный текстовый файл
        /// </summary>
        public const bool IS_PATH_TO_DIR  = false;
        /// <summary>
        /// Разделитель типов значений для одного узла комплекса "Радомир-М" (например: ток, скорость, позиция)
        /// </summary>
        public const string FIELD_SPLITTER  = "\t";
        /// <summary>
        /// Разделитель данных под каждый узел комплекса "Радомир-М" (например: R.WristF, R.ShoudlerS, L.ElbowR)
        /// </summary>
        public const string NODE_SPLITTER  = "\t\t";
        /// <summary>
        /// Разделитель строки. Каждая строка содержит в себе все данные со всех узлов комплекса "Радомир-М", полученные в определённое время
        /// </summary>
        public const string END_LINE  = "\r\n";
        /// <summary>
        /// Имя страницы в Excel файле, в которой будет записана сумма конкретных параметров каждого узла
        /// </summary>
        public const string SUMMARY_WORKSHEET_NAME  = "Sum";
        /// <summary>
        /// Индекс ячейки, в которой содержится имя узла. Это необходимо для создания страницы в Excel с данными конкретного узла. Имя страницы в Excel будет такое же, как имя узла
        /// </summary>
        public const int NAME_INDEX  = 0;
        /// <summary>
        /// Расстояние между графиками, измеряемое в строках
        /// </summary>
        public const int GRAPHIC_STEP_IN_ROWS  = 17;
        /// <summary>
        /// Ширина графика в пикселях
        /// </summary>
        public const int GRAPHIC_WIDTH_IN_PIXELS  = 1250;
        /// <summary>
        /// Высота графика в пикселях
        /// </summary>
        public const int GRAPHIC_HEIGHT_IN_PIXELS  = 300;
        /// <summary>
        /// Делитель оси Y графика
        /// </summary>
        public const double GRAPHIC_Y_AXIS_DIVIDER  = 5.0d;
        /// <summary>
        /// Максимальный размер входного файла (в мегабайтах). Если размер входного файла будет больше этого значения, то конвертация входного файла будет происходить по блокам, которые не будут превышать это значение.
        /// Выходные сконвертированные данные будут также разделены по блокам
        /// </summary>
        public const float MAX_READING_SIZE_MB  = 20.0f;
        /// <summary>
        /// Параметр содержит действие, которое следует выполнить в случае обнаружения уже сконверитрованного файла с таким же именем
        /// </summary>
        public const ActionOnExistFile ON_EXIST_FILE  = ActionOnExistFile.StopAll;
        /// <summary>
        /// Параметр содержит действие, которое следует выполнить в случае возникновения ошибки конвертации файла
        /// </summary>
        public const ActionOnErrorHandling ON_ERROR_HANDLING  = ActionOnErrorHandling.StopAll;
    }
}
