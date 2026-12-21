using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySqlConnector;

namespace StudioCRM.Modules
{
    // Раздел «Сделки» внутри главного окна. Здесь сотрудник выбирает запись и действие с ней.
    public class DealsControl : UserControl
    {
        // В режиме readOnly доступны поиск, фильтры и просмотр карточки.
        public DealsControl(bool readOnly = false)
        {
            Color burgundy = ColorTranslator.FromHtml("#7A1F2B");
            Color background = ColorTranslator.FromHtml("#FFFDFC");

            BackColor = background;

            // Заголовок раздела
            Label title = new Label();
            title.Text = "Сделки";
            title.Font = new Font("Segoe UI", 30, FontStyle.Bold);
            title.ForeColor = burgundy;
            title.Location = new Point(20, 10);
            title.AutoSize = true;
            Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Управление записями клиентов";
            subtitle.Font = new Font("Segoe UI", 11);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(24, 75);
            subtitle.AutoSize = true;
            Controls.Add(subtitle);

            // Закругляем края элемента по его высоте.
            void RoundElement(Control control)
            {
                GraphicsPath path = new GraphicsPath();

                int h = control.Height;
                int w = control.Width;

                path.AddArc(0, 0, h, h, 90, 180);
                path.AddArc(w - h, 0, h, h, 270, 180);
                path.CloseFigure();

                control.Region = new Region(path);
                path.Dispose();
            }

            Button btnCreateDeal = new Button();
            btnCreateDeal.Text = "Создать сделку";
            // В режиме просмотра скрываем кнопку создания сделки.
            btnCreateDeal.Visible = !readOnly;
            btnCreateDeal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnCreateDeal.BackColor = burgundy;
            btnCreateDeal.ForeColor = Color.White;
            btnCreateDeal.FlatStyle = FlatStyle.Flat;
            btnCreateDeal.FlatAppearance.BorderSize = 0;
            btnCreateDeal.Size = new Size(220, 60);
            btnCreateDeal.Cursor = Cursors.Hand;

            RoundElement(btnCreateDeal);
            Controls.Add(btnCreateDeal);

            // Общая рамка для поиска и двух фильтров.
            Panel CreateField()
            {
                Panel panel = new Panel();
                panel.Height = 50;
                panel.BackColor = background;

                panel.Paint += (sender, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    using var path = new GraphicsPath();

                    path.AddArc(1, 1, 47, 47, 90, 180);
                    path.AddArc(panel.Width - 48, 1,
                        47, 47, 270, 180);

                    path.CloseFigure();

                    e.Graphics.FillPath(Brushes.White, path);

                    using var pen = new Pen(burgundy);
                    e.Graphics.DrawPath(pen, path);
                };

                // При изменении ширины поля перерисовываем рамку.
                panel.Resize += (sender, e) => panel.Invalidate();

                Controls.Add(panel);

                return panel;
            }

            // Поиск по имени или телефону клиента
            Panel searchPanel = CreateField();

            TextBox searchBox = new TextBox();
            searchBox.PlaceholderText = "Поиск клиента";
            searchBox.Font = new Font("Segoe UI", 12);
            searchBox.BorderStyle = BorderStyle.None;
            searchBox.BackColor = Color.White;
            searchBox.Location = new Point(55, 10);

            searchPanel.Controls.Add(searchBox);

            // Значок лупы рисуем внутри поля поиска.
            searchPanel.Paint += (sender, e) =>
            {
                using var pen = new Pen(Color.Gray, 2);

                e.Graphics.DrawEllipse(pen, 18, 14, 17, 17);
                e.Graphics.DrawLine(pen, 32, 28, 39, 35);
            };

            // Фильтр по мастеру. Список имён заполняется в LoadMasters.
            Panel masterPanel = CreateField();

            ComboBox masterFilter = new ComboBox();
            masterFilter.Font = new Font("Segoe UI", 12);
            masterFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            masterFilter.FlatStyle = FlatStyle.Flat;
            masterFilter.BackColor = Color.White;
            masterFilter.Location = new Point(15, 6);

            masterFilter.Items.Add("Все мастера");
            masterFilter.SelectedIndex = 0;

            masterPanel.Controls.Add(masterFilter);

            // Фильтр по статусу сделки
            Panel statusPanel = CreateField();

            ComboBox statusFilter = new ComboBox();
            statusFilter.Font = new Font("Segoe UI", 12);
            statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            statusFilter.FlatStyle = FlatStyle.Flat;
            statusFilter.BackColor = Color.White;
            statusFilter.Location = new Point(15, 6);

            statusFilter.Items.Add("Все статусы");
            statusFilter.Items.Add("Запланирована");
            statusFilter.Items.Add("Выполнена");
            statusFilter.Items.Add("Отменена");
            statusFilter.Items.Add("Клиент не пришёл");

            statusFilter.SelectedIndex = 0;

            statusPanel.Controls.Add(statusFilter);

            // Строки можно выбирать, но редактирование прямо в ячейках отключено.
            DataGridView dealsTable = new DataGridView();

            dealsTable.BackgroundColor = background;
            dealsTable.BorderStyle = BorderStyle.None;
            dealsTable.ReadOnly = true;
            dealsTable.AllowUserToAddRows = false;
            dealsTable.AllowUserToDeleteRows = false;
            dealsTable.AllowUserToResizeRows = false;
            dealsTable.RowHeadersVisible = false;

            dealsTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dealsTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dealsTable.MultiSelect = false;

            dealsTable.Font = new Font("Segoe UI", 12);
            // Оформление строк и заголовков
            dealsTable.RowTemplate.Height = 50;
            dealsTable.ColumnHeadersHeight = 45;
            dealsTable.EnableHeadersVisualStyles = false;

            dealsTable.ColumnHeadersDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#E7D6D1");

            dealsTable.ColumnHeadersDefaultCellStyle.ForeColor = burgundy;

            dealsTable.ColumnHeadersDefaultCellStyle.SelectionBackColor =
    ColorTranslator.FromHtml("#E7D6D1");

            dealsTable.ColumnHeadersDefaultCellStyle.SelectionForeColor = burgundy;

            dealsTable.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            dealsTable.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dealsTable.DefaultCellStyle.BackColor = background;
            dealsTable.DefaultCellStyle.ForeColor = burgundy;

            dealsTable.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // При выделении строки сохраняем цвета интерфейса.
            dealsTable.DefaultCellStyle.SelectionBackColor =
                ColorTranslator.FromHtml("#F2E7E1");

            dealsTable.DefaultCellStyle.SelectionForeColor = burgundy;

            dealsTable.GridColor = burgundy;

            dealsTable.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dealsTable.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            // В первом столбце храним ID сделки, в последнем открываем меню действий.
            dealsTable.Columns.Add("id_deal", "ID");
            dealsTable.Columns.Add("client", "Клиент");
            dealsTable.Columns.Add("service", "Услуга");
            dealsTable.Columns.Add("master", "Мастер");
            dealsTable.Columns.Add("appointment", "Дата и время");
            dealsTable.Columns.Add("price", "Стоимость");
            dealsTable.Columns.Add("status", "Статус");
            dealsTable.Columns.Add("actions", "Действия");

            // Распределяем доступную ширину между столбцами.
            dealsTable.Columns[0].FillWeight = 5;
            dealsTable.Columns[1].FillWeight = 19;
            dealsTable.Columns[2].FillWeight = 17;
            dealsTable.Columns[3].FillWeight = 17;
            dealsTable.Columns[4].FillWeight = 16;
            dealsTable.Columns[5].FillWeight = 10;
            dealsTable.Columns[6].FillWeight = 12;
            dealsTable.Columns[7].FillWeight = 8;

            // Отключаем сортировку по заголовкам, чтобы сохранить порядок записей по дате.
            foreach (DataGridViewColumn column in dealsTable.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Рисуем цветную плашку только в столбце «Статус». Заголовок пропускаем.
            dealsTable.CellPainting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != 6)
                    return;

                string status = Convert.ToString(e.Value) ?? "";

                Color color;

                if (status == "Запланирована")
                    color = ColorTranslator.FromHtml("#D6E4F0");
                else if (status == "Выполнена")
                    color = ColorTranslator.FromHtml("#D5E6CF");
                else if (status == "Отменена")
                    color = ColorTranslator.FromHtml("#F5D5D2");
                else if (status == "Клиент не пришёл")
                    color = ColorTranslator.FromHtml("#E2E2E2");
                else
                    return;

                // Ограничиваем ширину плашки размером ячейки.
                int width = Math.Min(180, e.CellBounds.Width - 10);
                int height = 28;

                if (width < height)
                    return;

                e.PaintBackground(e.CellBounds, true);

                // Выравниваем плашку по центру ячейки.
                int x = e.CellBounds.X + (e.CellBounds.Width - width) / 2;
                int y = e.CellBounds.Y + (e.CellBounds.Height - height) / 2;

                using var brush = new SolidBrush(color);

                e.Graphics.FillEllipse(brush, x, y, height, height);
                e.Graphics.FillRectangle(brush, x + height / 2, y, width - height, height);
                e.Graphics.FillEllipse(brush, x + width - height, y, height, height);

                TextRenderer.DrawText(
                    e.Graphics,
                    status,
                    dealsTable.Font,
                    new Rectangle(x, y, width, height),
                    Color.Black,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);

                // Ячейка уже нарисована. Стандартную отрисовку пропускаем.
                e.Handled = true;
            };

