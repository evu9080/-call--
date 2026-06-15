using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using АРМ_оператор_call_центра.Models;


namespace АРМ_оператор_call_центра
{
    public partial class LoginForm : Form
    {
        private readonly CallCenterDBContext _context;
        public LoginForm()
        {
            InitializeComponent();
            _context = new CallCenterDBContext();
           
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string passwordHash = ComputeSha256Hash(password);
           



            // Объявили переменную ДО try, чтобы она была видна везде
            AuthOperatorResult authResult = null;


            try
            {
                var loginParam = new Microsoft.Data.SqlClient.SqlParameter("@Login", login);
                var hashParam = new Microsoft.Data.SqlClient.SqlParameter("@PasswordHash", passwordHash);


                authResult = _context.Set<AuthOperatorResult>()
                    .FromSqlRaw("EXEC sp_AuthOperator @Login, @PasswordHash", loginParam, hashParam)
                    .AsEnumerable()
                    .FirstOrDefault();

                // Логирование попытки
                var authLogEntry = new AuthLog
                {
                    OperatorId = authResult?.OperatorID,
                    LoginTry = login,
                    Success = authResult != null,
                    LoggedAt = DateTime.Now,
                    Ipaddress = "127.0.0.1"
                };
                _context.AuthLog.Add(authLogEntry);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обращении к базе данных: {ex.Message}",
                    "Системная ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Теперь проверяем результат
            if (authResult != null)
            {
                try
                {
                    // Создаём DTO
                    var dto = new OperatorDto
                    {
                        OperatorId = authResult.OperatorID,
                        LastName = authResult.LastName,
                        FirstName = authResult.FirstName,
                        Patronymic = authResult.Patronymic,
                        Login = authResult.Login,
                        RoleId = authResult.RoleID,
                        RoleName = authResult.RoleName
                    };

                    // Переход к главной форме
                    this.Hide();
                    MainForm mainForm = new MainForm(dto);
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии главной формы: {ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Show(); // показать снова форму логина, если её скрыли
                }
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль, либо учётная запись заблокирована.",
                    "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("X2"));
                return builder.ToString();
            }

        }

        private string GetLocalIPAddress()
        {
            return "127.0.0.1"; // локальное приложение, всегда loopback
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
