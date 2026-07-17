using System;
using MySqlConnector;

public class Escola
{
    private int id;
    private string nome;
    private string email;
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

    public DateTime CriadoEm
    {
        get { return this.criadoEm; }
        set { this.criadoEm = value; }
    }

    // Construtor para novas escolas
    public Escola(string nome, string email)
    {
        this.nome = nome;
        this.email = email;
    }

    // Construtor completo para busca
    public Escola(int id, string nome, string email, DateTime criadoEm)
    {
        this.id = id;
        this.nome = nome;
        this.email = email;
        this.criadoEm = criadoEm;
    }

    // Exibe as informações da escola
    public void Mostrar()
    {
        Console.WriteLine($"[Escola] ID: {this.id} | Nome: {this.nome} | E-mail: {this.email} | Criado Em: {this.criadoEm}");
    }

    // Insere uma nova escola no banco de dados (Active Record)
    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO escolas (nome, email) VALUES (@nome, @email)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@email", this.email);
                comando.ExecuteNonQuery();
                this.id = (int)comando.LastInsertedId;
            }
        }
    }

    // Atualiza os dados da escola no banco de dados (Active Record)
    public void Atualizar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "UPDATE escolas SET nome = @nome, email = @email WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@email", this.email);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Exclui a escola do banco de dados (Active Record)
    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM escolas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Busca uma escola pelo ID (Active Record - Estático)
    public static Escola? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, nome, email, criado_em FROM escolas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Escola(
                            leitor.GetInt32("id"),
                            leitor.GetString("nome"),
                            leitor.GetString("email"),
                            leitor.GetDateTime("criado_em")
                        );
                    }
                }
            }
        }
        return null;
    }
}
