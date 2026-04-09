📞 SistemaChamado - Sistema de Chamados em C#

Esse projeto foi desenvolvido como parte dos meus estudos em C# e .NET, com o objetivo de simular um sistema de abertura e gerenciamento de chamados entre clientes e suporte via console.

A ideia foi praticar conceitos importantes como organização em camadas, regras de negócio, autenticação e persistência de dados.

🚀 Funcionalidades

👤 Cliente
- Cadastro de conta
- Login
- Abertura de chamados
- Visualização dos próprios chamados
- Acompanhamento de status

🛠️ Suporte
- Cadastro de conta
- Login
- Visualização de chamados abertos
- Visualização de chamados resolvidos
- Resolução de chamados

⚙️ Geral
- Persistência de dados em JSON
- Sincronização de status entre cliente e suporte
- Validação de dados

🧠 Conceitos aplicados

Durante o desenvolvimento, foquei em aplicar boas práticas e conceitos que venho estudando:

- POO
- Separação de responsabilidades
- Organização em camadas
- Manipulação de arquivos (JSON)
- Criptografia de senha
- Validações de entrada
- Clean Code

🏗️ Estrutura do projeto

SistemaChamado/
├── Models
├── DTOs
├── Services
├── Repositories
├── Utils
├── Data
└── Program.cs

📌 Sobre o sistema de chamados

O sistema permite que clientes abram chamados e que o suporte gerencie esses chamados.

O fluxo funciona assim:

- Cliente cria um chamado com título e descrição
- O chamado fica com status Aberto
- O suporte visualiza os chamados disponíveis
- Ao resolver, o chamado muda para Resolvido
- O cliente consegue acompanhar o status atualizado

🔐 Segurança

As senhas não são armazenadas em texto puro.

O sistema utiliza:

- Hash de senha com PBKDF2
- Salt individual por usuário
- Validação segura no login

💾 Persistência de dados

Os dados são armazenados em arquivos JSON locais:

Data/
├── clientes.json
├── suportes.json
└── chamados.json

Isso permite que os dados continuem salvos mesmo após encerrar o programa.

📌 Objetivo

Esse projeto faz parte do meu desafio pessoal de criar aplicações práticas para consolidar meus conhecimentos e evoluir meu portfólio no GitHub.

🙋‍♂️ Sobre mim

Sou Dev Jr focado em C# e .NET, buscando minha primeira oportunidade no mercado.

Estou em constante evolução, praticando diariamente e desenvolvendo projetos para ganhar experiência real.

📩 Contato

Fico à disposição para feedbacks ou oportunidades.
