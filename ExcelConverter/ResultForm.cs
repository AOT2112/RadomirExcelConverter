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
    public partial class ResultForm : System.Windows.Forms.Form
    {
        /// <summary>
        /// Параметр для установки и получения текста из "TextBox" элемента, в котором содержится результат выполнения операции конвертирования
        /// </summary>
        public string InfoText { 
            set
            {
                textBox_result.Text = value;
            } 
        }
        public ResultForm()
        {
            InitializeComponent();
        }
    }
}
