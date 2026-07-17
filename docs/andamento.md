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

