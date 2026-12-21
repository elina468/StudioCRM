using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;
using System.Data;
using System.Drawing.Drawing2D;
using System.Collections.Generic;

namespace StudioCRM.Modules
{
    // Одна форма для создания сделки и переноса существующей записи.
    public class DealForm : Form
    {
        // Если ID не передан, оформляем новую сделку. Если передан, переносим запись с этим ID.
        public DealForm(int? transferDealId = null)
        {
            Color burgundy = ColorTranslator.FromHtml("#7A1F2B");
            Color background = ColorTranslator.FromHtml("#FFFDFC");

            // Параметры окна для новой сделки. В режиме переноса ниже меняются заголовок и кнопка.
            Text = "Создание сделки";
            ClientSize = new Size(650, 650);
            BackColor = background;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Label title = new Label();
            title.Text = "Новая сделка";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = burgundy;
            title.Location = new Point(25, 15);
            title.AutoSize = true;

            Controls.Add(title);

            // Общая рамка для полей ввода и выпадающих списков.
            Panel CreateField(int x, int y, int width)
            {
                Panel panel = new Panel();
                panel.Size = new Size(width, 50);
                panel.Location = new Point(x, y);

                // При перерисовке панели соединяем две дуги и обводим полученный контур.
                panel.Paint += (sender, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    using var path = new GraphicsPath();

                    path.AddArc(1, 1, 47, 47, 90, 180);
                    path.AddArc(panel.Width - 48, 1, 47, 47, 270, 180);
                    path.CloseFigure();

                    e.Graphics.FillPath(Brushes.White, path);

                    using var pen = new Pen(burgundy);
                    e.Graphics.DrawPath(pen, path);
                };

                Controls.Add(panel);

                return panel;
            }

            // Данные клиента
            Label clientTitle = new Label();
            clientTitle.Text = "Информация о клиенте";
            clientTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            clientTitle.ForeColor = burgundy;
            clientTitle.Location = new Point(25, 90);
            clientTitle.AutoSize = true;
            Controls.Add(clientTitle);

            Panel clientPanel = CreateField(25, 130, 340);

            ComboBox cmbClient = new ComboBox();
            cmbClient.Font = new Font("Segoe UI", 12);
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClient.FlatStyle = FlatStyle.Flat;
            cmbClient.BackColor = Color.White;
            cmbClient.Location = new Point(15, 6);
            cmbClient.Width = 310;

            clientPanel.Controls.Add(cmbClient);

            Panel phonePanel = CreateField(380, 130, 245);

            TextBox txtPhone = new TextBox();
            txtPhone.Font = new Font("Segoe UI", 12);
            txtPhone.BorderStyle = BorderStyle.None;
            // Телефон берём из карточки лида. Менять его в этой форме нельзя.
            txtPhone.ReadOnly = true;
            txtPhone.BackColor = Color.White;
            txtPhone.Location = new Point(18, 10);
            txtPhone.Width = 209;

            phonePanel.Controls.Add(txtPhone);

            // Загружаем клиентов, которые не находятся в архиве.
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                string query = @"SELECT id_leads, full_name, phone
                     FROM leads
                     WHERE is_archived = 0
                     ORDER BY full_name";

                using var command = new MySqlCommand(query, connection);
                using var reader = command.ExecuteReader();

                DataTable clients = new DataTable();
                clients.Load(reader);

                // В списке показываем ФИО, а при сохранении используем id_leads.
                // Индекс −1 оставляет поле пустым до выбора клиента.
                cmbClient.DataSource = clients;
                cmbClient.DisplayMember = "full_name";
                cmbClient.ValueMember = "id_leads";
                cmbClient.SelectedIndex = -1;
            }
            catch (MySqlException)
            {
                MessageBox.Show("Не удалось загрузить клиентов!");
            }

            // При смене клиента берём телефон из выбранной строки таблицы.
            cmbClient.SelectedIndexChanged += (sender, e) =>
            {
                if (cmbClient.SelectedItem is DataRowView client)
                {
                    txtPhone.Text = client["phone"].ToString();
                }
                else
                {
                    txtPhone.Clear();
                }
            };

