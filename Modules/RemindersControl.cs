using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySqlConnector;

namespace StudioCRM.Modules
{
    // Модуль управления напоминаниями
    public class RemindersControl : UserControl
    {
        // Таблица для отображения напоминаний
        private readonly DataGridView remindersTable = new DataGridView();

        // Основные цвета интерфейса
        private readonly Color burgundy = ColorTranslator.FromHtml("#7A1F2B");
        private readonly Color background = ColorTranslator.FromHtml("#FFFDFC");

        // Параметр readOnly определяет права пользователя
        // true — только просмотр информации
        // false — просмотр и управление напоминаниями
        public RemindersControl(bool readOnly = false)
        {
            // Настройка рабочей области
            Dock = DockStyle.Fill;
            BackColor = background;
            Padding = new Padding(20, 15, 20, 20);

            // Создание верхней панели раздела
            Panel header = new Panel();

            header.Dock = DockStyle.Top;
            header.Height = 100;
            header.BackColor = background;

            // Заголовок раздела
            Label title = new Label();

            title.Text = "Напоминания";
            title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            title.ForeColor = burgundy;
            title.Location = new Point(0, 0);
            title.AutoSize = true;

            header.Controls.Add(title);

            // Подзаголовок раздела
            Label subtitle = new Label();

            subtitle.Text = "Подтверждение предстоящих записей";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = burgundy;
            subtitle.Location = new Point(3, 48);
            subtitle.AutoSize = true;

            header.Controls.Add(subtitle);

            // Основные настройки таблицы напоминаний
            remindersTable.Dock = DockStyle.Fill;
            remindersTable.BackgroundColor = background;
            remindersTable.BorderStyle = BorderStyle.None;
            remindersTable.RowHeadersVisible = false;

            // Запрет редактирования информации непосредственно в таблице
            remindersTable.ReadOnly = true;

            // Запрет ручного добавления и удаления строк
            remindersTable.AllowUserToAddRows = false;
            remindersTable.AllowUserToDeleteRows = false;

            // Запрет изменения размеров строк и столбцов пользователем
            remindersTable.AllowUserToResizeRows = false;
            remindersTable.AllowUserToResizeColumns = false;

            // Столбцы таблицы создаются вручную
            remindersTable.AutoGenerateColumns = false;

            // Автоматическое распределение ширины столбцов
            remindersTable.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Выделение отдельной ячейки
            remindersTable.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            // Запрет одновременного выделения нескольких ячеек
            remindersTable.MultiSelect = false;

            // Отключение стандартного оформления заголовков
            remindersTable.EnableHeadersVisualStyles = false;

            remindersTable.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            remindersTable.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            // Настройка горизонтальных границ таблицы
            remindersTable.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            remindersTable.GridColor = burgundy;

            // Оформление заголовков столбцов
            remindersTable.ColumnHeadersDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#E5D4CD");

            remindersTable.ColumnHeadersDefaultCellStyle.ForeColor =
                burgundy;

            remindersTable.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            remindersTable.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Сохранение оформления заголовков при выделении
            remindersTable.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                ColorTranslator.FromHtml("#E5D4CD");

            remindersTable.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                burgundy;

            // Высота заголовков и строк таблицы
            remindersTable.ColumnHeadersHeight = 45;
            remindersTable.RowTemplate.Height = 50;

            // Оформление содержимого таблицы
            remindersTable.DefaultCellStyle.Font =
                new Font("Segoe UI", 11);

            remindersTable.DefaultCellStyle.ForeColor = burgundy;
            remindersTable.DefaultCellStyle.BackColor = background;

            // Отключение стандартной синей подсветки
            remindersTable.DefaultCellStyle.SelectionBackColor = background;
            remindersTable.DefaultCellStyle.SelectionForeColor = burgundy;

            // Выравнивание текста по центру ячеек
            remindersTable.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Создание столбцов таблицы напоминаний
            AddColumn("id_reminder", "ID", 6);
            AddColumn("client", "Клиент", 19);
            AddColumn("phone", "Телефон", 16);
            AddColumn("contact_method", "Способ связи", 15);
            AddColumn("appointment", "Дата записи", 19);
            AddColumn("display_status", "Статус", 25);
            AddColumn("actions", "Действия", 9);

            // Скрытие столбца действий для пользователей
            // с правами только на просмотр
            remindersTable.Columns["actions"].Visible = !readOnly;

            // Формат отображения даты и времени посещения
            remindersTable.Columns["appointment"].DefaultCellStyle.Format =
                "dd.MM.yyyy HH:mm";

            // Подключение метода отрисовки цветных плашек
            remindersTable.CellPainting += PaintStatus;

            // Добавление таблицы и заголовка в рабочую область
            Controls.Add(remindersTable);
            Controls.Add(header);

            // Создание контекстного меню
            ContextMenuStrip actionsMenu = new ContextMenuStrip();

            actionsMenu.Font = new Font("Segoe UI", 11);
            actionsMenu.ForeColor = burgundy;
            actionsMenu.BackColor = background;
            actionsMenu.ShowImageMargin = false;

            // Подтверждение клиентом предстоящего посещения
            actionsMenu.Items.Add("Подтвердить запись", null,
                (sender, e) => RunAction(() => SetResult(true)));

            // Фиксация отсутствия ответа от клиента
            actionsMenu.Items.Add("Клиент не ответил", null,
                (sender, e) => RunAction(() => SetResult(false)));

            // Переход к переносу записи
            actionsMenu.Items.Add("Перенести запись", null,
                (sender, e) => RunAction(TransferSelectedDeal));

            // Отмена выбранной записи
            actionsMenu.Items.Add("Отменить запись", null,
                (sender, e) => RunAction(CancelSelectedDeal));

            // Открытие меню при нажатии на многоточие
            remindersTable.CellClick += (sender, e) =>
            {
                // Проверка нажатия на столбец «Действия»
                if (e.RowIndex >= 0 &&
                    e.ColumnIndex == remindersTable.Columns["actions"].Index)
                {
                    // Определение выбранной пользователем записи
                    remindersTable.CurrentCell =
                        remindersTable.Rows[e.RowIndex].Cells["actions"];

                    // Отображение меню рядом с курсором
                    actionsMenu.Show(Cursor.Position);
                }
            };

            // Освобождение ресурсов контекстного меню
            // при уничтожении элемента управления
            Disposed += (sender, e) => actionsMenu.Dispose();

            // Первоначальная загрузка напоминаний
            Load += (sender, e) => RunAction(LoadReminders);

            // Обновление информации при повторном открытии раздела
            VisibleChanged += (sender, e) =>
            {
                // Проверяем видимость раздела и создание его дескриптора
                if (Visible && IsHandleCreated)
                    RunAction(LoadReminders);
            };
        }

