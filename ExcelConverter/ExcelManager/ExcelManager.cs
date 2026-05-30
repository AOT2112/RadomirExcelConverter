using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using static ExcelConverter.ExcelManager.ExcelManagerParameters;
using OfficeOpenXml;

namespace ExcelConverter.ExcelManager
{
    /// <summary>
    /// Класс "ExcelManager" предназначен для конвертации данных испытаний комплекса "Радомир-М" из текстового файла в Excel формат.
    /// Также программа выполняет построение графиков для каждого узла. На график добавляются легенды с названиямм типов значений, полученных с узла (например: сила тока, скорость, положение).
    /// На график добавляются последовательности значений под каждый их тип.
    /// </summary>
    public class ExcelManager
    {
        /* Внутренние параметры конвертации данных. Они устанавливаются только один раз при запуске операции конвертирования. На текущий момент они устанавливаются значениями по умолчанию */

        private ExcelManagerParameters _parameters;
        /// <summary>
        /// Максимальный размер входного файла (в байтах). Если размер входного файла будет больше этого значения, то конвертация входного файла будет происходить по блокам, которые не будут превышать это значение.
        /// Выходные сконвертированные данные будут также разделены по блокам
        /// </summary>
        private int _maxReadingFileSize;
        /// <summary>
        /// Состояние выполнения асинхронной операции. Значение доступно только для чтения. Если асинхронная операция выполняется, то имеет значение "true", в противном случае имеет значение "false"
        /// </summary>
        public bool AsyncTaskRunning { get; private set; } = false;
        /// <summary>
        /// Процент выполнения конвертации в процентах. Значение доступно только для чтения и имеет значение от 0 до 100
        /// </summary>
        public byte ProgressInPercents { get; private set; } = 0;
        public delegate void FaultCallback(Exception exception); // Делегат для события, которое возникает при ошибке конвертирования
        public delegate void SuccessCallback(string info); // Делегат для события, которое возникает при успешном выполнении конвертирования
        /// <summary>
        /// Событие, которое возникает при успешном выполнении конвертирования
        /// </summary>
        public event SuccessCallback AsyncTaskCompleted;
        /// <summary>
        /// Событие, которое возникает при ошибке конвертирования данных
        /// </summary>
        public event FaultCallback AsyncTaskFailed;
        /// <summary>
        /// Пакет для формирования Excel файла
        /// </summary>
        private ExcelPackage _package;
        /// <summary>
        /// Буфер для входных данных текстового файла. Эти данные требуется сконвертировать в Excel формат
        /// </summary>
        private string _rawData;
        /// <summary>
        /// Список заголовков данных для каждого узла
        /// </summary>
        private string[] _nodeHeaders;
        /// <summary>
        /// Список данных для каждого узла комплекса, полученные из второй строки входного файла
        /// </summary>
        private List<string> _oneMomentNodes;
        /// <summary>
        /// Список данных под каждый их вид для конкретного узла комплекса, полученные из второй строки входного файла
        /// </summary>
        private List<string[]> _oneMomentFields;
        /// <summary>
        /// Токен для отмены асинхронной операции
        /// </summary>
        private CancellationToken _token;
        public ExcelManager() { // Конструктор класса "ExcelManager"
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Библиотека "EPPlus" требует обязательной установки вида лицензии, иначе эта библиотека выбрасывает исключение. Используем некоммерческую лицензию
        }