            Controls.Add(dealsTable);

            // Счётчик записей, которые видны после поиска и фильтрации
            Label countLabel = new Label();
            countLabel.Text = "Всего записей: 0";
            countLabel.Font = new Font("Segoe UI", 11);
            countLabel.ForeColor = Color.Gray;
            countLabel.AutoSize = true;

            Controls.Add(countLabel);

            // Заполняем фильтр именами мастеров из базы.
            void LoadMasters()
            {
                try
                {
                    using var connection = Database.GetConnection();
                    connection.Open();

                    // DISTINCT оставляет один пункт для каждого уникального ФИО.
                    string query = "SELECT DISTINCT full_name FROM masters ORDER BY full_name";

                    using var command = new MySqlCommand(query, connection);
                    using var reader = command.ExecuteReader();

                    // При повторном открытии раздела заменяем старый список имён и сбрасываем выбор мастера.
                    masterFilter.Items.Clear();
                    masterFilter.Items.Add("Все мастера");

                    while (reader.Read())
                    {
                        masterFilter.Items.Add(reader["full_name"].ToString());
                    }

                    masterFilter.SelectedIndex = 0;
                }
                catch (MySqlException)
                {
                    MessageBox.Show("Не удалось загрузить мастеров!");
                }
            }

            // Загружаем сделки с учётом строки поиска и обоих фильтров.
            void LoadDeals()
            {
                try
                {
                    using var connection = Database.GetConnection();
                    connection.Open();

                    // По идентификаторам из deals находим клиента, услугу и мастера.
                    // Имена клиента и мастера различаем по названиям client и master.
                    // Поиск идёт по ФИО или телефону. Оба фильтра применяются к найденным записям.
                    string query = @"SELECT d.id_deal, l.full_name AS client,
                         s.service_name, m.full_name AS master,
                         d.appointment_datetime, d.price, d.deal_status
                         FROM deals d
                         JOIN leads l ON d.id_leads = l.id_leads
                         JOIN services s ON d.id_service = s.id_service
                         JOIN masters m ON d.id_master = m.id_master
                         WHERE (l.full_name LIKE @search OR l.phone LIKE @search)
                         AND (@status = 'Все статусы' OR d.deal_status = @status)
                         AND (@master = 'Все мастера' OR m.full_name = @master)
                         ORDER BY d.appointment_datetime";

                    using var command = new MySqlCommand(query, connection);
                    // Знаки % позволяют искать совпадение в любой части имени или телефона.
                    command.Parameters.AddWithValue("@search", "%" + searchBox.Text.Trim() + "%");

                    command.Parameters.AddWithValue("@status", statusFilter.Text);
                    command.Parameters.AddWithValue("@master", masterFilter.Text);
                    using var reader = command.ExecuteReader();

                    // Очищаем строки на экране. Записи в MySQL остаются без изменений.
                    dealsTable.Rows.Clear();

                    // Для каждой найденной сделки добавляем строку в том же порядке, что и столбцы.
                    while (reader.Read())
                    {
                        dealsTable.Rows.Add(
                            reader["id_deal"],
                            reader["client"],
                            reader["service_name"],
                            reader["master"],
                            reader["appointment_datetime"],
                            reader["price"],
                            reader["deal_status"],
                            "..."
                        );
                    }

                    // Показываем количество найденных сделок.
                    countLabel.Text = "Всего записей: " + dealsTable.Rows.Count;
                }
                catch (MySqlException)
                {
                    MessageBox.Show("Не удалось загрузить сделки!");
                }
            }

