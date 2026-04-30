using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgendaPessoal
{
    public class Banco
    {
        public static string connectionString = "Data Source=agenda.db";
        public Banco(){
          createDatabase(); 
        }
        private void createDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"CREATE TABLE IF NOT EXISTS Pessoa(id Integer primary key not null,nome text, sobrenome text, telefone text, email text)";
                command.ExecuteNonQuery();
            }
        }
    }
}
