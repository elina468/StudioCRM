using System;
using System.Drawing;
using System.Windows.Forms;
using MySqlConnector;

namespace StudioCRM.Modules
{
    // Форма просмотра информации о сделке
    public class DealDetailsForm : Form
    {
        // Получение идентификатора выбранной сделки
        public DealDetailsForm(int dealId)
        {
            Color burgundy = ColorTranslator.FromHtml("#7A1F2B");

            // Настройка внешнего вида окна
            Text = "Карточка сделки";
            ClientSize = new Size(650, 600);
            BackColor = ColorTranslator.FromHtml("#FFFDFC");
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            // Заголовок с номером выбранной сделки
            Label title = new Label();
            title.Text = "Сделка № " + dealId;
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = burgundy;
            title.Location = new Point(25, 15);
            title.AutoSize = true;

            Controls.Add(title);

            // Создание области для отображения информации о сделке
            Label details = new Label();
            details.Font = new Font("Segoe UI", 12);
            details.ForeColor = burgundy;
            details.Location = new Point(30, 85);
            details.MaximumSize = new Size(590, 0);
            details.AutoSize = true;

            Controls.Add(details);

            // Загрузка информации о выбранной сделке
            try
            {
                // Подключение к базе данных
                using var connection = Database.GetConnection();
                connection.Open();

                // Получение данных сделки из таблицы deals
                // JOIN объединяет данные клиента, услуги и мастера
                // AS позволяет различать имена клиента и мастера
                // WHERE ограничивает поиск выбранной сделкой
                string query = @"SELECT d.*, l.full_name AS client,
                     l.phone, s.service_name,
                     m.full_name AS master
                     FROM deals d
                     JOIN leads l ON d.id_leads = l.id_leads
                     JOIN services s ON d.id_service = s.id_service
                     JOIN masters m ON d.id_master = m.id_master
                     WHERE d.id_deal = @id";

                // Создание команды для выполнения SQL-запроса
                using var command = new MySqlCommand(query, connection);

                // Передача идентификатора выбранной сделки
                command.Parameters.AddWithValue("@id", dealId);

                // Выполнение запроса и получение результата
                using var reader = command.ExecuteReader();

                // Проверка наличия сделки в базе данных
                if (reader.Read())
                {
                    // Формирование содержимого карточки сделки
                    details.Text =

                        // Контактные данные клиента
                        "Клиент: " + reader["client"] + "\n" +
                        "Телефон: " + reader["phone"] + "\n\n" +

                        // Информация о записи на услугу
                        "Услуга: " + reader["service_name"] + "\n" +
                        "Мастер: " + reader["master"] + "\n" +
                        "Дата и время: " + reader["appointment_datetime"] + "\n" +
                        "Длительность: " + reader["duration"] + " мин.\n\n" +

                        // Информация о стоимости и оплате
                        "Стоимость: " + reader["price"] + " ₽\n" +
                        "Предоплата: " + reader["prepayment"] + " ₽\n" +
                        "Получено: " + reader["paid_amount"] + " ₽\n" +
                        "Остаток к оплате: " + reader["remaining_payment"] + " ₽\n\n" +

                        // Текущее состояние сделки
                        "Статус сделки: " + reader["deal_status"] + "\n" +
                        "Статус оплаты: " + reader["payment_status"] + "\n" +
                        "Причина отмены: " + reader["cancel_reason"];
                }
                else
                {
                    // Запрос не вернул данные о сделке
                    details.Text = "Сделка не найдена!";
                }
            }

            // Обработка ошибок подключения и выполнения SQL-запроса
            catch (MySqlException)
            {
                details.Text = "Не удалось загрузить информацию о сделке!";
            }
        }
    }
}