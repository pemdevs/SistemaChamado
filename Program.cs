using SistemaChamado.DTOs;
using SistemaChamado.Models;
using SistemaChamado.Repositories;
using SistemaChamado.Services;
using SistemaChamado.Utils;

var clienteRepository = new ClienteRepository();
var suporteRepository = new SuporteRepository();
var chamadoRepository = new ChamadoRepository();

var senhaService = new SenhaService();

var clienteService = new ClienteService(clienteRepository, senhaService);
var suporteService = new SuporteService(suporteRepository, senhaService);
var chamadoService = new ChamadoService(chamadoRepository, clienteRepository, suporteRepository);

ConsoleHelper.ExibirCabecalho("Sistema de Chamados");

while (true)
{
    ExibirMenuInicial();
    var opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            MenuCliente(clienteService, chamadoService);
            break;
        case "2":
            MenuSuporte(suporteService, chamadoService);
            break;
        case "0":
            Console.WriteLine("Encerrando o sistema...");
            return;
        default:
            ConsoleHelper.ExibirErro("Opcao invalida.");
            break;
    }
}

static void ExibirMenuInicial()
{
    Console.WriteLine();
    Console.WriteLine("Quem voce e?");
    Console.WriteLine("1 - Cliente");
    Console.WriteLine("2 - Suporte");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opcao: ");
}

static void MenuCliente(ClienteService clienteService, ChamadoService chamadoService)
{
    while (true)
    {
        Console.Clear();
        ConsoleHelper.ExibirCabecalho("Area do Cliente");
        Console.WriteLine("1 - Entrar");
        Console.WriteLine("2 - Criar conta");
        Console.WriteLine("0 - Voltar");
        Console.Write("Escolha uma opcao: ");

        var opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                FazerLoginCliente(clienteService, chamadoService);
                break;
            case "2":
                CriarContaCliente(clienteService);
                break;
            case "0":
                return;
            default:
                ConsoleHelper.ExibirErro("Opcao invalida.");
                break;
        }
    }
}

static void MenuSuporte(SuporteService suporteService, ChamadoService chamadoService)
{
    while (true)
    {
        ConsoleHelper.ExibirCabecalho("Area do Suporte");
        Console.WriteLine("1 - Entrar");
        Console.WriteLine("2 - Criar conta");
        Console.WriteLine("0 - Voltar");
        Console.Write("Escolha uma opcao: ");

        var opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                FazerLoginSuporte(suporteService, chamadoService);
                break;
            case "2":
                CriarContaSuporte(suporteService);
                break;
            case "0":
                return;
            default:
                ConsoleHelper.ExibirErro("Opcao invalida.");
                break;
        }
    }
}

static void CriarContaCliente(ClienteService clienteService)
{
    ConsoleHelper.ExibirCabecalho("Cadastro de Cliente");

    var request = new CadastroClienteRequest
    {
        Nome = ConsoleHelper.LerObrigatorio("Nome: "),
        CPF = ConsoleHelper.LerObrigatorio("CPF (apenas numeros): "),
        Email = ConsoleHelper.LerObrigatorio("Email: "),
        Senha = ConsoleHelper.LerObrigatorio("Senha: ")
    };

    var resultado = clienteService.Cadastrar(request);

    if (!resultado.Sucesso)
    {
        ConsoleHelper.ExibirErro(resultado.Mensagem);
        return;
    }

    ConsoleHelper.ExibirSucesso(resultado.Mensagem);
}

static void CriarContaSuporte(SuporteService suporteService)
{
    ConsoleHelper.ExibirCabecalho("Cadastro de Suporte");

    var request = new CadastroSuporteRequest
    {
        Nome = ConsoleHelper.LerObrigatorio("Nome: "),
        Email = ConsoleHelper.LerObrigatorio("Email: "),
        Senha = ConsoleHelper.LerObrigatorio("Senha: ")
    };

    var resultado = suporteService.Cadastrar(request);

    if (!resultado.Sucesso)
    {
        ConsoleHelper.ExibirErro(resultado.Mensagem);
        return;
    }

    ConsoleHelper.ExibirSucesso(resultado.Mensagem);
}

static void FazerLoginCliente(ClienteService clienteService, ChamadoService chamadoService)
{
    Console.Clear();
    ConsoleHelper.ExibirCabecalho("Login do Cliente");

    var request = new LoginRequest
    {
        Email = ConsoleHelper.LerObrigatorio("Email: "),
        Senha = ConsoleHelper.LerObrigatorio("Senha: ")
    };

    var cliente = clienteService.Login(request);

    if (cliente is null)
    {
        ConsoleHelper.ExibirErro("Email ou senha invalidos.");
        return;
    }

    PainelCliente(cliente, chamadoService);
}

static void FazerLoginSuporte(SuporteService suporteService, ChamadoService chamadoService)
{
    Console.Clear();
    ConsoleHelper.ExibirCabecalho("Login do Suporte");

    var request = new LoginRequest
    {
        Email = ConsoleHelper.LerObrigatorio("Email: "),
        Senha = ConsoleHelper.LerObrigatorio("Senha: ")
    };

    var suporte = suporteService.Login(request);

    if (suporte is null)
    {
        ConsoleHelper.ExibirErro("Email ou senha invalidos.");
        return;
    }

    PainelSuporte(suporte, chamadoService);
}

