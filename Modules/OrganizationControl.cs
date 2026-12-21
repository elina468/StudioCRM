using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using MySqlConnector;

namespace StudioCRM.Modules
{
    // Общий класс для разделов «Услуги», «Мастера» и «График работы»
    public class OrganizationControl : UserControl
    {
        // Таблица для отображения информации из базы данных
        private readonly DataGridView table = new DataGridView();

        // Основные цвета интерфейса
        private readonly Color burgundy =
            ColorTranslator.FromHtml("#7A1F2B");

        private readonly Color background =
            ColorTranslator.FromHtml("#FFFDFC");

        // Переменная для хранения SQL-запроса выбранного раздела
        private readonly string query;

        // В конструктор передаётся название открываемого раздела
        public OrganizationControl(string section)
        {
            // Настройка рабочей области
            Dock = DockStyle.Fill;
            BackColor = background;
            Padding = new Padding(20, 15, 20, 20);

            // Основные настройки таблицы
            table.Dock = DockStyle.Fill;
            table.BackgroundColor = background;
            table.BorderStyle = BorderStyle.None;

            // Столбцы создаются вручную для каждого раздела
            table.AutoGenerateColumns = false;

            // Скрытие заголовков строк
            table.RowHeadersVisible = false;

            // Разрешён только просмотр информации
            table.ReadOnly = true;
            table.AllowUserToAddRows = false;
            table.AllowUserToDeleteRows = false;

            // Запрет изменения размеров строк и столбцов пользователем
            table.AllowUserToResizeRows = false;
            table.AllowUserToResizeColumns = false;

            // Запрет выделения нескольких записей одновременно
            table.MultiSelect = false;

            // Автоматическое распределение ширины столбцов
            table.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Отключение стандартного оформления заголовков
            table.EnableHeadersVisualStyles = false;

            table.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            table.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Настройка высоты заголовков и строк
            table.ColumnHeadersHeight = 45;
            table.RowTemplate.Height = 50;
            table.RowTemplate.MinimumHeight = 50;

            // Цвет фона заголовков таблицы
            table.ColumnHeadersDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#E5D4CD");

            table.ColumnHeadersDefaultCellStyle.ForeColor =
                burgundy;

            // Сохранение оформления заголовков при выделении
            table.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                ColorTranslator.FromHtml("#E5D4CD");

            table.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                burgundy;

            // Настройка шрифта заголовков
            table.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            // Выравнивание заголовков по центру
            table.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Оформление содержимого таблицы
            table.DefaultCellStyle.Font =
                new Font("Segoe UI", 11);

            table.DefaultCellStyle.BackColor = background;
            table.DefaultCellStyle.ForeColor = burgundy;

            // Отключение стандартной синей подсветки при выделении
            table.DefaultCellStyle.SelectionBackColor = background;
            table.DefaultCellStyle.SelectionForeColor = burgundy;

            // Выравнивание содержимого ячеек по центру
            table.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Использование российского формата чисел и дат
            table.DefaultCellStyle.FormatProvider =
                new CultureInfo("ru-RU");

            // Настройка границ таблицы
            table.GridColor = burgundy;

            table.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            // Переменная для хранения подзаголовка раздела
            string subtitle;

            // Выбор SQL-запроса и столбцов таблицы
            // в зависимости от переданного названия раздела
            switch (section)
            {
                // Раздел «Услуги»
                case "Услуги":

                    subtitle = "Стоимость и длительность процедур";

                    // Получение списка услуг, стоимости и длительности
                    // CASE определяет статус услуги по признаку is_archived
                    // 0 — активная услуга, 1 — архивная
                    // ORDER BY сортирует записи по идентификатору
                    query = @"SELECT id_service,
                        service_name,
                        price,
                        duration,
                        CASE WHEN is_archived = 0
                        THEN 'Активна'
                        ELSE 'В архиве'
                        END AS status
                        FROM services
                        ORDER BY id_service";

                    // Создание столбцов таблицы услуг
                    AddColumn("id_service", "ID", 7);
                    AddColumn("service_name", "Название услуги", 38);
                    AddColumn("price", "Стоимость", 18);
                    AddColumn("duration", "Длительность", 20);
                    AddColumn("status", "Статус", 17);

                    // Отображение стоимости услуги в рублях
                    table.Columns["price"].DefaultCellStyle.Format =
                        "#,0.## '₽'";

                    // Отображение длительности услуги в минутах
                    table.Columns["duration"].DefaultCellStyle.Format =
                        "0 'мин'";

                    break;

                // Раздел «Мастера»
                case "Мастера":

                    subtitle =
                        "Специалисты студии и оказываемые услуги";

                    // Получение информации о мастерах и их услугах
                    // LEFT JOIN позволяет вывести всех мастеров,
                    // даже если за ними не закреплены услуги

                    // Таблица master_services связывает мастеров и услуги
                    // GROUP_CONCAT объединяет названия услуг в одну строку
                    // COALESCE выводит прочерк при отсутствии активных услуг
                    // GROUP BY объединяет записи по каждому мастеру

                    query = @"SELECT m.id_master,
                        m.full_name,
                        COALESCE(
                            GROUP_CONCAT(s.service_name
                                ORDER BY s.service_name
                                SEPARATOR ', '),
                            '—') AS services,
                        CASE WHEN m.is_archived = 0
                        THEN 'Активен'
                        ELSE 'В архиве'
                        END AS status
                        FROM masters m
                        LEFT JOIN master_services ms
                            ON ms.id_master = m.id_master
                        LEFT JOIN services s
                            ON s.id_service = ms.id_service
                            AND s.is_archived = 0
                        GROUP BY m.id_master,
                            m.full_name, m.is_archived
                        ORDER BY m.id_master";

                    // Создание столбцов таблицы мастеров
                    AddColumn("id_master", "ID", 7);
                    AddColumn("full_name", "ФИО мастера", 28);
                    AddColumn("services", "Услуги", 48);
                    AddColumn("status", "Статус", 17);

                    // Перенос названий услуг на следующую строку,
                    // если они не помещаются в ячейке
                    table.Columns["services"].DefaultCellStyle.WrapMode =
                        DataGridViewTriState.True;

                    // Автоматическое изменение высоты строк
                    // в зависимости от количества текста
                    table.AutoSizeRowsMode =
                        DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

                    break;

                // Раздел «График работы»
                case "График работы":

                    subtitle = "Расписание рабочих смен мастеров";

                    // Получение графика работы мастеров
                    // INNER JOIN связывает рабочую смену с конкретным мастером
                    // TIME_FORMAT отображает время в формате часы и минуты
                    // Сортировка выполняется по дате, ФИО и началу смены
                    query = @"SELECT ms.id_schedule,
                        m.full_name AS master,
                        ms.work_date,
                        TIME_FORMAT(ms.start_time, '%H:%i')
                            AS start_time,
                        TIME_FORMAT(ms.end_time, '%H:%i')
                            AS end_time
                        FROM master_schedule ms
                        INNER JOIN masters m
                            ON m.id_master = ms.id_master
                        ORDER BY ms.work_date,
                            m.full_name, ms.start_time";

                    // Создание столбцов таблицы графика работы
                    AddColumn("id_schedule", "ID", 7);
                    AddColumn("master", "Мастер", 30);
                    AddColumn("work_date", "Дата", 21);
                    AddColumn("start_time", "Начало работы", 21);
                    AddColumn("end_time", "Конец работы", 21);

                    // Настройка формата отображения даты
                    table.Columns["work_date"].DefaultCellStyle.Format =
                        "dd.MM.yyyy";

                    break;

                // Обработка неизвестного названия раздела
                default:
                    throw new ArgumentException("Неизвестный раздел");
            }

            // Создание верхней панели страницы
            Panel header = new Panel();

            header.Dock = DockStyle.Top;
            header.Height = 100;
            header.BackColor = background;

            // Создание заголовка выбранного раздела
            Label title = new Label();

            title.Text = section;
            title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            title.ForeColor = burgundy;
            title.Location = new Point(0, 0);
            title.AutoSize = true;

            header.Controls.Add(title);

            // Отображение подзаголовка выбранного раздела
            Label description = new Label();

            description.Text = subtitle;
            description.Font = new Font("Segoe UI", 12);
            description.ForeColor = burgundy;
            description.Location = new Point(3, 48);
            description.AutoSize = true;

            header.Controls.Add(description);

            // Подключение метода отрисовки цветных плашек статусов
            table.CellPainting += PaintStatus;

            // Добавление таблицы и верхней панели в рабочую область
            Controls.Add(table);
            Controls.Add(header);

            // Первоначальная загрузка данных
            Load += (sender, e) => LoadData();

            // Повторная загрузка актуальных данных
            // при переходе пользователя в раздел
            VisibleChanged += (sender, e) =>
            {
                if (Visible && IsHandleCreated)
                    LoadData();
            };
        }