        // Общий метод создания столбцов таблицы
        // name — название поля источника данных
        // header — заголовок столбца
        // width — относительная ширина столбца
        private void AddColumn(string name, string header, float width)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn();

            // Название столбца внутри программы
            column.Name = name;

            // Название, отображаемое пользователю
            column.HeaderText = header;

            // Связь столбца с полем результата SQL-запроса
            column.DataPropertyName = name;

            // Установка пропорции ширины столбца
            column.FillWeight = width;

            // Отключение сортировки по заголовкам
            column.SortMode = DataGridViewColumnSortMode.NotSortable;

            remindersTable.Columns.Add(column);
        }

        // Метод загрузки актуальных напоминаний
        private void LoadReminders()
        {
            // Подключение к базе данных
            using var connection = Database.GetConnection();
            connection.Open();

            // Объединение информации из трёх программных модулей
            // reminders — данные напоминания
            // deals — дата, время и статус сделки
            // leads — ФИО, телефон и способ связи с клиентом

            // CASE определяет статус, отображаемый в таблице
            // Если клиент не ответил, выводится «Нет ответа»

            // Отбираются только незакрытые напоминания,
            // время которых уже наступило,
            // а связанные сделки имеют статус «Запланирована»

            string query = @"SELECT r.id_reminder,
                    r.id_deal,
                    l.full_name AS client,
                    l.phone,
                    l.contact_method,
                    d.appointment_datetime AS appointment,
                    CASE
                        WHEN r.status = 'Ожидает подтверждения'
                             AND r.comment = 'Нет ответа'
                        THEN 'Нет ответа'
                        ELSE r.status
                    END AS display_status,
                    '...' AS actions
                FROM reminders r
                INNER JOIN deals d ON d.id_deal = r.id_deal
                INNER JOIN leads l ON l.id_leads = d.id_leads
                WHERE r.is_closed = 0
                    AND r.reminder_datetime <= NOW()
                    AND d.deal_status = 'Запланирована'
                ORDER BY r.reminder_datetime, r.id_reminder";

            // Создание команды для выполнения SQL-запроса
            using var command = new MySqlCommand(query, connection);

            // Создание адаптера для получения данных из MySQL
            using var adapter = new MySqlDataAdapter(command);

            // Создание временной таблицы в памяти программы
            DataTable data = new DataTable();

            // Выполнение запроса и заполнение таблицы
            adapter.Fill(data);

            // Отображение полученных данных в интерфейсе
            remindersTable.DataSource = data;

            // Снятие автоматического выделения ячеек
            remindersTable.ClearSelection();
        }

