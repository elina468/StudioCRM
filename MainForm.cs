using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.IO;
using StudioCRM.Modules;
using MySqlConnector;

namespace StudioCRM
{
    // Главная форма CRM-системы
    public partial class MainForm : Form
    {
        // Данные авторизованного сотрудника
        private string employeeName;
        private string employeeRole;
        private int employeeID;

        // Получение ФИО, роли и идентификатора сотрудника
        // из формы авторизации
        public MainForm(string fullName, string role, int userID)
        {
            // Инициализация компонентов формы
            InitializeComponent();

            // Сохранение полученных данных сотрудника
            employeeName = fullName;
            employeeRole = role;
            employeeID = userID;

            // Основные настройки главного окна
            Text = "STUDIO";
            BackColor = ColorTranslator.FromHtml("#F7F3EF");

            // Открытие окна в развёрнутом состоянии
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;

            // Цветовая палитра бокового меню
            Color burgundy = ColorTranslator.FromHtml("#7A1F2B");
            Color activeColor = ColorTranslator.FromHtml("#994651");
            Color mutedColor = ColorTranslator.FromHtml("#B56A72");
            Color lineColor = ColorTranslator.FromHtml("#E7D6D1");

            // Создание внешней панели для формирования отступов
            Panel sidebarHost = new Panel();

            sidebarHost.Width = 334;
            sidebarHost.Dock = DockStyle.Left;
            sidebarHost.Padding = new Padding(7, 6, 7, 14);

            Controls.Add(sidebarHost);

            // Создание боковой панели навигации
            Panel sidebar = new Panel();

            sidebar.Dock = DockStyle.Fill;
            sidebar.BackColor = burgundy;

            sidebarHost.Controls.Add(sidebar);

            // Масштабирование координат элементов бокового меню
            // относительно первоначальных размеров макета
            int X(int value) => (int)(value * sidebar.Width / 297.0);
            int Y(int value) => (int)(value * sidebar.Height / 987.0);

            // Метод закругления углов элементов интерфейса
            void RoundControl(Control control, int radius)
            {
                // Получение ширины и высоты элемента
                int w = control.Width;
                int h = control.Height;

                // Определение допустимого диаметра закругления
                int d = Math.Min(radius * 2, Math.Min(w, h));

                // Проверка корректности размеров
                if (d <= 0)
                    return;

                // Создание контура элемента
                using GraphicsPath path = new GraphicsPath();

                // Формирование четырёх закруглённых углов
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(w - d, 0, d, d, 270, 90);
                path.AddArc(w - d, h - d, d, d, 0, 90);
                path.AddArc(0, h - d, d, d, 90, 90);

                // Замыкание контура
                path.CloseFigure();

                // Применение полученной формы к элементу
                control.Region = new Region(path);
            }

            // Общий метод создания надписей бокового меню
            // Принимает текст, шрифт, размер, стиль, цвет и выравнивание
            Label CreateLabel(string text, string font,
                float fontSize, FontStyle style, Color color,
                ContentAlignment alignment)
            {
                Label label = new Label();

                label.Text = text;
                label.Font = new Font(font, fontSize, style);
                label.ForeColor = color;
                label.TextAlign = alignment;
                label.AutoSize = false;

                // Добавление надписи на боковую панель
                sidebar.Controls.Add(label);

                // Возвращение созданной надписи
                return label;
            }

            // Метод создания разделительных линий бокового меню
            Panel CreateLine()
            {
                Panel line = new Panel();

                line.BackColor = lineColor;

                sidebar.Controls.Add(line);

                return line;
            }

            // Общий метод создания кнопок навигации
            Button CreateMenuButton(string text)
            {
                Button button = new Button();

                // Настройка внешнего вида кнопки
                button.Text = text;
                button.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                button.ForeColor = Color.White;
                button.BackColor = burgundy;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;

                // Изменение цвета при наведении и нажатии
                button.FlatAppearance.MouseOverBackColor = activeColor;
                button.FlatAppearance.MouseDownBackColor = activeColor;

                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Cursor = Cursors.Hand;
                button.UseVisualStyleBackColor = false;

                // Добавление кнопки на боковую панель
                sidebar.Controls.Add(button);

                return button;
            }

            // Создание логотипа STUDIO
            Label logo = CreateLabel(
                "STUDIO", "Times New Roman", 40,
                FontStyle.Bold, Color.White,
                ContentAlignment.MiddleCenter);

            // Подпись под логотипом
            Label subtitle = CreateLabel(
                "Рабочее пространство", "Segoe UI", 13,
                FontStyle.Regular, Color.White,
                ContentAlignment.MiddleCenter);

            // Названия групп разделов
            Label mainTitle = CreateLabel(
                "ОСНОВНОЕ", "Segoe UI", 11,
                FontStyle.Bold, mutedColor,
                ContentAlignment.MiddleLeft);

            Label organizationTitle = CreateLabel(
                "ОРГАНИЗАЦИЯ", "Segoe UI", 11,
                FontStyle.Bold, mutedColor,
                ContentAlignment.MiddleLeft);

            // Создание разделительных линий
            Panel line1 = CreateLine();
            Panel line2 = CreateLine();
            Panel line3 = CreateLine();

            // Кнопки основных разделов системы
            Button btnLeads = CreateMenuButton("Лиды");
            Button btnDeals = CreateMenuButton("Сделки");
            Button btnCalendar = CreateMenuButton("Календарь");
            Button btnReminders = CreateMenuButton("Напоминания");

            // Кнопки разделов организации
            Button btnServices = CreateMenuButton("Услуги");
            Button btnMasters = CreateMenuButton("Мастера");
            Button btnSchedule = CreateMenuButton("График работы");

            // Кнопка выхода из учётной записи
            Button btnExit = CreateMenuButton("Выйти");

            // Метод загрузки иконок для кнопок меню
            void AddIcon(Button button, string fileName)
            {
                // Формирование пути к файлу в папке Icons
                string path = Path.Combine(
                    AppContext.BaseDirectory, "Icons", fileName);

                // Проверка существования файла иконки
                if (!File.Exists(path))
                    return;

                // Загрузка изображения из файла
                Image icon = Image.FromFile(path);

                // Отрисовка иконки на кнопке
                button.Paint += (sender, e) =>
                {
                    // Определение размера и положения иконки
                    int size = X(24);
                    int x = X(16);
                    int y = (button.Height - size) / 2;

                    e.Graphics.DrawImage(icon, x, y, size, size);
                };

                // Освобождение ресурсов изображения
                // при уничтожении кнопки
                button.Disposed += (sender, e) => icon.Dispose();
            }

            // Подключение соответствующих иконок к кнопкам
            AddIcon(btnLeads, "leads.png");
            AddIcon(btnDeals, "deals.png");
            AddIcon(btnCalendar, "calendar.png");
            AddIcon(btnReminders, "reminders.png");

            AddIcon(btnServices, "services.png");
            AddIcon(btnMasters, "masters.png");
            AddIcon(btnSchedule, "schedule.png");

            AddIcon(btnExit, "exit.png");

            // Метод расположения элементов боковой панели
            void LayoutSidebar()
            {
                // Закругление боковой панели
                RoundControl(sidebar, X(40));

                // Расположение логотипа и подписи
                logo.SetBounds(0, Y(55), sidebar.Width, 75);
                subtitle.SetBounds(0, logo.Bottom, sidebar.Width, 40);

                // Первая разделительная линия
                line1.SetBounds(X(34), Y(192), X(245), 1);

                // Заголовок группы «Основное»
                mainTitle.SetBounds(X(38), Y(224), X(230), Y(30));

                // Общий метод расположения кнопок меню
                void PlaceButton(Button button, int y)
                {
                    // Установка положения и размеров кнопки
                    button.SetBounds(X(22), Y(y), X(245), Y(44));

                    // Отступ текста от иконки
                    button.Padding = new Padding(X(54), 0, 0, 0);

                    // Закругление углов кнопки
                    RoundControl(button, X(22));
                }

                // Расположение кнопок основных разделов
                PlaceButton(btnLeads, 261);
                PlaceButton(btnDeals, 310);
                PlaceButton(btnCalendar, 360);
                PlaceButton(btnReminders, 408);

                // Вторая разделительная линия
                line2.SetBounds(X(28), Y(492), X(244), 1);

                // Заголовок группы «Организация»
                organizationTitle.SetBounds(
                    X(38), Y(513), X(230), Y(30));

                // Расположение кнопок организации
                PlaceButton(btnServices, 550);
                PlaceButton(btnMasters, 598);
                PlaceButton(btnSchedule, 646);

                // Третья разделительная линия
                line3.SetBounds(X(21), Y(729), X(245), 1);

                // Расположение кнопки выхода
                PlaceButton(btnExit, 912);
            }

            // Перерасчёт расположения элементов
            // при изменении размеров боковой панели
            sidebar.Resize += (sender, e) => LayoutSidebar();

            // Первоначальное расположение элементов меню
            LayoutSidebar();

            // Цветовая палитра рабочего пространства
            Color workspaceBackground =
                ColorTranslator.FromHtml("#F7F3EF");

            Color workspaceWhite =
                ColorTranslator.FromHtml("#FFFDFC");

            // Создание основной рабочей области системы
            Panel workspace = new Panel();

            workspace.Dock = DockStyle.Fill;
            workspace.BackColor = workspaceBackground;

            Controls.Add(workspace);

            // Перемещение рабочей области на передний план
            workspace.BringToFront();

            // Масштабирование элементов рабочего пространства
            // относительно размеров исходного макета
            int WX(int value) => (int)(value * workspace.Width / 1255.0);
            int WY(int value) => (int)(value * workspace.Height / 980.0);

            // Создание верхней информационной панели
            Panel header = new Panel();

            header.BackColor = workspaceWhite;

            workspace.Controls.Add(header);

            // Заголовок рабочего пространства
            Label workspaceTitle = new Label();

            workspaceTitle.Text = "Рабочее пространство";
            workspaceTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            workspaceTitle.ForeColor = burgundy;
            workspaceTitle.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(workspaceTitle);

            // Получение текущей даты при открытии главного окна
            Label dateLabel = new Label();

            // Отображение даты на русском языке
            dateLabel.Text = DateTime.Now.ToString(
                "d MMMM yyyy 'год'",
                new System.Globalization.CultureInfo("ru-RU"));

            dateLabel.Font = new Font("Segoe UI", 10);
            dateLabel.ForeColor = burgundy;
            dateLabel.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(dateLabel);

            // Создание области для иконки профиля
            PictureBox profileIcon = new PictureBox();

            // Формирование пути к изображению профиля
            string profilePath = Path.Combine(
                AppContext.BaseDirectory, "Icons", "profile.png");

            // Загрузка иконки при наличии файла
            if (File.Exists(profilePath))
            {
                profileIcon.Image = Image.FromFile(profilePath);
            }

            // Масштабирование изображения с сохранением пропорций
            profileIcon.SizeMode = PictureBoxSizeMode.Zoom;
            profileIcon.Cursor = Cursors.Hand;

            header.Controls.Add(profileIcon);

            // Отображение ФИО авторизованного сотрудника
            Label profileLabel = new Label();

            profileLabel.Text = employeeName;
            profileLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            profileLabel.ForeColor = burgundy;
            profileLabel.TextAlign = ContentAlignment.MiddleCenter;
            profileLabel.Cursor = Cursors.Hand;

            header.Controls.Add(profileLabel);

            // Создание внешней рамки рабочей области
            Panel contentFrame = new Panel();

            contentFrame.BackColor = workspaceBackground;

            workspace.Controls.Add(contentFrame);

            // Отрисовка закруглённой рамки рабочего пространства
            contentFrame.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Получение размеров рабочей области
                int w = contentFrame.Width - 2;
                int h = contentFrame.Height - 2;

                // Определение диаметра закругления
                int d = Math.Min(80, Math.Min(w, h));

                if (d <= 0)
                    return;

                using GraphicsPath path = new GraphicsPath();

                // Создание четырёх закруглённых углов
                path.AddArc(1, 1, d, d, 180, 90);
                path.AddArc(w - d + 1, 1, d, d, 270, 90);
                path.AddArc(w - d + 1, h - d + 1, d, d, 0, 90);
                path.AddArc(1, h - d + 1, d, d, 90, 90);

                path.CloseFigure();

                // Создание кисти для фона и пера для границы
                using SolidBrush brush = new SolidBrush(workspaceWhite);
                using Pen pen = new Pen(burgundy, 1);

                // Заливка рабочей области и отрисовка границы
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            };

