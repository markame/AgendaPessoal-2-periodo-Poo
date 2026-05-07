using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace AgendaPessoal.Modelo
{
    public class Pessoa:Banco
    {
        private int id;
        private string nome;
        private string sobrenome;
        private string telefone;
        private string email;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public string Sobrenome { get => sobrenome; set => sobrenome = value; }
        public string Telefone { get => telefone; set => telefone = value; }
        public string Email { get => email; set => email = value; }

        public virtual string Salvar(Pessoa pessoa)
        {
            
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO Pessoa (nome, sobrenome, telefone, email) VALUES (@nome, @sobrenome, @telefone, @email)";
                command.Parameters.AddWithValue("@nome", pessoa.Nome);
                command.Parameters.AddWithValue("@sobrenome", pessoa.Sobrenome);
                command.Parameters.AddWithValue("@telefone", pessoa.Telefone);
                command.Parameters.AddWithValue("@email", pessoa.Email);
                command.ExecuteNonQuery();
            }
            return "Pessoa Salva com sucesso";
        }
        public virtual string Excluir()
        {
            return "Pessoa Excluida com sucesso";
        }
        public virtual string Editar(Pessoa pessoa)
        {

            using (var connection = new SqliteConnection(
                    connectionString))
            {
                connection.Open(); 
                var command = connection.CreateCommand();
                command.CommandText = @"UPDATE Pessoa SET nome = @nome, sobrenome = @sobrenome, telefone = @telefone, email = @email WHERE id = @id";
                command.Parameters.AddWithValue("@id", pessoa.Id);
                command.Parameters.AddWithValue("@nome", pessoa.Nome);
                command.Parameters.AddWithValue("@sobrenome", pessoa.Sobrenome);
                command.Parameters.AddWithValue("@telefone", pessoa.Telefone);
                command.Parameters.AddWithValue("@email", pessoa.Email);
                command.ExecuteNonQuery();
            }
            return "Pessoa Editada com sucesso";
        }
        public static List<Pessoa> Listar()
        {
            var list = new List<Pessoa>();
         
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"Select * from Pessoa";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var pessoa = new Pessoa
                        {
                            Id = reader.GetInt32(0),
                            Nome = reader.GetString(1),
                            Sobrenome = reader.GetString(2),
                            Telefone = reader.GetString(3),
                            Email = reader.GetString(4)
                        };
                        list.Add(pessoa);
                    }
                }
            }
            return list;
        }
    }
    }