        // Метод отрисовки цветных плашек статусов
        private void PaintStatus(
            object? sender,
            DataGridViewCellPaintingEventArgs e)
        {
            // Обрабатываем только ячейки столбца «Статус»
            if (e.RowIndex < 0 ||
                e.ColumnIndex != remindersTable.Columns["display_status"].Index)
                return;

            // Получение текущего статуса напоминания
            string status = Convert.ToString(e.Value) ?? "";

            // Проверка наличия значения
            if (string.IsNullOrEmpty(status))
                return;

            // Зелёный цвет — запись подтверждена
            // Бежевый цвет — остальные статусы
            Color badgeColor = status == "Подтверждено"
                ? ColorTranslator.FromHtml("#D5E6CF")
                : ColorTranslator.FromHtml("#F2DFCC");

            // Получение шрифта текущей ячейки
            Font font = e.CellStyle.Font ?? remindersTable.Font;

            // Расчёт ширины плашки с учётом длины текста
            int width = Math.Min(
                e.CellBounds.Width - 10,
                TextRenderer.MeasureText(status, font).Width + 18);

            int height = 28;

            // Проверка достаточности места для отрисовки
            if (width < height || e.CellBounds.Height < height)
                return;

            // Выравнивание плашки по центру ячейки
            int x = e.CellBounds.X +
                (e.CellBounds.Width - width) / 2;

            int y = e.CellBounds.Y +
                (e.CellBounds.Height - height) / 2;

            // Отрисовка фона и границ ячейки
            e.Paint(e.CellBounds,
                DataGridViewPaintParts.Background |
                DataGridViewPaintParts.SelectionBackground |
                DataGridViewPaintParts.Border);

            // Формирование закруглённого контура
            using var path = new GraphicsPath();

            // Левая дуга
            path.AddArc(x, y, height, height, 90, 180);

            // Правая дуга
            path.AddArc(
                x + width - height,
                y,
                height,
                height,
                270,
                180);

            path.CloseFigure();

            // Сохранение текущего режима сглаживания
            SmoothingMode oldMode = e.Graphics.SmoothingMode;

            // Сглаживание краёв плашки
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Закрашивание плашки выбранным цветом
            using var brush = new SolidBrush(badgeColor);

            e.Graphics.FillPath(brush, path);

            // Восстановление первоначального режима сглаживания
            e.Graphics.SmoothingMode = oldMode;

            // Отображение текста статуса внутри плашки
            TextRenderer.DrawText(
                e.Graphics,
                status,
                font,
                new Rectangle(x + 4, y, width - 8, height),
                burgundy,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis);

            // Отключение стандартной отрисовки обработанной ячейки
            e.Handled = true;
        }

        // Метод сохранения результата связи с клиентом
        // true — клиент подтвердил запись
        // false — клиент не ответил
        private void SetResult(bool confirmed)
        {
            // Проверка наличия выбранной записи
            if (remindersTable.CurrentRow?.DataBoundItem
                is not DataRowView row)
                return;

            // Получение идентификатора выбранного напоминания
            int reminderId =
                Convert.ToInt32(row["id_reminder"]);

            // Определение статуса в зависимости от ответа клиента
            string status = confirmed
                ? "Подтверждено"
                : "Ожидает подтверждения";

            // Формирование комментария о результате связи
            string comment = confirmed
                ? "Клиент подтвердил запись"
                : "Нет ответа";

            // Подключение к базе данных
            using var connection = Database.GetConnection();
            connection.Open();

            // Обновление статуса и комментария напоминания
            // Дополнительно проверяется актуальность записи
            // При отсутствии ответа сделка остаётся запланированной
            string query = @"UPDATE reminders r
                INNER JOIN deals d ON d.id_deal = r.id_deal
                SET r.status = @status,
                    r.comment = @comment
                WHERE r.id_reminder = @id
                    AND r.is_closed = 0
                    AND r.reminder_datetime <= NOW()
                    AND d.deal_status = 'Запланирована'";

            using var command = new MySqlCommand(query, connection);

            // Передача параметров в SQL-запрос
            command.Parameters.AddWithValue("@status", status);
            command.Parameters.AddWithValue("@comment", comment);
            command.Parameters.AddWithValue("@id", reminderId);

            // Проверка результата выполнения запроса
            if (command.ExecuteNonQuery() == 0)
            {
                MessageBox.Show(
                    "Напоминание уже обработано или больше не доступно!");
            }

            // Обновление списка напоминаний
            LoadReminders();
        }

