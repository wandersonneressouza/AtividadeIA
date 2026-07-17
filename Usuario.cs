using System;
using MySqlConnector;

public class Usuario
{
    private int id;
    private string nome;
    private string email;
    private string senha;
    private string perfil;
    private bool ativo;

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

    public string Senha
    {
        get { return this.senha; }
        set { this.senha = value; }
    }

    public string Perfil
    {
        get { return this.perfil; }
        set { this.perfil = value; }
    }

    public bool Ativo
    {
        get { return this.ativo; }
        set { this.ativo = value; }
    }

    // Construtor para novos usuários
    public Usuario(string nome, string email, string senha, string perfil, bool ativo)
    {
        this.nome = nome;
        this.email = email;
        this.senha = senha;
        this.perfil = perfil;
        this.ativo = ativo;
    }

    // Construtor completo para busca
    public Usuario(int id, string nome, string email, string senha, string perfil, bool ativo)
    {
        this.id = id;
        this.nome = nome;
        this.email = email;
        this.senha = senha;
        this.perfil = perfil;
        this.ativo = ativo;
    }

    // Exibe as informações do usuário (sem exibir a senha por segurança)
    public void Mostrar()
    {
        Console.WriteLine($"[Usuário] ID: {this.id} | Nome: {this.nome} | E-mail: {this.email} | Perfil: {this.perfil} | Ativo: {(this.ativo == true ? "Sim" : "Não")}");
    }

    // Insere um novo usuário no banco de dados (Active Record)
    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO usuarios (nome, email, senha, perfil, ativo) VALUES (@nome, @email, @senha, @perfil, @ativo)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@email", this.email);
                comando.Parameters.AddWithValue("@senha", this.senha);
                comando.Parameters.AddWithValue("@perfil", this.perfil);
                comando.Parameters.AddWithValue("@ativo", this.ativo == true ? 1 : 0);
                comando.ExecuteNonQuery();
                this.id = (int)comando.LastInsertedId;
            }
        }
    }

    // Atualiza os dados do usuário no banco de dados (Active Record)
    public void Atualizar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "UPDATE usuarios SET nome = @nome, email = @email, senha = @senha, perfil = @perfil, ativo = @ativo WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@email", this.email);
                comando.Parameters.AddWithValue("@senha", this.senha);
                comando.Parameters.AddWithValue("@perfil", this.perfil);
                comando.Parameters.AddWithValue("@ativo", this.ativo == true ? 1 : 0);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Exclui o usuário do banco de dados (Active Record)
    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM usuarios WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Busca um usuário pelo ID (Active Record - Estático)
    public static Usuario? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, nome, email, senha, perfil, ativo FROM usuarios WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Usuario(
                            leitor.GetInt32("id"),
                            leitor.GetString("nome"),
                            leitor.GetString("email"),
                            leitor.GetString("senha"),
                            leitor.GetString("perfil"),
                            leitor.GetBoolean("ativo")
                        );
                    }
                }
            }
        }
        return null;
    }
}
