using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo26
{
    public partial class FormLogin : Form
    {
        private DatabaseHelper dbHelper; // Объект для работы с базой данны
        public FormLogin()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper(); // Создаем экземпляр DatabaseHelper
        }
        // Обработчик кнопки "Вход"
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            try
            {
                // Экранируем кавычки для PostgreSQL
                login = login.Replace("'", "''");
                password = password.Replace("'", "''");

                string query = $@"
                    SELECT u.id_user, u.familia, u.name, u.otchestvo, r.role_pk 
                    FROM ""user"" u 
                    INNER JOIN role r ON u.role_fk = r.id_role 
                    WHERE u.login = '{login}' AND u.password = '{password}'";

                DataTable dt = dbHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string role = row["role_pk"].ToString();
                    string familia = row["familia"].ToString();
                    string name = row["name"].ToString();
                    string otchestvo = row["otchestvo"].ToString();
                    string fullName = $"{familia} {name} {otchestvo}";

                    FormProducts productsForm = new FormProducts(role, fullName);
                    productsForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            FormProducts productsForm = new FormProducts("guest", "Гость");
            productsForm.Show();
            this.Hide();
        }
    }
}

