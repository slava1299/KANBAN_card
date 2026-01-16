using System.Drawing.Printing;
using System.Drawing;
using System.Windows.Forms;
using System;
using ZXing.Common;
using ZXing; 
using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic;
using System.Linq;
// Вторая форма с самой карточкой КАНБАН
namespace KANBAN_card
{ 
    public partial class FormResult : Form
    {

        private const string connectionString = "Initial Catalog=SLHistory;Data Source=s04-sp04;Packet Size=4096;User Id=tech_soft;Password=1VzkvT*7QfZw;Connection Timeout=60";
        const int WidthA4Inches = 827;
        const int HeightA4Inches = 1169;
        // Константы для конвертации пикселей в дюймы
        float dpiX, dpiY;

        string rz_char;
        // Объект для печати
        PrintDocument printDoc;
        string _status ="";
        // Панель для листа A4
        Panel panelA4;
        // Количество страниц для печати
        int pageCount;
       
        private DataGridView dataGridView;
        private List<Panel> panels;

        // FlowLayoutPanel для размещения панелей
        private FlowLayoutPanel flowPanel;
        // private static int globalFifoCounter = 0; // Глобальный счётчик для fifo
        public FormResult(string value1, string value2, int pages, string _item, string _itemDesc, DateTime _datStart, DateTime _dateEnd, string _storage,
                    decimal _kRealised, decimal _kComplete, string _lot, string _stat, string _ko, string _logo, string _ku, string _tag, string _plata, string _folder, string _color, int fifo, string _tu,
                    string _reasonvpo, string _vpo, string _rez_char)
        {
            InitializeComponent();

            // Сохраняем количество страниц
            if (pages % 4 != 0)
            {
                pageCount = pages / 4 + 1;
            }
            else
            {
                pageCount = pages / 4;
            }

            int currentCardFifo = fifo;
            rz_char = _rez_char;

            // Инициализируем коллекцию панелей
            panels = new List<Panel>();

            // Получение разрешения экрана
            using (Graphics g = this.CreateGraphics())
            {
                dpiX = g.DpiX;
                dpiY = g.DpiY;
            }

            // Создание необходимого количества панелей A4
            for (int i = 0; i < pageCount; i++)
            {
                // Создаем новую панель для текущего листа
                panelA4 = new Panel
                {
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Size = new Size((int)(WidthA4Inches * dpiX / 96), (int)(HeightA4Inches * dpiY / 96)),
                    Anchor = AnchorStyles.None
                };

                // Уменьшаем размер панели на 8%
                ScalePanel(panelA4, 0.92f);

                // Рассчитываем ширину и высоту одной четверти листа
                int quarterWidth = panelA4.Width / 2;
                int quarterHeight = panelA4.Height / 2;

                // Создаем линии для разделения листа на четыре части
                CreateLines(panelA4, quarterWidth, quarterHeight);

                // Добавляем метки с текстом для каждой четверти листа
                AddLabels(currentCardFifo, value1, value2, quarterWidth, quarterHeight, _item, _itemDesc, _datStart, _dateEnd, _storage,
                        _kRealised, _kComplete, _lot, _stat, _ko, _logo, _ku, _tag, _plata, _folder, _color, _tu, _reasonvpo, _vpo);

                // Добавляем панель в список
                panels.Add(panelA4);
                currentCardFifo += 4;
            }

            // Создаем FlowLayoutPanel для размещения панелей
            flowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            // Добавляем все созданные панели в FlowLayoutPanel и добавляем ее на форму
            foreach (Panel panel in panels)
            {
                flowPanel.Controls.Add(panel);
            }

            Controls.Add(flowPanel);

            // Настройка размеров формы
            WindowState = FormWindowState.Maximized;

            // Объект для печати
            printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;

            // Привязываем логику печати к кнопке button1
            button1.Click += BtnPrint_Click;
        }


