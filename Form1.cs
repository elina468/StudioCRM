using MySqlConnector;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudioCRM
{
    // Форма авторизации сотрудников
    public partial class LoginForm : Form
    {
        // Создание полей ввода логина, пароля и кнопки входа
        private TextBox txtLogin = new TextBox();
        private TextBox txtPassword = new TextBox();
        private Button btnLogin = new Button();

        // Конструктор формы авторизации
        public LoginForm()
        {
            // Инициализация компонентов формы
            InitializeComponent();

            // Создание пользовательского интерфейса
            CreateInterface();
        }

        // Метод создания интерфейса окна авторизации
        private void CreateInterface()
        {
            // Очистка ранее добавленных элементов формы
            Controls.Clear();

            // Основная цветовая палитра системы
            Color burgundy = ColorTranslator.FromHtml("#7A1F2B");
            Color background = ColorTranslator.FromHtml("#F7F3EF");
            Color card = ColorTranslator.FromHtml("#FFFDFC");
            Color dark = ColorTranslator.FromHtml("#2F2A2A");
            Color muted = ColorTranslator.FromHtml("#6E6464");
            Color border = ColorTranslator.FromHtml("#DDD3CD");

            // Настройка внешнего вида окна авторизации
            Text = "STUDIO — Авторизация";
            ClientSize = new Size(480, 540);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 11);

            // Центральная панель с элементами авторизации
            Panel panel = new Panel();

            panel.Size = new Size(380, 460);
            panel.Location = new Point(50, 40);
            panel.BackColor = card;

            Controls.Add(panel);

            // Создание логотипа STUDIO
            Label logo = new Label();

            logo.Text = "STUDIO";
            logo.Font = new Font(
                "Times New Roman", 36, FontStyle.Bold);
            logo.ForeColor = burgundy;
            logo.Size = new Size(380, 70);
            logo.Location = new Point(0, 20);
            logo.TextAlign = ContentAlignment.MiddleCenter;

            panel.Controls.Add(logo);

            // Разделительная линия
            Panel line = new Panel();

            line.BackColor = border;
            line.Size = new Size(310, 1);
            line.Location = new Point(35, 105);

            panel.Controls.Add(line);

            // Заголовок формы авторизации
            Label title = new Label();

            title.Text = "Вход в систему";
            title.Font = new Font(
                "Segoe UI", 19, FontStyle.Bold);
            title.ForeColor = burgundy;
            title.Size = new Size(380, 40);
            title.Location = new Point(0, 120);
            title.TextAlign = ContentAlignment.MiddleCenter;

            panel.Controls.Add(title);

            // Подсказка для пользователя
            Label description = new Label();

            description.Text =
                "Введите данные своей учётной записи";

            description.Font = new Font("Segoe UI", 10);
            description.ForeColor = muted;
            description.Size = new Size(380, 25);
            description.Location = new Point(0, 160);
            description.TextAlign =
                ContentAlignment.MiddleCenter;

            panel.Controls.Add(description);

            // Подпись поля логина
            Label lblLogin = new Label();

            lblLogin.Text = "Логин";
            lblLogin.ForeColor = dark;
            lblLogin.Location = new Point(35, 205);
            lblLogin.AutoSize = true;

            panel.Controls.Add(lblLogin);

            // Поле ввода логина сотрудника
            txtLogin.Location = new Point(35, 235);
            txtLogin.Size = new Size(310, 35);
            txtLogin.Font = new Font("Segoe UI", 12);
            txtLogin.PlaceholderText = "Введите логин";
            txtLogin.BorderStyle = BorderStyle.FixedSingle;

            panel.Controls.Add(txtLogin);

            // Подпись поля пароля
            Label lblPassword = new Label();

            lblPassword.Text = "Пароль";
            lblPassword.ForeColor = dark;
            lblPassword.Location = new Point(35, 285);
            lblPassword.AutoSize = true;

            panel.Controls.Add(lblPassword);

            // Поле ввода пароля сотрудника
            txtPassword.Location = new Point(35, 315);
            txtPassword.Size = new Size(310, 35);
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.PlaceholderText = "Введите пароль";

            // Скрытие символов вводимого пароля
            txtPassword.UseSystemPasswordChar = true;

            txtPassword.BorderStyle = BorderStyle.FixedSingle;

            panel.Controls.Add(txtPassword);

            // Настройка кнопки входа в систему
            btnLogin.Text = "Войти";
            btnLogin.Location = new Point(35, 380);
            btnLogin.Size = new Size(310, 45);
            btnLogin.BackColor = burgundy;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;

            // Изменение цвета кнопки при наведении курсора
            btnLogin.FlatAppearance.MouseOverBackColor =
                ColorTranslator.FromHtml("#5E1721");

            btnLogin.Font = new Font(
                "Segoe UI", 12, FontStyle.Bold);

            btnLogin.Cursor = Cursors.Hand;

            panel.Controls.Add(btnLogin);

            // Подключение обработчика нажатия кнопки входа
            btnLogin.Click += Login_Click;

            // Возможность авторизации при нажатии клавиши Enter
            AcceptButton = btnLogin;
        }

        // Обработчик нажатия кнопки «Войти»
        private void Login_Click(object sender, EventArgs e)
        {
            // Проверка заполнения полей логина и пароля
            // Поля не должны быть пустыми или содержать только пробелы
            if (string.IsNullOrWhiteSpace(txtLogin.Text)
                || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль!");

                // Прекращение выполнения авторизации
                return;
            }

            try
            {
                // Получение объекта подключения из класса Database
                using var connection = Database.GetConnection();

                // Открытие соединения с базой данных
                connection.Open();

                // Поиск учётной записи пользователя по логину
                string query = "SELECT * FROM users WHERE login = @login";

                // Создание команды для выполнения SQL-запроса
                MySqlCommand command = new MySqlCommand(query, connection);

                // Передача введённого логина через параметр запроса
                command.Parameters.AddWithValue("@login", txtLogin.Text);

                // Выполнение запроса и получение результата
                using var reader = command.ExecuteReader();

                // Проверка наличия пользователя в базе данных
                if (reader.Read())
                {
                    // Получение хеша пароля из таблицы users
                    string passwordHash = reader.GetString("password_hash");

                    // Проверка введённого пароля с помощью библиотеки BCrypt
                    // Результат проверки сохраняется в логической переменной
                    bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(
                        txtPassword.Text, passwordHash);

                    // Если введённый пароль верный
                    if (isPasswordCorrect)
                    {
                        // Получение ФИО сотрудника
                        string fullName = reader.GetString("full_name");

                        // Получение роли для разграничения прав доступа
                        string role = reader.GetString("role");

                        // Получение уникального идентификатора сотрудника
                        int userID = reader.GetInt32("id_user");

                        // Завершение чтения данных и закрытие соединения
                        reader.Close();
                        connection.Close();

                        // Создание главного окна и передача
                        // информации об авторизованном сотруднике
                        MainForm mainForm = new MainForm(fullName, role, userID);

                        // Скрытие окна авторизации
                        Hide();

                        // Открытие главного окна системы
                        mainForm.ShowDialog();

                        // Повторное отображение окна авторизации
                        // после закрытия главного окна
                        Show();
                    }
                    else
                    {
                        // Пользователь найден, но пароль введён неверно
                        MessageBox.Show("Неверный логин или пароль!");
                    }
                }
                else
                {
                    // Пользователь с указанным логином не найден
                    MessageBox.Show("Неверный логин или пароль!");
                }
            }

            // Обработка ошибок при работе с базой данных
            catch (MySqlException)
            {
                MessageBox.Show(
                    "Ошибка работы с базой данных. Повторите попытку.");
            }
        }

        // Обработчик события загрузки формы
        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}