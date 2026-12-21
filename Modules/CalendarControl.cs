using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySqlConnector;

namespace StudioCRM.Modules
{
    //Календарь на один день. 
    public class CalendarControl : UserControl
    {
        // readonly запрещает заново присвоить полю значение после создания объекта.
        // У элементов управления при этом можно менять свойства, например выбранную дату.
        private readonly Color burgundy =
            ColorTranslator.FromHtml("#7A1F2B");

        private readonly Color background =
    ColorTranslator.FromHtml("#FFFDFC");

        private readonly DateTimePicker datePicker = new DateTimePicker();
        private readonly ComboBox masterFilter = new ComboBox();
        private readonly ComboBox statusFilter = new ComboBox();
        private readonly Panel grid = new Panel();

        // здесь хранятся результаты запросов
        private DataTable masters = new DataTable();
        private DataTable schedule = new DataTable();
        private DataTable deals = new DataTable();

        // До загрузки списка мастеров игнорируем события фильтров.
        private bool initialized = false;

        // int? допускает число или null. Число ограничивает выборку конкретным мастером.
        // Если передан null, доступны все мастера, которые не находятся в архиве.
        private readonly int? onlyMasterId;

      
        private int startHour = 9;
        private int endHour = 19;

        //значения в пикселях. дизайн сетки
        private const int hourHeight = 70;
        private const int headerHeight = 50;
        private const int timeWidth = 100;

        // При создании календаря MainForm задаёт, чьи записи доступны и можно ли создавать сделки.
        public CalendarControl(
    int? onlyMasterId = null,
    bool readOnly = false)
        {
            // Слева поле класса, справа одноимённый параметр конструктора.
            this.onlyMasterId = onlyMasterId;
            Dock = DockStyle.Fill;
            BackColor = background;
            Padding = new Padding(20);

            // Заголовок слева, кнопка создания сделки справа
            TableLayoutPanel header = new TableLayoutPanel();

            //дизайн кнопок
            header.Dock = DockStyle.Top;
            header.Height = 90;
            header.ColumnCount = 2;
            header.RowCount = 1;

            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            header.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 270));

            Panel titlePanel = new Panel();
            titlePanel.Dock = DockStyle.Fill;

            Label title = new Label();

            title.Text = "Календарь";
            title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            title.ForeColor = burgundy;
            title.Location = new Point(0, 0);
            title.AutoSize = true;

            titlePanel.Controls.Add(title);

            Label subtitle = new Label();

            subtitle.Text = "Расписание записей и занятость мастеров";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = burgundy;
            subtitle.Location = new Point(3, 48);
            subtitle.AutoSize = true;

            titlePanel.Controls.Add(subtitle);

            // Кнопка создания сделки
            Button createButton = new Button();

            createButton.Text = "+ Создать сделку";
            createButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            createButton.BackColor = burgundy;
            createButton.ForeColor = Color.White;
            createButton.FlatStyle = FlatStyle.Flat;
            createButton.FlatAppearance.BorderSize = 0;
            createButton.Size = new Size(260, 52);

            createButton.Anchor =
                AnchorStyles.Right | AnchorStyles.Top;

            createButton.Margin = new Padding(0, 8, 0, 0);

            // В личном календаре и в режиме просмотра скрываем кнопку создания сделки.
            createButton.Visible = !onlyMasterId.HasValue && !readOnly;

            using (var path = RoundedRectangle(
                new Rectangle(0, 0, 260, 52), 26))
            {
                createButton.Region = new Region(path);
            }

            // Открываем форму записи. После сохранения заново загружаем расписание выбранного дня.
            createButton.Click += (sender, e) => RunAction(() =>
            {
                using var form = new DealForm();

                if (form.ShowDialog() == DialogResult.OK)
                    LoadCalendar();
            });

            header.Controls.Add(titlePanel, 0, 0);
            header.Controls.Add(createButton, 1, 0);

            // Фильтры календаря
            TableLayoutPanel filters = new TableLayoutPanel();

            filters.Dock = DockStyle.Top;
            filters.Height = 75;
            filters.ColumnCount = 5;
            filters.RowCount = 1;

            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

            // Существующие элементы для хранения выбранных значений
            datePicker.Visible = false;