            // Внутренняя панель для размещения программных модулей
            Panel contentPanel = new Panel();

            contentPanel.BackColor = workspaceWhite;
            contentPanel.Dock = DockStyle.Fill;

            // Создание внутренних отступов между рамкой и модулями
            contentFrame.Padding = new Padding(25);

            contentFrame.Controls.Add(contentPanel);

            // Метод расположения элементов рабочего пространства
            void LayoutWorkspace()
            {
                // Расположение верхней информационной панели
                header.SetBounds(
                    0, WY(67),
                    workspace.Width, WY(92));

                // Расположение заголовка
                workspaceTitle.SetBounds(
                    WX(65), WY(10),
                    WX(850), WY(45));

                // Расположение текущей даты
                dateLabel.SetBounds(
                    WX(65), WY(57),
                    WX(400), WY(25));

                // Определение размера иконки профиля
                int iconSize = Math.Min(WX(52), WY(52));

                // Расположение иконки профиля
                profileIcon.SetBounds(
                    WX(1110) - iconSize / 2,
                    WY(7),
                    iconSize, iconSize);

                // Расположение ФИО сотрудника
                profileLabel.SetBounds(
                    WX(990), WY(60),
                    WX(240), WY(25));

                // Расположение основной области для модулей
                contentFrame.SetBounds(
                    WX(40), WY(194),
                    WX(1183), WY(713));

                // Обновление отрисовки рамки
                contentFrame.Invalidate();
            }

