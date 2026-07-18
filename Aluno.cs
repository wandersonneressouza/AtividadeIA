using System;
using MySqlConnector;

public class Aluno
{
    private int id;
    private string nome;
    private string sobrenome;
    private DateTime dataNascimento;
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

    public string Sobrenome
    {
        get { return this.sobrenome; }
        set { this.sobrenome = value; }
    }

    public DateTime DataNascimento
    {
        get { return this.dataNascimento; }
        set { this.dataNascimento = value; }
    }

    public DateTime CriadoEm
    {
        get { return this.criadoEm; }
        set { this.criadoEm = value; }
    }

    // Construtor para novos alunos
    public Aluno(string nome, string sobrenome, DateTime dataNascimento)
    {
        this.nome = nome;
        this.sobrenome = sobrenome;
        this.dataNascimento = dataNascimento;
    }

    // Construtor completo para busca
    public Aluno(int id, string nome, string sobrenome, DateTime dataNascimento, DateTime criadoEm)
    {
        this.id = id;
        this.nome = nome;
        this.sobrenome = sobrenome;
        this.dataNascimento = dataNascimento;
        this.criadoEm = criadoEm;
    }

    // Exibe as informações do aluno
    public void Mostrar()
    {
        Console.WriteLine($"[Aluno] ID: {this.id} | Nome: {this.nome} {this.sobrenome} | Nascimento: {this.dataNascimento:dd/MM/yyyy} | Criado Em: {this.criadoEm}");
    }

    // Insere um novo aluno no banco de dados (Active Record)
    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO alunos (nome, sobrenome, data_nascimento) VALUES (@nome, @sobrenome, @dataNascimento)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@sobrenome", this.sobrenome);
                comando.Parameters.AddWithValue("@dataNascimento", this.dataNascimento);
                comando.ExecuteNonQuery();
                this.id = (int)comando.LastInsertedId;
            }
        }
    }

    // Atualiza os dados do aluno no banco de dados (Active Record)
    public void Atualizar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "UPDATE alunos SET nome = @nome, sobrenome = @sobrenome, data_nascimento = @dataNascimento WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@sobrenome", this.sobrenome);
                comando.Parameters.AddWithValue("@dataNascimento", this.dataNascimento);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Exclui o aluno do banco de dados (Active Record)
    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM alunos WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Busca um aluno pelo ID (Active Record - Estático)
    public static Aluno? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, nome, sobrenome, data_nascimento, criado_em FROM alunos WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Aluno(
                            leitor.GetInt32("id"),
                            leitor.GetString("nome"),
                            leitor.GetString("sobrenome"),
                            leitor.GetDateTime("data_nascimento"),
                            leitor.GetDateTime("criado_em")
                        );
                    }
                }
            }
        }
        return null;
    }

    // Busca alunos pelo nome ou sobrenome (Active Record - Estático)
    public static List<Aluno> ObterPorNome(string buscaNome)
    {
        List<Aluno> listaAlunos = new List<Aluno>();

        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, nome, sobrenome, data_nascimento, criado_em FROM alunos WHERE nome LIKE @nome OR sobrenome LIKE @nome";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", "%" + buscaNome + "%");
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    while (leitor.Read() == true)
                    {
                        Aluno aluno = new Aluno(
                            leitor.GetInt32("id"),
                            leitor.GetString("nome"),
                            leitor.GetString("sobrenome"),
                            leitor.GetDateTime("data_nascimento"),
                            leitor.GetDateTime("criado_em")
                        );
                        listaAlunos.Add(aluno);
                    }
                }
            }
        }

        return listaAlunos;
    }
}