        // Метод переноса записи через модуль «Сделки»
        private void TransferSelectedDeal()
        {
            // Получение выбранной строки таблицы
            if (remindersTable.CurrentRow?.DataBoundItem
                is not DataRowView row)
                return;

            // Получение идентификатора сделки,
            // связанной с выбранным напоминанием
            int dealId = Convert.ToInt32(row["id_deal"]);

            // Открытие формы сделки в режиме переноса
            using var form = new DealForm(dealId);

            // Обновление напоминаний после успешного переноса
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadReminders();
            }
        }

        // Обработка выбора действия «Отменить запись»
        private void CancelSelectedDeal()
        {
            // Проверка наличия выбранной строки
            if (remindersTable.CurrentRow?.DataBoundItem
                is not DataRowView row)
                return;

            // Получение идентификатора связанной сделки
            int dealId = Convert.ToInt32(row["id_deal"]);

            // Вызов метода отмены сделки
            if (CancelDeal(dealId))
            {
                // Обновление списка после успешной отмены
                LoadReminders();
            }
        }

        // Метод отмены сделки
        // Возвращает true при успешной отмене
        private bool CancelDeal(int dealId)
        {
            // Определение инициатора отмены записи
            DialogResult answer = MessageBox.Show(
                "Кто отменяет запись?\n\n" +
                "Да — клиент\nНет — студия",
                "Отмена записи",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            // Прекращение операции при нажатии кнопки отмены
            if (answer == DialogResult.Cancel)
                return false;

            // Формирование причины отмены
            string reason = answer == DialogResult.Yes
                ? "По инициативе клиента"
                : "По инициативе студии";

            // Подключение к базе данных
            using var connection = Database.GetConnection();
            connection.Open();

            // Начало транзакции для совместного изменения
            // данных сделки и связанных напоминаний
            using var transaction = connection.BeginTransaction();

            // Изменение статуса сделки и определение статуса оплаты
            // При отмене студией предоплата подлежит возврату
            // При отмене клиентом за 24 часа или более — возврат
            // При более поздней отмене клиентом — удержание

            string query = @"UPDATE deals
                SET deal_status = 'Отменена',
                    cancel_reason = @reason,
                    payment_status = CASE
                        WHEN @reason = 'По инициативе студии'
                        OR appointment_datetime >=
                            DATE_ADD(NOW(), INTERVAL 24 HOUR)
                        THEN 'Ожидает возврата'
                        ELSE 'Ожидает удержания'
                    END
                WHERE id_deal = @id
                    AND deal_status = 'Запланирована'";

            // Выполнение запроса в рамках текущей транзакции
            using var command = new MySqlCommand(
                query, connection, transaction);

            // Передача причины отмены и идентификатора сделки
            command.Parameters.AddWithValue("@reason", reason);
            command.Parameters.AddWithValue("@id", dealId);

            // Проверка успешности изменения сделки
            if (command.ExecuteNonQuery() == 0)
            {
                // Отмена изменений текущей транзакции
                transaction.Rollback();

                MessageBox.Show(
                    "Эту запись невозможно отменить!");

                return false;
            }

            // Закрытие всех напоминаний,
            // связанных с отменённой сделкой
            string reminderQuery = @"UPDATE reminders
                SET is_closed = 1
                WHERE id_deal = @id";

            using var reminderCommand = new MySqlCommand(
                reminderQuery, connection, transaction);

            reminderCommand.Parameters.AddWithValue("@id", dealId);

            // Выполнение запроса закрытия напоминаний
            reminderCommand.ExecuteNonQuery();

            // Сохранение изменений в обеих таблицах
            transaction.Commit();

            MessageBox.Show("Запись успешно отменена!");

            // Возвращение результата успешной операции
            return true;
        }

        // Общий метод обработки ошибок при работе с MySQL
        private void RunAction(Action action)
        {
            try
            {
                // Выполнение переданного действия
                action();
            }
            catch (MySqlException ex)
            {
                // Вывод сообщения при возникновении ошибки БД
                MessageBox.Show(
                    "Ошибка работы с базой данных: " + ex.Message);
            }
        }
    }
}
