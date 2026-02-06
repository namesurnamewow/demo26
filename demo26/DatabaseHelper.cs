using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace demo26
{
    internal class DatabaseHelper
    {
        // Строка подключения к базе данных PostgreSQL
        private string connectionString = "Host=localhost;Username=postgres;Password=789456;Database=demo";

        // Метод для выполнения запросов с возвратом данных (SELECT)
        public DataTable ExecuteQuery(string query)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open(); // Открываем соединение с базой данных
                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    DataTable dataTable = new DataTable(); // Создаем таблицу для хранения результатов
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable); // Заполняем таблицу данными из базы
                    }
                    return dataTable; // Возвращаем результат
                }
            }
        }

        // Метод для выполнения команд без возврата данных (INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    return command.ExecuteNonQuery(); // Выполняем команду и возвращаем количество затронутых строк
                }
            }
        }
    }
}

