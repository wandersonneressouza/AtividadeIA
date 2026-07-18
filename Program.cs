// ============================================================
// Sistema Escolar EDPAN - Escola de Programação Anderson Neres
// Ponto de entrada do sistema via Console
// ============================================================

bool continuar = true;

while (continuar == true)
{
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║      Sistema Escolar EDPAN           ║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine("║  0. Cadastrar Aluno                  ║");
    Console.WriteLine("║  1. Cadastrar dados de teste         ║");
    Console.WriteLine("║  2. Buscar Aluno por ID              ║");
    Console.WriteLine("║  3. Buscar Curso por ID              ║");
    Console.WriteLine("║  4. Buscar Professor por ID          ║");
    Console.WriteLine("║  5. Buscar Turma por ID              ║");
    Console.WriteLine("║  6. Buscar Disciplina por ID         ║");
    Console.WriteLine("║  7. Buscar Aluno por Nome            ║");
    Console.WriteLine("║  9. Sair                             ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.Write("Escolha uma opção: ");

    string opcaoDigitada = Console.ReadLine() ?? string.Empty;

    switch (opcaoDigitada)
    {

        case "0":
            CadastrarAluno();
            break;

        case "1":
            CadastrarDadosDeTeste();
            break;

        case "2":
            Console.Write("Digite o ID do aluno: ");
            string idAlunoDigitado = Console.ReadLine() ?? string.Empty;
            if (int.TryParse(idAlunoDigitado, out int idAluno) == true)
            {
                Aluno? alunoEncontrado = Aluno.ObterPorId(idAluno);
                if (alunoEncontrado != null)
                {
                    alunoEncontrado.Mostrar();
                }
                else
                {
                    Console.WriteLine("Aluno não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadLine();
            break;

        case "3":
            Console.Write("Digite o ID do curso: ");
            string idCursoDigitado = Console.ReadLine() ?? string.Empty;
            if (int.TryParse(idCursoDigitado, out int idCurso) == true)
            {
                Curso? cursoEncontrado = Curso.ObterPorId(idCurso);
                if (cursoEncontrado != null)
                {
                    cursoEncontrado.Mostrar();
                }
                else
                {
                    Console.WriteLine("Curso não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadLine();
            break;

        case "4":
            Console.Write("Digite o ID do professor: ");
            string idProfessorDigitado = Console.ReadLine() ?? string.Empty;
            if (int.TryParse(idProfessorDigitado, out int idProfessor) == true)
            {
                Professor? professorEncontrado = Professor.ObterPorId(idProfessor);
                if (professorEncontrado != null)
                {
                    professorEncontrado.Mostrar();
                }
                else
                {
                    Console.WriteLine("Professor não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadLine();
            break;

        case "5":
            Console.Write("Digite o ID da turma: ");
            string idTurmaDigitado = Console.ReadLine() ?? string.Empty;
            if (int.TryParse(idTurmaDigitado, out int idTurma) == true)
            {
                Turma? turmaEncontrada = Turma.ObterPorId(idTurma);
                if (turmaEncontrada != null)
                {
                    turmaEncontrada.Mostrar();
                }
                else
                {
                    Console.WriteLine("Turma não encontrada.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadLine();
            break;

        case "6":
            Console.Write("Digite o ID da disciplina: ");
            string idDisciplinaDigitado = Console.ReadLine() ?? string.Empty;
            if (int.TryParse(idDisciplinaDigitado, out int idDisciplina) == true)
            {
                Disciplina? disciplinaEncontrada = Disciplina.ObterPorId(idDisciplina);
                if (disciplinaEncontrada != null)
                {
                    disciplinaEncontrada.Mostrar();
                }
                else
                {
                    Console.WriteLine("Disciplina não encontrada.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadLine();
            break;

        case "7":
            Console.Write("Digite o nome do aluno: ");
            string nomeAluno = Console.ReadLine() ?? "";

            List<Aluno> alunos = Aluno.ObterPorNome(nomeAluno);

            if (alunos.Count > 0)
            {
                Console.WriteLine($"\nForam encontrados {alunos.Count} aluno(s):\n");

                foreach (Aluno aluno in alunos)
                {
                    aluno.Mostrar();
                    Console.WriteLine("--------------------------------");
                }
            }
            else
            {
                Console.WriteLine("Nenhum aluno encontrado.");
            }

            Console.WriteLine("\nPressione ENTER para continuar...");
    Console.ReadLine();
    break;



        case "9":
            continuar = false;
            Console.WriteLine("Encerrando o sistema. Até logo!");
            break;

        default:
            Console.WriteLine("Opção inválida. Pressione Enter para tentar novamente...");
            Console.ReadLine();
            break;
            
    }
}

// Cadastra um conjunto de dados de teste no banco de dados
void CadastrarDadosDeTeste()
{
    Console.WriteLine("\n--- Cadastrando dados de teste ---\n");

    Escola escola = new Escola("EDPAN", "contato@edpan.com.br");
    escola.Salvar();
    escola.Mostrar();

    Curso curso = new Curso("Desenvolvimento de Software", "Curso focado em programação e sistemas.", 800, "Presencial", true);
    curso.Salvar();
    curso.Mostrar();

    Professor professor = new Professor("Anderson", "anderson@edpan.com.br", "Programação C#");
    professor.Salvar();
    professor.Mostrar();

    Aluno aluno = new Aluno("João", "Silva", new DateTime(2005, 3, 15));
    aluno.Salvar();
    aluno.Mostrar();

    Turma turma = new Turma("Turma A", 2026, 1, curso.Id, professor.Id);
    turma.Salvar();
    turma.Mostrar();

    Matricula matricula = new Matricula(aluno.Id, turma.Id, DateTime.Today, "Ativo");
    matricula.Salvar();
    matricula.Mostrar();

    Disciplina disciplina = new Disciplina("Lógica de Programação", 80, curso.Id);
    disciplina.Salvar();
    disciplina.Mostrar();

    Nota nota = new Nota(aluno.Id, disciplina.Id, 9.5m, 1);
    nota.Salvar();
    nota.Mostrar();

    Frequencia frequencia = new Frequencia(aluno.Id, disciplina.Id, DateTime.Today, true);
    frequencia.Salvar();
    frequencia.Mostrar();

    Usuario usuario = new Usuario("Admin", "admin@edpan.com.br", "senha123", "Administrador", true);
    usuario.Salvar();
    usuario.Mostrar();

    Console.WriteLine("\nDados de teste cadastrados com sucesso!");
    Console.WriteLine("\nPressione Enter para voltar ao menu...");
    Console.ReadLine();
}
void CadastrarAluno()
{
    Console.Clear();
    Console.WriteLine("======================================");
    Console.WriteLine("      CADASTRO DE ALUNO");
    Console.WriteLine("======================================");

    Console.Write("Nome: ");
    string nome = Console.ReadLine() ?? "";

    Console.Write("Sobrenome: ");
    string sobrenome = Console.ReadLine() ?? "";

    Console.Write("Data de nascimento (dd/MM/yyyy): ");
    string dataTexto = Console.ReadLine() ?? "";

    if (DateTime.TryParse(dataTexto, out DateTime dataNascimento))
    {
        Aluno aluno = new Aluno(nome, sobrenome, dataNascimento);

        aluno.Salvar();

        Console.WriteLine("\nAluno cadastrado com sucesso!");
        Console.WriteLine($"ID: {aluno.Id}");

        Console.WriteLine();
        aluno.Mostrar();
    }
    else
    {
        Console.WriteLine("\nData inválida!");
    }

    Console.WriteLine("\nPressione ENTER para voltar ao menu...");
    Console.ReadLine();
}

void BuscarAlunoPorNome()
{
    Console.Write("Digite o nome do aluno: ");
    string nome = Console.ReadLine() ?? "";

    List<Aluno> alunos = Aluno.ObterPorNome(nome);

    if (alunos.Count > 0)
    {
        foreach (Aluno aluno in alunos)
        {
            aluno.Mostrar();
        }
    }
    else
    {
        Console.WriteLine("Nenhum aluno encontrado.");
    }

    Console.WriteLine("\nPressione ENTER para continuar...");
    Console.ReadLine();
}