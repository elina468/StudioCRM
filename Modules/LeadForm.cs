using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Text.RegularExpressions;
using MySqlConnector;

namespace StudioCRM.Modules
{
    // Одна форма для создания, просмотра и редактирования карточки лида.
    public class LeadForm : Form
    {
        // Без ID создаём лида. Если ID передан, editMode определяет, можно ли менять данные.
        public LeadForm(int? leadId = null, bool editMode = false)
        {
            // Настройки окна для нового лида
            Text = "Создание нового лида";

            Size = new Size(500, 450);

            StartPosition = FormStartPosition.CenterParent;

            BackColor = ColorTranslator.FromHtml("#F7F3EF");

            FormBorderStyle = FormBorderStyle.FixedDialog;

            MaximizeBox = false;
            MinimizeBox = false;

            Color burgundy = ColorTranslator.FromHtml("#7A1F2B");

            // Размещаем подписи полей друг под другом. Параметр y задаёт отступ сверху.
            void AddLabel(string text, int y)
            {
                Label label = new Label();

                label.Text = text;
                label.Font = new Font("Segoe UI", 12);
                label.ForeColor = burgundy;
                label.Location = new Point(30, y);
                label.AutoSize = true;

                Controls.Add(label);
            }

            // Создаём поле и возвращаем его, чтобы затем читать или заполнять текст.
            TextBox CreateTextBox(int y)
            {
                TextBox textBox = new TextBox();

                textBox.Font = new Font("Segoe UI", 13);
                textBox.Location = new Point(30, y);
                textBox.Width = 420;

                Controls.Add(textBox);

                return textBox;
            }

            // Контактные данные клиента
            AddLabel("ФИО клиента", 25);
            TextBox txtFullName = CreateTextBox(55);

            AddLabel("Номер телефона", 115);
            TextBox txtPhone = CreateTextBox(145);

            AddLabel("Предпочтительный способ связи", 205);

            ComboBox cmbContactMethod = new ComboBox();

            cmbContactMethod.Font = new Font("Segoe UI", 13);
            cmbContactMethod.Location = new Point(30, 235);
            cmbContactMethod.Width = 420;

            // Способ связи выбирают из списка. Ввод произвольного текста отключён.
            cmbContactMethod.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbContactMethod.Items.AddRange(new string[]
            {
                 "Телефон",
                 "WhatsApp",
                 "Telegram"
            });

            Controls.Add(cmbContactMethod);

            // Кнопки сохранения и отмены
            Button btnSave = new Button();

            btnSave.Text = "Сохранить";
            btnSave.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSave.BackColor = burgundy;
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Size = new Size(200, 50);
            btnSave.Location = new Point(30, 325);
            btnSave.Cursor = Cursors.Hand;

            Controls.Add(btnSave);

            Button btnCancel = new Button();

            btnCancel.Text = "Отмена";
            btnCancel.Font = new Font("Segoe UI", 12);
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = burgundy;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderColor = burgundy;
            btnCancel.Size = new Size(200, 50);
            btnCancel.Location = new Point(250, 325);
            btnCancel.Cursor = Cursors.Hand;

            Controls.Add(btnCancel);

            // Закрываем форму без записи изменений в базу.
            btnCancel.Click += (sender, e) =>
            {
                Close();
            };

            // Для новой карточки Enter сохраняет данные, Esc закрывает форму.
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            // Сохранение карточки
            btnSave.Click += (sender, e) =>
            {
                // При первой ошибке выводим подсказку и прерываем сохранение.
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Введите ФИО клиента!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Введите номер телефона!");
                    return;
                }

                // Индекс −1 означает, что способ связи ещё не выбран.
                if (cmbContactMethod.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите способ связи!");
                    return;
                }

                // Допускаем цифры, пробелы, скобки и дефисы. Плюс разрешён только в начале.
                if (!Regex.IsMatch(txtPhone.Text.Trim(), @"^\+?[0-9 ()-]+$"))
                {
                    MessageBox.Show("Номер телефона содержит недопустимые символы!");
                    return;
                }

                // Оставляем только цифры, чтобы оформление номера не влияло на поиск дубликатов.
                string phone = new string(
                txtPhone.Text.Where(char.IsDigit).ToArray());

                // После удаления разделителей должно остаться 11 цифр.
                if (phone.Length != 11)
                {
                    MessageBox.Show("Введите корректный номер телефона!");
                    return;
                }

                // Отклоняем номер, если первая цифра отличается и от 7, и от 8.
                if (!phone.StartsWith("7") && !phone.StartsWith("8"))
                {
                    MessageBox.Show("Номер телефона должен начинаться с +7 или 8!");
                    return;
                }

                // Заменяем начальную восьмёрку на семёрку. Остальные десять цифр сохраняем.
                if (phone.StartsWith("8"))
                {
                    phone = "7" + phone.Substring(1);
                }

                // Для поиска и сохранения используем один формат — +7 и десять цифр.
                phone = "+" + phone;

                try
                {
                    using var connection = Database.GetConnection();
                    connection.Open();

                    // Ищем номер среди всех лидов, включая архивные карточки.
                    string query = @"SELECT id_leads
                 FROM leads
                 WHERE phone = @phone";

                    // При редактировании исключаем текущую карточку из поиска.
                    // Так можно изменить способ связи, оставив прежний телефон.
                    if (leadId.HasValue)
                    {
                        query += " AND id_leads <> @id";
                    }

                    using var command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@phone", phone);

                    // Параметр @id нужен только при наличии условия id_leads <> @id.
                    if (leadId.HasValue)
                    {
                        command.Parameters.AddWithValue("@id", leadId.Value);
                    }

                    // Получаем ID найденной карточки. Если совпадений нет, результат равен null.
                    object? existingId = command.ExecuteScalar();

                    if (existingId != null)
                    {
                        // Проверяем, находится ли найденная карточка в архиве.
                        string archiveQuery = "SELECT is_archived FROM leads WHERE id_leads = @id";

                        using var archiveCommand = new MySqlCommand(archiveQuery, connection);

                        archiveCommand.Parameters.AddWithValue("@id", existingId);

                        int archived = Convert.ToInt32(archiveCommand.ExecuteScalar());

                        // При создании нового лида предлагаем восстановить архивную карточку с таким номером.
                        if (archived == 1 && !leadId.HasValue)
                        {
                            DialogResult restore = MessageBox.Show(
                                "Клиент находится в архиве. Восстановить его?",
                                "Архив",
                                MessageBoxButtons.YesNo);

                            if (restore == DialogResult.Yes)
                            {
                                // Возвращаем прежнюю карточку в активный список. Её ID и контакты сохраняются.
                                string restoreQuery = "UPDATE leads SET is_archived = 0 WHERE id_leads = @id";

                                using var restoreCommand = new MySqlCommand(restoreQuery, connection);

                                restoreCommand.Parameters.AddWithValue("@id", existingId);

                                restoreCommand.ExecuteNonQuery();

                                MessageBox.Show("Клиент восстановлен!");

                                DialogResult = DialogResult.OK;
                                Close();
                            }

                            // При любом ответе завершаем обработчик, чтобы не создавать вторую карточку.
                            return;
                        }
                        // Если номер занят, предлагаем открыть найденную карточку.
                        DialogResult answer = MessageBox.Show(
                            "Клиент с таким номером телефона уже существует!\n" +
                            "Открыть существующую карточку?",
                            "Обнаружен дубликат",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (answer == DialogResult.Yes)
                        {
                            // Передаём только ID, поэтому найденная карточка откроется в режиме просмотра.
                            using var existingForm =
                                new LeadForm(Convert.ToInt32(existingId));

                            existingForm.ShowDialog(this);
                        }

                        // При совпадении номера выходим до выполнения INSERT или UPDATE.
                        return;
                    }

                    string saveQuery;

                    // По наличию ID выбираем между изменением и добавлением записи.
                    if (leadId.HasValue)
                    {
                        // Меняем только контактные данные. Статус и признак архива остаются прежними.
                        saveQuery = @"UPDATE leads
                  SET full_name = @fullName,
                      phone = @phone,
                      contact_method = @contactMethod
                  WHERE id_leads = @id";
                    }
                    else
                    {
                        // Новый лид сразу попадает в активный список со статусом «Новый».
                        saveQuery = @"INSERT INTO leads
                  (full_name, phone, contact_method,
                   status, is_archived)
                  VALUES
                  (@fullName, @phone, @contactMethod,
                   'Новый', 0)";
                    }

                    using var saveCommand =
                        new MySqlCommand(saveQuery, connection);

                    // Передаём значения полей отдельно от текста SQL-запроса.
                    saveCommand.Parameters.AddWithValue(
                        "@fullName", txtFullName.Text.Trim());

                    saveCommand.Parameters.AddWithValue(
                        "@phone", phone);

                    saveCommand.Parameters.AddWithValue(
                        "@contactMethod", cmbContactMethod.Text);

                    // Для UPDATE указываем, какую именно карточку изменить.
                    if (leadId.HasValue)
                    {
                        saveCommand.Parameters.AddWithValue("@id", leadId.Value);
                    }

                    // Выполняем выбранный запрос — INSERT или UPDATE.
                    saveCommand.ExecuteNonQuery();

                    if (leadId.HasValue)
                    {
                        MessageBox.Show("Данные клиента успешно изменены!");
                    }
                    else
                    {
                        MessageBox.Show("Новый лид успешно создан!");
                    }

                    // Возвращаем вызывающему окну результат OK, чтобы оно могло обновить список.
                    DialogResult = DialogResult.OK;
                    Close();
                }

                catch (MySqlException ex)
                {
                    // Ошибка 1062 возникает при нарушении уникальности. Например, другой сотрудник
                    // мог сохранить тот же номер после нашей проверки.
                    if (ex.Number == 1062)
                    {
                        MessageBox.Show(
                            "Клиент с таким номером телефона уже существует!");
                    }
                    else
                    {
                        MessageBox.Show(
                            "Не удалось сохранить клиента. Повторите попытку.");
                    }
                }
            };
            // Если передан ID, настраиваем форму для существующей карточки.
            if (leadId.HasValue)
            {
                Text = "Карточка клиента";

                // В режиме просмотра блокируем изменение контактов и скрываем кнопку сохранения.
                txtFullName.ReadOnly = !editMode;
                txtPhone.ReadOnly = !editMode;
                cmbContactMethod.Enabled = editMode;

                btnSave.Visible = editMode;

                btnCancel.Text = editMode ? "Отмена" : "Закрыть";

                // При просмотре Enter закрывает окно, при редактировании — сохраняет изменения.
                AcceptButton = editMode ? btnSave : btnCancel;

                // При первом показе формы загружаем данные выбранного клиента.
                Shown += (sender, e) =>
                {
                    try
                    {
                        using var connection = Database.GetConnection();
                        connection.Open();

                        string query = @"SELECT full_name, phone,
                             contact_method, status
                             FROM leads
                             WHERE id_leads = @id";

                        using var command =
                            new MySqlCommand(query, connection);

                        command.Parameters.AddWithValue("@id", leadId.Value);

                        using var reader = command.ExecuteReader();

                        // По уникальному ID можно получить только одну карточку.
                        if (reader.Read())
                        {
                            txtFullName.Text = reader.GetString("full_name");
                            txtPhone.Text = reader.GetString("phone");

                            string contactMethod =
                                reader.GetString("contact_method");

                            // Если сохранённого способа связи нет в списке, добавляем его для отображения.
                            if (!cmbContactMethod.Items.Contains(contactMethod))
                            {
                                cmbContactMethod.Items.Add(contactMethod);
                            }

                            cmbContactMethod.SelectedItem = contactMethod;

                            // Номер карточки и статус лида показываем в заголовке окна.
                            Text = "Карточка клиента — ID " + leadId.Value
                                + " — " + reader.GetString("status");
                        }
                        else
                        {
                            // Если запись больше не существует, закрываем пустую карточку.
                            MessageBox.Show("Клиент не найден!");
                            Close();
                        }
                    }
                    catch (MySqlException)
                    {
                        MessageBox.Show("Не удалось загрузить карточку клиента!");
                        Close();
                    }
                };
            }
        }
    }
}