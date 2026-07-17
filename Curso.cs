using System;
using MySqlConnector;

public class Curso
{
    private int id;
    private string nome;
    private string descricao;
    private int cargaHoraria;
    private string modalidade;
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

    public string Descricao
    {
        get { return this.descricao; }
        set { this.descricao = value; }
    }

    public int CargaHoraria
    {
        get { return this.cargaHoraria; }
        set { this.cargaHoraria = value; }
    }

    public string Modalidade
    {
        get { return this.modalidade; }
        set { this.modalidade = value; }
    }

    public bool Ativo
    {
        get { return this.ativo; }
        set { this.ativo = value; }
    }

    public Curso(string nome, string descricao, int cargaHoraria, string modalidade, bool ativo)
    {
        this.nome = nome;
        this.descricao = descricao;
        this.cargaHoraria = cargaHoraria;
        this.modalidade = modalidade;
        this.ativo = ativo;
    }

    public Curso(int id, string nome, string descricao, int cargaHoraria, string modalidade, bool ativo)
    {
        this.id = id;
        this.nome = nome;
        this.descricao = descricao;
        this.cargaHoraria = cargaHoraria;
        this.modalidade = modalidade;
        this.ativo = ativo;
    }

    public void Mostrar()
    {
        Console.WriteLine($"[Curso] ID: {this.id} | Nome: {this.nome} | Descrição: {this.descricao} | Carga Horária: {this.cargaHoraria}h | Modalidade: {this.modalidade} | Ativo: {(this.ativo == true ? "Sim" : "Não")}");
    }

    public void Salvar()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "INSERT INTO cursos (nome, descricao, carga_horaria, modalidade, ativo) VALUES (@nome, @descricao, @cargaHoraria, @modalidade, @ativo)";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@descricao", this.descricao);
                comando.Parameters.AddWithValue("@cargaHoraria", this.cargaHoraria);
                comando.Parameters.AddWithValue("@modalidade", this.modalidade);
                comando.Parameters.AddWithValue("@ativo", this.ativo == true ? 1 : 0);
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
            string sql = "UPDATE cursos SET nome = @nome, descricao = @descricao, carga_horaria = @cargaHoraria, modalidade = @modalidade, ativo = @ativo WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.Parameters.AddWithValue("@nome", this.nome);
                comando.Parameters.AddWithValue("@descricao", this.descricao);
                comando.Parameters.AddWithValue("@cargaHoraria", this.cargaHoraria);
                comando.Parameters.AddWithValue("@modalidade", this.modalidade);
                comando.Parameters.AddWithValue("@ativo", this.ativo == true ? 1 : 0);
                comando.ExecuteNonQuery();
            }
        }
    }

    public void Excluir()
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "DELETE FROM cursos WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", this.id);
                comando.ExecuteNonQuery();
            }
        }
    }

    public static Curso? ObterPorId(int buscaId)
    {
        using (MySqlConnection conexao = new MySqlConnection(ConfiguracaoBD.connectionString))
        {
            conexao.Open();
            string sql = "SELECT id, nome, descricao, carga_horaria, modalidade, ativo FROM cursos WHERE id = @id";
            using (MySqlCommand comando = new MySqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("@id", buscaId);
                using (MySqlDataReader leitor = comando.ExecuteReader())
                {
                    if (leitor.Read() == true)
                    {
                        return new Curso(
                            leitor.GetInt32("id"),
                            leitor.GetString("nome"),
                            leitor.IsDBNull(leitor.GetOrdinal("descricao")) ? string.Empty : leitor.GetString("descricao"),
                            leitor.GetInt32("carga_horaria"),
                            leitor.GetString("modalidade"),
                            leitor.GetBoolean("ativo")
                        );
                    }
                }
            }
        }
        return null;
    }
}
