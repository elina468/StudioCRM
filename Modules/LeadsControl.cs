using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using MySqlConnector;
using System.Collections.Generic;

namespace StudioCRM.Modules
{
    // Модуль управления лидами
    public class LeadsControl : UserControl
    {
        public LeadsControl()
        {
            // Основная цветовая палитра модуля
            BackColor = ColorTranslator.FromHtml("#FFFDFC");

            Color burgundy = ColorTranslator.FromHtml("#7A1F2B");
            Color muted = ColorTranslator.FromHtml("#6E6464");

            // Заголовок раздела
            Label title = new Label();

            title.Text = "Лиды";
            title.Font = new Font("Segoe UI", 30, FontStyle.Bold);
            title.ForeColor = burgundy;
            title.Location = new Point(20, 10);
            title.AutoSize = true;

            Controls.Add(title);

            // Метод закругления элементов интерфейса
            void RoundElement(Control control)
            {
                // Определение диаметра закругления
                int diameter = Math.Min(control.Width, control.Height);

                // Проверка размеров элемента
                if (diameter <= 0)
                    return;

                using GraphicsPath path = new GraphicsPath();

                // Формирование левой и правой дуги
                path.AddArc(0, 0, diameter, diameter, 90, 180);

                path.AddArc(
                    control.Width - diameter, 0,
                    diameter, diameter, 270, 180);

                path.CloseFigure();

                // Применение полученной формы к элементу
                control.Region = new Region(path);
            }

            // Кнопка создания нового лида
            Button btnCreateLead = new Button();

            btnCreateLead.Text = "Создать лид";
            btnCreateLead.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnCreateLead.ForeColor = Color.White;
            btnCreateLead.BackColor = burgundy;

            btnCreateLead.FlatStyle = FlatStyle.Flat;
            btnCreateLead.FlatAppearance.BorderSize = 0;
            btnCreateLead.Cursor = Cursors.Hand;
            btnCreateLead.UseVisualStyleBackColor = false;

            Controls.Add(btnCreateLead);

            // Создание панели поиска
            Panel searchPanel = new Panel();

            searchPanel.BackColor = Color.White;

            Controls.Add(searchPanel);

            // Поле поиска клиента по номеру телефона
            TextBox searchBox = new TextBox();

            searchBox.Font = new Font("Segoe UI", 12);
            searchBox.ForeColor = burgundy;
            searchBox.BackColor = Color.White;
            searchBox.BorderStyle = BorderStyle.None;
            searchBox.PlaceholderText = "Поиск по номеру телефона";

            searchPanel.Controls.Add(searchBox);

            // Отрисовка закруглённой рамки поисковой строки
            searchPanel.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int w = searchPanel.Width - 2;
                int h = searchPanel.Height - 2;

                // Проверка допустимых размеров панели
                if (w < h || h <= 0)
                    return;

                using GraphicsPath path = new GraphicsPath();

                path.AddArc(1, 1, h, h, 90, 180);
                path.AddArc(w - h + 1, 1, h, h, 270, 180);
                path.CloseFigure();

                using Pen border = new Pen(burgundy, 1);
                e.Graphics.DrawPath(border, path);

                // Отрисовка значка лупы
                using Pen iconPen = new Pen(muted, 2);

                int y = searchPanel.Height / 2 - 9;

                e.Graphics.DrawEllipse(iconPen, 20, y, 16, 16);
                e.Graphics.DrawLine(iconPen, 33, y + 13, 40, y + 20);
            };

            // Кнопка перехода в архив
            Button btnArchive = new Button();

            btnArchive.Text = "Архив";
            btnArchive.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnArchive.ForeColor = burgundy;
            btnArchive.BackColor = Color.White;

            btnArchive.FlatStyle = FlatStyle.Flat;
            btnArchive.FlatAppearance.BorderSize = 0;
            btnArchive.Cursor = Cursors.Hand;
            btnArchive.UseVisualStyleBackColor = false;

            Controls.Add(btnArchive);

            // Отрисовка закруглённой рамки кнопки архива
            btnArchive.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int w = btnArchive.Width - 2;
                int h = btnArchive.Height - 2;

                if (w < h || h <= 0)
                    return;

                using GraphicsPath path = new GraphicsPath();

                path.AddArc(1, 1, h, h, 90, 180);
                path.AddArc(w - h + 1, 1, h, h, 270, 180);
                path.CloseFigure();

                using Pen pen = new Pen(burgundy, 1);
                e.Graphics.DrawPath(pen, path);
            };

            // Подзаголовок раздела
            Label subtitle = new Label();