            masterFilter.Visible = false;
            masterFilter.DropDownStyle = ComboBoxStyle.DropDownList;

            statusFilter.Visible = false;
            statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;

            statusFilter.Items.AddRange(new object[]
            {
    "Все статусы",
    "Запланирована",
    "Выполнена",
    "Отменена",
    "Клиент не пришёл"
            });

            statusFilter.SelectedIndex = 0;

            Controls.Add(datePicker);
            Controls.Add(masterFilter);
            Controls.Add(statusFilter);

            // Видимые закруглённые поля
            Button dateButton = CreateFilterButton(
                () => datePicker.Value.ToString(
                    "d MMMM yyyy 'г.'",
                    new System.Globalization.CultureInfo("ru-RU")),
                "date");

            Button masterButton = CreateFilterButton(
                () => masterFilter.SelectedIndex <= 0
                    ? "Выберите мастера"
                    : masterFilter.Text,
                "master");

            Button statusButton = CreateFilterButton(
                () => statusFilter.SelectedIndex == 0
                    ? "Статус сделки"
                    : statusFilter.Text,
                "status");

            filters.Controls.Add(dateButton, 0, 0);
            filters.Controls.Add(masterButton, 2, 0);
            filters.Controls.Add(statusButton, 4, 0);

            // Открытие календаря
            
            
                // Создание календаря для выбора даты
                MonthCalendar calendar = new MonthCalendar();

                calendar.MaxSelectionCount = 1;

                // Создание всплывающего окна календаря
                ToolStripDropDown popup = new ToolStripDropDown();

                popup.Padding = new Padding(0);

                popup.Items.Add(new ToolStripControlHost(calendar));

                // Открытие календаря при нажатии на кнопку
                dateButton.Click += (sender, e) =>
                {
                    calendar.SetDate(datePicker.Value);

                    popup.Show(dateButton,
                        new Point(0, dateButton.Height));
                };

                // Обработка выбранной даты
                calendar.DateSelected += (sender, e) =>
                {
                    // Закрытие всплывающего календаря
                    popup.Close();

                    // Установка выбранной даты
                    datePicker.Value = e.Start;

                    // Обновление надписи на кнопке
                    dateButton.Invalidate();
                };

                // Освобождение ресурсов при уничтожении модуля
                Disposed += (sender, e) =>
                {
                    popup.Dispose();
                };

                masterButton.Click += (sender, e) =>
                ShowFilterMenu(masterButton, masterFilter);

            statusButton.Click += (sender, e) =>
                ShowFilterMenu(statusButton, statusFilter);

            // Область календаря
            Panel scrollPanel = new Panel();

            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.AutoScroll = true;
            scrollPanel.BackColor = background;

            grid.Dock = DockStyle.Top;

            grid.BackColor =
                ColorTranslator.FromHtml("#FFFDFC");

            grid.Height =
                headerHeight + (endHour - startHour) * hourHeight;

            // Смена значения запускает ValueChanged, а Invalidate обновляет надпись на кнопке.
            grid.Paint += DrawCalendar;

            grid.Resize += (sender, e) =>
                grid.Invalidate();

            scrollPanel.Controls.Add(grid);

            Controls.Add(scrollPanel);
            Controls.Add(filters);
            Controls.Add(header);

            // Обновление при изменении фильтров
            datePicker.ValueChanged += (sender, e) =>
                RefreshCalendar();

            masterFilter.SelectionChangeCommitted += (sender, e) =>
                RefreshCalendar();

            statusFilter.SelectedIndexChanged += (sender, e) =>
                RefreshCalendar();

            // Загрузка календаря. Сначала заполняем список мастеров, затем разрешаем обновление через фильтры.
            Load += (sender, e) => RunAction(() =>
            {
                LoadMasters();
                initialized = true;
                LoadCalendar();
            });