        /// <summary>
        /// Функция для запуска асинхронной операции конвертирования текстового файла с результатами испытаний комплекса в Excel файл
        /// </summary>
        /// <param name="cancellationToken">Токен для отмены асинхронной операции</param>
        /// <returns>Экземпляр класса асинхронной операции конвертирования данных в Excel файл</returns>
        public async Task RunConvertingToExcel(ExcelManagerParameters parameters, CancellationToken cancellationToken)
        {
            await Task.Run(new Action(() => {
                _token = cancellationToken; // Сохраняем токен для отмены асинхронной операции
                ProgressInPercents = 0; // Сброс процента выполнения конвертации
                AsyncTaskRunning = true; // Устанавливаем флаг выполнения асинхронной операции
                string log = ""; // Подготавливаем строку с сообщением о статусе выполнения конвертации нескольких файлов
                try
                {
                    // Сохранение параметров конвертации, установленных польозователем.
                    // Это необходимо для того, чтобы при смене какого-либо параметра в процессе выполнения конвертации не произошло использование нового значения параметра.
                    // Иначе может произойти ошибка в процессе конвертации

                    _parameters = (ExcelManagerParameters)parameters.Clone();
                    _maxReadingFileSize = (int)Math.Round(parameters.MaxReadingSizeMB * 1048576.0f); // Перевод мегабайтов в байты с округлением

                    int localCounter = 0; // Счётчик прочитанных текстовых файлов, которые требуется сконвертировать в Excel файлы
                    if (parameters.IsPathToDir) // Если путь указывает на папку с несколькими текстовыми файлами, то выполняем код ниже
                    {
                        string[] allFiles = Directory.GetFiles(parameters.Path); // Получаем список файлов в папке, на которую ссылается путь, заданный пользователем
                        string sFiles = ""; // Строка для отображения списка текстовых файлов, которые были успешно сконвертированы в Excel файлы
                        byte newProgress = 0;
                        foreach (string file in allFiles) // Перебор текстовых файлов из списка файлов, которые находятся в папке
                        {
                            if (_token != null)
                            {
                                if (_token.IsCancellationRequested) // Если есть запрос на отмену асинхронной операции, то незамедлительно отменяем её
                                    _token.ThrowIfCancellationRequested();
                            }
                            try
                            {
                                // Выполняем конвертацию текущего текстового файла в Excel файл.
                                // При успешной конвертации продолжится выполнение кода.
                                // При ошибки конвертации выбросится исключение, которое будет обработано в блоке "catch".
                                ConvertOneFile(file, GetPercent(localCounter + 1, allFiles.Length));
                                // Если успешно сконвертированные файлы ещё не добавлялись в строку "sFiles", то подготавливаем эту строку для отображения успешно сконвертированных файлов
                                if (sFiles == "")
                                    sFiles = "------------------------------------------------------------------------------------------------------\r\nУспешно выполнена конвертация для следующих файлов:\r\n";
                                sFiles += file + "\r\n"; // Добавляем текущий файл в строку. Этот файл был успешно сконвертирован, т.к. исключение из метода "ConvertOneFile" не выбросилось
                            }
                            catch (Exception exception) // Если произошла ошибка конвертации текущего файла, то выполняем код ниже
                            {
                                if (exception is OperationCanceledException) // Если асинхронная операция конвертирования была отменена пользователем, то передаём исключение дальше, в следующий блок "catch"
                                    throw exception;
                                // Если ошибок конвертации не было, то подготавливаем сообщение об ошибке конвертации нескольких файлов и вставляем в это сообщение путь к текущему текстовому файлу.
                                // Когда эта строка пустая, после завершения операции конвертации выводится сообщение об успешном выполнении конвертации всех файлов, находящихся в папке, на которую ссылается путь "path".
                                // Когда эта строка содержит данные, после завершения операции конвертации выводится отдельное окно со списком успешно сконвертированных данных и со списком файлов, которые не удалось сконвертировать
                                if (log == "")
                                    log = "Не удалось выполнить конвертацию для следующих файлов:\r\n";
                                log += "Файл: \"" + file + "\": " + exception.Message + "\r\n";
                            }
                            finally
                            {
                                ClearResources(); // Очистка ОЗУ от мусора после конвертации каждого файла
                            }
                            localCounter++; // Прибавляем "1" к счётчику обработанных текстовых файлов, двже если конвертация не удалась
                            newProgress = GetPercent(localCounter, allFiles.Length); // Получаем процент обработки нескольких текстовых файлов
                            SetProgress(newProgress); // Устанавливаем этот процент для отображения в "ProgressBar" элементе
                        }
                        // Добавляем список успешно сконвертированных файлов к сообщению о статусе выполнения конвертации нескольких файлов
                        if (log != "")
                            log += sFiles;
                    }
                    else // Если путь указывает на конкретный файл, то выполняем конвертацию этого файла
                    {
                        ConvertOneFile(parameters.Path, 100);
                        ProgressInPercents = 100; // После завершения процесса конвертации текущего файла, устанавливаем 100 процентов для "ProgressBar" элемента
                    }
                }
                catch (Exception ex) // Если произошла ошибка конвертации одного конкретного файла
                {
                    AsyncTaskRunning = false; // Сброс флага выполнения асинхронной операции
                    ProgressInPercents = 0; // Установка процента выполнения конвертации в "0" для отображения в "ProgressBar" элементе
                    AsyncTaskFailed?.Invoke(ex); // Запускаем событие для вывода ошибки конвертации файла
                    return; // Выходим из функции, т.к. дальше идёт код, который должен выполняться при успешной конвертации файла
                }
                finally
                {
                    ClearResources(); // Очистка ОЗУ
                }
                AsyncTaskRunning = false; // Сброс флага выполнения асинхронной операции
                ProgressInPercents = 100; // Устанавливаем 100 процентов для "ProgressBar" элемента
                AsyncTaskCompleted?.Invoke(log); // Сообщаем об успешном выполнении опреации конвертирования
            }));
        }