            // Параметры записи
            Label appointmentTitle = new Label();
            appointmentTitle.Text = "Информация о записи";
            appointmentTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            appointmentTitle.ForeColor = burgundy;
            appointmentTitle.Location = new Point(25, 200);
            appointmentTitle.AutoSize = true;
            Controls.Add(appointmentTitle);

            Panel servicePanel = CreateField(25, 265, 340);

            Label serviceLabel = new Label();
            serviceLabel.Text = "Услуга";
            serviceLabel.Font = new Font("Segoe UI", 11);
            serviceLabel.ForeColor = burgundy;
            serviceLabel.Location = new Point(30, 238);
            serviceLabel.AutoSize = true;
            Controls.Add(serviceLabel);

            ComboBox cmbService = new ComboBox();
            cmbService.Font = new Font("Segoe UI", 12);
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.FlatStyle = FlatStyle.Flat;
            cmbService.BackColor = Color.White;
            cmbService.Location = new Point(15, 6);
            cmbService.Width = 310;

            servicePanel.Controls.Add(cmbService);

            Panel masterPanel = CreateField(380, 265, 245);

            Label masterLabel = new Label();
            masterLabel.Text = "Мастер";
            masterLabel.Font = new Font("Segoe UI", 11);
            masterLabel.ForeColor = burgundy;
            masterLabel.Location = new Point(385, 238);
            masterLabel.AutoSize = true;
            Controls.Add(masterLabel);

            ComboBox cmbMaster = new ComboBox();
            cmbMaster.Font = new Font("Segoe UI", 12);
            cmbMaster.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMaster.FlatStyle = FlatStyle.Flat;
            cmbMaster.BackColor = Color.White;
            cmbMaster.Location = new Point(15, 6);
            cmbMaster.Width = 215;

            masterPanel.Controls.Add(cmbMaster);

            // Вместе с названием услуги загружаем её цену и длительность.
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                string query = @"SELECT id_service, service_name, price, duration
                     FROM services
                     WHERE is_archived = 0
                     ORDER BY service_name";

                using var command = new MySqlCommand(query, connection);
                using var reader = command.ExecuteReader();

                DataTable services = new DataTable();
                services.Load(reader);

                cmbService.DataSource = services;
                cmbService.DisplayMember = "service_name";
                cmbService.ValueMember = "id_service";
                cmbService.SelectedIndex = -1;
            }
            catch (MySqlException)
            {
                MessageBox.Show("Не удалось загрузить услуги!");
            }

            // При смене услуги сбрасываем предыдущий выбор мастера.
            cmbService.SelectedIndexChanged += (sender, e) =>
            {
                cmbMaster.DataSource = null;

                if (cmbService.SelectedIndex == -1)
                    return;

                try
                {
                    using var connection = Database.GetConnection();
                    connection.Open();

                    // В master_services хранятся пары «мастер — услуга».
                    // Оставляем только действующих мастеров, которые оказывают выбранную услугу.
                    string query = @"SELECT m.id_master, m.full_name
                         FROM masters m
                         JOIN master_services ms
                         ON m.id_master = ms.id_master
                         WHERE ms.id_service = @service
                         AND m.is_archived = 0";

                    using var command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@service", cmbService.SelectedValue);

                    using var reader = command.ExecuteReader();

                    DataTable masters = new DataTable();
                    masters.Load(reader);

                    cmbMaster.DataSource = masters;
                    cmbMaster.DisplayMember = "full_name";
                    cmbMaster.ValueMember = "id_master";
                    cmbMaster.SelectedIndex = -1;
                }
                catch (MySqlException)
                {
                    MessageBox.Show("Не удалось загрузить мастеров!");
                }
            };

            // Дата, время и длительность посещения
            Label dateLabel = new Label();
            dateLabel.Text = "Дата записи";
            dateLabel.Font = new Font("Segoe UI", 11);
            dateLabel.ForeColor = burgundy;
            dateLabel.Location = new Point(30, 322);
            dateLabel.AutoSize = true;
            Controls.Add(dateLabel);

            Panel datePanel = CreateField(25, 350, 225);

            ComboBox cmbDate = new ComboBox();
            cmbDate.Font = new Font("Segoe UI", 12);
            cmbDate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDate.FlatStyle = FlatStyle.Flat;
            cmbDate.BackColor = Color.White;
            cmbDate.Location = new Point(15, 6);
            cmbDate.Width = 195;