            // Перерасчёт расположения элементов
            // при изменении размеров рабочего пространства
            workspace.Resize += (sender, e) => LayoutWorkspace();

            // Первоначальное расположение элементов
            LayoutWorkspace();

            // Массив кнопок навигации между разделами
            Button[] menuButtons =
            {
                btnLeads,
                btnDeals,
                btnCalendar,
                btnReminders,
                btnServices,
                btnMasters,
                btnSchedule
            };

            // Метод выделения активного раздела
            void SelectMenuButton(Button selectedButton)
            {
                // Возвращение исходного цвета всем кнопкам
                foreach (Button button in menuButtons)
                {
                    button.BackColor = burgundy;
                }

                // Изменение цвета выбранной кнопки
                selectedButton.BackColor = activeColor;
            }

            // Подключение обработчика выделения
            // ко всем кнопкам навигации
            foreach (Button button in menuButtons)
            {
                button.Click += (sender, e) =>
                {
                    SelectMenuButton(button);
                };
            }

            // Выход из учётной записи
            // После закрытия главного окна отображается форма авторизации
            btnExit.Click += (sender, e) =>
            {
                Close();
            };

            // Подготовка названия роли к сравнению
            // Trim удаляет пробелы по краям строки
            // ToLowerInvariant переводит символы в нижний регистр
            string currentRole = employeeRole.Trim().ToLowerInvariant();