        // Обработчик нажатия кнопки Печать
        private void BtnPrint_Click(object sender, EventArgs e)
        { if (_status == "Запущено" & rz_char=="GOOD")
            {
                using (var dialog = new PrintDialog())
                {
                    dialog.Document = printDoc;

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            foreach (Panel panel in panels)
                            {
                                // Создаем новое растровое изображение для текущей панели
                                var bitmap = new Bitmap(panel.Width, panel.Height);

                                // Рисуем содержимое панели на изображении
                                panel.DrawToBitmap(bitmap, new Rectangle(0, 0, panel.Width, panel.Height));
                                // Создаем экземпляр события PrintPage для передачи изображения на принтер
                                printDoc.PrintPage += delegate (object s, PrintPageEventArgs pe)
                                {
                                    // Рисуем изображение на странице
                                    pe.Graphics.DrawImage(bitmap, 0, 0);

                                    pe.HasMorePages = false;
                                };
                                
                                // Начинаем печать документа
                                printDoc.Print();

                                // Отписываемся от события PrintPage, чтобы оно не срабатывало повторно
                                printDoc.PrintPage -= null;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка печати: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        
        // Обработчик события печати страницы
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Рисуем содержимое панелей на страницах для печати
            int currentPageIndex = printDoc.PrinterSettings.FromPage - 1;

            if (currentPageIndex >= panels.Count || currentPageIndex < 0)
            {
                e.HasMorePages = false;
                return;
            }

            Panel currentPanel = panels[currentPageIndex];

            var bitmap = new Bitmap(currentPanel.Width, currentPanel.Height);
            currentPanel.DrawToBitmap(bitmap, new Rectangle(0, 0, currentPanel.Width, currentPanel.Height));
            e.Graphics.DrawImage(bitmap, 0, 0);

            e.HasMorePages = currentPageIndex < panels.Count - 1;
        }


        // Метод для создания линий разделения на панели
        private void CreateLines(Panel panel, int quarterWidth, int quarterHeight)
        {
            // Линии разделения на 4 части
            Pen pen = new Pen(Color.Black, 2); // Черная линия толщиной 2 пикселя


            // Горизонтальная линия посередине
            panel.Paint += (sender, args) =>
            {
                args.Graphics.DrawLine(pen, 0, quarterHeight, panel.Width, quarterHeight);
            };

            // Вертикальная линия посередине
            panel.Paint += (sender, args) =>
            {
                args.Graphics.DrawLine(pen, quarterWidth, 0, quarterWidth, panel.Height);
            };
        }

        // Метод для добавления меток с текстом в каждую четверть листа
        private void AddLabels(int currentCardFifo, string textFromTextBox1, string textFromTextBox2, int quarterWidth, int quarterHeight,
            string _item, string _itemDesc, DateTime _datStart, DateTime _dateEnd, string _storage,
        decimal _kRealised, decimal _kComplete, string _lot, string _stat, string _ko, string _logo, string _ku,
                    string _tag, string _plata, string _folder, string _color, string _tu, string _reasonvpo, string _vpo)
        {
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {   // Вычислим номер fifo для этой карточки
                    currentCardFifo++;

                    // Координаты верхнего левого угла текущей четверти
                    int x = i * quarterWidth;
                    int y = j * quarterHeight;


                    // Метка с текстом "Карточка Канбан"
                    Label kanbanLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 10f, FontStyle.Italic | FontStyle.Bold), // Курсив и жирный
                        ForeColor = Color.Black,
                        Text = "Карточка Канбан",
                        Location = new Point(x + 5, y + 5), // Левый верхний угол с небольшим отступом
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(kanbanLabel);

                    // Метка с текстом "КЭ-З-109-17"
                    Label codeLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 10f, FontStyle.Italic | FontStyle.Bold), // Курсив и жирный
                        ForeColor = Color.Black,
                        Text = "КЭ-З-110-01",
                        Location = new Point(x + quarterWidth - 100, y + 5), // Правый верхний угол с небольшим отступом
                    };

                   
                    panelA4.Controls.Add(codeLabel);

                    // Горизонтальная линия под надписями
                    Pen linePen = new Pen(Color.Black, 1); // Тонкая черная линия
                    int lineStartX = kanbanLabel.Left; // Начало линии слева от "Карточка Канбан"
                    int lineEndX = codeLabel.Right - 2; // Конец линии справа от "КЭ-З-109-17"
                    int lineY = kanbanLabel.Bottom + 3; // Линия ниже меток

                    // Рисование линии
                    panelA4.Paint += (sender, args) =>
                    {
                        args.Graphics.DrawLine(linePen, lineStartX, lineY, lineEndX, lineY);
                    };

                    // Метка с текстом "ЗНП:"
                    Label znpLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "ЗНП:",
                        Location = new Point(x + 5, lineY + 5), // Ниже черты с небольшим отступом
                    };

                    panelA4.Controls.Add(znpLabel);

                    // Метка с текстом из textBox1
                    Label textBox1Label = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = textFromTextBox1,
                        Location = new Point(znpLabel.Right, lineY + 5), // Справа от "ЗНП:"
                    };

