using FreelancePlatform;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace main_freel
{
    public partial class MainForm : Form
    {
        private DataSet dataSet = new DataSet();
        private NpgsqlDataAdapter usersAdapter;
        private NpgsqlDataAdapter projectsAdapter;

        // Объявляем элементы управления
        private TabControl tabControl;
        private TabPage tabUsers;
        private TabPage tabProjects;
        private TabPage tabQuery;
        private TabPage tabStoredProc;

        private DataGridView usersGridView;
        private DataGridView projectsGridView;
        private DataGridView queryResultGridView;
        private DataGridView spResultGridView;

        private Button btnSaveUsers;
        private Button btnSaveProjects;
        private Button btnExecuteQuery;
        private Button btnCallStoredProcedure;
        private Button btnAddUser;

        private TextBox txtQuery;
        private TextBox txtStatus;
        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtPassword;

        private ComboBox cmbUserType;
        private Label lblUserType;
        private Label lblUsername;
        private Label lblEmail;
        private Label lblPassword;
        private Label lblStatus;
        private Label lblQuery;

        public MainForm()
        {
            // Инициализируем компоненты формы (этот метод создается автоматически)
            InitializeComponent();
            this.Load += MainForm_Load;
            // Создаем и настраиваем элементы управления
            InitializeControls();

            // Загружаем данные
            LoadData();
        }

        private void InitializeControls()
        {
            // Настройка основных свойств формы
            this.Text = "Фриланс Платформа";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Создаем и настраиваем TabControl
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            this.Controls.Add(tabControl);

            // Создаем вкладки
            tabUsers = new TabPage("Пользователи");
            tabProjects = new TabPage("Проекты");
            tabQuery = new TabPage("Запрос");
            tabStoredProc = new TabPage("Хранимая процедура");

            tabControl.TabPages.Add(tabUsers);
            tabControl.TabPages.Add(tabProjects);
            tabControl.TabPages.Add(tabQuery);
            tabControl.TabPages.Add(tabStoredProc);

            // Создаем DataGridView для пользователей
            usersGridView = new DataGridView();
            usersGridView.Dock = DockStyle.Fill;
            usersGridView.ReadOnly = false;
            tabUsers.Controls.Add(usersGridView);

            // Создаем DataGridView для проектов
            projectsGridView = new DataGridView();
            projectsGridView.Dock = DockStyle.Fill;
            projectsGridView.ReadOnly = false;
            tabProjects.Controls.Add(projectsGridView);

            // ===== ИСПРАВЛЕННЫЙ КОД ДЛЯ ВКЛАДКИ ЗАПРОСА =====

            // Сначала создаем элементы управления
            lblQuery = new Label();
            lblQuery.Text = "SQL запрос:";
            lblQuery.Location = new Point(10, 10);
            lblQuery.Size = new Size(100, 20);

            txtQuery = new TextBox();
            txtQuery.Location = new Point(10, 35);
            txtQuery.Size = new Size(500, 60);
            txtQuery.Multiline = true;

            btnExecuteQuery = new Button();
            btnExecuteQuery.Text = "Выполнить запрос";
            btnExecuteQuery.Location = new Point(520, 35);
            btnExecuteQuery.Size = new Size(120, 30);
            btnExecuteQuery.Click += btnExecuteQuery_Click;

            // Затем создаем DataGridView и отправляем на задний план
            queryResultGridView = new DataGridView();
            queryResultGridView.Dock = DockStyle.Fill;
            queryResultGridView.ReadOnly = true;

            // Добавляем элементы на вкладку в правильном порядке
            tabQuery.Controls.Add(queryResultGridView); // Сначала таблица (будет под всеми)
            tabQuery.Controls.Add(lblQuery);           // Затем элементы поверх
            tabQuery.Controls.Add(txtQuery);
            tabQuery.Controls.Add(btnExecuteQuery);

            queryResultGridView.SendToBack(); // Отправляем таблицу на задний план

            // ===== КОНЕЦ ИСПРАВЛЕННОГО КОДА =====

            // Создаем DataGridView для результатов хранимой процедуры
            spResultGridView = new DataGridView();
            spResultGridView.Dock = DockStyle.Fill;
            spResultGridView.ReadOnly = true;
            tabStoredProc.Controls.Add(spResultGridView);

            // Создаем кнопки для вкладки пользователей
            btnSaveUsers = new Button();
            btnSaveUsers.Text = "Сохранить пользователей";
            btnSaveUsers.Location = new Point(10, 10);
            btnSaveUsers.Size = new Size(150, 30);
            btnSaveUsers.Click += btnSaveUsers_Click;
            tabUsers.Controls.Add(btnSaveUsers);

            btnAddUser = new Button();
            btnAddUser.Text = "Добавить пользователя";
            btnAddUser.Location = new Point(170, 10);
            btnAddUser.Size = new Size(150, 30);
            btnAddUser.Click += btnAddUser_Click;
            tabUsers.Controls.Add(btnAddUser);

            // Создаем кнопку для вкладки проектов
            btnSaveProjects = new Button();
            btnSaveProjects.Text = "Сохранить проекты";
            btnSaveProjects.Location = new Point(10, 10);
            btnSaveProjects.Size = new Size(150, 30);
            btnSaveProjects.Click += btnSaveProjects_Click;
            tabProjects.Controls.Add(btnSaveProjects);

            // Создаем элементы для вкладки хранимой процедуры
            lblStatus = new Label();
            lblStatus.Text = "Статус проекта:";
            lblStatus.Location = new Point(10, 10);
            lblStatus.Size = new Size(100, 20);
            tabStoredProc.Controls.Add(lblStatus);

            txtStatus = new TextBox();
            txtStatus.Location = new Point(10, 35);
            txtStatus.Size = new Size(200, 20);
            tabStoredProc.Controls.Add(txtStatus);

            btnCallStoredProcedure = new Button();
            btnCallStoredProcedure.Text = "Вызвать процедуру";
            btnCallStoredProcedure.Location = new Point(220, 35);
            btnCallStoredProcedure.Size = new Size(120, 30);
            btnCallStoredProcedure.Click += btnCallStoredProcedure_Click;
            tabStoredProc.Controls.Add(btnCallStoredProcedure);

            // Создаем элементы для добавления пользователя
            lblUsername = new Label();
            lblUsername.Text = "Имя пользователя:";
            lblUsername.Location = new Point(10, 50);
            lblUsername.Size = new Size(120, 20);
            tabUsers.Controls.Add(lblUsername);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(130, 50);
            txtUsername.Size = new Size(150, 20);
            tabUsers.Controls.Add(txtUsername);

            lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(10, 80);
            lblEmail.Size = new Size(120, 20);
            tabUsers.Controls.Add(lblEmail);

            txtEmail = new TextBox();
            txtEmail.Location = new Point(130, 80);
            txtEmail.Size = new Size(150, 20);
            tabUsers.Controls.Add(txtEmail);

            lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Location = new Point(10, 110);
            lblPassword.Size = new Size(120, 20);
            tabUsers.Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(130, 110);
            txtPassword.Size = new Size(150, 20);
            txtPassword.PasswordChar = '*';
            tabUsers.Controls.Add(txtPassword);

            lblUserType = new Label();
            lblUserType.Text = "Тип пользователя:";
            lblUserType.Location = new Point(10, 140);
            lblUserType.Size = new Size(120, 20);
            tabUsers.Controls.Add(lblUserType);

            cmbUserType = new ComboBox();
            cmbUserType.Location = new Point(130, 140);
            cmbUserType.Size = new Size(150, 20);
            cmbUserType.Items.AddRange(new object[] { "Freelancer", "Client" });
            tabUsers.Controls.Add(cmbUserType);
        }

        private void LoadData()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    // Загрузка пользователей (отключенный режим)
                    usersAdapter = new NpgsqlDataAdapter("SELECT * FROM Users", conn);
                    var usersBuilder = new NpgsqlCommandBuilder(usersAdapter);
                    usersAdapter.Fill(dataSet, "Users");

                    // Загрузка проектов (отключенный режим)
                    projectsAdapter = new NpgsqlDataAdapter("SELECT * FROM Projects", conn);
                    var projectsBuilder = new NpgsqlCommandBuilder(projectsAdapter);
                    projectsAdapter.Fill(dataSet, "Projects");

                    // Привязка данных
                    usersGridView.DataSource = dataSet.Tables["Users"];
                    projectsGridView.DataSource = dataSet.Tables["Projects"];

                    // Настройка столбцов
                    ConfigureGridColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void ConfigureGridColumns()
        {
            // Настройка столбцов для Users
            usersGridView.Columns["Id"].ReadOnly = true;
            usersGridView.Columns["RegistrationDate"].ReadOnly = true;

            // Настройка столбцов для Projects
            projectsGridView.Columns["Id"].ReadOnly = true;
            projectsGridView.Columns["CreatedDate"].ReadOnly = true;

            // Добавление выпадающего списка для ClientId
            DataGridViewComboBoxColumn clientColumn = new DataGridViewComboBoxColumn();
            clientColumn.HeaderText = "Client";
            clientColumn.DataPropertyName = "ClientId";
            clientColumn.DisplayMember = "Username";
            clientColumn.ValueMember = "Id";

            // Создаем копию таблицы Users для привязки
            DataTable usersTable = dataSet.Tables["Users"].Copy();
            clientColumn.DataSource = usersTable;

            projectsGridView.Columns.Add(clientColumn);

            // Скрытие старого столбца ClientId
            projectsGridView.Columns["ClientId"].Visible = false;
        }

        private void btnSaveUsers_Click(object sender, EventArgs e)
        {
            try
            {
                usersAdapter.Update(dataSet, "Users");
                MessageBox.Show("Данные пользователей сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void btnSaveProjects_Click(object sender, EventArgs e)
        {
            try
            {
                projectsAdapter.Update(dataSet, "Projects");
                MessageBox.Show("Данные проектов сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void btnExecuteQuery_Click(object sender, EventArgs e)
        {
            // Подключенный режим с использованием DataReader
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(txtQuery.Text, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable resultTable = new DataTable();
                            resultTable.Load(reader);
                            queryResultGridView.DataSource = resultTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}");
            }
        }

        private void btnCallStoredProcedure_Click(object sender, EventArgs e)
        {
            // Отключенный режим с использованием хранимой процедуры
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    var adapter = new NpgsqlDataAdapter("get_projects_by_status", conn);
                    adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    adapter.SelectCommand.Parameters.AddWithValue("status_filter", NpgsqlTypes.NpgsqlDbType.Varchar, txtStatus.Text);

                    DataTable resultTable = new DataTable();
                    adapter.Fill(resultTable);
                    spResultGridView.DataSource = resultTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка вызова хранимой процедуры: {ex.Message}");
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                cmbUserType.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля");
                return;
            }

            // Добавление нового пользователя
            DataRow newRow = dataSet.Tables["Users"].NewRow();
            newRow["Username"] = txtUsername.Text;
            newRow["Email"] = txtEmail.Text;
            newRow["PasswordHash"] = HashPassword(txtPassword.Text);
            newRow["UserType"] = cmbUserType.SelectedItem.ToString();
            newRow["RegistrationDate"] = DateTime.Now;
            newRow["Rating"] = 0.0m;

            dataSet.Tables["Users"].Rows.Add(newRow);

            // Очистка полей после добавления
            txtUsername.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            cmbUserType.SelectedIndex = -1;

            MessageBox.Show("Пользователь добавлен. Не забудьте сохранить изменения!");
        }

        private string HashPassword(string password)
        {
            // Простая реализация хэширования (в реальном приложении используйте более надежные методы)
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            using (var hash = System.Security.Cryptography.SHA256.Create())
            {
                var hashedBytes = hash.ComputeHash(bytes);
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                //// Инициализация подключения к базе данных
                //DatabaseHelper.InitializeConnection();

                // Дополнительная настройка интерфейса при загрузке формы
                ConfigureUI();

                // Автоматическое выполнение начального запроса или загрузка данных
                LoadInitialData();

                // Установка фокуса на первую вкладку
                tabControl.SelectedIndex = 0;

                MessageBox.Show("Форма успешно загружена!", "Информация",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке формы: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureUI()
        {
            // Настройка внешнего вида DataGridView
            usersGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            projectsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            queryResultGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            spResultGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Установка заголовков для вкладок
            tabUsers.Text = "👥 Пользователи";
            tabProjects.Text = "📋 Проекты";
            tabQuery.Text = "🔍 Запросы";
            tabStoredProc.Text = "⚡ Хранимые процедуры";

            // Настройка шрифтов
            Font defaultFont = new Font("Segoe UI", 9);
            this.Font = defaultFont;

            // Установка значений по умолчанию для комбобокса
            if (cmbUserType.Items.Count > 0)
                cmbUserType.SelectedIndex = 0;
        }

        private void LoadInitialData()
        {
            // Автоматическая загрузка тестового запроса при старте
            txtQuery.Text = "SELECT * FROM Users WHERE UserType = 'Freelancer'";

            // Автоматическая установка статуса для тестирования
            txtStatus.Text = "Active";

            // Обновление статусной строки (если бы она была)
            // statusLabel.Text = "Готов к работе";
        }
    }
}