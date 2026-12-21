using System;
using MySqlConnector;

namespace StudioCRM
{
    // Общий класс подключения к базе данных MySQL
    public static class Database
    {
        // Метод создания и возвращения объекта подключения
        public static MySqlConnection GetConnection()
        {
            // Формирование строки подключения к базе данных
            var builder = new MySqlConnectionStringBuilder
            {
                // Адрес локального сервера MySQL
                Server = "127.0.0.1",

                // Порт подключения к серверу
                Port = 3307,

                // Название базы данных CRM-системы
                Database = "studio_crm",

                // Имя пользователя базы данных
                UserID = "studio_app",

                // Получение пароля из переменной окружения Windows
                // При отсутствии переменной используется пустая строка
                Password = Environment.GetEnvironmentVariable(
                    "STUDIOCRM_DB_PASSWORD",
                    EnvironmentVariableTarget.User
                ) ?? ""
            };

            // Создание и возврат объекта подключения
            // с указанными параметрами
            return new MySqlConnection(
                builder.ConnectionString
            );
        }
    }
}