            // Проверка роли администратора
            bool isAdmin = currentRole == "администратор" ||
                           currentRole == "admin" ||
                           currentRole == "administrator";

            // Проверка роли мастера
            bool isMaster = currentRole == "мастер" ||
                            currentRole == "master";

            // Проверка роли руководителя
            bool isManager = currentRole == "руководитель" ||
                             currentRole == "manager";

            // Переменная для хранения идентификатора мастера
            // Первоначально значение отсутствует
            int? masterId = null;

            // Получение идентификатора мастера
            // выполняется только для сотрудников с ролью «Мастер»
            if (isMaster)
            {
                // Подключение к базе данных
                using var connection = Database.GetConnection();
                connection.Open();

                // Поиск идентификатора мастера
                // по идентификатору авторизованного пользователя
                string query = @"SELECT id_master
                                 FROM users
                                 WHERE id_user = @id";

                // Создание команды для выполнения запроса
                using var command = new MySqlCommand(query, connection);

                // Передача идентификатора сотрудника в SQL-запрос
                command.Parameters.AddWithValue("@id", employeeID);

                // Получение одного значения из базы данных
                object? result = command.ExecuteScalar();

                // Проверка наличия результата
                // и отсутствия значения NULL в базе данных
                if (result != null && result != DBNull.Value)
                {
                    // Преобразование полученного значения в целое число
                    int foundId = Convert.ToInt32(result);

                    // Сохранение корректного идентификатора мастера
                    if (foundId > 0)
                        masterId = foundId;
                }

                // Обработка отсутствия связи между сотрудником и мастером
                if (!masterId.HasValue)
                {
                    MessageBox.Show(
                        "Учётная запись не привязана к мастеру!");
                }
            }