                    panelA4.Controls.Add(textBox1Label);
                    // Метка с дефисом "-"
                    Label dashLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = "-",
                        Location = new Point(textBox1Label.Right, lineY + 5), // Справа от текста из textBox1
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(dashLabel);

                    // Метка с текстом из textBox2
                    Label textBox2Label = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = textFromTextBox2,
                        Location = new Point(dashLabel.Right, lineY + 5), // Справа от дефиса
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(textBox2Label);

                    // Метка с текстом "Дата ЗНП:"
                    Label dateZNPLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = "Дата ЗНП:",
                        Location = new Point(textBox2Label.Right + 5, lineY + 5), // Правее числа из textBox2
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(dateZNPLabel);

                    // Метка с текстом "Изделие:"
                    Label productLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "Изделие:",
                        Location = new Point(x + 5, dateZNPLabel.Bottom + 5), // Ниже блока "Дата ЗНП:"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(productLabel);

                    // Метка с текстом "Запущено:"
                    Label launchedLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "Запущено:",
                        Location = new Point(x + 5, productLabel.Bottom + 30), // Ниже блока "Изделие:"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(launchedLabel);

                    // Прямоугольник напротив блока "Запущено"
                    Rectangle rectangleLocation = new Rectangle(
                        launchedLabel.Right + 169, // Позиция X справа от метки "Запущено"
                        launchedLabel.Top + 10,        // Позиция Y совпадает с верхом метки "Запущено"
                        135,                      // Ширина прямоугольника
                        25                        // Высота прямоугольника
                    );

                    // Рисование прямоугольника
                    panelA4.Paint += (sender, args) =>
                    {
                        using (Pen pen = new Pen(Color.Black)) // Цвет границы прямоугольника
                        {
                            args.Graphics.DrawRectangle(pen, rectangleLocation);
                        }
                    };

                    // Метка с текущей датой и временем
                    Label dateLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm"), // Полная дата и время
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(dateLabel);

                    // Расчёт положения метки внутри прямоугольника
                    dateLabel.Location = new Point(
                        rectangleLocation.X + (rectangleLocation.Width - dateLabel.Width) / 2, // Центр по горизонтали
                        rectangleLocation.Y + (rectangleLocation.Height - dateLabel.Height) / 2  // Центр по вертикали
                    );

                    // Второй прямоугольник под первым
                    Rectangle secondRectangleLocation = new Rectangle(
                        rectangleLocation.X,           //  То же самое положение по оси X
                        rectangleLocation.Bottom + 1,  // Положение по оси Y под первым прямоугольником
                        rectangleLocation.Width,       // Та же самая ширина
                        rectangleLocation.Height       // Та же самая высота
                    );

                    // Рисование второго прямоугольника
                    panelA4.Paint += (sender, args) =>
                    {
                        using (Pen pen = new Pen(Color.Black)) // Цвет границы прямоугольника
                        {
                            args.Graphics.DrawRectangle(pen, secondRectangleLocation);
                        }
                    };
                    // Новый прямоугольник над первым
                    Rectangle upperRectangleLocation = new Rectangle(
                        rectangleLocation.X + 20,              // То же самое положение по оси X
                        rectangleLocation.Y - 26,        // Положение по оси Y над первым прямоугольником
                        115,                             // Ширина прямоугольника
                        25                               // Высота прямоугольника
                    );

