using System;
using MySqlConnector;

public class Turma
{
    private int id;
    private string nome;
    private int ano;
    private int semestre;
    private int cursoId;
    private int professorId;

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

    public int Ano
    {
        get { return this.ano; }
        set { this.ano = value; }
    }

    public int Semestre
    {
        get { return this.semestre; }
        set { this.semestre = value; }
    }

    public int CursoId
    {
        get { return this.cursoId; }
        set { this.cursoId = value; }
    }

    public int ProfessorId
    {
        get { return this.professorId; }
        set { this.professorId = value; }
    }

    // Construtor para novas turmas
    public Turma(string nome, int ano, int semestre, int cursoId, int professorId)
    {
        this.nome = nome;
        this.ano = ano;
        this.semestre = semestre;
        this.cursoId = cursoId;
        this.professorId = professorId;
    }

    // Construtor completo para busca
    public Turma(int id, string nome, int ano, int semestre, int cursoId, int professorId)
    {
        this.id = id;
        this.nome = nome;
        this.ano = ano;
        this.semestre = semestre;
        this.cursoId = cursoId;
        this.professorId = professorId;
    }

    // Exibe as informações da turma
    public void Mostrar()
    {
        Console.WriteLine($"[Turma] ID: {this.id} | Nome: {this.nome} | Ano: {this.ano} | Semestre: {this.semestre} | Curso ID: {this.cursoId} | Professor ID: {this.professorId}");
    }

    // Insere uma nova turma no banco de dados (Active Record)
    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO turmas (nome, ano, semestre, curso_id, professor_id) VALUES (@nome, @ano, @semestre, @cursoId, @professorId)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@ano", this.ano);
                comando.Parameters.AddWithValue("@semestre", this.semestre);
                comando.Parameters.AddWithValue("@cursoId", this.cursoId);
                comando.Parameters.AddWithValue("@professorId", this.professorId);
                comando.ExecuteNonQuery();
                this.id = (int)comando.LastInsertedId;
            }
        }
    }

    // Atualiza os dados da turma no banco de dados (Active Record)
    public void Atualizar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "UPDATE turmas SET nome = @nome, ano = @ano, semestre = @semestre, curso_id = @cursoId, professor_id = @professorId WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@ano", this.ano);
                comando.Parameters.AddWithValue("@semestre", this.semestre);
                comando.Parameters.AddWithValue("@cursoId", this.cursoId);
                comando.Parameters.AddWithValue("@professorId", this.professorId);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Exclui a turma do banco de dados (Active Record)
    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM turmas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Busca uma turma pelo ID (Active Record - Estático)
    public static Turma? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, nome, ano, semestre, curso_id, professor_id FROM turmas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Turma(
                            leitor.GetInt32("id"),
                            leitor.GetString("nome"),
                            leitor.GetInt32("ano"),
                            leitor.GetInt32("semestre"),
                            leitor.GetInt32("curso_id"),
                            leitor.GetInt32("professor_id")
                        );
                    }
                }
            }
        }
        return null;
    }
}
