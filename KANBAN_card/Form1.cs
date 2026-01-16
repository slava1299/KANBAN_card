using System;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using KANBAN_cardA6;

// Первая форма, получаем значения ЗНП, суффикса и количества из текстбоксов, передаем в качестве входных параметров в процедуры, результаты выполнения процедур передаем в конструктор новой формы
namespace KANBAN_card
{
    public partial class Form1 : Form
    {
        private const string connectionString = "Initial Catalog=SLHistory;Data Source=s04-sp04;Packet Size=4096;User Id=tech_soft;Password=1VzkvT*7QfZw;Connection Timeout=60";

        // Переменные для хранения выходных параметров
        private string _item;
        private string _itemDesc;
        private DateTime _datStart;
        private DateTime _dateEnd;
        private string _storage;
        private decimal _kRealised;
        private decimal _kComplete;
        private string _lot;
        private string _stat;
        private string _ko;
        private string _logo;
        private string _ku;
        private string _tag;

        private string _plata;
        private string _folder;
        private string _color;
        int fifo;
        private string _tu;
        private string _reasonvpo;
        private string _vpo;
        private string _rez_char;

       
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonExecute_Click(object sender, EventArgs e)
        {
            // Получаем значения из текстовых полей
            string value1 = textBox1.Text;
            string value2 = textBox2.Text;
            string pagesStr = textBox3.Text;
            // Проверяем, что значение в textBox3 целое число
            if (!int.TryParse(pagesStr, out int pages))
            {
                MessageBox.Show("Неверное значение количества страниц. Введите целое число.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Передаем данные в конструктор новой формы
            try
            {
                ExecuteStoredProcedure(value1, value2);
                ExecuteStoredProcedure3(value1, value2);
                ExecuteStoredProcedure4(value1, value2);
                ExecuteStoredProcedure5(value1, value2);
                // Добавим отладочное сообщение для проверки всех параметров
                MessageBox.Show($"value1: {value1}, value2: {value2}, pages: {pages}, _item: {_item}, _itemDesc: {_itemDesc}, _datStart: {_datStart}, _dateEnd: {_dateEnd}, _storage: {_storage}, _kRealised: {_kRealised}, _kComplete: {_kComplete}, _lot: {_lot}, _stat: {_stat}, _ko: {_ko}, _logo: {_logo}, _ku: {_ku}, _tag: {_tag}, _plata: {_plata}, _folder: {_folder}, _color: {_color}");
                if(_rez_char !="GOOD")
                {
                    MessageBox.Show(_rez_char);
                }
                if (checkBox1.Checked)
                {
                    ExecuteStoredProcedure2(value1, value2, pages, 1);
                    FormResultA6 resultFormA6 = new FormResultA6(value1, value2, pages, _item, _itemDesc, _datStart, _dateEnd, _storage,
                        _kRealised, _kComplete, _lot, _stat, _ko, _logo, _ku, _tag, _plata, _folder, _color, fifo, _tu, _reasonvpo, _vpo, _rez_char);
                    resultFormA6.WindowState = FormWindowState.Maximized;
                    resultFormA6.Show(); // Открываем вторую форму
                }
                else
                {
                    ExecuteStoredProcedure2(value1, value2, pages, 0);
                    FormResult resultForm = new FormResult(value1, value2, pages, _item, _itemDesc, _datStart, _dateEnd, _storage,
                        _kRealised, _kComplete, _lot, _stat, _ko, _logo, _ku, _tag, _plata, _folder, _color, fifo, _tu, _reasonvpo, _vpo, _rez_char);
                    resultForm.WindowState = FormWindowState.Maximized;
                    resultForm.Show(); // Открываем вторую форму
                }
            }
            catch (Exception ex)
            {// Выводим подробное сообщение об ошибке, включая трассировку стека
                MessageBox.Show("ЗНП не запущено!");
                MessageBox.Show($"Ошибка выполнения: {ex.Message}\n\nТрассировка стека:\n{ex.StackTrace}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ExecuteStoredProcedure(string input1, string input2)
        {
            // Подключение к базе данных
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("[dbo].[kam_kanban_info]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Входные параметры
                    command.Parameters.AddWithValue("@job", input1);
                    command.Parameters.AddWithValue("@suffix", input2);

                    // Выходные параметры
                    command.Parameters.Add("@item", SqlDbType.VarChar, 15).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@item_desc", SqlDbType.VarChar, 40).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@dat_start", SqlDbType.DateTime).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@date_end", SqlDbType.DateTime).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@storage", SqlDbType.VarChar, 4).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@k_realised", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@k_complete", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@lot", SqlDbType.VarChar, 15).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@stat", SqlDbType.VarChar, 15).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@ko", SqlDbType.VarChar, 20).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@logo", SqlDbType.VarChar, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@ku", SqlDbType.VarChar, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@tag", SqlDbType.VarChar, 255).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@plata", SqlDbType.VarChar, 40).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@folder", SqlDbType.VarChar, 10).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@color", SqlDbType.VarChar, 20).Direction = ParameterDirection.Output;

                    command.ExecuteNonQuery();

                    // Получение выходных параметров
                    _item = command.Parameters["@item"].Value.ToString();
                    _itemDesc = command.Parameters["@item_desc"].Value.ToString();
                    _datStart = Convert.ToDateTime(command.Parameters["@dat_start"].Value);
                    _dateEnd = Convert.ToDateTime(command.Parameters["@date_end"].Value);
                    _storage = command.Parameters["@storage"].Value.ToString();
                    _kRealised = Convert.ToDecimal(command.Parameters["@k_realised"].Value);
                    _kComplete = Convert.ToDecimal(command.Parameters["@k_complete"].Value);
                    _lot = command.Parameters["@lot"].Value.ToString();
                    _stat = command.Parameters["@stat"].Value.ToString();
                    _ko = command.Parameters["@ko"].Value.ToString();
                    _logo = command.Parameters["@logo"].Value.ToString();
                    _ku = command.Parameters["@ku"].Value.ToString();
                    _tag = command.Parameters["@tag"].Value.ToString();
                    _plata = command.Parameters["@plata"].Value.ToString();
                    _folder = command.Parameters["@folder"].Value.ToString();
                    _color = command.Parameters["@color"].Value.ToString();

                }
                connection.Close();

            }
        }
        private void ExecuteStoredProcedure2(string input1, string input2, int pages, int mode)
        {// Подключение к базе данных
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("[dbo].[kam_find_job_fifo]", connection))
                //using (SqlCommand command = new SqlCommand("[dbo].[kam_kanban_test]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Входные параметры
                    command.Parameters.AddWithValue("@job", input1);
                    command.Parameters.AddWithValue("@suffix", input2);
                    command.Parameters.AddWithValue("@count", pages);
                    command.Parameters.AddWithValue("@mode", mode);