                    // Метка с текстом "№ ФИФО:"
                    Label fifoLabel = new Label
                    {
                        AutoSize = false, // Нужно вручную настроить размер
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "№ ФИФО:",
                        Location = new Point(upperRectangleLocation.X + 5, upperRectangleLocation.Y + 5), // Внутри третьего прямоугольника
                        Size = new Size(upperRectangleLocation.Width - 40, upperRectangleLocation.Height - 10) // Размер метки чуть меньше прямоугольника
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(fifoLabel);



                    // Надпись "Склад" над прямоугольником с "ФИФО"
                    Label warehouseLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = "Склад",
                        Location = new Point(upperRectangleLocation.X + 40, upperRectangleLocation.Y - 25) // Над прямоугольником с "ФИФО"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(warehouseLabel);
                    // Метка с текстом "Оконч.:" 
                    Label completionLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = "Оконч.:",
                        Location = new Point(warehouseLabel.Left - 110, warehouseLabel.Top) // Левее метки "Склад"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(completionLabel);

                    // Рисование нового прямоугольника
                    panelA4.Paint += (sender, args) =>
                    {
                        using (Pen pen = new Pen(Color.Black)) // Цвет границы прямоугольника
                        {
                            args.Graphics.DrawRectangle(pen, upperRectangleLocation);
                        }
                    };
                    // Метка с надписью "Кол-во листов:"
                    Label sheetsLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "Кол-во листов:",
                        Location = new Point(secondRectangleLocation.X + 5, secondRectangleLocation.Y + 5) // Внутри второго прямоугольника
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(sheetsLabel);

                    // Метка с текстом "Заверш.:"
                    Label completedLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "Заверш.:",
                        Location = new Point(x + 5, launchedLabel.Bottom + 5), // Ниже блока "Запущено:"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(completedLabel);

                    // Метка с текстом "Партия:"
                    Label batchLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "Партия:",
                        Location = new Point(x + 5, completedLabel.Bottom + 5), // Ниже блока "Заверш.:"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(batchLabel);

                   
                    // Метка с текстом "КУ:"
                    Label kuLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "КУ:",
                        Location = new Point(x + 5, batchLabel.Bottom + 15), // Ниже блока "Партия:"
                    };
                    // Добавление метки на панель
                    panelA4.Controls.Add(kuLabel);

                    // Параметр @ku правее надписи "КУ"
                    Label KuLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _ku.Length > 62
           ? string.Join("\n", Enumerable.Range(0, (_ku.Length / 62) + ((_ku.Length % 62) > 0 ? 1 : 0))
                       .Select(ij => _ku.Substring(ij * 62, Math.Min(62, _ku.Length - ij * 62)))
              )
           : _ku,
                        Location = new Point(kuLabel.Right+1, kuLabel.Top)
                    };
                    panelA4.Controls.Add(KuLabel);


                    // Метка с текстом "TУ:"
                    Label tuLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "ТУ:",
                        Location = new Point(x + 5, KuLabel.Bottom + 3), // Ниже блока "КУ:"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(tuLabel);


