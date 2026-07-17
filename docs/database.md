# Banco de Dados

## Objetivo

O banco de dados será responsável por armazenar todas as informações do sistema de forma organizada, evitando duplicação de dados e facilitando futuras manutenções.

para isso vou usar aqui em sala de aula o Xamps. na esola preciso que esteja na porta 3307. o usuario e a senha sao: root e (vazio). nao e para colocar senha.

quero que o nome do banco de dados seja EDPAN.DB


## Regras

- Todas as tabelas possuem chave primária (ID)
- Utilizar UUID ou INT AUTO_INCREMENT
- Campos obrigatórios não podem aceitar NULL
- Utilizar chaves estrangeiras para relacionamentos
- Criar índices nos campos mais pesquisados

---

# Tabelas

## Alunos

Representa os estudantes cadastrados.

Campos:

- id
- nome
- sobrenome
- data_nascimento
- criado_em
---

## Escolas

Representa as escolas cadastradas.

Campos:

- id
- nome
- email
- criado_em

---

## Cursos

Representa os cursos disponíveis.

Campos:

- id
- nome
- descricao
- carga_horaria
- modalidade
- ativo

---

## Professores

Campos:

- id
- nome
- email
- especialidade
- criado_em

---

## Turmas

Campos:

- id
- nome
- ano
- semestre
- curso_id
- professor_id

---

## Matrículas

Relaciona um aluno com uma turma.

Campos:

- id
- aluno_id
- turma_id
- data_matricula
- status

---

## Disciplinas

Campos:

- id
- nome
- carga_horaria
- curso_id

---

## Notas

Campos:

- id
- aluno_id
- disciplina_id
- nota
- semestre

---

## Frequência

Campos:

- id
- aluno_id
- disciplina_id
- data
- presente

---

## Usuários

Campos:

- id
- nome
- email
- senha
- perfil
- ativo