        // Общий метод создания столбцов таблицы
        // name — название поля в результате SQL-запроса
        // header — заголовок, который видит пользователь
        // width — относительная ширина столбца
        private void AddColumn(
            string name, string header, float width)
        {
            // Создание текстового столбца
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn();

            // Название столбца внутри программы
            column.Name = name;

            // Отображаемое название столбца
            column.HeaderText = header;

            // Связь столбца с соответствующим полем источника данных
            column.DataPropertyName = name;

            // Установка пропорции ширины столбца
            column.FillWeight = width;

            // Отключение сортировки при нажатии на заголовок
            column.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            // Добавление созданного столбца в таблицу
            table.Columns.Add(column);
        }

        // Общий метод загрузки данных для всех трёх разделов
        private void LoadData()
        {
            try
            {
                // Подключение к базе данных
                using var connection = Database.GetConnection();
                connection.Open();

                // Создание команды с запросом выбранного раздела
                using var command =
                    new MySqlCommand(query, connection);

                // Создание адаптера для получения данных из MySQL
                using var adapter =
                    new MySqlDataAdapter(command);

                // Создание временной таблицы в памяти программы
                DataTable data = new DataTable();

                // Выполнение SQL-запроса и заполнение таблицы
                adapter.Fill(data);

                // Передача полученных данных в таблицу интерфейса
                table.DataSource = data;

                // Снятие автоматического выделения ячеек
                table.ClearSelection();
            }

            // Обработка ошибок при работе с базой данных
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки данных: " + ex.Message);
            }
        }

