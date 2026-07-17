// ============================================================
// Sistema Escolar EDPAN - Escola de Programação Anderson Neres
// Ponto de entrada do sistema via Console
// ============================================================

Console.WriteLine("=== Sistema Escolar EDPAN ===");
Console.WriteLine();

// --- Cadastrando uma Escola ---
Console.WriteLine("--- Cadastrando Escola ---");
Escola escola = new Escola("EDPAN", "contato@edpan.com.br");
escola.Salvar();
escola.Mostrar();
Console.WriteLine();

// --- Cadastrando um Curso ---
Console.WriteLine("--- Cadastrando Curso ---");
Curso curso = new Curso("Desenvolvimento de Software", "Curso focado em programação e sistemas.", 800, "Presencial", true);
curso.Salvar();
curso.Mostrar();
Console.WriteLine();

// --- Cadastrando um Professor ---
Console.WriteLine("--- Cadastrando Professor ---");
Professor professor = new Professor("Anderson", "anderson@edpan.com.br", "Programação C#");
professor.Salvar();
professor.Mostrar();
Console.WriteLine();

// --- Cadastrando um Aluno ---
Console.WriteLine("--- Cadastrando Aluno ---");
Aluno aluno = new Aluno("João", "Silva", new DateTime(2005, 3, 15));
aluno.Salvar();
aluno.Mostrar();
Console.WriteLine();

// --- Cadastrando uma Turma ---
Console.WriteLine("--- Cadastrando Turma ---");
Turma turma = new Turma("Turma A", 2026, 1, curso.Id, professor.Id);
turma.Salvar();
turma.Mostrar();
Console.WriteLine();

// --- Cadastrando uma Matrícula ---
Console.WriteLine("--- Cadastrando Matrícula ---");
Matricula matricula = new Matricula(aluno.Id, turma.Id, DateTime.Today, "Ativo");
matricula.Salvar();
matricula.Mostrar();
Console.WriteLine();

// --- Cadastrando uma Disciplina ---
Console.WriteLine("--- Cadastrando Disciplina ---");
Disciplina disciplina = new Disciplina("Lógica de Programação", 80, curso.Id);
disciplina.Salvar();
disciplina.Mostrar();
Console.WriteLine();

// --- Cadastrando uma Nota ---
Console.WriteLine("--- Cadastrando Nota ---");
Nota nota = new Nota(aluno.Id, disciplina.Id, 9.5m, 1);
nota.Salvar();
nota.Mostrar();
Console.WriteLine();

// --- Cadastrando Frequência ---
Console.WriteLine("--- Cadastrando Frequência ---");
Frequencia frequencia = new Frequencia(aluno.Id, disciplina.Id, DateTime.Today, true);
frequencia.Salvar();
frequencia.Mostrar();
Console.WriteLine();

// --- Cadastrando um Usuário ---
Console.WriteLine("--- Cadastrando Usuário ---");
Usuario usuario = new Usuario("Admin", "admin@edpan.com.br", "senha123", "Administrador", true);
usuario.Salvar();
usuario.Mostrar();
Console.WriteLine();

Console.WriteLine("=== Todos os registros foram salvos com sucesso! ===");
Console.WriteLine();

// --- Verificando busca por ID ---
Console.WriteLine("--- Buscando Aluno por ID ---");
Aluno? alunoEncontrado = Aluno.ObterPorId(aluno.Id);
if (alunoEncontrado != null)
{
    alunoEncontrado.Mostrar();
}
else
{
    Console.WriteLine("Aluno não encontrado.");
}

Console.WriteLine();
Console.WriteLine("Pressione qualquer tecla para sair...");
Console.ReadKey();
