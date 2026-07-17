using System;
using MySqlConnector;

public class Nota
{
    private int id;
    private int alunoId;
    private int disciplinaId;
    private decimal nota;
    private int semestre;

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

    public decimal ValorNota
    {
        get { return this.nota; }
        set { this.nota = value; }
    }

    public int Semestre
    {
        get { return this.semestre; }
        set { this.semestre = value; }
    }

    // Construtor para novas notas
    public Nota(int alunoId, int disciplinaId, decimal nota, int semestre)
    {
        this.alunoId = alunoId;
        this.disciplinaId = disciplinaId;
        this.nota = nota;
        this.semestre = semestre;
    }

    // Construtor completo para busca
    public Nota(int id, int alunoId, int disciplinaId, decimal nota, int semestre)
    {
        this.id = id;
        this.alunoId = alunoId;
        this.disciplinaId = disciplinaId;
        this.nota = nota;
        this.semestre = semestre;
    }

    // Exibe as informações da nota
    public void Mostrar()
    {
        Console.WriteLine($"[Nota] ID: {this.id} | Aluno ID: {this.alunoId} | Disciplina ID: {this.disciplinaId} | Nota: {this.nota:F2} | Semestre: {this.semestre}");
    }

    // Insere uma nova nota no banco de dados (Active Record)
    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO notas (aluno_id, disciplina_id, nota, semestre) VALUES (@alunoId, @disciplinaId, @nota, @semestre)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@alunoId", this.alunoId);
                comando.Parameters.AddWithValue("@disciplinaId", this.disciplinaId);
                comando.Parameters.AddWithValue("@nota", this.nota);
                comando.Parameters.AddWithValue("@semestre", this.semestre);
                comando.ExecuteNonQuery();
                this.id = (int)comando.LastInsertedId;
            }
        }
    }

    // Atualiza os dados da nota no banco de dados (Active Record)
    public void Atualizar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "UPDATE notas SET aluno_id = @alunoId, disciplina_id = @disciplinaId, nota = @nota, semestre = @semestre WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@alunoId", this.alunoId);
                comando.Parameters.AddWithValue("@disciplinaId", this.disciplinaId);
                comando.Parameters.AddWithValue("@nota", this.nota);
                comando.Parameters.AddWithValue("@semestre", this.semestre);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Exclui a nota do banco de dados (Active Record)
    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM notas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Busca uma nota pelo ID (Active Record - Estático)
    public static Nota? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, aluno_id, disciplina_id, nota, semestre FROM notas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Nota(
                            leitor.GetInt32("id"),
                            leitor.GetInt32("aluno_id"),
                            leitor.GetInt32("disciplina_id"),
                            leitor.GetDecimal("nota"),
                            leitor.GetInt32("semestre")
                        );
                    }
                }
            }
        }
        return null;
    }
}