            datePanel.Controls.Add(cmbDate);

            Label timeLabel = new Label();
            timeLabel.Text = "Время записи";
            timeLabel.Font = new Font("Segoe UI", 11);
            timeLabel.ForeColor = burgundy;
            timeLabel.Location = new Point(270, 322);
            timeLabel.AutoSize = true;
            Controls.Add(timeLabel);

            Panel timePanel = CreateField(265, 350, 160);

            ComboBox cmbTime = new ComboBox();
            cmbTime.Font = new Font("Segoe UI", 12);
            cmbTime.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTime.FlatStyle = FlatStyle.Flat;
            cmbTime.BackColor = Color.White;
            cmbTime.Location = new Point(15, 6);
            cmbTime.Width = 130;

            timePanel.Controls.Add(cmbTime);

            Label durationLabel = new Label();
            durationLabel.Text = "Длительность";
            durationLabel.Font = new Font("Segoe UI", 11);
            durationLabel.ForeColor = burgundy;
            durationLabel.Location = new Point(445, 322);
            durationLabel.AutoSize = true;
            Controls.Add(durationLabel);

            Panel durationPanel = CreateField(440, 350, 185);

            TextBox txtDuration = new TextBox();
            txtDuration.Font = new Font("Segoe UI", 12);
            txtDuration.BorderStyle = BorderStyle.None;
            txtDuration.ReadOnly = true;
            txtDuration.BackColor = Color.White;
            txtDuration.Location = new Point(18, 10);
            txtDuration.Width = 149;

            durationPanel.Controls.Add(txtDuration);

            // При выборе другой услуги меняется длительность. Прежнее время может уже не подойти.
            cmbService.SelectedIndexChanged += (sender, e) =>
            {
                if (cmbService.SelectedItem is DataRowView service)
                {
                    txtDuration.Text = service["duration"].ToString() + " мин.";
                }
                else
                {
                    txtDuration.Clear();
                }

                cmbDate.Items.Clear();
                cmbTime.Items.Clear();
            };