            // При изменении размера окна пересчитываем размеры полей и таблицы.
            void LayoutDeals()
            {
                if (Width < 500)
                    return;

                btnCreateDeal.Location = new Point(Width - 240, 10);

                // Поиску отводим 48 % ширины. Оставшееся место делим между фильтрами с учётом отступов.
                int searchWidth = (int)(Width * 0.48);
                int filterWidth = (Width - searchWidth - 80) / 2;

                searchPanel.SetBounds(24, 115, searchWidth, 50);

                masterPanel.SetBounds(
                    searchPanel.Right + 16, 115, filterWidth, 50);

                statusPanel.SetBounds(
                    masterPanel.Right + 16, 115, filterWidth, 50);

                searchBox.Width = searchPanel.Width - 75;
                masterFilter.Width = masterPanel.Width - 30;
                statusFilter.Width = statusPanel.Width - 30;

                dealsTable.SetBounds(24, 210, Width - 44, Height - 265);

                countLabel.Location = new Point(24, Height - 35);
            }

            Resize += (sender, e) => LayoutDeals();

            LayoutDeals();

            // При каждом переходе в раздел заново читаем список мастеров и сделки.
            VisibleChanged += (sender, e) =>
            {
                if (Visible)
                {
                    LoadMasters();
                    LoadDeals();
                }
            };