            // Определение прав доступа к календарю
            // Администратор и руководитель имеют доступ к общему календарю
            // Мастер имеет доступ только при наличии своего идентификатора
            bool canCalendar = isAdmin || isManager ||
                               (isMaster && masterId.HasValue);

            // Доступ к разделам организации имеют
            // администратор и руководитель
            bool canOrganization = isAdmin || isManager;

            // Создание массива доступных пользователю разделов
            // Если доступ отсутствует, вместо раздела сохраняется null
            Control?[] pages =
            {
                // Модуль «Лиды» доступен только администратору
                isAdmin
                    ? new LeadsControl() : null,

                // Модуль «Сделки» доступен администратору и руководителю
                // Руководителю передаётся режим только для просмотра
                (isAdmin || isManager)
                    ? new DealsControl(isManager) : null,

                // Календарь с учётом роли и идентификатора мастера
                canCalendar
                    ? new CalendarControl(masterId, isManager) : null,

                // Модуль «Напоминания»
                // Руководителю доступен только просмотр
                (isAdmin || isManager)
                    ? new RemindersControl(isManager) : null,

                // Раздел «Услуги»
                canOrganization
                    ? new OrganizationControl("Услуги") : null,

                // Раздел «Мастера»
                canOrganization
                    ? new OrganizationControl("Мастера") : null,

                // Раздел «График работы»
                canOrganization
                    ? new OrganizationControl("График работы") : null
            };

            // Массив кнопок, соответствующих разделам системы
            // Порядок кнопок совпадает с порядком элементов массива pages
            Button[] pageButtons =
            {
                btnLeads,
                btnDeals,
                btnCalendar,
                btnReminders,
                btnServices,
                btnMasters,
                btnSchedule
            };

            // Настройка доступности разделов
            // с учётом роли авторизованного сотрудника
            for (int i = 0; i < pages.Length; i++)
            {
                // Получение текущего раздела из массива
                Control? page = pages[i];

                // Скрытие кнопок недоступных разделов
                pageButtons[i].Visible = page != null;

                // Добавление раздела в рабочую область,
                // если пользователь имеет к нему доступ
                if (page != null)
                {
                    // Заполнение всей доступной рабочей области
                    page.Dock = DockStyle.Fill;

                    // Первоначальное скрытие раздела
                    page.Visible = false;

                    // Добавление раздела на внутреннюю панель
                    contentPanel.Controls.Add(page);
                }
            }

            // Переключение между доступными разделами системы
            foreach (Button button in menuButtons)
            {
                // Подключение обработчика нажатия к каждой кнопке
                button.Click += (sender, e) =>
                {
                    // Перебор всех разделов системы
                    for (int i = 0; i < pages.Length; i++)
                    {
                        // Проверка доступности раздела
                        if (pages[i] != null)
                        {
                            // Отображение выбранного раздела
                            // и скрытие остальных разделов
                            pages[i].Visible = button == pageButtons[i];
                        }
                    }
                };
            }
        }
    }
}