            // После выбора мастера заново подбираем даты и время.
            cmbMaster.SelectionChangeCommitted += (sender, e) =>
            {
                cmbDate.Items.Clear();
                cmbTime.Items.Clear();

                if (cmbMaster.SelectedIndex == -1)
                    return;

                try
                {
                    using var connection = Database.GetConnection();
                    connection.Open();

                    // Берём рабочие даты с сегодняшнего дня. DISTINCT убирает повторы,
                    // если у мастера несколько смен в один день.
                    string query = @"SELECT DISTINCT work_date
                         FROM master_schedule
                         WHERE id_master = @master
                         AND work_date >= CURDATE()
                         ORDER BY work_date";

                    using var command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@master", cmbMaster.SelectedValue);

                    using var reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        DateTime date = reader.GetDateTime("work_date");

                        // Показываем дату, только если в этот день есть время для всей услуги.
                        if (GetFreeTimes(date).Count > 0)
                        {
                            cmbDate.Items.Add(date.ToString("dd.MM.yyyy"));
                        }
                    }
                }
                catch (MySqlException)
                {
                    MessageBox.Show("Не удалось загрузить график мастера!");
                }
            };

            // Возвращаем возможное время начала записи на выбранный день.
            List<string> GetFreeTimes(DateTime date)
            {
                List<string> freeTimes = new List<string>();

                // Длительность услуги в минутах нужна для проверки каждого варианта.
                DataRowView service = (DataRowView)cmbService.SelectedItem;
                int duration = Convert.ToInt32(service["duration"]);

                using var connection = Database.GetConnection();
                connection.Open();

                // Получаем все смены выбранного мастера на эту дату.
                string scheduleQuery = @"SELECT start_time, end_time
                             FROM master_schedule
                             WHERE id_master = @master
                             AND work_date = @date
                             ORDER BY start_time";

                using var scheduleCommand = new MySqlCommand(scheduleQuery, connection);

                scheduleCommand.Parameters.AddWithValue("@master", cmbMaster.SelectedValue);
                scheduleCommand.Parameters.AddWithValue("@date", date.Date);

                DataTable schedule = new DataTable();

                using (var reader = scheduleCommand.ExecuteReader())
                {
                    schedule.Load(reader);
                }

                // Учитываем запланированные записи, которые хотя бы частично попадают на этот день.
                // Время окончания каждой записи вычисляем по её собственной длительности.
                string dealsQuery = @"SELECT appointment_datetime,
                         DATE_ADD(appointment_datetime, INTERVAL duration MINUTE) AS end_datetime
                         FROM deals
                         WHERE id_master = @master
                         AND appointment_datetime < @dayEnd
                         AND DATE_ADD(appointment_datetime, INTERVAL duration MINUTE) > @date
                         AND deal_status = 'Запланирована'";

                using var dealsCommand = new MySqlCommand(dealsQuery, connection);

                dealsCommand.Parameters.AddWithValue("@master", cmbMaster.SelectedValue);
                dealsCommand.Parameters.AddWithValue("@date", date.Date);
                dealsCommand.Parameters.AddWithValue("@dayEnd", date.Date.AddDays(1));

                DataTable deals = new DataTable();

                using (var reader = dealsCommand.ExecuteReader())
                {
                    deals.Load(reader);
                }

                // Проверяем каждую смену отдельно, чтобы услуга не попадала на перерыв.
                foreach (DataRow row in schedule.Rows)
                {
                    DateTime start = date.Date.Add((TimeSpan)row["start_time"]);
                    DateTime end = date.Date.Add((TimeSpan)row["end_time"]);

                    // Последний допустимый вариант заканчивается ровно в конце смены.
                    while (start.AddMinutes(duration) <= end)
                    {
                        DateTime finish = start.AddMinutes(duration);

                        bool busy = false;

                        // Сравниваем предполагаемое время посещения со всеми записями мастера.
                        foreach (DataRow deal in deals.Rows)
                        {
                            DateTime dealStart = Convert.ToDateTime(deal["appointment_datetime"]);
                            DateTime dealEnd = Convert.ToDateTime(deal["end_datetime"]);

                            // Интервалы пересекаются, если новая запись начинается до конца существующей
                            // и заканчивается после её начала. Запись впритык разрешена.
                            if (start < dealEnd && finish > dealStart)
                            {
                                // Одного пересечения достаточно, чтобы исключить этот вариант.
                                busy = true;
                                break;
                            }
                        }

                        // Предлагаем только свободное время, которое ещё не наступило.
                        if (!busy && start > DateTime.Now)
                        {
                            string time = start.ToString("HH:mm");

                            // Не повторяем время, если оно встретилось в нескольких сменах.
                            if (!freeTimes.Contains(time))
                                freeTimes.Add(time);
                        }

                        // Сдвигаем начало на полчаса. Длительность самой услуги остаётся прежней.
                        start = start.AddMinutes(30);
                    }
                }

                return freeTimes;
            }
            // При выборе даты заполняем список свободного времени для этого дня.
            cmbDate.SelectionChangeCommitted += (sender, e) =>
            {
                cmbTime.Items.Clear();

                if (cmbDate.SelectedIndex == -1)
                    return;

                try
                {
                    // Преобразуем текст из списка в дату по тому же формату, в котором её вывели.
                    DateTime date = DateTime.ParseExact(
                        cmbDate.Text,
                        "dd.MM.yyyy",
                        System.Globalization.CultureInfo.InvariantCulture);

                    List<string> times = GetFreeTimes(date);

                    foreach (string time in times)
                    {
                        cmbTime.Items.Add(time);
                    }
                }
                catch (MySqlException)
                {
                    MessageBox.Show("Не удалось загрузить свободное время!");
                }
            };

            // Расчёт оплаты
            Label paymentTitle = new Label();
            paymentTitle.Text = "Информация об оплате";
            paymentTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            paymentTitle.ForeColor = burgundy;
            paymentTitle.Location = new Point(25, 420);
            paymentTitle.AutoSize = true;
            Controls.Add(paymentTitle);

            // Создаём поле с подписью. Суммы рассчитываются автоматически.
            TextBox CreatePaymentField(string caption, int x)
            {
                Label label = new Label();
                label.Text = caption;
                label.Font = new Font("Segoe UI", 11);
                label.ForeColor = burgundy;
                label.Location = new Point(x + 5, 458);
                label.AutoSize = true;
                Controls.Add(label);

                Panel panel = CreateField(x, 485, 190);

                TextBox textBox = new TextBox();
                textBox.Font = new Font("Segoe UI", 12);
                textBox.BorderStyle = BorderStyle.None;
                textBox.BackColor = Color.White;
                textBox.ReadOnly = true;
                textBox.Location = new Point(18, 10);
                textBox.Width = 154;

                panel.Controls.Add(textBox);

                return textBox;
            }

            TextBox txtPrice = CreatePaymentField("Стоимость", 25);
            TextBox txtPrepayment = CreatePaymentField("Предоплата (40%)", 230);
            TextBox txtRemaining = CreatePaymentField("Остаток к оплате", 435);


            // Пересчитываем суммы при каждой смене услуги.
            cmbService.SelectedIndexChanged += (sender, e) =>
            {
                if (cmbService.SelectedItem is DataRowView service)
                {
                    decimal price = Convert.ToDecimal(service["price"]);

                    // Предоплата составляет 40 % стоимости. Округляем до копеек.
                    decimal prepayment = Math.Round(price * 0.4m, 2);

                    decimal remaining = price - prepayment;

                    txtPrice.Text = price.ToString("0.00") + " ₽";
                    txtPrepayment.Text = prepayment.ToString("0.00") + " ₽";
                    txtRemaining.Text = remaining.ToString("0.00") + " ₽";
                }
                else
                {
                    txtPrice.Clear();
                    txtPrepayment.Clear();
                    txtRemaining.Clear();
                }
            };

            // Общее оформление кнопок сохранения и отмены.
            Button CreateButton(string text, int x, Color color, Color textColor)
            {
                Button button = new Button();
                button.Text = text;
                button.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                button.BackColor = color;
                button.ForeColor = textColor;
                button.Size = new Size(190, 50);
                button.Location = new Point(x, 575);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Cursor = Cursors.Hand;

                using var path = new GraphicsPath();

                path.AddArc(0, 0, 50, 50, 90, 180);
                path.AddArc(140, 0, 50, 50, 270, 180);
                path.CloseFigure();

                button.Region = new Region(path);

                Controls.Add(button);

                return button;
            }

            Button btnCancel = CreateButton(
                "Отмена", 230,
                ColorTranslator.FromHtml("#E7D6D1"), burgundy);

            Button btnSave = CreateButton(
                "Создать сделку", 435, burgundy, Color.White);

            // Закрываем форму без сохранения изменений.
            btnCancel.Click += (sender, e) =>
            {
                Close();
            };

            // Одна кнопка сохраняет и новую сделку, и перенос.
            btnSave.Click += (sender, e) =>
            {
                // Если хотя бы одно поле не выбрано, прерываем сохранение.
                if (cmbClient.SelectedIndex == -1 ||
                    cmbService.SelectedIndex == -1 ||
                    cmbMaster.SelectedIndex == -1 ||
                    cmbDate.SelectedIndex == -1 ||
                    cmbTime.SelectedIndex == -1)
                {
                    MessageBox.Show("Заполните все обязательные поля!");
                    return;
                }

                // Сотрудник вручную подтверждает получение предоплаты.
                // Этот вопрос появляется и при переносе записи.
                DialogResult answer = MessageBox.Show(
                    "Получена ли предоплата в размере " + txtPrepayment.Text + "?",
                    "Подтверждение предоплаты",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                    return;

                try
                {
                    DateTime date = DateTime.ParseExact(
                        cmbDate.Text,
                        "dd.MM.yyyy",
                        System.Globalization.CultureInfo.InvariantCulture);

                    // Пока форма была открыта, время мог занять другой клиент. Проверяем его ещё раз.
                    List<string> times = GetFreeTimes(date);

                    if (!times.Contains(cmbTime.Text))
                    {
                        MessageBox.Show("Выбранное время больше недоступно!");

                        // Обновляем варианты и оставляем форму открытой для повторного выбора.
                        cmbTime.Items.Clear();

                        foreach (string time in times)
                        {
                            cmbTime.Items.Add(time);
                        }

                        return;
                    }

                    // Для связей между таблицами берём идентификаторы выбранных записей.
                    int clientId = Convert.ToInt32(cmbClient.SelectedValue);
                    int serviceId = Convert.ToInt32(cmbService.SelectedValue);
                    int masterId = Convert.ToInt32(cmbMaster.SelectedValue);

                    DataRowView service = (DataRowView)cmbService.SelectedItem;

                    int duration = Convert.ToInt32(service["duration"]);
                    decimal price = Convert.ToDecimal(service["price"]);

                    // Суммы для новой сделки рассчитываем из цены услуги, без разбора текста с символом рубля.
                    decimal prepayment = Math.Round(price * 0.4m, 2);
                    decimal remaining = price - prepayment;

                    // Объединяем выбранную дату и время в одно значение для appointment_datetime.
                    DateTime appointment = date.Add(
                        TimeSpan.Parse(cmbTime.Text));

                    using var connection = Database.GetConnection();
                    connection.Open();

                    // Связанные изменения сохраняем одной транзакцией. До Commit их можно отменить.
                    using var transaction = connection.BeginTransaction();

                    // Перенос записи. Сохраняем ID сделки и ранее внесённую предоплату.
                    if (transferDealId.HasValue)
                    {
                        // Меняем только мастера и время посещения. Перенос доступен для запланированной сделки.
                        string transferQuery = @"UPDATE deals
                    SET id_master = @master,
                    appointment_datetime = @appointment
                    WHERE id_deal = @id
                    AND deal_status = 'Запланирована'";

                        using var transferCommand = new MySqlCommand(
                            transferQuery, connection, transaction);

                        transferCommand.Parameters.AddWithValue("@master", masterId);
                        transferCommand.Parameters.AddWithValue("@appointment", appointment);
                        transferCommand.Parameters.AddWithValue("@id", transferDealId.Value);

                        // Если запрос не затронул ни одной строки, отменяем операцию.
                        if (transferCommand.ExecuteNonQuery() == 0)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Не удалось перенести запись!");
                            return;
                        }

                        // Закрываем прежние напоминания, чтобы они не сработали по старой дате.
                        string closeQuery = @"UPDATE reminders
                        SET is_closed = 1
                        WHERE id_deal = @id";

                        using var closeCommand = new MySqlCommand(
                            closeQuery, connection, transaction);

                        closeCommand.Parameters.AddWithValue("@id", transferDealId.Value);
                        closeCommand.ExecuteNonQuery();

                        // Новое напоминание связываем с той же сделкой и назначаем за сутки до визита.
                        string newReminderQuery = @"INSERT INTO reminders
                        (id_deal, reminder_datetime, status, comment, is_closed)
                        VALUES (@id, @date, 'Ожидает подтверждения', '', 0)";

                        using var newReminderCommand = new MySqlCommand(
                            newReminderQuery, connection, transaction);

                        newReminderCommand.Parameters.AddWithValue("@id", transferDealId.Value);
                        newReminderCommand.Parameters.AddWithValue("@date", appointment.AddHours(-24));
                        newReminderCommand.ExecuteNonQuery();

                        // Сохраняем перенос вместе с изменениями напоминаний.
                        transaction.Commit();

                        MessageBox.Show("Запись успешно перенесена!");

                        DialogResult = DialogResult.OK;
                        Close();
                        // Завершаем обработчик, иначе следующий INSERT создаст дубликат сделки.
                        return;
                    }

                    // Новая сделка. При создании полученная сумма равна предоплате.
                    string query = @"INSERT INTO deals
                 (id_leads, id_service, id_master,
                  appointment_datetime, duration, price,
                  prepayment, remaining_payment, paid_amount,
                  deal_status, payment_status, cancel_reason)
                 VALUES
                 (@client, @service, @master,
                  @appointment, @duration, @price,
                  @prepayment, @remaining, @prepayment,
                  'Запланирована', 'Предоплата внесена', '')";

                    using var command = new MySqlCommand(
                        query, connection, transaction);

                    // Передаём значения формы в параметры SQL-запроса.
                    command.Parameters.AddWithValue("@client", clientId);
                    command.Parameters.AddWithValue("@service", serviceId);
                    command.Parameters.AddWithValue("@master", masterId);
                    command.Parameters.AddWithValue("@appointment", appointment);
                    command.Parameters.AddWithValue("@duration", duration);
                    command.Parameters.AddWithValue("@price", price);
                    command.Parameters.AddWithValue("@prepayment", prepayment);
                    command.Parameters.AddWithValue("@remaining", remaining);

                    command.ExecuteNonQuery();

                    // Получаем ID, который MySQL присвоил новой сделке. Он нужен для напоминания.
                    long dealId = command.LastInsertedId;

                    // Меняем статус только у того лида, на которого оформили сделку.
                    string leadQuery = @"UPDATE leads
                     SET status = 'Клиент'
                     WHERE id_leads = @client";

                    using var leadCommand = new MySqlCommand(
                        leadQuery, connection, transaction);

                    leadCommand.Parameters.AddWithValue("@client", clientId);

                    leadCommand.ExecuteNonQuery();

                    // Напоминание создаём сразу. Время его показа — за 24 часа до посещения.
                    DateTime reminderDate = appointment.AddHours(-24);

                    string reminderQuery = @"INSERT INTO reminders
                         (id_deal, reminder_datetime,
                          status, comment, is_closed)
                         VALUES
                         (@deal, @date,
                          'Ожидает подтверждения', '', 0)";

                    using var reminderCommand = new MySqlCommand(
                        reminderQuery, connection, transaction);

                    // Поле id_deal связывает напоминание с только что созданной сделкой.
                    reminderCommand.Parameters.AddWithValue("@deal", dealId);
                    reminderCommand.Parameters.AddWithValue("@date", reminderDate);

                    reminderCommand.ExecuteNonQuery();

                    // Подтверждаем все три изменения вместе — сделку, статус лида и напоминание.
                    transaction.Commit();

                    MessageBox.Show("Сделка успешно создана!");

                    // Сообщаем окну, из которого открыли форму, что запись сохранена.
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Ошибка сохранения сделки: " + ex.Message);
                }
            };

            // Настраиваем форму переноса при её создании, до нажатия кнопки сохранения.
            if (transferDealId.HasValue)
            {
                Text = "Перенос записи";
                title.Text = "Перенос записи";

                btnSave.Text = "Перенести запись";
                btnSave.Enabled = true;

                // Если кнопка отключена, сохраняем бордовый фон и белую надпись.
                btnSave.Paint += (sender, e) =>
                {
                    if (!btnSave.Enabled)
                    {
                        e.Graphics.Clear(burgundy);

                        TextRenderer.DrawText(
                            e.Graphics,
                            btnSave.Text,
                            btnSave.Font,
                            btnSave.ClientRectangle,
                            Color.White,
                            TextFormatFlags.HorizontalCenter |
                            TextFormatFlags.VerticalCenter);
                    }
                };

                // При переносе сотрудник может сменить мастера, дату и время. Клиент и услуга остаются прежними.
                cmbClient.Enabled = false;
                cmbService.Enabled = false;

                // При первом показе формы загружаем исходную сделку по переданному ID.
                Shown += (sender, e) =>
                {
                    try
                    {
                        using var connection = Database.GetConnection();
                        connection.Open();

                        // Имя и телефон берём из leads, название услуги — из services.
                        // Цена и длительность берутся из самой сделки.
                        string query = @"SELECT d.id_leads, l.full_name,
                             l.phone, d.id_service,
                             s.service_name, d.price, d.duration
                             FROM deals d
                             JOIN leads l ON d.id_leads = l.id_leads
                             JOIN services s ON d.id_service = s.id_service
                             WHERE d.id_deal = @id
                             AND d.deal_status = 'Запланирована'";

                        using var command = new MySqlCommand(query, connection);

                        command.Parameters.AddWithValue("@id", transferDealId.Value);

                        using var reader = command.ExecuteReader();

                        DataTable data = new DataTable();
                        data.Load(reader);

                        // Если запланированная сделка не найдена, закрываем форму переноса.
                        if (data.Rows.Count == 0)
                        {
                            MessageBox.Show("Запись недоступна для переноса!");
                            Close();
                            return;
                        }

                        // Заполняем оба списка данными исходной записи. Для клиента используем отдельную копию таблицы.
                        cmbClient.DataSource = data.Copy();
                        cmbClient.SelectedIndex = 0;

                        cmbService.DataSource = data;
                        cmbService.SelectedIndex = 0;
                    }
                    catch (MySqlException)
                    {
                        MessageBox.Show("Не удалось загрузить сделку!");
                        Close();
                    }
                };
            }
        }
    }
}