            subtitle.Text = "Потенциальные и действующие клиенты";
            subtitle.Font = new Font("Segoe UI", 11);
            subtitle.ForeColor = muted;
            subtitle.Location = new Point(24, 75);
            subtitle.AutoSize = true;

            Controls.Add(subtitle);

            // Создание таблицы для отображения лидов
            DataGridView leadsTable = new DataGridView();

            leadsTable.BackgroundColor = BackColor;
            leadsTable.BorderStyle = BorderStyle.None;
            leadsTable.GridColor = burgundy;

            // Запрет редактирования данных непосредственно в таблице
            leadsTable.ReadOnly = true;

            // Запрет добавления и удаления строк вручную
            leadsTable.AllowUserToAddRows = false;
            leadsTable.AllowUserToDeleteRows = false;

            // Запрет изменения размеров строк и столбцов пользователем
            leadsTable.AllowUserToResizeRows = false;
            leadsTable.AllowUserToResizeColumns = false;

            // Скрытие заголовков строк
            leadsTable.RowHeadersVisible = false;

            // Запрет одновременного выделения нескольких записей
            leadsTable.MultiSelect = false;

            // Автоматическое заполнение доступной ширины таблицы
            leadsTable.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Настройка границ ячеек
            leadsTable.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            leadsTable.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            leadsTable.EnableHeadersVisualStyles = false;

            // Оформление заголовков таблицы
            leadsTable.ColumnHeadersHeight = 45;

            leadsTable.ColumnHeadersDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#E7D6D1");

            leadsTable.ColumnHeadersDefaultCellStyle.ForeColor =
                burgundy;

            leadsTable.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            leadsTable.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Оформление строк таблицы
            leadsTable.RowTemplate.Height = 50;

            leadsTable.DefaultCellStyle.BackColor = BackColor;
            leadsTable.DefaultCellStyle.ForeColor = burgundy;

            leadsTable.DefaultCellStyle.Font =
                new Font("Segoe UI", 12);

            // Цвет выделенной ячейки
            leadsTable.DefaultCellStyle.SelectionBackColor =
                ColorTranslator.FromHtml("#F1E5E1");

            leadsTable.DefaultCellStyle.SelectionForeColor =
                burgundy;

            // Выравнивание содержимого ячеек по центру
            leadsTable.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            Controls.Add(leadsTable);

            // Создание столбцов таблицы
            leadsTable.Columns.Add("id_leads", "ID");
            leadsTable.Columns.Add("full_name", "ФИО");
            leadsTable.Columns.Add("phone", "Телефон");
            leadsTable.Columns.Add("contact_method", "Способ связи");
            leadsTable.Columns.Add("status", "Статус");
            leadsTable.Columns.Add("actions", "Действия");

            // Распределение ширины между столбцами
            leadsTable.Columns[0].FillWeight = 7;
            leadsTable.Columns[1].FillWeight = 24;
            leadsTable.Columns[2].FillWeight = 21;
            leadsTable.Columns[3].FillWeight = 21;
            leadsTable.Columns[4].FillWeight = 16;
            leadsTable.Columns[5].FillWeight = 11;