        // Метод отрисовки цветных плашек статусов
        private void PaintStatus(
            object? sender,
            DataGridViewCellPaintingEventArgs e)
        {
            // Пропускаем заголовки таблицы и ячейки других столбцов
            // В разделе «График работы» столбец статуса отсутствует
            if (e.RowIndex < 0 ||
                !table.Columns.Contains("status") ||
                e.ColumnIndex != table.Columns["status"].Index)
                return;

            // Получение значения статуса из текущей ячейки
            string status = Convert.ToString(e.Value) ?? "";

            // Проверка наличия значения
            if (string.IsNullOrEmpty(status))
                return;

            // Выбор цвета в зависимости от статуса
            // Бежевый — архивная запись
            // Зелёный — активная запись
            Color badgeColor = status == "В архиве"
                ? ColorTranslator.FromHtml("#F2DFCC")
                : ColorTranslator.FromHtml("#D5E6CF");

            // Определение размеров плашки
            int height = 28;
            int width = Math.Min(130, e.CellBounds.Width - 10);

            // Проверка достаточности места для отрисовки
            if (width < height ||
                e.CellBounds.Height < height)
                return;

            // Расположение плашки по центру ячейки
            int x = e.CellBounds.X +
                (e.CellBounds.Width - width) / 2;

            int y = e.CellBounds.Y +
                (e.CellBounds.Height - height) / 2;

            // Отрисовка фона и границ ячейки
            e.Paint(e.CellBounds,
                DataGridViewPaintParts.Background |
                DataGridViewPaintParts.SelectionBackground |
                DataGridViewPaintParts.Border);

            // Создание закруглённого контура плашки
            using var path = new GraphicsPath();

            // Левая дуга
            path.AddArc(
                x, y, height, height, 90, 180);

            // Правая дуга
            path.AddArc(
                x + width - height,
                y,
                height,
                height,
                270,
                180);

            // Замыкание контура
            path.CloseFigure();

            // Сглаживание краёв изображения
            e.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            // Создание кисти выбранного цвета
            using var brush = new SolidBrush(badgeColor);

            // Закрашивание плашки
            e.Graphics.FillPath(brush, path);

            // Отображение названия статуса по центру плашки
            TextRenderer.DrawText(
                e.Graphics,
                status,
                e.CellStyle.Font ?? table.Font,
                new Rectangle(x + 2, y, width - 4, height),
                Color.Black,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis);

            // Отключение стандартной отрисовки обработанной ячейки
            e.Handled = true;
        }
    }
}