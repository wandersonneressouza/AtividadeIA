using System;
using MySqlConnector;

public class Frequencia
{
    private int id;
    private int alunoId;
    private int disciplinaId;
    private DateTime data;
    private bool presente;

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

    public int DisciplinaId
    {
        get { return this.disciplinaId; }
        set { this.disciplinaId = value; }
    }

    public DateTime Data
    {
        get { return this.data; }
        set { this.data = value; }
    }

    public bool Presente
    {
        get { return this.presente; }
        set { this.presente = value; }
    }

    // Construtor para novos registros de frequência
    public Frequencia(int alunoId, int disciplinaId, DateTime data, bool presente)
    {
        this.alunoId = alunoId;
        this.disciplinaId = disciplinaId;
        this.data = data;
        this.presente = presente;
    }

    // Construtor completo para busca
    public Frequencia(int id, int alunoId, int disciplinaId, DateTime data, bool presente)
    {
        this.id = id;
        this.alunoId = alunoId;
        this.disciplinaId = disciplinaId;
        this.data = data;
        this.presente = presente;
    }

    // Exibe as informações da frequência
    public void Mostrar()
    {
        Console.WriteLine($"[Frequência] ID: {this.id} | Aluno ID: {this.alunoId} | Disciplina ID: {this.disciplinaId} | Data: {this.data:dd/MM/yyyy} | Presente: {(this.presente == true ? "Sim" : "Não")}");
    }

    // Insere um novo registro de frequência no banco de dados (Active Record)
    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO frequencia (aluno_id, disciplina_id, data, presente) VALUES (@alunoId, @disciplinaId, @data, @presente)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@alunoId", this.alunoId);
                comando.Parameters.AddWithValue("@disciplinaId", this.disciplinaId);
                comando.Parameters.AddWithValue("@data", this.data);
                comando.Parameters.AddWithValue("@presente", this.presente == true ? 1 : 0);
                comando.ExecuteNonQuery();
                this.id = (int)comando.LastInsertedId;
            }
        }
    }

    // Atualiza o registro de frequência no banco de dados (Active Record)
    public void Atualizar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "UPDATE frequencia SET aluno_id = @alunoId, disciplina_id = @disciplinaId, data = @data, presente = @presente WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@alunoId", this.alunoId);
                comando.Parameters.AddWithValue("@disciplinaId", this.disciplinaId);
                comando.Parameters.AddWithValue("@data", this.data);
                comando.Parameters.AddWithValue("@presente", this.presente == true ? 1 : 0);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Exclui o registro de frequência do banco de dados (Active Record)
    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM frequencia WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Busca um registro de frequência pelo ID (Active Record - Estático)
    public static Frequencia? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, aluno_id, disciplina_id, data, presente FROM frequencia WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Frequencia(
                            leitor.GetInt32("id"),
                            leitor.GetInt32("aluno_id"),
                            leitor.GetInt32("disciplina_id"),
                            leitor.GetDateTime("data"),
                            leitor.GetBoolean("presente")
                        );
                    }
                }
            }
        }
        return null;
    }
}
