using System;
using MySqlConnector;

public class Disciplina
{
    private int id;
    private string nome;
    private int cargaHoraria;
    private int cursoId;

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

    public int CargaHoraria
    {
        get { return this.cargaHoraria; }
        set { this.cargaHoraria = value; }
    }

    public int CursoId
    {
        get { return this.cursoId; }
        set { this.cursoId = value; }
    }

    // Construtor para novas disciplinas
    public Disciplina(string nome, int cargaHoraria, int cursoId)
    {
        this.nome = nome;
        this.cargaHoraria = cargaHoraria;
        this.cursoId = cursoId;
    }

    // Construtor completo para busca
    public Disciplina(int id, string nome, int cargaHoraria, int cursoId)
    {
        this.id = id;
        this.nome = nome;
        this.cargaHoraria = cargaHoraria;
        this.cursoId = cursoId;
    }

    // Exibe as informações da disciplina
    public void Mostrar()
    {
        Console.WriteLine($"[Disciplina] ID: {this.id} | Nome: {this.nome} | Carga Horária: {this.cargaHoraria}h | Curso ID: {this.cursoId}");
    }

    // Insere uma nova disciplina no banco de dados (Active Record)
    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO disciplinas (nome, carga_horaria, curso_id) VALUES (@nome, @cargaHoraria, @cursoId)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@cargaHoraria", this.cargaHoraria);
                comando.Parameters.AddWithValue("@cursoId", this.cursoId);
                comando.ExecuteNonQuery();
                this.id = (int)comando.LastInsertedId;
            }
        }
    }

    // Atualiza os dados da disciplina no banco de dados (Active Record)
    public void Atualizar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "UPDATE disciplinas SET nome = @nome, carga_horaria = @cargaHoraria, curso_id = @cursoId WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@cargaHoraria", this.cargaHoraria);
                comando.Parameters.AddWithValue("@cursoId", this.cursoId);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Exclui a disciplina do banco de dados (Active Record)
    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM disciplinas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    // Busca uma disciplina pelo ID (Active Record - Estático)
    public static Disciplina? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, nome, carga_horaria, curso_id FROM disciplinas WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Disciplina(
                            leitor.GetInt32("id"),
                            leitor.GetString("nome"),
                            leitor.GetInt32("carga_horaria"),
                            leitor.GetInt32("curso_id")
                        );
                    }
                }
            }
        }
        return null;
    }
}