        /// <summary>
        /// Метод для конвертации одного текстового файла в Excel файл
        /// </summary>
        /// <param name="pathToFile">Путь к текстовому файлу, который требуется сконвертировать в Excel файл</param>
        /// <param name="maxProgress">Процент выполнения общей операции конвертирования, который должен установиться после выполнения этого метода. При выборе конвертирования только одного файла за всю операцию конвертирования, это значение устанавливается в 100. В противном случае - процент обработанных файлов + обрабатываемый файл от количества всех файлов, которые необходимо сконвертировать</param>
        /// <exception cref="Exception"></exception>
        private void ConvertOneFile(string pathToFile, byte maxProgress)
        {
            int endDotIndex = pathToFile.LastIndexOf('.'); // Получаем индекс последнего символа "." с конца пути к файлу
            if (endDotIndex != -1) // Если файл содержит расширение (получен индекс символа "."), то выполняем код ниже
            {
                string extens = pathToFile.Substring(endDotIndex, pathToFile.Length - endDotIndex); // Извлекаем расширение выбранного файла из строки пути к файлу
                if (extens == ".xlsx" || extens == ".xls" || extens == ".xlsm" || extens == ".xlsb" || extens == ".xltm" || extens == ".xlam") // Если расширение относится к формату "Excel"
                {
                    throw new Exception("Расширение этого файла относится к Excel"); // Выдаём ошибку, т.к. такой файл не нужно конвертировать
                }
            }
            int endSlashIndex = pathToFile.LastIndexOf("\\"); // Получаем индекс последнего символа "\" с конца пути к файлу
            string fileName;

            if (endSlashIndex != -1 && endDotIndex != -1 && endSlashIndex < endDotIndex) // Если индексы символов "." и "\" корректные
                fileName = pathToFile.Substring(0, endDotIndex); // Получаем путь к файлу без расширения этого файла
            else
                fileName = pathToFile; // Если расширение отсутствует, то просто получаем путь к файлу

            long fileSize = new FileInfo(pathToFile).Length; // Определяем размер текстового файла
            bool smallFile = fileSize < _maxReadingFileSize; // Если файл небольшой, то устанавливаем флаг, указывающий небольшой размер файла
            if (smallFile) // Если файл небольшого размера, то проверяем, есть ли уже сконвертированный файл с таким же именем
            {
                if (File.Exists(fileName + ".xlsx")) // Если уже есть сконвертированный файл с таким же именем
                {
                    switch (_parameters.OnExistFile) // Определяем какое действие выбрал пользователь в случае обнаружения уже сконвертированного файла
                    {
                        case ActionOnExistFile.StopAll: // Останавливаем конвертацию с ошибкой
                            throw new Exception("Этот файл уже существует в формате Excel");
                        case ActionOnExistFile.Skip: // Пропускаем этот файл, переходим к следующему
                            return;
                    }
                }
            } // В случае большого файла, проверка на наличие уже сконвертированного файла будет позже, когда будут сохраняться несколько сегментированных Excel файлов

            // Готовим переменные для хранения промежуточных данных
            List<int[]> numericValueIndexes = new List<int[]>();
            List<string[]> outputHeaders = new List<string[]>();
            List<string> sumHeaders = new List<string>();
            List<string> lines;
            // Получаем минимальное значение, которое можно установить в процент выполнения операции конвертации файлов.
            // Это значение не должно превышать значение текущего процента выполнения конвертации
            byte minProgress = ProgressInPercents;
            // Далее вычисляем разность между максимальным и минимальным значением процента общего выполнения операции конвертации для последующего расчёта процента общего выполнения операции конвертации, учитывая процент выполнения конвертации текущего файла
            byte step = maxProgress;
            step -= ProgressInPercents;
            using (StreamReader sr = new StreamReader(pathToFile)) // Используем библиотеку "StreamReader" только на время обработки текстового файла. После обработки, все ресурсы этой библиотеки будут очищены
            {
                try
                {
                    if (smallFile) // Если файл небольшого размера, то выполняем код ниже. На выходе будет один Excel файл
                    {
                        _rawData = sr.ReadToEnd(); // Считываем все данные из текстового файла в буфер, в виде строки
                        if (_rawData == null || _rawData == "") // Если файл пустой, то выбрасываем исключение
                            throw new NullReferenceException("Пустой файл!");
                        lines = SplitString(_rawData, _parameters.EndLine); // Делим все данные буфера на несколько строк, которые заканчиваются на "\r\n"
                        // Обрабатываем первые две строки: в первой строке содержатся заголовки таблицы (например: момент времени, имя узла, позиция, ток, скорость). Для каждого узла комплекса "Радомир-М" эти столбцы повторяются
                        HandleFirstData(step, minProgress, in lines, ref numericValueIndexes, ref outputHeaders, ref sumHeaders);
                        float localProgress = step;
                        localProgress *= 0.33f; // Устанавливаем процент выполнения конвертации текущего файла в 33
                        localProgress += minProgress; // Вычисляем общий процент выполнения конвертации файлов
                        SetProgress((byte)Math.Round(localProgress)); // Устанавливаем полученный процент выполнения конвертации файлов для отображения в "ProgressBar"
                        FillDataOnWorksheets(in lines, ref numericValueIndexes, ref outputHeaders, in sumHeaders); // Обрабатываем остальные данные текстового документа
                        localProgress = step;
                        localProgress *= 0.9f; // Устанавливаем процент выполнения конвертации текущего файла в 90. Конвертация почти завершена
                        localProgress += minProgress; // Вычисляем общий процент выполнения конвертации файлов
                        SetProgress((byte)Math.Round(localProgress)); // Устанавливаем полученный процент выполнения конвертации файлов для отображения в "ProgressBar"
                        File.WriteAllBytes(fileName + ".xlsx", _package.GetAsByteArray()); // Записываем сконвертированные данные в Excel файл
                    }
                    else // Если файл большого размера, то выполняем код ниже. На выходе будет неколько сегментированных Excel файлов
                    { // Сегментирование файлов выполняется из-за того, что количество строк в Excel файле ограничено до значения "1048576". Также сегментирование предотвращает переполнение ОЗУ
                        long currentIndex = 0; // Индекс на символ текстового файла, с которого нужно выполнить чтение данных до конца файла
                        int lineCounter = 0; // Количество обработанных строк текстового файла, которые заканчиваются на "\r\n"
                        int segmentCounter = 0; // Количество сегментированных выходных Excel файлов
                        // Инициализация регулярного выражения
                        Regex regex = new Regex(@"\r\n$", RegexOptions.Multiline | RegexOptions.RightToLeft | RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace);
                        _rawData = ""; // Подготавливаем буфер для чтения данных
                        float localProgress = step;
                        localProgress *= 0.04f; // Устанавливаем процент выполнения конвертации текущего файла в 4
                        localProgress += minProgress; // Вычисляем общий процент выполнения конвертации файлов
                        SetProgress((byte)Math.Round(localProgress)); // Устанавливаем полученный процент выполнения конвертации файлов для отображения в "ProgressBar"
                        double dPercent = 0; // Процент прочитанных символов входного текстового файла
                        while (currentIndex < fileSize - 1) // Если ещё не все символы входного текстового файла прочитаны, то выполняем код ниже
                        {
                            if (_token != null)
                            {
                                if (_token.IsCancellationRequested) // Если есть запрос на отмену асинхронной операции, то незамедлительно отменяем её
                                    _token.ThrowIfCancellationRequested();
                            }
                            try
                            {
                                // Вычисляем процент прочитанных символов входного текстового файла
                                dPercent = currentIndex;
                                dPercent /= fileSize;
                                // Вычисляем общий процент выполнения конвертации файлов и устанавливаем для отображения
                                localProgress = step;
                                localProgress *= Convert.ToSingle(dPercent);
                                localProgress += minProgress;
                                if (localProgress < 96) // Защита от переполнения. Пока конвертация выполняется, процент выполнения не должен превышать 96
                                    SetProgress((byte)Math.Round(localProgress));

                                string segmentedFileName = fileName + "_segment_" + segmentCounter.ToString() + ".xlsx"; // Формируем имя сегментированного Excel файла
                                if (File.Exists(segmentedFileName)) // Если сегментированный Excel файл уже существует с таким именем, то определяем действие, которое нужно выполнить в этом случае
                                {
                                    switch (_parameters.OnExistFile) // Определяем действие, выбранное пользователем, которое нужно выполнить в этом случае
                                    {
                                        case ActionOnExistFile.StopAll: // Остановка операции конвертации файла
                                            throw new Exception($"Файл \"{segmentedFileName}\" уже существует"); // Вывод ошибки
                                        case ActionOnExistFile.Skip: // Пропускаем этот файл
                                            ReadData(sr, fileSize, ref currentIndex, true); // Здесь чтения файла нет, только изменяется значение переменной "currentIndex"
                                            segmentCounter++; // Прибавляем "1" к счётчику сегментированных Excel файлов
                                            continue; // Продолжаем дальше считывать данные из входного текстового файла
                                    }
                                }
                                _rawData += ReadData(sr, fileSize, ref currentIndex, false); // Чтение символов из текстового файла с индекса "currentIndex" до конца файла
                                lines = SplitString(_rawData, _parameters.EndLine); // Разделяем прочитанные данные на строки, которые заканчиваются на "\r\n"
                                CorrectData(regex, ref lines); // Отбрасываем последнюю строку, т.к. она не полная и не заканчивается на "\r\n"
                                // Обрабатываем первые две строки: в первой строке содержатся заголовки таблицы (например: момент времени, имя узла, позиция, ток, скорость). Для каждого узла комплекса "Радомир-М" эти столбцы повторяются
                                HandleFirstData(0, 0, in lines, ref numericValueIndexes, ref outputHeaders, ref sumHeaders);
                                FillDataOnWorksheets(in lines, ref numericValueIndexes, ref outputHeaders, in sumHeaders); // Обрабатываем остальные данные текстового документа
                                lineCounter += lines.Count; // Прибавляем число обработанных строк к счётчику
                                File.WriteAllBytes(segmentedFileName, _package.GetAsByteArray()); // Записываем обработанные данные в Excel файл
                                segmentCounter++; // Прибавляем "1" к счётчику сегментированных Excel файлов
                            }
                            catch (Exception ex) // В случае возникновения ошибки, выполняем код ниже
                            {
                                switch (_parameters.OnErrorHandling) // Определяем действие, выбранное пользователем, которое нужно выполнить случае возникновения ошибки конвертации файла
                                {
                                    case ActionOnErrorHandling.StopAll: // Остановка операции конвертации файла
                                        throw ex; // Передаём исключение в следующий "catch" блок
                                    case ActionOnErrorHandling.Skip: // Пропускаем этот файл
                                        ReadData(sr, fileSize, ref currentIndex, true); // Здесь чтения файла нет, только изменяется значение переменной "currentIndex"
                                        segmentCounter++; // Прибавляем "1" к счётчику сегментированных Excel файлов
                                        continue; // Продолжаем дальше считывать данные из входного текстового файла
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) // В случае возникновения исключения, обрабатываем его
                {
                    if (ex is OperationCanceledException) // Если опреация конвертирования была прервана пользователем, то передаём исключение в следующий "catch" блок
                    {
                        throw ex;
                    }
                    switch (_parameters.OnErrorHandling) // Если произошла ошибка конвертации входного файла, то определяем действие, которое нужно выполнить в этом случае
                    {
                        case ActionOnErrorHandling.StopAll: // Остановка операции конвертации
                            throw ex; // Передаём исключение в следующий "catch" блок
                        case ActionOnErrorHandling.Skip: // Пропускаем текущий файл
                            return;
                    }
                }
                finally // В любом случае закрываем входной файл и очищаем ресурсы
                {
                    sr.Close();
                    sr.Dispose();
                }
            }
        }

        /// <summary>
        /// Функция выполняет чтение данных из входного файла, которые не превышают размер, заданный в параметре "maxHandlingFileSize". 
        /// После успешного чтения данных происходит сдвигание значения индекса "currentIndex" в положительную сторону на величину прочитанных данных, которая не превышает "maxHandlingFileSize".
        /// Если флаг "skipData" равен "true", то также происходит сдвигание значения "currentIndex" в положительную сторону
        /// </summary>
        /// <param name="streamReader">Объект библиотеки для потокового чтения файлов</param>
        /// <param name="file_size">Размер входного файла, который будет прочитан</param>
        /// <param name="currentIndex">Ссылка на индекс символа, с которого будет происходить чтение данных из входного файла. Значение по этой ссылке изменяется в положительную сторону после чтения данных</param>
        /// <param name="skipData">Флаг, указывающий, нужно ли выполнять чтение данных или нужно только изменить индекс "currentIndex". При значении "false", происходит чтение входного файла, а также сдвигание значения индекса "currentIndex" в положительную сторону. При значении "true", происходит только изменение значение индекса "currentIndex"</param>
        /// <returns>Строка, содержащая данные, которые были прочитаны из входного файла</returns>
        /// <exception cref="IOException">Возникает при получении некорректного количества прочитанных байтов</exception>
        private string ReadData(StreamReader streamReader, long file_size, ref long currentIndex, bool skipData)
        {
            int len = (int)(file_size - currentIndex); // Определяем количество байтов, которые осталось прочитать из входного текстового файла. Чтение происходит до конца файла
            if (len >= _maxReadingFileSize) // Если количество оставшихся байтов превышает максимальный обрабатываемый размер, то ограничиваем количество байтов, которые будут прочитаны до максимального обрабатываемого размера
                len = _maxReadingFileSize;

            if (skipData) // Если не нужно читать данные, а нужно только пересчитать "currentIndex"
            {
                currentIndex += len; // Сдвигаем индекс символа входных данных, с которого будет происходить чтение данных входного файла на величину максимально возможного количества читаемых байтов. Данные, размером со значением "len" будут пропущены
                return null; // Выходим из функции, т.к. дальнейшие действия в этой функции не требуются. Возвращаем нулевой объект
            }
            char[] arr = new char[len]; // Подготавливаем буфер для чтения в него данных из файла
            int readedBytes = streamReader.Read(arr, 0, len); // Читаем данные из входного тектового файла
            if (readedBytes < 0) // Если получено некорректное число прочитанных байтов из входного файла, то выводим ошибку
                throw new IOException("Ошибка чтения файла");

            currentIndex += readedBytes; // Сдвигаем индекс символа входных данных, с которого будет происходить чтение данных входного файла на величину прочитанных байтов
            return new string(arr); // Возвращаем строку с прочитанными данными из текстового входного файла
        }

        /// <summary>
        /// Процедура для корректировки последней прочитанной строки
        /// </summary>
        /// <param name="regex">Экземпляр класса регулярного выражения, необходимого для определения окончания строки</param>
        /// <param name="lines">Список прочитанных строк</param>
        private void CorrectData(Regex regex, ref List<string> lines)
        {
            // Если последняя строка неполная и не завершается на "\r\n", то убираем эту строку из обработки. В следующей итерации чтения данных из входного файла эта строка будет восстановлена и обработана
            if (!regex.IsMatch(_rawData))
            {
                _rawData = lines[lines.Count - 1]; // Сохраняем последнюю неполную строку для её последующего восстановления
                lines.RemoveAt(lines.Count - 1); // Убираем эту неполную строку из обработки
            }
            else
                _rawData = ""; // Очищаем буфер, в котором хранится неполная строка
        }

        /// <summary>
        /// Процедура для подготовки Excel файла. Происходит обработка только первых двух строк входного текстового файла
        /// </summary>
        /// <param name="stepProgress">Максимальный процент, который будет установлен для отображения в элементе "ProgressBar" после выполнения этой процедуры</param>
        /// <param name="minProgress">Минимальный процент, который может быть установлен для отображения в элементе "ProgressBar" до выполнения этой процедуры</param>
        /// <param name="lines">Список прочитанных строк из входного файла</param>
        /// <param name="numericValueIndexes">Ссылка на матрицу соответствий индекса подзаголовка конкретной страницы с индексом подзаголовка, имеющим такое же имя на последней страницей</param>
        /// <param name="outputHeaders">Ссылка на список позаголовков под каждую страницу Excel файла, в том числе и под последнюю страницу с результатами суммы</param>
        /// <param name="sumHeaders">Ссылка на список позаголовков под последнюю страницу с результатами суммы</param>
        /// <exception cref="Exception">Возникает при ошибке разделения текста</exception>
        private void HandleFirstData(byte stepProgress, byte minProgress, in List<string> lines, ref List<int[]> numericValueIndexes, ref List<string[]> outputHeaders, ref List<string> sumHeaders)
        {
            _oneMomentNodes?.Clear(); // Очищаем список данных под каждый узел комплекса
            // Список данных под каждый узел в первый момент времени (получены из первой строки входного файла).

            // Если заголовки таблицы с наименованиями видов данных (например: time, current, position) уже определены, то получаем первые результаты испытаний с первой строки
            _oneMomentNodes = SplitString(_nodeHeaders == null ? lines[1] : lines[0], _parameters.NodeSplitter);
            // Если заголовки таблицы с наименованиями видов данных ещё не определены, то получаем их с самой первой строки.
            // А первые данные получаем из второй строки
            if (_nodeHeaders == null)
                _nodeHeaders = SplitString(lines[0], _parameters.NodeSplitter).ToArray();
            _oneMomentFields = new List<string[]>(); // Подготавливаем столбцы под каждый вид данных (например: time, current, position).
            _package = new ExcelPackage(); // Подготавливаем библиотеку для формирования Excel файла
            float localProgress = stepProgress;
            localProgress *= 0.1f; // Устанавливаем процент обработки первых двух строк в 10
            localProgress += minProgress;
            SetProgress((byte)Math.Round(localProgress)); // Вычисляем и отображаем общий процент выполнения конвертации
            for (int i = 0; i < _oneMomentNodes.Count; i++) // Перебор каждого узла комплекса, содержащий одну строку данных
            {
                if (_token != null)
                {
                    if (_token.IsCancellationRequested) // Если операция была отменена пользователем, то незамедлительно прерываем конвертирование
                        _token.ThrowIfCancellationRequested();
                }
                _oneMomentFields.Add(SplitString(_oneMomentNodes[i], _parameters.FieldSplitter).ToArray()); // Делим данные первой строки под каждый вид данных (например: time, current, position)
                _package.Workbook.Worksheets.Add(_oneMomentFields[i][_parameters.NameIndex]); // Создаём страницу в Excel файле с названием узла комплекса
            }
            if ((_nodeHeaders.Length != _oneMomentNodes.Count) || (_oneMomentNodes.Count != _oneMomentFields.Count))
                throw new Exception("Ошибка разделения текста!");

            localProgress = stepProgress;
            localProgress *= 0.25f; // Устанавливаем процент обработки первых двух строк в 25
            localProgress += minProgress;
            SetProgress((byte)Math.Round(localProgress)); // Вычисляем и отображаем общий процент выполнения конвертации
            // После создания страниц под каждый узел комплекса, заполняем первые две строки во всех страницах (первая строка - заголовки столбцов таблицы, вторая строка - первые данные с результатами испытания)
            CopyHeaderAndFirstDataToEachWorksheets(ref numericValueIndexes, ref outputHeaders, ref sumHeaders);
        }

        /// <summary>
        /// Функция для разделения строки на несколько строк с помощью разделительной строки. Последовательность символов разделительной строки не будет записано в выходном листе с подстроками.
        /// </summary>
        /// <param name="inputString">Входная строка, которая будет разделена на несколько строк</param>
        /// <param name="splitter">Разделительная строка</param>
        /// <returns>Лист с подстроками, которые получены из входной строки путём её разделения</returns>
        private List<string> SplitString(string inputString, string splitter)
        {
            if (splitter.Length == 1) // Если разделительная строка содержит только один символ, то разделяем входную строку с помощью стандартной функции "String.Split"
            {
                List<string> strs = new List<string>();
                strs.AddRange(inputString.Split(splitter[0]));
                return strs;
            }
            // Если в разделительной строке несколько символов, то используем собственный алгоритм разделения
            int counter = 0; // Счётчик обнаруженных символов разделительной строки во входной строке
            List<char> sList = new List<char>(); // Символы для набора подстроки. Здесь отсутствуют символы разделительной строки
            List<string> nList = new List<string>(); // Лист с готовыми выходными подстроками
            List<char> spList = new List<char>(); // Символы разделительной строки
            foreach (char c in inputString) // Перебор каждого символа во входной строке
            {
                if (c == splitter[counter]) // Если символ входной строки совпадает с символом разделительной строки
                {
                    counter++;
                    if (counter == splitter.Length) // Когда будет достигнут конец разделительной строки (обнаружена полная разделительная строка во входной строке),
                                                     // выполнится код для записи подстроки в лист без символов разделительной строки
                    {
                        nList.Add(new string(sList.ToArray())); // Записываем полученную подстроку в лист выходных подстрок
                        // Удаляем все символы в промежуточных листах
                        sList.Clear();
                        spList.Clear();
                        counter = 0; // Сбрасываем счётчик разделительных символов
                    }
                    else // Если конец разделительной строки ещё не достигнут
                    {
                        spList.Add(c); // Сохраняем символ разделительной строки. Возможно, их придётся записать в выходную подстроку, если разделительная строка во входной строке будет неполной
                    }
                }
                else // Если символ входной строки не совпадает с символом разделительной строки
                {
                    if (spList.Count > 0) // Если накопились обнаруженные разделительные символы (обнаружена неполная разделительная строка во входной строке),
                                        // то готовим эти символы для набора выходной подстроки
                    {
                        sList.AddRange(spList.ToArray()); // Готовим обнаруженные разделительные символы для выходной подстроки
                        spList.Clear(); // Очищаем лист с обнаруженными разделительными символами
                    }
                    sList.Add(c); // Добавляем текущий символ входной строки для набора выходной подстроки
                    counter = 0; // Сбрасываем счётчик разделительных символов
                }
            }
            if (sList.Count > 0) // Если остались символы для набора выходной подстроки, то записываем их в последнюю подстроку
                nList.Add(new string(sList.ToArray())); // Записываем полученную подстроку в лист выходных подстрок

            return nList; // Возвращаем готовый лист с выходными подстроками
        }
        /// <summary>
        /// Процедура для распределения первых двух строк с данными под каждый узел и каждый вид данных (первая строка - заголовки столбцов таблицы, вторая строка - первые данные с результатами испытания).
        /// Данные с двух строк распределяются в нужном порядке, в каждую страницу Excel файла, в каждые столбцы таблицы.
        /// После выполнения, в каждой странице будут по две строки.
        /// </summary>
        /// <param name="outputNumericValueIndexes">Ссылка на матрицу соответствий индекса подзаголовка конкретной страницы с индексом подзаголовка, имеющим такое же имя на последней страницей</param>
        /// <param name="outputHeaders">Ссылка на список позаголовков под каждую страницу Excel файла, в том числе и под последнюю страницу с результатами суммы</param>
        /// <param name="outputSumHeaders">Ссылка на список позаголовков под последнюю страницу с результатами суммы</param>
        /// <exception cref="Exception"></exception>
        private void CopyHeaderAndFirstDataToEachWorksheets(ref List<int[]> outputNumericValueIndexes, ref List<string[]> outputHeaders, ref List<string> outputSumHeaders)
        {
            string[] header;
            List<int> indexes = new List<int>();
            List<string> hs = new List<string>();
            _package.Workbook.Worksheets.Add(_parameters.SummaryWorksheetName); // Добавляем страницу с вычисленной суммой каждого вида данных
            bool isExistHeaders = outputHeaders.Count > 0; // Если уже подготовлен список с подзаголовками
            for (int i = 0; i < _package.Workbook.Worksheets.Count - 1; i++) // Перебор каждой страницы Excel файла
            {
                hs = SplitString(_nodeHeaders[i], _parameters.FieldSplitter); // Получаем заголовки таблицы под каждый узел (в идеале эти заголовки для каждого узла должны совпадать друг с другом). Делим заголовки на подзаголовки
                hs.RemoveAll(new Predicate<string>(str => { return str == "" || str == null || str == string.Empty; })); // Удаляются все пустые строки
                header = hs.ToArray(); 
                RenameDuplicateStrings(ref header); // Переименовываем одинаковые имена подзаголовков для последующего добавления их в первые строки во всех страницах Excel файла. Каждый подзаголовок описывает свой столбец таблицы
                for (int j = 0; j < header.Length; j++) // Перебор подзаголовков видов данных
                {
                    if (_token != null)
                    {
                        if (_token.IsCancellationRequested) // Если операция была отменена пользователем, то незамедлительно прерываем конвертирование
                            _token.ThrowIfCancellationRequested();
                    }
                    string subHeader = header[j]; // Записываем имя подзаголовка в локальную переменную
                    _package.Workbook.Worksheets[i].Cells[1, j + 1].Value = subHeader; // Записываем подзаголовок в нужный столбец таблицы, в первую строку, в нужную страницу. "i" - индекс страницы, "j" - индекс столбца
                    if (float.TryParse(_oneMomentFields[i][j], out float f1)) // Конвертируем конкретное значение результатов испытания в тип "float". Если успешно сконвертировали, то обрабатываем это значение дальше
                    {
                        _package.Workbook.Worksheets[i].Cells[2, j + 1].Value = f1; // Сохраняем это значение в нужный столбец, во вторую строку, в нужную страницу). "i" - индекс страницы, "j" - индекс столбца

                        if (!isExistHeaders) // Если не подготовлен список с подзаголовками
                        {
                            indexes.Add(j); // Сохраняем индекс подзаголовка в локальный список
                            if (!outputSumHeaders.Contains(subHeader)) // Если в списке подзаголовков для последней страницы с результатом суммы данных нет такого подзаголовка, то добавляем его в этот список
                                outputSumHeaders.Add(subHeader);
                        }

                        string addr = _package.Workbook.Worksheets[i].Cells[2, j + 1].Address; // Получаем адрес текущей ячейки в строковом виде для создания формулы
                        int fil = outputSumHeaders.IndexOf(subHeader); // Получаем индекс текущего подзаголовка из списка с подзаголовками, которые будут находиться на последней странице Excel файла
                        if (fil == -1) // Если не удалось вычислить индекс, то выводим ошибку
                            throw new Exception($"Индекс подзаголовка \"{subHeader}\" не найден!");
                        // Собираем формулу суммы под конкретный вид данных и помещаем её в нужную ячейку на последней странице Excel файла
                        ExcelRange er = _package.Workbook.Worksheets[_package.Workbook.Worksheets.Count - 1].Cells[2, fil + 1];
                        er.Formula += $"ABS({_package.Workbook.Worksheets[i].Name}!{addr})";
                        if (i < _package.Workbook.Worksheets.Count - 2)
                            er.Formula += "+"; // Добавляем знак операции суммы только тогда, когда у нас есть ещё данные для суммирования
                    }
                    else
                    {
                        _package.Workbook.Worksheets[i].Cells[2, j + 1].Value = _oneMomentFields[i][j]; // Если не удалось сконвертировать во "float", то записываем его в нужную ячейку как есть, в строковом виде
                    }
                }
                if (isExistHeaders) // Если уже подготовлены необходимые списки, то переходим к следующей итерации, т.к. больше не нужно их подготавливать
                    continue;
                outputNumericValueIndexes.Add(indexes.ToArray());
                indexes.Clear(); // Удаляем все индексы из списка
                outputHeaders.Add(header); // Добавляем подзаголовки таблицы под каждую страницу
            }
            List<int> nis = new List<int>(); // Список индексов подзаголовков, которые будут записаны в последней странице Excel файле с результатом суммы
            // Добавляем подзаголовки столбцов на последнюю страницу Excel файла
            for (int n = 0; n < outputSumHeaders.Count; n++)
            {
                _package.Workbook.Worksheets[_package.Workbook.Worksheets.Count - 1].Cells[1, n + 1].Value = outputSumHeaders[n];
                if (isExistHeaders)
                    continue;

                nis.Add(n);
            }
            if (isExistHeaders) // Если уже подготовлены необходимые списки, то выходим из процедуры, т.к. больше не нужно их подготавливать
                return;
            // Подготавливаем матрицу соответствия индекса подзаголовка конкретной страницы с индексом подзаголовка с таким же именем на последней страницей
            // В идеале эти массивы индексов должны совпадать друг с другом в списке и идти по порядку
            outputNumericValueIndexes.Add(nis.ToArray()); // Подготавливаем матрицу соответствия индекса подзаголовка конкретной страницы с индексом подзаголовка с таким же именем на последней страницей
            outputHeaders.Add(outputSumHeaders.ToArray()); // Добавляем подзаголовки с последней страницы Excel файла в общий список подзаголовков
        }

        /// <summary>
        /// Процедура для заполнения основной части данных с построением графиков данных
        /// </summary>
        /// <param name="lines">Ссылка на строки, прочитанные с входного файла</param>
        /// <param name="numericValueIndexes">Ссылка на матрицу соответствий индекса подзаголовка конкретной страницы с индексом подзаголовка, имеющим такое же имя на последней страницей</param>
        /// <param name="allHeaders">Ссылка на список позаголовков под каждую страницу Excel файла, в том числе и под последнюю страницу с результатами суммы</param>
        /// <param name="headersSum">Ссылка на список позаголовков под последнюю страницу с результатами суммы</param>
        /// <exception cref="Exception"></exception>
        private void FillDataOnWorksheets(in List<string> lines, ref List<int[]> numericValueIndexes, ref List<string[]> allHeaders, in List<string> headersSum)
        {
            string[] nodeMoment; // Список данных под каждый узел, полученный с одной строки данных (для определённого момента времени)
            string[] fields; // Список всех видов данных под конкретный узел, полученный с одной строки данных (для определённого момента времени)
            // Разделение оси "Y" на графиках по значению делителя "GraphicYAxisDivider"
            double unit = lines.Count - 1.0d;
            unit /= _parameters.GraphicYAxisDivider;
            unit = Math.Truncate(unit);
            for (int j = 0; j < _package.Workbook.Worksheets.Count; j++) // Перебор страниц Excel файла
            {               
                for (int m = 2; m < lines.Count; m++) // Перебор строк, начиная с третей, т.к. первые две уже обработаны
                {
                    if (_token != null)
                    {
                        if (_token.IsCancellationRequested) // Если операция была отменена пользователем, то незамедлительно прерываем конвертирование
                            _token.ThrowIfCancellationRequested();
                    }
                    if (j < _package.Workbook.Worksheets.Count - 1) // Если текущая страница не является последней страницей с результатами суммы
                    {
                        nodeMoment = SplitString(lines[m], _parameters.NodeSplitter).ToArray();
                        fields = SplitString(nodeMoment[j], _parameters.FieldSplitter).ToArray();
                        for (int i = 0; i < allHeaders[j].Length; i++) // Перебор полей одной строки
                        {
                            if (i == _parameters.NameIndex) // Если индекс текущего подзаголовка соответствует индексу столбца, в котором указано имя узла
                            {
                                _package.Workbook.Worksheets[j].Cells[m + 1, i + 1].Value = fields[i]; // Просто записываем имя текущего узла в нужную ячейку
                            }
                            else // Если индекс текущего подзаголовка соответствует индексу столбца, в котором указано имя узла
                            {
                                if (float.TryParse(fields[i], out float f1)) // Конвертируем конкретное значение результатов испытания в тип "float". Если успешно сконвертировали, то обрабатываем это значение дальше 
                                {
                                    //float f1 = float.Parse(fields[i]);
                                    _package.Workbook.Worksheets[j].Cells[m + 1, i + 1].Value = f1; // Сохраняем это значение в нужный столбец, во вторую строку, в нужную страницу). "i" - индекс страницы, "j" - индекс столбца

                                    string addr = _package.Workbook.Worksheets[j].Cells[m + 1, i + 1].Address; // Получаем адрес текущей ячейки в строковом виде для создания формулы
                                    string subHeader = allHeaders[j][i]; // Записываем имя подзаголовка в локальную переменную
                                    int fil = headersSum.IndexOf(subHeader); // Получаем индекс текущего подзаголовка из списка с подзаголовками, которые будут находиться на последней странице Excel файла
                                    if (fil == -1) // Если не удалось вычислить индекс, то выводим ошибку
                                        throw new Exception($"Индекс подзаголовка \"{subHeader}\" для вычисления суммы не найден!");
                                    // Собираем формулу суммы под конкретный вид данных и помещаем её в нужную ячейку на последней странице Excel файла
                                    ExcelRange er = _package.Workbook.Worksheets[_package.Workbook.Worksheets.Count - 1].Cells[m + 1, fil + 1];
                                    er.Formula += $"ABS({_package.Workbook.Worksheets[j].Name}!{addr})";
                                    if (j < _package.Workbook.Worksheets.Count - 2)
                                        er.Formula += "+"; // Добавляем знак операции суммы только тогда, когда у нас есть ещё данные для суммирования
                                }
                                else
                                {
                                    _package.Workbook.Worksheets[j].Cells[m + 1, i + 1].Value = fields[i]; // Если не удалось сконвертировать во "float", то записываем его в нужную ячейку как есть, в строковом виде
                                }
                            }
                            if (m == lines.Count - 1) // Выравнивание столбцов по их содержимому, когда все данные на одной странице заполнены
                                _package.Workbook.Worksheets[j].Cells[m + 1, i + 1].AutoFitColumns();
                        }
                    }
                }
                for (int g = 0; g < numericValueIndexes[j].Length; g++) // Построение графиков под каждый вид данных (например: ток, скорость, позиция)
                {
                    int inv = numericValueIndexes[j][g]; //Получаем индекс подзаголовка для текущего вида данных. j - индекс страницы; g - индекс вида данных
                    string hon = allHeaders[j][inv]; // Имя текущего вида данных
                    var dataChart = _package.Workbook.Worksheets[j].Drawings.AddChart(_package.Workbook.Worksheets[j].Name + "_" + hon, OfficeOpenXml.Drawing.Chart.eChartType.Line);
                    dataChart.Title.Text = hon; // Добавляем имя текущего вида данных в заголовок графика
                    dataChart.XAxis.AddGridlines(true, false); // Добавляем только основную сетку на график. Вспомогательную не добавляем
                    dataChart.XAxis.DisplayUnit = unit; // Делим ось "X" в соответствии с параметром
                    dataChart.XAxis.MajorTickMark = OfficeOpenXml.Drawing.Chart.eAxisTickMark.None; // Не используем подписи меток оси "X"
                    dataChart.XAxis.MinorTickMark = OfficeOpenXml.Drawing.Chart.eAxisTickMark.None;
                    dataChart.XAxis.MajorUnit = unit; // Делим ось "X" в соответствии с параметром
                    dataChart.XAxis.MinorUnit = unit; // Делим ось "X" в соответствии с параметром
                    dataChart.XAxis.TickLabelPosition = OfficeOpenXml.Drawing.Chart.eTickLabelPosition.Low; // Расположение подписей меток под графиком
                    dataChart.XAxis.MajorGridlines.Fill.Style = OfficeOpenXml.Drawing.eFillStyle.SolidFill; // Устанавливаем стиль линий основной сетки
                    dataChart.XAxis.MajorGridlines.Fill.Color = System.Drawing.Color.FromArgb(255, 0xBF, 0xBF, 0xBF); // Устанавливаем цвет линий основной сетки
                    dataChart.SetPosition(1 + (g * _parameters.GraphicStepInRows), 0, allHeaders[j].Length + 2, 0); // Устанавливаем позицию графика. По оси "Y" графики располагаются с заданным интервалом строк в "GraphicStepInRows"
                    dataChart.SetSize(_parameters.GraphicWidthInPixels, _parameters.GraphicHeightInPixels); // Устанавливаем график в соответствии с заданным размером
                    dataChart.RoundedCorners = false; // Не используем сглаживания углов графика
                    dataChart.YAxis.MajorGridlines.Fill.Color = System.Drawing.Color.FromArgb(255, 0xBF, 0xBF, 0xBF); // Устанавливаем цвет линий основной сетки
                    dataChart.YAxis.MajorTickMark = OfficeOpenXml.Drawing.Chart.eAxisTickMark.None; // Не используем подписи меток оси "Y"
                    dataChart.YAxis.MinorTickMark = OfficeOpenXml.Drawing.Chart.eAxisTickMark.None;
                    var serie = dataChart.Series.Add(_package.Workbook.Worksheets[j].Cells[2, inv + 1, lines.Count + 1, inv + 1]); // Помещаем каждое значение в график

                    serie.Header = hon; // Добавляем имя текущего вида данных в последовательность точек графика
                }
            }
        }

        /// <summary>
        /// Процедура для переименования одинаковых строк, находящихся в одном массиве
        /// </summary>
        /// <param name="inputString">Массив строк, в котором необходимо переименовать одинаковые строки</param>
        private void RenameDuplicateStrings(ref string[] inputString)
        {
            for (int i = 0; i < inputString.Length; i++) // Перебор всех строк
            {
                if (_token != null)
                {
                    if (_token.IsCancellationRequested) // Если операция была отменена пользователем, то незамедлительно прерываем конвертирование
                        _token.ThrowIfCancellationRequested();
                }
                int counter = 1; // Ставим счётчик в значение "1"
                for (int j = i; j < inputString.Length; j++) // Повторный перебор строк со сравнением текущей строки
                {
                    if (i != j) // Сравнение проводим только с разными строками массива. С одной и той же строкой массива сравнение проводить не нужно
                    {
                        if (inputString[j] == inputString[i]) // Если обнаружены одинаковые строки
                        {
                            inputString[j] += "_duplicate_" + counter.ToString(); // Переименовываем строку
                            counter++; // Прибавляем "1" к счётчику одинаковых строк
                        }   
                    }
                }
            }
        }

        /// <summary>
        /// Функция для вычисления процента по текущему значения от максимального значения. Рассчитанный процент имеет максимальное значение "100"
        /// </summary>
        /// <param name="currentValue">Текущее значение</param>
        /// <param name="maxValue">Максимальное значение</param>
        /// <returns>Рассчитанный процент с типом данных "byte"</returns>
        private byte GetPercent(int currentValue, int maxValue)
        {
            float f = currentValue;
            f /= maxValue; // Определяем соотношение текущего значения к максимальному
            f *= 100.0f; // Умножаем на 100
            f = (float)Math.Round(f); // Округляем процент

            if (f > 100.0f) // Ограничиваем рассчитанный процент до значения "100"
                f = 100.0f;

            return (byte)f; // Возвращаем процент в виде байта
        }
        /// <summary>
        /// Процедура для установки общего процента выполнения операции конвертации для отображения в элементе "ProgressBar"
        /// </summary>
        /// <param name="progress">Общий процент выполнения операции конвертации</param>
        private void SetProgress(byte progress)
        {
            if (progress > 100) // Ограничиваем значение процента до "100"
            {
                ProgressInPercents = 100;
                return;
            }
            if (progress > ProgressInPercents) // Запрещаем уменьшать общий процент выполнения операции конвертации. Он должен только увеличиваться, либо сбрасываться в "0" при запуске операции конвертации
                ProgressInPercents = progress;
        }
        /// <summary>
        /// Процедура для очистки ресурсов, которые остались после выполнения конвертации файлов
        /// </summary>
        private void ClearResources()
        {
            _rawData = null;
            _oneMomentNodes?.Clear();
            _oneMomentNodes = null;
            _oneMomentFields?.Clear();
            _oneMomentFields = null;
            _nodeHeaders = null;
            _package?.Dispose();
            _package = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}
