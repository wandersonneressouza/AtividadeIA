# Andamento do Projeto

## Tarefas Concluídas

### 1. Criação do Banco de Dados
- Banco criado com o nome `edpan` no XAMPP (MariaDB) porta **3307**, usuário `root`, sem senha.
- **10 tabelas criadas:** `escolas`, `cursos`, `professores`, `alunos`, `turmas`, `matriculas`, `disciplinas`, `notas`, `frequencia`, `usuarios`.

---

### 2. Criação das Classes (C# / Active Record)
- Adicionada dependência **MySqlConnector** ao projeto.
- Criadas **10 classes** de entidade em C#, cada uma com:
  - Encapsulamento (campos `private`, getters e setters)
  - Construtores para novo registro e para busca
  - Método `Mostrar()` para exibir dados no console
  - Métodos Active Record: `Salvar()`, `Atualizar()`, `Excluir()`, `ObterPorId()`
- **Classes criadas:** `Escola`, `Curso`, `Professor`, `Aluno`, `Turma`, `Matricula`, `Disciplina`, `Nota`, `Frequencia`, `Usuario`.
- **`Program.cs`** atualizado com fluxo completo de cadastro e exibição de todas as entidades via `Console.WriteLine`.

---

### 3. Menu Interativo no Program.cs
- `Program.cs` substituído por um menu interativo com loop `while`.
- O programa **não fecha** ao executar uma ação, retorna ao menu automaticamente.
- Encerra **somente** ao selecionar a opção `0`.
- **Opções disponíveis:**
  - `1` Cadastrar dados de teste
  - `2` Buscar Aluno por ID
  - `3` Buscar Curso por ID
  - `4` Buscar Professor por ID
  - `5` Buscar Turma por ID
  - `6` Buscar Disciplina por ID
  - `0` Sair