            // Отключение сортировки при нажатии на заголовки
            foreach (DataGridViewColumn column in leadsTable.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Отрисовка цветных плашек статусов
            leadsTable.CellPainting += (sender, e) =>
            {
                // Обрабатываем только ячейки столбца «Статус»
                if (e.RowIndex < 0 || e.ColumnIndex != 4)
                    return;

                // Получение текущего статуса клиента
                string status = Convert.ToString(e.Value) ?? "";

                Color color;

                // Выбор цвета в зависимости от статуса
                if (status == "Новый")
                    color = ColorTranslator.FromHtml("#D5E6CF");

                else if (status == "Клиент")
                    color = ColorTranslator.FromHtml("#F2DFCC");

                else
                    return;

                // Определение размеров плашки
                int width = Math.Min(110, e.CellBounds.Width - 10);
                int height = 28;

                if (width < height)
                    return;

                e.PaintBackground(e.CellBounds, true);

                // Расположение плашки по центру ячейки
                int x = e.CellBounds.X + (e.CellBounds.Width - width) / 2;
                int y = e.CellBounds.Y + (e.CellBounds.Height - height) / 2;

                using var brush = new SolidBrush(color);

                // Формирование закруглённой плашки
                e.Graphics.FillEllipse(brush, x, y, height, height);

                e.Graphics.FillRectangle(
                    brush, x + height / 2, y, width - height, height);

                e.Graphics.FillEllipse(
                    brush, x + width - height, y, height, height);

                // Отображение названия статуса
                TextRenderer.DrawText(
                    e.Graphics,
                    status,
                    leadsTable.Font,
                    new Rectangle(x, y, width, height),
                    Color.Black,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);

                // Отключение стандартной отрисовки обработанной ячейки
                e.Handled = true;
            };

            // Создание контекстного меню действий с клиентом
            ContextMenuStrip actionsMenu = new ContextMenuStrip();

            actionsMenu.Font = new Font("Segoe UI", 11);
            actionsMenu.BackColor = Color.White;
            actionsMenu.ForeColor = burgundy;

            actionsMenu.Items.Add("Открыть карточку");
            actionsMenu.Items.Add("Редактировать");
            actionsMenu.Items.Add("История сделок");
            actionsMenu.Items.Add("Переместить в архив");

            // Открытие карточки клиента для просмотра
            actionsMenu.Items[0].Click += (sender, e) =>
            {
                // Проверка наличия выбранной строки
                if (leadsTable.CurrentRow == null)
                    return;

                // Получение идентификатора выбранного лида
                int id = Convert.ToInt32(
                    leadsTable.CurrentRow.Cells["id_leads"].Value);

                // Передача идентификатора в форму просмотра
                using var form = new LeadForm(id);

                form.ShowDialog(this);
            };

            // Открытие меню при нажатии на многоточие
            leadsTable.CellClick += (sender, e) =>
            {
                // Проверка нажатия на столбец «Действия»
                if (e.RowIndex >= 0 && e.ColumnIndex == 5)
                {
                    // Установка текущей ячейки выбранной строки
                    leadsTable.CurrentCell =
                        leadsTable.Rows[e.RowIndex].Cells[5];

                    // Отображение меню рядом с курсором
                    actionsMenu.Show(Cursor.Position);
                }
            };

            // Счётчик отображаемых записей
            Label countLabel = new Label();

            countLabel.Text = "Всего записей: —";
            countLabel.Font = new Font("Segoe UI", 11);
            countLabel.ForeColor = muted;
            countLabel.AutoSize = true;

            Controls.Add(countLabel);

            // Определение текущего режима отображения
            // false — активные клиенты
            // true — архивные клиенты
            bool showArchive = false;

            // Метод загрузки лидов из базы данных
            void LoadLeads()
            {
                try
                {
                    // Подключение к базе данных
                    using var connection = Database.GetConnection();
                    connection.Open();

                    // Получение списка клиентов с учётом
                    // режима архива и введённого номера телефона
                    string query = @"SELECT id_leads, full_name, phone,
                                     contact_method, status
                                     FROM leads
                                     WHERE is_archived = @archived
                                     AND phone LIKE @phone
                                     ORDER BY id_leads";

                    // Создание команды для выполнения запроса
                    using var command = new MySqlCommand(query, connection);

                    // Передача признака архивной записи
                    command.Parameters.AddWithValue(
                        "@archived", showArchive ? 1 : 0);

                    // Поиск по полному номеру телефона или его части
                    command.Parameters.AddWithValue(
                        "@phone", "%" + searchBox.Text.Trim() + "%");

                    // Выполнение SQL-запроса
                    using var reader = command.ExecuteReader();

                    // Создание временного списка для хранения
                    // полученных из базы данных записей
                    List<object[]> rows = new List<object[]>();

                    // Последовательное чтение всех найденных записей
                    while (reader.Read())
                    {
                        rows.Add(new object[]
                        {
                            reader["id_leads"],
                            reader["full_name"],
                            reader["phone"],
                            reader["contact_method"],
                            reader["status"],
                            "..."
                        });
                    }

                    // Очистка предыдущего содержимого таблицы
                    leadsTable.Rows.Clear();

                    // Добавление полученных записей в таблицу
                    foreach (object[] row in rows)
                    {
                        leadsTable.Rows.Add(row);
                    }

                    // Обновление количества отображаемых записей
                    countLabel.Text = "Всего записей: " + leadsTable.Rows.Count;
                }
                catch (MySqlException)
                {
                    // Обработка ошибок загрузки данных
                    MessageBox.Show(
                        "Не удалось загрузить список клиентов. Проверьте подключение к базе данных.");
                }
            }

            // Метод расположения элементов интерфейса
            void LayoutLeads()
            {
                // Проверка минимальной ширины раздела
                if (Width < 500)
                    return;

                // Расположение кнопки создания лида
                btnCreateLead.SetBounds(
                    Width - 240, 10, 220, 60);

                RoundElement(btnCreateLead);

                // Поисковая строка занимает 62% ширины раздела
                searchPanel.SetBounds(
                    24, 115, (int)(Width * 0.62), 50);

                // Выравнивание поля ввода внутри поисковой панели
                searchBox.SetBounds(
                    55,
                    (searchPanel.Height - searchBox.PreferredHeight) / 2,
                    searchPanel.Width - 75,
                    searchBox.PreferredHeight);

                // Расположение кнопки архива
                btnArchive.SetBounds(
                    Width - 145, 110, 125, 60);

                // Обновление внешнего вида элементов
                searchPanel.Invalidate();
                btnArchive.Invalidate();

                // Расположение таблицы с учётом размеров окна
                leadsTable.SetBounds(
                    24, 210,
                    Width - 44,
                    Math.Max(0, Height - 265));

                // Расположение счётчика под таблицей
                countLabel.Location = new Point(
                    24, Height - 35);
            }

            // Перерасчёт расположения элементов при изменении размера окна
            Resize += (sender, e) => LayoutLeads();

            // Первоначальное расположение элементов
            LayoutLeads();

            // Обновление списка клиентов при открытии раздела
            // Позволяет отобразить изменённые статусы после создания сделок
            VisibleChanged += (sender, e) =>
            {
                if (Visible)
                {
                    LoadLeads();
                }
            };

            // Автоматический поиск при изменении текста поисковой строки
            searchBox.TextChanged += (sender, e) =>
            {
                LoadLeads();
            };

            // Открытие формы создания нового лида
            btnCreateLead.Click += (sender, e) =>
            {
                // Создание формы без передачи идентификатора
                using var form = new LeadForm();

                // Обновление списка после успешного сохранения
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    searchBox.Clear();
                    LoadLeads();
                }
            };