            // Создание сделки
            btnCreateDeal.Click += (sender, e) =>
            {
                // Открываем DealForm без ID, поэтому форма работает в режиме создания.
                using var form = new DealForm();

                // Обновляем таблицу только после успешного сохранения.
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDeals();
                }
            };

            // Поиск срабатывает при каждом изменении текста.
            searchBox.TextChanged += (sender, e) =>
            {
                LoadDeals();
            };

            // При смене статуса перечитываем сделки с учётом остальных фильтров.
            statusFilter.SelectedIndexChanged += (sender, e) =>
            {
                LoadDeals();
            };

            // Обновляем список, когда сотрудник выбирает мастера вручную.
            masterFilter.SelectionChangeCommitted += (sender, e) =>
            {
                LoadDeals();
            };

            // Порядок пунктов определяет их индексы в обработчиках ниже.
            ContextMenuStrip actionsMenu = new ContextMenuStrip();

            actionsMenu.Font = new Font("Segoe UI", 11);

            actionsMenu.Items.Add("Открыть карточку");
            actionsMenu.Items.Add("Перенести запись");
            actionsMenu.Items.Add("Отменить запись");
            actionsMenu.Items.Add("Завершить сделку");
            actionsMenu.Items.Add("Клиент не пришёл");
            actionsMenu.Items.Add("Подтвердить расчёт");

            // В режиме просмотра оставляем только пункт 0 — «Открыть карточку».
            if (readOnly)
            {
                for (int i = 1; i < actionsMenu.Items.Count; i++)
                {
                    actionsMenu.Items[i].Available = false;
                }
            }