                    // Выходной параметр
                    SqlParameter fifoParam = new SqlParameter("@fifo", SqlDbType.Int);
                    fifoParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(fifoParam);

                    // Выполнение команды
                    command.ExecuteNonQuery();

                    // Получение выходного параметра
                    fifo = (int)fifoParam.Value;
                }
                connection.Close();
            }
        }
        private void ExecuteStoredProcedure3(string input1, string input2)
        {// Подключение к базе данных
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("[dbo].[kam_job_tu]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@job", input1);
                    command.Parameters.AddWithValue("@suffix", input2);
                    command.Parameters.Add("@tu", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    // Выполнение команды
                    command.ExecuteNonQuery();


                    _tu = command.Parameters["@tu"].Value.ToString();
                }
                connection.Close();
            }
        }
        private void ExecuteStoredProcedure4(string input1, string input2)
        {// Подключение к базе данных
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("[dbo].[kam_job_vpo]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@job", input1);
                    command.Parameters.AddWithValue("@suffix", input2);
                    command.Parameters.Add("@reason_vpo", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    command.Parameters.Add("@vpo", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    // Выполнение команды
                    command.ExecuteNonQuery();


                    _reasonvpo = command.Parameters["@reason_vpo"].Value.ToString();
                    _vpo = command.Parameters["@vpo"].Value.ToString();
                }
                connection.Close();
            }
        }

        private void ExecuteStoredProcedure5(string input1, string input2)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("[dbo].[mas_test_job_allow_kanban_print]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@test_job", $"{input1}-{input2}");

                    command.Parameters.Add("@rez_char", SqlDbType.VarChar, 40).Direction = ParameterDirection.Output;
                    
                    command.ExecuteNonQuery();

                    _rez_char = command.Parameters["@rez_char"].Value.ToString();

                }
                connection.Close();
            }
        }
    }
}
