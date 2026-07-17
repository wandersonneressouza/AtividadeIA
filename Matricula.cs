using System;
using MySqlConnector;

public class Matricula
{
    private int id;
    private int alunoId;
    private int turmaId;
    private DateTime dataMatricula;
    private string status;

    public int Id
    {
        get { return this.id; }
        set { this.id = value; }
    }

    public int AlunoId
    {
        get { return this.alunoId; }
        set { this.alunoId = value; }
    }

    public int TurmaId
    {
        get { return this.turmaId; }
        set { this.turmaId = value; }
    }

    public DateTime DataMatricula
    {
        get { return this.dataMatricula; }
        set { this.dataMatricula = value; }
    }

    public string Status
    {
        get { return this.status; }
        set { this.status = value; }
    }

    // Construtor para novas matrículas
    public Matricula(int alunoId, int turmaId, DateTime dataMatricula, string status)
    {
        this.alunoId = alunoId;
        this.turmaId = turmaId;
        this.dataMatricula = dataMatricula;
        this.status = status;
    }

    // Construtor completo para busca
    public Matricula(int id, int alunoId, int turmaId, DateTime dataMatricula, string status)
    {
        this.id = id;
        this.alunoId = alunoId;
        this.turmaId = turmaId;
        this.dataMatricula = dataMatricula;
        this.status = status;
    }

    // Exibe as informações da matrícula
    public void Mostrar()
    {
        Console.WriteLine($"[Matrícula] ID: {this.id} | Aluno ID: {this.alunoId} | Turma ID: {this.turmaId} | Data: {this.dataMatricula:dd/MM/yyyy} | Status: {this.status}");
    }

    // Insere uma nova matrícula no banco de dados (Active Record)
    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO matriculas (aluno_id, turma_id, data_matricula, status) VALUES (@alunoId, @turmaId, @dataMatricula, @status)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@alunoId", this.alunoId);
                comando.Parameters.AddWithValue("@turmaId", this.turmaId);
                comando.Parameters.AddWithValue("@dataMatricula", this.dataMatricula);
                comando.Parameters.AddWithValue("@status", this.status);
                comando.ExecuteNonQuery();
                this.id = (int)comando.LastInsertedId;
            }
        }
    }

    // Atualiza os dados da matrícula no banco de dados (Active Record)
    public void Atualizar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "UPDATE matriculas SET aluno_id = @alunoId, turma_id = @turmaId, data_matricula = @dataMatricula, status = @status WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@alunoId", this.alunoId);
                comando.Parameters.AddWithValue("@turmaId", this.turmaId);
                comando.Parameters.AddWithValue("@dataMatricula", this.dataMatricula);
                comando.Parameters.AddWithValue("@status", this.status);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Exclui a matrícula do banco de dados (Active Record)
    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM matriculas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Busca uma matrícula pelo ID (Active Record - Estático)
    public static Matricula? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, aluno_id, turma_id, data_matricula, status FROM matriculas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Matricula(
                            leitor.GetInt32("id"),
                            leitor.GetInt32("aluno_id"),
                            leitor.GetInt32("turma_id"),
                            leitor.GetDateTime("data_matricula"),
                            leitor.GetString("status")
                        );
                    }
                }
            }
        }
        return null;
    }
}