            // При возврате в календарь показываем изменения, сделанные в других разделах.
            VisibleChanged += (sender, e) =>
            {
                if (Visible)
                    RefreshCalendar();
            };
        }

        // Создаём кнопку фильтра. Вид значка зависит от icon, а подпись получаем через getText.
        private Button CreateFilterButton(
    Func<string> getText, string icon)
        {
            Button button = new Button();

            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0, 5, 0, 20);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = background;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI", 11);

            // Рисуем закруглённую рамку, значок и текст при каждом обновлении кнопки.
            button.Paint += (sender, e) =>
            {
                e.Graphics.Clear(background);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using var path = RoundedRectangle(
                    new Rectangle(1, 1,
                        button.Width - 3, button.Height - 3),
                    button.Height / 2);

                using var brush = new SolidBrush(Color.White);
                using var pen = new Pen(burgundy, 1.5f);

                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);

                int y = button.Height / 2;

                // Иконка календаря
                if (icon == "date")
                {
                    e.Graphics.DrawRectangle(pen, 18, y - 9, 18, 18);
                    e.Graphics.DrawLine(pen, 18, y - 3, 36, y - 3);
                    e.Graphics.DrawLine(pen, 23, y - 12, 23, y - 6);
                    e.Graphics.DrawLine(pen, 31, y - 12, 31, y - 6);
                }

                // Иконка мастера
                if (icon == "master")
                {
                    e.Graphics.DrawEllipse(pen, 23, y - 12, 10, 10);
                    e.Graphics.DrawArc(pen, 17, y, 22, 18, 180, 180);
                }

                // Иконка фильтра
                if (icon == "status")
                {
                    e.Graphics.DrawLine(pen, 18, y - 5, 38, y - 5);
                    e.Graphics.DrawLine(pen, 18, y + 5, 38, y + 5);
                    e.Graphics.DrawEllipse(pen, 22, y - 8, 6, 6);
                    e.Graphics.DrawEllipse(pen, 30, y + 2, 6, 6);
                }

                // Текст поля
                TextRenderer.DrawText(
                    e.Graphics,
                    getText(),
                    button.Font,
                    new Rectangle(48, 0,
                        button.Width - 85, button.Height),
                    burgundy,
                    TextFormatFlags.Left |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis);

                // Стрелочка
                e.Graphics.DrawLines(pen, new Point[]
                {
            new Point(button.Width - 28, y - 4),
            new Point(button.Width - 23, y + 1),
            new Point(button.Width - 18, y - 4)
                });
            };

            return button;
        }

        // Открываем под кнопкой меню с вариантами из соответствующего списка.
        private void ShowFilterMenu(Button button, ComboBox source)
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            menu.Font = new Font("Segoe UI", 11);
            menu.ForeColor = burgundy;
            menu.BackColor = Color.White;

            for (int i = 0; i < source.Items.Count; i++)
            {
                int index = i;

                menu.Items.Add(
                    source.GetItemText(source.Items[i]),
                    null,
                    (sender, e) =>
                    {
                        source.SelectedIndex = index;
                        button.Invalidate();

                        if (source == masterFilter)
                            RefreshCalendar();
                    });
            }

            menu.Closed += (sender, e) => menu.Dispose();

            menu.Show(button, new Point(0, button.Height));
        }

        // Получение данных из MySQL
        private DataTable ReadData(
            string query,
            params MySqlParameter[] parameters)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddRange(parameters);

            using var adapter = new MySqlDataAdapter(command);

            DataTable data = new DataTable();

            adapter.Fill(data);

            return data;
        }

        // Загрузка мастеров вне архива
        private void LoadMasters()
        {
            masters = ReadData(@"SELECT id_master, full_name
                FROM masters
                WHERE is_archived = 0
                AND (@masterId = 0 OR id_master = @masterId)
                ORDER BY full_name",
                new MySqlParameter("@masterId", onlyMasterId ?? 0));

            // Добавляем «Все мастера» только в список фильтра, иначе появится лишний столбец.
            DataTable filterData = masters.Copy();

            DataRow all = filterData.NewRow();

            all["id_master"] = 0;
            all["full_name"] = "Все мастера";

            filterData.Rows.InsertAt(all, 0);

            masterFilter.DisplayMember = "full_name";
            masterFilter.ValueMember = "id_master";
            masterFilter.DataSource = filterData;

            // В личном календаре под индексом 1 находится сам мастер, под индексом 0 - общий пункт.
            if (onlyMasterId.HasValue && masterFilter.Items.Count > 1)
            {
                masterFilter.SelectedIndex = 1;
            }
        }

        // Обновление календаря только после того как настроились фильтры
        private void RefreshCalendar()
        {
            if (initialized)
                RunAction(LoadCalendar);
        }

        // Загрузка графика работы и сделок
        private void LoadCalendar()
        {
            DateTime day = datePicker.Value.Date;

            // Ограничение по учётной записи применяем в SQL. Выбор мастера в меню
            // влияет только на то, какие столбцы покажет DrawCalendar.
            schedule = ReadData(
                @"SELECT id_master, start_time, end_time
                FROM master_schedule
                WHERE work_date = @day
                AND (@masterId = 0 OR id_master = @masterId)",
            new MySqlParameter("@day", day),
            new MySqlParameter("@masterId", onlyMasterId ?? 0));

            string status =
                Convert.ToString(statusFilter.SelectedItem)
                ?? "Все статусы";

            // Из leads берём имя клиента, из services — название услуги.
            // Для подтверждения ищем открытое напоминание со статусом «Подтверждено».
            // В выборку входят записи от начала выбранного дня до полуночи следующего дня, не включая её.
            // Запланированные сделки рисуем последними, чтобы их было видно при совпадении времени.
            deals = ReadData(@"SELECT d.id_deal,
                d.id_master,
                d.appointment_datetime,
                d.duration,
                d.deal_status,
                l.full_name AS client,
                s.service_name,
                CASE WHEN EXISTS (
                SELECT 1 FROM reminders r
                WHERE r.id_deal = d.id_deal
                AND r.is_closed = 0
                AND r.status = 'Подтверждено'
             )
        THEN 'Подтверждено'
        ELSE 'Не подтверждено'
        END AS confirmation
        FROM deals d
    INNER JOIN leads l
        ON l.id_leads = d.id_leads
    INNER JOIN services s
        ON s.id_service = d.id_service
    WHERE d.appointment_datetime >= @day
        AND d.appointment_datetime <
            DATE_ADD(@day, INTERVAL 1 DAY)
        AND (@masterId = 0 OR d.id_master = @masterId)
        AND (@status = 'Все статусы'
            OR d.deal_status = @status)
    ORDER BY
        (d.deal_status = 'Запланирована'),
        d.appointment_datetime",
    new MySqlParameter("@day", day),
    new MySqlParameter("@status", status),
    new MySqlParameter("@masterId", onlyMasterId ?? 0));

            // Определение временных границ
            startHour = 9;
            endHour = 19;

            // Если смена длится с 08:30 до 19:15, на шкале нужны границы 08:00 и 20:00.
            foreach (DataRow row in schedule.Rows)
            {
                TimeSpan start = (TimeSpan)row["start_time"];
                TimeSpan end = (TimeSpan)row["end_time"];

                startHour = Math.Min(
                    startHour,
                    (int)Math.Floor(start.TotalHours));

                endHour = Math.Max(
                    endHour,
                    (int)Math.Ceiling(end.TotalHours));
            }

            // Учитываем и записи, которые выходят за пределы текущего графика мастера.
            foreach (DataRow row in deals.Rows)
            {
                DateTime start =
                    Convert.ToDateTime(row["appointment_datetime"]);

                // В базе хранится длительность в минутах. По ней вычисляем время окончания услуги.
                DateTime end = start.AddMinutes(
                    Convert.ToInt32(row["duration"]));

                startHour = Math.Min(startHour,
                    (int)Math.Floor((start - day).TotalHours));

                endHour = Math.Max(endHour,
                    (int)Math.Ceiling((end - day).TotalHours));
            }

            // Ограничиваем шкалу выбранными сутками.
            startHour = Math.Max(0, startHour);
            endHour = Math.Min(24, endHour);

            grid.Height =
                headerHeight + (endHour - startHour) * hourHeight;

            grid.Invalidate();
        }

        // Определение положения времени на календаре
        private float Y(double minutes)
        {
            return headerHeight +
                (float)((minutes - startHour * 60) * hourHeight / 60);
        }

        // Отображение календаря
        private void DrawCalendar(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int selectedMaster =
                masterFilter.SelectedValue is int id ? id : 0;

            // До загрузки данных список пуст. При выборе «Все мастера» показываем
            // всех, кого вернул запрос с учётом прав сотрудника.
            DataRow[] visibleMasters =
                masters.Columns.Contains("id_master")
                ? masters.Select(selectedMaster == 0
                    ? ""
                    : "id_master = " + selectedMaster)
                : Array.Empty<DataRow>();

            using var headerFont =
                new Font("Segoe UI", 11, FontStyle.Bold);

            using var smallFont =
                new Font("Segoe UI", 9);

            using var clientFont =
                new Font("Segoe UI", 9, FontStyle.Bold);

            using var headerBrush = new SolidBrush(
                ColorTranslator.FromHtml("#E5D4CD"));

            using var unavailableBrush = new SolidBrush(
                ColorTranslator.FromHtml("#EFEAE7"));

            using var availableBrush = new SolidBrush(
                ColorTranslator.FromHtml("#FFFDFC"));

            using var line = new Pen(
                ColorTranslator.FromHtml("#D9CCC6"));

            if (visibleMasters.Length == 0)
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    "Нет мастеров для отображения",
                    headerFont,
                    new Rectangle(0, 0, grid.Width, 50),
                    burgundy,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);

                return;
            }

            // Оставляем слева место для времени, остальную ширину делим между мастерами.
            float columnWidth =
                (float)(grid.ClientSize.Width - timeWidth)
                / visibleMasters.Length;

            if (columnWidth <= 0)
                return;

            // Шапка таблицы
            using var timeHeader = RoundedRectangle(
                new Rectangle(0, 0, timeWidth - 2, headerHeight - 2), 8);

            e.Graphics.FillPath(headerBrush, timeHeader);

            TextRenderer.DrawText(
                e.Graphics,
                "Время",
                headerFont,
                new Rectangle(0, 0, timeWidth, headerHeight),
                burgundy,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter);

            // Столбцы мастеров
            for (int i = 0; i < visibleMasters.Length; i++)
            {
                DataRow master = visibleMasters[i];

                int masterId =
                    Convert.ToInt32(master["id_master"]);

                float x = timeWidth + i * columnWidth;

                using var masterHeader = RoundedRectangle(
                    new Rectangle(
                        (int)x + 1,
                        0,
                        (int)columnWidth - 2,
                        headerHeight - 2),
                    8);

                e.Graphics.FillPath(headerBrush, masterHeader);

                TextRenderer.DrawText(
                    e.Graphics,
                    Convert.ToString(master["full_name"]) ?? "",
                    headerFont,
                    Rectangle.Round(new RectangleF(
                        x, 0, columnWidth, headerHeight)),
                    burgundy,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis);

                // Нерабочее время
                e.Graphics.FillRectangle(
                    unavailableBrush,
                    x,
                    headerHeight,
                    columnWidth,
                    grid.Height - headerHeight);

                // Рабочее время мастера
                foreach (DataRow work in schedule.Rows)
                {
                    if (Convert.ToInt32(work["id_master"]) != masterId)
                        continue;

                    TimeSpan workStart =
                        (TimeSpan)work["start_time"];

                    TimeSpan workEnd =
                        (TimeSpan)work["end_time"];

                    float top = Math.Max(
                        headerHeight,
                        Y(workStart.TotalMinutes));

                    float bottom = Math.Min(
                        grid.Height,
                        Y(workEnd.TotalMinutes));

                    if (bottom > top)
                    {
                        e.Graphics.FillRectangle(
                            availableBrush,
                            x,
                            top,
                            columnWidth,
                            bottom - top);
                    }
                }

                e.Graphics.DrawLine(
                    line, x, headerHeight, x, grid.Height);
            }

            // Часовые строки
            for (int hour = startHour; hour <= endHour; hour++)
            {
                float y = Y(hour * 60);

                e.Graphics.DrawLine(
                    line, 0, y, grid.Width, y);

                if (hour < endHour)
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        $"{hour:00}:00",
                        smallFont,
                        new Rectangle(
                            5, (int)y + 7, timeWidth - 10, 25),
                        burgundy,
                        TextFormatFlags.HorizontalCenter);
                }
            }

            DateTime day = datePicker.Value.Date;

            // Карточки сделок
            foreach (DataRow deal in deals.Rows)
            {
                int masterId =
                    Convert.ToInt32(deal["id_master"]);

                int index = Array.FindIndex(
                    visibleMasters,
                    row => Convert.ToInt32(row["id_master"]) == masterId);

                if (index < 0)
                    continue;

                DateTime start =
                    Convert.ToDateTime(deal["appointment_datetime"]);

                DateTime end = start.AddMinutes(
                    Convert.ToInt32(deal["duration"]));

                float top = Math.Max(
                    headerHeight,
                    Y((start - day).TotalMinutes));

                float bottom = Math.Min(
                    grid.Height,
                    Y((end - day).TotalMinutes));

                RectangleF card = new RectangleF(
                    timeWidth + index * columnWidth + 6,
                    top + 2,
                    columnWidth - 12,
                    bottom - top - 4);

                if (card.Width <= 10 || card.Height <= 6)
                    continue;

                string status =
                    Convert.ToString(deal["deal_status"]) ?? "";

                Color cardColor = status == "Запланирована"
                    ? ColorTranslator.FromHtml("#D5E6CF")
                    : ColorTranslator.FromHtml("#F2DFCC");

                using var cardBrush = new SolidBrush(cardColor);

                using var path = RoundedRectangle(
                    Rectangle.Round(card), 6);

                e.Graphics.FillPath(cardBrush, path);

                // Цветная полоса карточки
                using var stripe = new SolidBrush(
                    status == "Запланирована"
                    ? ColorTranslator.FromHtml("#527B50")
                    : burgundy);

                e.Graphics.FillRectangle(
                    stripe,
                    card.X + 3,
                    card.Y + 4,
                    3,
                    Math.Max(1, card.Height - 8));

                // Информация о сделке
                GraphicsState state = e.Graphics.Save();

                e.Graphics.SetClip(card, CombineMode.Intersect);

                int textX = (int)card.X + 12;
                int textY = (int)card.Y + 5;
                int textWidth = Math.Max(1, (int)card.Width - 20);
                int lineHeight = 22;

                TextFormatFlags flags =
                    TextFormatFlags.Left |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis |
                    TextFormatFlags.PreserveGraphicsClipping;

                // Время записи

                string timeText = $"{start:HH:mm} – {end:HH:mm}";

                // Подтверждение показываем мастеру только у его запланированных записей.
                if (onlyMasterId.HasValue && status == "Запланирована")
                {
                    timeText += " · " + Convert.ToString(deal["confirmation"]);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    timeText,
                    smallFont,
                    new Rectangle(textX, textY, textWidth, lineHeight),
                    burgundy,
                    flags);

                // Имя клиента
                TextRenderer.DrawText(
                    e.Graphics,
                    Convert.ToString(deal["client"]) ?? "",
                    clientFont,
                    new Rectangle(textX, textY + lineHeight,
                        textWidth, lineHeight),
                    burgundy,
                    flags);

                // Услуга
                if (card.Height >= 72)
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        Convert.ToString(deal["service_name"]) ?? "",
                        smallFont,
                        new Rectangle(textX, textY + lineHeight * 2,
                            textWidth, lineHeight),
                        burgundy,
                        flags);
                }

                e.Graphics.Restore(state);
            }
        }

        // Метод закругления углов
        private static GraphicsPath RoundedRectangle(
            Rectangle rect, int radius)
        {
            int diameter = Math.Max(1,
                Math.Min(radius * 2,
                    Math.Min(rect.Width, rect.Height)));

            GraphicsPath path = new GraphicsPath();

            path.AddArc(
                rect.X, rect.Y,
                diameter, diameter, 180, 90);

            path.AddArc(

                rect.Right - diameter, rect.Y,
                diameter, diameter, 270, 90);

            path.AddArc(
                rect.Right - diameter,
                rect.Bottom - diameter,
                diameter, diameter, 0, 90);

            path.AddArc(
                rect.X, rect.Bottom - diameter,
                diameter, diameter, 90, 90);

            path.CloseFigure();

            return path;
        }

        // Обработка ошибок
        private void RunAction(Action action)
        {
            try
            {
                action();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Ошибка работы с базой данных: " + ex.Message);
            }
        }
    }
}