                    // Параметр @tu правее надписи "ТУ"
                    Label TuLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _tu,
                        Location = new Point(tuLabel.Right + 1, tuLabel.Top)
                    };
                    panelA4.Controls.Add(TuLabel);

                    // Метка с текстом "Логотип:"
                    Label LogoLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "Логотип:",
                        Location = new Point(x + 5, tuLabel.Bottom + 3), // Ниже блока "Партия:"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(LogoLabel);


                    // Параметр @logo правее надписи "Логотип"
                    Label LogoPLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _logo,
                        Location = new Point(LogoLabel.Right + 1, LogoLabel.Top)
                    };
                    panelA4.Controls.Add(LogoPLabel);


                    // Метка с текстом "Причина ввода ВПО:"
                    Label VPOReasonLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "Прич. ВПО:",
                        Location = new Point(x + 5, LogoLabel.Bottom + 3), // Ниже блока "Логотип:"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(VPOReasonLabel);

                    // Параметр @reasonVPO правее надписи "Причина ВПО"
                    Label ReasonVPOPLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _reasonvpo,
                        Location = new Point(VPOReasonLabel.Right + 1, VPOReasonLabel.Top)
                    };
                    panelA4.Controls.Add(ReasonVPOPLabel);

                    // Метка с текстом "ВПО:"
                    Label VPOLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "ВПО:",
                        Location = new Point(x + 5, VPOReasonLabel.Bottom + 3), // Ниже блока "Партия:"
                    };

                    // Добавление метки на панель
                    panelA4.Controls.Add(VPOLabel);

                    // Параметр VPO правее надписи "ПВПО"
                    Label VPOPLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _vpo.Length > 55 ? _vpo.Substring(0, 55) + "\n" + _vpo.Substring(55) : _vpo,
                        Location = new Point(VPOLabel.Right + 1, VPOLabel.Top)
                    };
                    panelA4.Controls.Add(VPOPLabel);


                    // Создание штрих-кода Code128 из объединенной строки
                    string barcodeData = $"{textFromTextBox1}-{textFromTextBox2}";
                    BarcodeWriter writer = new BarcodeWriter
                    {
                        Format = BarcodeFormat.CODE_128,
                        Options = new EncodingOptions
                        {
                            PureBarcode = true,
                            Height = 25, // Высота штрих-кода в пикселях
                            Width = 175,  // Ширина штрих-кода в пикселях
                            Margin = 0    // Отступ вокруг штрих-кода
                        }
                    };
                    // Генерируем изображение штрих-кода
                    Bitmap barcodeImage = writer.Write(barcodeData);

                    // Создаем PictureBox для отображения штрих-кода
                    PictureBox barcodePictureBox = new PictureBox
                    {
                        Image = barcodeImage,
                        SizeMode = PictureBoxSizeMode.StretchImage, // Масштабируем изображение
                        Location = new Point(x + 5, VPOPLabel.Bottom + 5), // Расположение под меткой "Логотип:"
                        Size = new Size(barcodeImage.Width, barcodeImage.Height)
                    };
                    if (_stat == "Запущено")
                    { // Добавляем PictureBox на панель

                        panelA4.Controls.Add(barcodePictureBox);
                        _status = _stat;
                    }
                    // Прямоугольник правее штрих-кода
                    Rectangle rightRectangleLocation = new Rectangle(
                        rectangleLocation.X + 25,         // Позиция X справа от штрих-кода
                        barcodePictureBox.Top,            // Позиция Y совпадает с верхом штрих-кода
                        110,                              // Ширина прямоугольника
                        25                                // Высота прямоугольника
                    );

                    // Рисование прямоугольника
                    panelA4.Paint += (sender, args) =>
                    {
                        using (Pen pen = new Pen(Color.Black)) // Цвет границы прямоугольника
                        {
                            args.Graphics.DrawRectangle(pen, rightRectangleLocation);
                        }
                    };

                    // Параметр @dat_start правее строки "Дата ЗНП"
                    Label datStartLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _datStart.ToShortDateString(),
                        Location = new Point(dateZNPLabel.Right + 1, dateZNPLabel.Top)
                    };
                    panelA4.Controls.Add(datStartLabel);

                    // Параметр @stat правее параметра @dat_start
                    Label startLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _stat,
                        Location = new Point(datStartLabel.Right + 1, datStartLabel.Top)
                    };
                    panelA4.Controls.Add(startLabel);

                    // Параметр @item правее строки "Изделие"
                    Label itemLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _item,
                        Location = new Point(productLabel.Right + 1, productLabel.Top)
                    };
                    panelA4.Controls.Add(itemLabel);

                    // Параметр @date_end правее строки "Оконч.:"
                    Label dateEndLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _dateEnd.ToShortDateString(),
                        Location = new Point(completionLabel.Right + 1, completionLabel.Top)
                    };
                    panelA4.Controls.Add(dateEndLabel);

                    // Параметр @storage правее строки "Склад"
                    Label storageLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _storage,
                        Location = new Point(warehouseLabel.Right + 1, warehouseLabel.Top)
                    };
                    panelA4.Controls.Add(storageLabel);

                    // Добавим метку с номером fifo
                    Label fifoNLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = $"{currentCardFifo}",
                        Location = new Point(storageLabel.Left-8, storageLabel.Bottom + 18),

                    };
                    panelA4.Controls.Add(fifoNLabel);

                    // Параметр @item_desc под надписью "Изделие"
                    Label itemDescLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _itemDesc,
                        Location = new Point(productLabel.Left, productLabel.Bottom + 10)
                    };
                    panelA4.Controls.Add(itemDescLabel);

                    // Параметр @k_realised правее надписи "Запущено"
                    Label kRealisedLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _kRealised.ToString(),
                        Location = new Point(launchedLabel.Right + 1, launchedLabel.Top)
                    };
                    panelA4.Controls.Add(kRealisedLabel);

                    // Параметр @k_complete правее надписи "Завершено"
                    Label kCompleteLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _kComplete.ToString(),
                        Location = new Point(completedLabel.Right + 1, completedLabel.Top)
                    };
                    panelA4.Controls.Add(kCompleteLabel);

                    // Параметр @lot правее надписи "Партия"
                    Label lotLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = _lot,
                        Location = new Point(batchLabel.Right + 1, batchLabel.Top)
                    };
                    panelA4.Controls.Add(lotLabel);

                    // Параметры @folder и @color в прямоугольнике правее штрихкода
                    Label folderLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _folder,
                        Location = new Point(rightRectangleLocation.X + 5, rightRectangleLocation.Y + 5)
                    };
                    panelA4.Controls.Add(folderLabel);

                    Label colorLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 9f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _color,
                        Location = new Point(folderLabel.Right + 1, folderLabel.Top)
                    };
                    panelA4.Controls.Add(colorLabel);

                    // Метка "КО:" правее параметра @lot
                    Label koLabelText = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text = "КО:",
                        Location = new Point(lotLabel.Right + 1, lotLabel.Top)
                    };
                    panelA4.Controls.Add(koLabelText);


                    // Параметр @ko правее метки "КО:"
                    Label koLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Arial", 8f, FontStyle.Bold),
                        ForeColor = Color.Black,
                        Text=_ko.Length > 8 ? _ko.Substring(0, 8) + "\n" + _ko.Substring(8) : _ko,
                        Location = new Point(koLabelText.Right + 1, koLabelText.Top)
                    };
                    panelA4.Controls.Add(koLabel);

                    // Прямоугольник правее параметра @k_realised
                    Rectangle plataRectangleLocation = new Rectangle(
                        kRealisedLabel.Right + 10, // Позиция X правее метки @k_realised
                        kRealisedLabel.Top - 10,   // Позиция Y совпадает с верхом метки @k_realised
                        110,                       // Ширина прямоугольника
                        55                         // Высота прямоугольника
                    );

                    // Рисование прямоугольника
                    panelA4.Paint += (sender, args) =>
                    {
                        using (Pen pen = new Pen(Color.White)) // Цвет границы прямоугольника
                        {
                            args.Graphics.DrawRectangle(pen, plataRectangleLocation);
                        }
                    };

                    // Метка для параметра @plata внутри прямоугольника
                    Label plataLabel = new Label
                    {
                        AutoSize = false, // Не использовать автоматический размер
                        Font = new Font("Arial", 7f, FontStyle.Regular),
                        ForeColor = Color.Black,
                        Text = _plata,
                        Location = new Point(plataRectangleLocation.X + 5, plataRectangleLocation.Y + 5), // Внутри прямоугольника с отступами
                        Size = new Size(plataRectangleLocation.Width - 10, plataRectangleLocation.Height - 10) // Размер метки чуть меньше прямоугольника
                    };
                    panelA4.Controls.Add(plataLabel);

                    // Добавление DataGridView на форму
                    DataGridView dataGridView = new DataGridView
                    {
                        RowHeadersVisible = false,
                        Location = new Point(x + 5, barcodePictureBox.Bottom + 3), // Расположение под штрихкодом
                        Size = new Size(368, 195), // Размер таблицы
                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells, // Автоматическое подгонка столбцов
                        ReadOnly = true, // Таблица только для чтения
                        Dock = DockStyle.Fill, // Заполнение всей доступной области
                        AllowUserToAddRows = false, // Запрет на добавление строк 
                        AllowUserToDeleteRows = false, // Запрет на удаление строк 
                        AllowUserToResizeRows = false, // Запрет на изменение размера строк 
                        AllowUserToResizeColumns = false, // Запрет на изменение размера столбцов 
                        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize, // Автоматическое подгонка высоты заголовков
                        CellBorderStyle = DataGridViewCellBorderStyle.Single, // Скрытие рамки выделения ячеек
                        SelectionMode = DataGridViewSelectionMode.CellSelect, // Только ячейка выбирается
                        Enabled = false, // Сделать таблицу неактивной
                        ShowCellErrors = false, // Скрывать выделение ошибок ввода
                        ShowEditingIcon = false, // Скрывать иконку редактирования
                        MultiSelect = false, // Запрет на множественный выбор
                        TabIndex = 0, // Индекс табуляции
                        TabStop = true, // Разрешение табуляции
                        ScrollBars = ScrollBars.None, // Наличие полос прокрутки
                        AutoGenerateColumns = false, // Отключение автоматической генерации столбцов
                        AutoSize = true, // Автоматическое изменение размера
                        BackgroundColor = Color.White,
                        BorderStyle = BorderStyle.None,
                        Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom, // Привязка к границам формы
                        DefaultCellStyle =
    {
        Font = new Font("Arial", 7.0f, FontStyle.Regular), // Уменьшенный шрифт
        //WrapMode = DataGridViewTriState.True
    },
                        RowTemplate =
    {
                        Height = 17 // Уменьшенная высота строки

    },
                        ColumnHeadersHeight = 20, // Уменьшенная высота заголовков
                        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
                        //AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    };

                    // Создание и настройка столбцов DataGridView
                    DataGridViewTextBoxColumn column1 = new DataGridViewTextBoxColumn();
                    column1.HeaderText = "Скан."; // Название колонки
                    column1.Name = "Column1"; // Внутреннее имя колонки
                    column1.DataPropertyName = "scan"; // Связь с источником данных
                    dataGridView.Columns.Add(column1);
                    
                    DataGridViewTextBoxColumn column2 = new DataGridViewTextBoxColumn();
                    column2.HeaderText = "Наименование опер."; 
                    column2.Name = "Column2";
                    column2.DataPropertyName = "oper"; 
                    dataGridView.Columns.Add(column2);

                    // Две пустые колонки для Дата и Время
                    DataGridViewTextBoxColumn column3 = new DataGridViewTextBoxColumn();
                    column3.HeaderText = "Дата";
                    column3.Name = "Column3"; 
                    dataGridView.Columns.Add(column3);

                    DataGridViewTextBoxColumn column4 = new DataGridViewTextBoxColumn();
                    column4.HeaderText = "Время"; 
                    column4.Name = "Column4"; 
                    dataGridView.Columns.Add(column4);

                    // Добавление DataGridView на панель
                    panelA4.Controls.Add(dataGridView);

                    // Получение данных из базы данных
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand("[dbo].[kam_job_order_of_oper]", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@job", textFromTextBox1);
                            command.Parameters.AddWithValue("@suffix", textFromTextBox2);
                            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            {
                                DataTable dataTable = new DataTable();
                                adapter.Fill(dataTable);
                                dataGridView.DataSource = dataTable;

                                // Очищаем выделение после загрузки данных
                                dataGridView.ClearSelection();
                                // Или в событии DataBindingComplete
                                dataGridView.DataBindingComplete += (sender, e) =>
                                {
                                    dataGridView.ClearSelection();
                                };
                            }
                        }
                        connection.Close();
                    }
                }
            }
        }



        // Метод для масштабирования панели и всех её элементов
        private void ScalePanel(Control control, float scaleFactor)
        {
            foreach (Control child in control.Controls)
            {
                // Масштабируем размер элемента
                child.Width = (int)(child.Width * scaleFactor);
                child.Height = (int)(child.Height * scaleFactor);

                // Масштабируем положение элемента
                child.Left = (int)(child.Left * scaleFactor);
                child.Top = (int)(child.Top * scaleFactor);

                // Рекурсивно применяем масштабирование ко всем дочерним элементам
                ScalePanel(child, scaleFactor);
            }

            // Масштабируем саму панель
            control.Width = (int)(control.Width * scaleFactor);
            control.Height = (int)(control.Height * scaleFactor);
        }
       
    }
}