using System;
using MySqlConnector;

public class Professor
{
    private int id;
    private string nome;
    private string email;
    private string especialidade;
    private DateTime criadoEm;

    public int Id
    {
        get { return this.id; }
        set { this.id = value; }
    }

    public string Nome
    {
        get { return this.nome; }
        set { this.nome = value; }
    }

    public string Email
    {
        get { return this.email; }
        set { this.email = value; }
    }

    public string Especialidade
    {
        get { return this.especialidade; }
        set { this.especialidade = value; }
    }

    public DateTime CriadoEm
    {
        get { return this.criadoEm; }
        set { this.criadoEm = value; }
    }

    public Professor(string nome, string email, string especialidade)
    {
        this.nome = nome;
        this.email = email;
        this.especialidade = especialidade;
    }

    public Professor(int id, string nome, string email, string especialidade, DateTime criadoEm)
    {
        this.id = id;
        this.nome = nome;
        this.email = email;
        this.especialidade = especialidade;
        this.criadoEm = criadoEm;
    }

    public void Mostrar()
    {
        Console.WriteLine($"[Professor] ID: {this.id} | Nome: {this.nome} | E-mail: {this.email} | Especialidade: {this.especialidade} | Criado Em: {this.criadoEm}");
    }

    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO professores (nome, email, especialidade) VALUES (@nome, @email, @especialidade)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@email", this.email);
                comando.Parameters.AddWithValue("@especialidade", this.especialidade);
                comando.ExecuteNonQuery();
                this.id = (int)comando.LastInsertedId;
            }
        }
    }

    public void Atualizar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "UPDATE professores SET nome = @nome, email = @email, especialidade = @especialidade WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@email", this.email);
                comando.Parameters.AddWithValue("@especialidade", this.especialidade);
                comando.ExecuteNonQuery();
            }
        }
    }

    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM professores WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    public static Professor? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, nome, email, especialidade, criado_em FROM professores WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Professor(
                            leitor.GetInt32("id"),
                            leitor.GetString("nome"),
                            leitor.GetString("email"),
                            leitor.IsDBNull(leitor.GetOrdinal("especialidade")) ? string.Empty : leitor.GetString("especialidade"),
                            leitor.GetDateTime("criado_em")
                        );
                    }
                }
            }
        }
        return null;
    }
}