            // Редактирование выбранного клиента
            actionsMenu.Items[1].Click += (sender, e) =>
            {
                // Проверка наличия выбранной записи
                if (leadsTable.CurrentRow == null)
                    return;

                // Получение идентификатора клиента
                int id = Convert.ToInt32(
                    leadsTable.CurrentRow.Cells["id_leads"].Value);

                // Передача ID клиента и разрешения на редактирование
                using var form = new LeadForm(id, true);

                // Обновление таблицы после сохранения изменений
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadLeads();
                }
            };

            // Архивирование и восстановление клиента
            actionsMenu.Items[3].Click += (sender, e) =>
            {
                if (leadsTable.CurrentRow == null)
                    return;

                // Получение идентификатора выбранного клиента
                int id = Convert.ToInt32(
                    leadsTable.CurrentRow.Cells["id_leads"].Value);

                try
                {
                    // Подключение к базе данных
                    using var connection = Database.GetConnection();
                    connection.Open();

                    string query;

                    // Выбор действия в зависимости от открытого списка
                    if (showArchive)
                    {
                        // Восстановление клиента из архива
                        query = "UPDATE leads SET is_archived = 0 WHERE id_leads = @id";
                    }
                    else
                    {
                        // Перемещение клиента в архив
                        // Данные клиента и связи со сделками сохраняются
                        query = "UPDATE leads SET is_archived = 1 WHERE id_leads = @id";
                    }

                    using var command = new MySqlCommand(query, connection);

                    // Передача идентификатора клиента в SQL-запрос
                    command.Parameters.AddWithValue("@id", id);

                    // Выполнение запроса изменения данных
                    command.ExecuteNonQuery();

                    // Вывод сообщения о результате операции
                    if (showArchive)
                    {
                        MessageBox.Show("Клиент восстановлен!");
                    }
                    else
                    {
                        MessageBox.Show("Клиент перемещён в архив!");
                    }

                    // Обновление списка после изменения признака архива
                    LoadLeads();
                }
                catch (MySqlException)
                {
                    // Обработка ошибки при изменении данных
                    MessageBox.Show("Не удалось архивировать клиента!");
                }
            };

            // Переключение между основным списком и архивом
            btnArchive.Click += (sender, e) =>
            {
                // Изменение текущего режима на противоположный
                showArchive = !showArchive;

                if (showArchive)
                {
                    // Настройка кнопок при открытии архива
                    btnArchive.Text = "Назад";
                    actionsMenu.Items[3].Text = "Восстановить";
                }
                else
                {
                    // Настройка кнопок при возвращении в основной список
                    btnArchive.Text = "Архив";
                    actionsMenu.Items[3].Text = "Переместить в архив";
                }

                // Загрузка записей в зависимости от выбранного режима
                LoadLeads();
            };
        }
    }
}