static void PainelCliente(Cliente cliente, ChamadoService chamadoService)
{
    while (true)
    {
        ConsoleHelper.ExibirCabecalho($"Painel do Cliente - {cliente.Nome}");
        Console.WriteLine("1 - Abrir chamado");
        Console.WriteLine("2 - Ver meus chamados");
        Console.WriteLine("0 - Sair");
        Console.Write("Escolha uma opcao: ");

        var opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                AbrirChamado(cliente, chamadoService);
                break;
            case "2":
                ListarChamadosDoCliente(cliente, chamadoService);
                break;
            case "0":
                return;
            default:
                ConsoleHelper.ExibirErro("Opcao invalida.");
                break;
        }
    }
}

static void PainelSuporte(Suporte suporte, ChamadoService chamadoService)
{
    while (true)
    {
        ConsoleHelper.ExibirCabecalho($"Painel do Suporte - {suporte.Nome}");
        Console.WriteLine("1 - Ver chamados abertos");
        Console.WriteLine("2 - Ver chamados resolvidos");
        Console.WriteLine("3 - Resolver chamado");
        Console.WriteLine("0 - Sair");
        Console.Write("Escolha uma opcao: ");

        var opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                ListarChamadosAbertos(chamadoService);
                break;
            case "2":
                ListarChamadosResolvidos(chamadoService);
                break;
            case "3":
                ResolverChamado(suporte, chamadoService);
                break;
            case "0":
                return;
            default:
                ConsoleHelper.ExibirErro("Opcao invalida.");
                break;
        }
    }
}

static void AbrirChamado(Cliente cliente, ChamadoService chamadoService)
{
    ConsoleHelper.ExibirCabecalho("Novo Chamado");

    var request = new AberturaChamadoRequest
    {
        Titulo = ConsoleHelper.LerObrigatorio("Titulo do chamado: "),
        Descricao = ConsoleHelper.LerObrigatorio("Descricao do problema: ")
    };

    var resultado = chamadoService.AbrirChamado(cliente, request);

    if (!resultado.Sucesso)
    {
        ConsoleHelper.ExibirErro(resultado.Mensagem);
        return;
    }

    ConsoleHelper.ExibirSucesso(resultado.Mensagem);
}

static void ListarChamadosDoCliente(Cliente cliente, ChamadoService chamadoService)
{
    ConsoleHelper.ExibirCabecalho("Meus Chamados");

    var chamados = chamadoService.ListarPorCliente(cliente.Id);

    if (!chamados.Any())
    {
        ConsoleHelper.ExibirAviso("Voce ainda nao abriu chamados.");
        return;
    }

    foreach (var chamado in chamados.OrderByDescending(c => c.DataCriacao))
    {
        ExibirDetalhesChamado(chamado);
    }
}

static void ListarChamadosAbertos(ChamadoService chamadoService)
{
    ConsoleHelper.ExibirCabecalho("Chamados Abertos");

    var chamados = chamadoService.ListarAbertos();

    if (!chamados.Any())
    {
        ConsoleHelper.ExibirAviso("Nao ha chamados abertos.");
        return;
    }

    foreach (var chamado in chamados.OrderBy(c => c.DataCriacao))
    {
        ExibirDetalhesChamado(chamado);
    }
}

static void ListarChamadosResolvidos(ChamadoService chamadoService)
{
    ConsoleHelper.ExibirCabecalho("Chamados Resolvidos");

    var chamados = chamadoService.ListarResolvidos();

    if (!chamados.Any())
    {
        ConsoleHelper.ExibirAviso("Nao ha chamados resolvidos.");
        return;
    }

    foreach (var chamado in chamados.OrderByDescending(c => c.DataResolucao))
    {
        ExibirDetalhesChamado(chamado);
    }
}

static void ResolverChamado(Suporte suporte, ChamadoService chamadoService)
{
    ConsoleHelper.ExibirCabecalho("Resolver Chamado");

    var chamados = chamadoService.ListarAbertos();

    if (!chamados.Any())
    {
        ConsoleHelper.ExibirAviso("Nao ha chamados abertos para resolver.");
        return;
    }

    foreach (var chamado in chamados.OrderBy(c => c.DataCriacao))
    {
        Console.WriteLine($"{chamado.Id} | {chamado.NomeCliente} | {chamado.Titulo} | {chamado.DataCriacao:dd/MM/yyyy HH:mm}");
    }

    Console.WriteLine();
    var idTexto = ConsoleHelper.LerObrigatorio("Digite o ID do chamado: ");

    if (!Guid.TryParse(idTexto, out var chamadoId))
    {
        ConsoleHelper.ExibirErro("ID invalido.");
        return;
    }

    var resultado = chamadoService.ResolverChamado(chamadoId, suporte);

    if (!resultado.Sucesso)
    {
        ConsoleHelper.ExibirErro(resultado.Mensagem);
        return;
    }

    ConsoleHelper.ExibirSucesso(resultado.Mensagem);
}

static void ExibirDetalhesChamado(Chamado chamado)
{
    Console.WriteLine(new string('-', 70));
    Console.WriteLine($"ID: {chamado.Id}");
    Console.WriteLine($"Cliente: {chamado.NomeCliente}");
    Console.WriteLine($"Titulo: {chamado.Titulo}");
    Console.WriteLine($"Descricao: {chamado.Descricao}");
    Console.WriteLine($"Status: {chamado.Status}");
    Console.WriteLine($"Criado em: {chamado.DataCriacao:dd/MM/yyyy HH:mm}");
    Console.WriteLine($"Resolvido em: {(chamado.DataResolucao.HasValue ? chamado.DataResolucao.Value.ToString("dd/MM/yyyy HH:mm") : "-")}");
    Console.WriteLine($"Resolvido por: {(!string.IsNullOrWhiteSpace(chamado.ResolvidoPor) ? chamado.ResolvidoPor : "-")}");
    Console.WriteLine(new string('-', 70));
}