            // При нажатии на многоточие в столбце «Действия» запоминаем выбранную строку.
            dealsTable.CellClick += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 7)
                {
                    dealsTable.CurrentCell = dealsTable.Rows[e.RowIndex].Cells[7];

                    actionsMenu.Show(Cursor.Position);
                }
            };

            // Отмена записи
            actionsMenu.Items[2].Click += (sender, e) =>
            {
                if (dealsTable.CurrentRow == null)
                    return;

                // В первой ячейке находится ID сделки в базе. Номер строки может меняться при поиске.
                int id = Convert.ToInt32(
                    dealsTable.CurrentRow.Cells[0].Value);

                // CancelDeal возвращает true, если отмена сохранена.
                if (CancelDeal(id))
                {
                    LoadDeals();
                }
            };

            // При отмене сохраняем причину и определяем, что делать с предоплатой.
            bool CancelDeal(int dealId)
            {
                DialogResult answer = MessageBox.Show(
                    "Кто отменяет запись?\n\n" +
                    "Да — клиент\n" +
                    "Нет — студия",
                    "Отмена записи",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                // Сотрудник закрыл диалог без выбора причины. Сделку не меняем.
                if (answer == DialogResult.Cancel)
                    return false;

                string reason = answer == DialogResult.Yes
                    ? "По инициативе клиента"
                    : "По инициативе студии";

                using var connection = Database.GetConnection();
                connection.Open();

                // Отмену сделки и закрытие напоминаний сохраняем вместе.
                using var transaction = connection.BeginTransaction();

                // Если запись отменила студия или до визита осталось не меньше суток, ожидается возврат.
                // При более поздней отмене клиентом ожидается удержание. Здесь меняется только статус расчёта.
                string query = @"UPDATE deals
                SET deal_status = 'Отменена',
                cancel_reason = @reason,
                payment_status = CASE
                WHEN @reason = 'По инициативе студии'
                OR appointment_datetime >= DATE_ADD(NOW(), INTERVAL 24 HOUR)
                THEN 'Ожидает возврата'
                ELSE 'Ожидает удержания'
                END
                WHERE id_deal = @id
                AND deal_status = 'Запланирована'";

                using var command = new MySqlCommand(
                    query, connection, transaction);

                command.Parameters.AddWithValue("@reason", reason);
                command.Parameters.AddWithValue("@id", dealId);

                // Если запрос не изменил ни одной строки, отменяем транзакцию.
                if (command.ExecuteNonQuery() == 0)
                {
                    transaction.Rollback();
                    MessageBox.Show("Эту запись невозможно отменить!");
                    return false;
                }

                // Закрываем напоминания только для отменённой сделки.
                string reminderQuery = @"UPDATE reminders
                SET is_closed = 1
                WHERE id_deal = @id";

                using var reminderCommand = new MySqlCommand(
                    reminderQuery, connection, transaction);

                reminderCommand.Parameters.AddWithValue("@id", dealId);
                reminderCommand.ExecuteNonQuery();

                // Подтверждаем изменения в обеих таблицах.
                transaction.Commit();

                MessageBox.Show("Запись успешно отменена!");

                return true;
            }

            // Услуга оказана. Передаём false, потому что клиент пришёл.
            actionsMenu.Items[3].Click += (sender, e) =>
            {
                if (dealsTable.CurrentRow == null)
                    return;

                int id = Convert.ToInt32(
                    dealsTable.CurrentRow.Cells[0].Value);

                FinishDeal(id, false);
            };

            // Неявка клиента. Тот же метод вызываем с признаком noShow = true.
            actionsMenu.Items[4].Click += (sender, e) =>
            {
                if (dealsTable.CurrentRow == null)
                    return;

                int id = Convert.ToInt32(
                    dealsTable.CurrentRow.Cells[0].Value);

                FinishDeal(id, true);
            };

            // Общий метод для завершения услуги и регистрации неявки.
            void FinishDeal(int dealId, bool noShow)
            {
                string message = noShow
                    ? "Подтверждаете, что клиент не пришёл?"
                    : "Подтверждаете завершение услуги и получение остатка оплаты?";

                if (MessageBox.Show(message, "Подтверждение",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                using var connection = Database.GetConnection();
                connection.Open();

                using var transaction = connection.BeginTransaction();

                string query;

                // При неявке ставим предоплату в ожидание удержания.
                if (noShow)
                {
                    query = @"UPDATE deals
            SET deal_status = 'Клиент не пришёл',
                payment_status = 'Ожидает удержания'
            WHERE id_deal = @id
            AND deal_status = 'Запланирована'";
                }
                else
                {
                    // После подтверждения полной оплаты указываем всю стоимость в paid_amount и обнуляем остаток.
                    query = @"UPDATE deals
            SET deal_status = 'Выполнена',
                payment_status = 'Оплачено',
                paid_amount = price,
                remaining_payment = 0
            WHERE id_deal = @id
            AND deal_status = 'Запланирована'";
                }

                using var command = new MySqlCommand(
                    query, connection, transaction);

                command.Parameters.AddWithValue("@id", dealId);

                // Менять можно только запланированную сделку. Если она уже обработана, выходим.
                if (command.ExecuteNonQuery() == 0)
                {
                    transaction.Rollback();
                    MessageBox.Show("Невозможно изменить статус сделки!");
                    return;
                }

                // После завершения или неявки напоминания о визите больше не нужны.
                string reminderQuery = @"UPDATE reminders
                SET is_closed = 1
                WHERE id_deal = @id";

                using var reminderCommand = new MySqlCommand(
                    reminderQuery, connection, transaction);

                reminderCommand.Parameters.AddWithValue("@id", dealId);
                reminderCommand.ExecuteNonQuery();

                transaction.Commit();

                MessageBox.Show("Статус сделки успешно изменён!");

                LoadDeals();
            }

            // Сотрудник подтверждает возврат или удержание предоплаты. Форма только фиксирует результат.
            actionsMenu.Items[5].Click += (sender, e) =>
            {
                if (dealsTable.CurrentRow == null)
                    return;

                int id = Convert.ToInt32(
                    dealsTable.CurrentRow.Cells[0].Value);

                using var connection = Database.GetConnection();
                connection.Open();

                string query = @"SELECT payment_status
                FROM deals WHERE id_deal = @id";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);

                // ExecuteScalar возвращает одно значение — текущий статус оплаты.
                string status = Convert.ToString(command.ExecuteScalar());

                // Подтверждение нужно только для двух ожидающих статусов.
                if (status != "Ожидает возврата" &&
                    status != "Ожидает удержания")
                {
                    MessageBox.Show("Подтверждение расчёта не требуется!");
                    return;
                }

                // По статусу определяем, какой вопрос показать сотруднику.
                bool refund = status == "Ожидает возврата";

                string message = refund
                    ? "Подтверждаете, что предоплата возвращена клиенту?"
                    : "Подтверждаете удержание предоплаты?";

                if (MessageBox.Show(message, "Подтверждение",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                // При возврате обнуляем полученную сумму, при удержании сохраняем её.
                // Условие по @oldStatus защищает от повторного изменения, если статус уже успели обновить.
                string updateQuery = @"UPDATE deals
                SET payment_status = @status,
                remaining_payment = 0,
                paid_amount = CASE
                WHEN @refund = 1 THEN 0
                ELSE paid_amount
                END
                WHERE id_deal = @id
                AND payment_status = @oldStatus";

                using var updateCommand = new MySqlCommand(
                    updateQuery, connection);

                updateCommand.Parameters.AddWithValue("@status",
                    refund ? "Предоплата возвращена" : "Предоплата удержана");

                updateCommand.Parameters.AddWithValue("@refund", refund ? 1 : 0);
                updateCommand.Parameters.AddWithValue("@id", id);
                updateCommand.Parameters.AddWithValue("@oldStatus", status);

                if (updateCommand.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show("Не удалось подтвердить расчёт!");
                    return;
                }

                MessageBox.Show("Расчёт подтверждён!");

                LoadDeals();
            };

            // Просмотр карточки сделки
            actionsMenu.Items[0].Click += (sender, e) =>
            {
                if (dealsTable.CurrentRow == null)
                    return;

                // Берём ID из выбранной строки и передаём его в конструктор карточки.
                int id = Convert.ToInt32(
                    dealsTable.CurrentRow.Cells["id_deal"].Value);

                using var form = new DealDetailsForm(id);

                form.ShowDialog(this);
            };

            // Перенос записи
            actionsMenu.Items[1].Click += (sender, e) =>
            {
                if (dealsTable.CurrentRow == null)
                    return;

                // Сначала проверяем статус выбранной сделки.
                if (dealsTable.CurrentRow.Cells["status"].Value.ToString()
                    != "Запланирована")
                {
                    MessageBox.Show("Перенести можно только запланированную запись!");
                    return;
                }

                int id = Convert.ToInt32(
                    dealsTable.CurrentRow.Cells["id_deal"].Value);

                // Переданный ID включает режим переноса. Сама запись обновляется в DealForm.
                using var form = new DealForm(id);

                // После сохранения показываем новую дату, время и мастера.
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDeals();
                }
            };
        }
    }
}