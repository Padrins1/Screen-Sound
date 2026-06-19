//List<string> listaBandas = new List<string> {"U2", "The Beatles", "Bring Me The Horizon", "Bad Omens", "Black Sabbath", "Skillet", "AC/DC", "Iron Maiden", "Metalica", "Led Zeppelin", "Guns N' Roses" };
Dictionary<string, List<int>> bandasRegistradas = new Dictionary<string, List<int>>(); 
bandasRegistradas.Add("Linkin Park", new List<int> { 10, 8, 6});
bandasRegistradas.Add("Bad omens", new List<int> {5, 4, 8 });
bandasRegistradas.Add("Pink Floyd", new List<int> { 10, 4, 3});
bandasRegistradas.Add("Avenged SevenFold", new List<int> {10, 9 , 9 });
bandasRegistradas.Add("Baby Metal", new List<int> { 6, 8, 3});
bandasRegistradas.Add("AC / DC", new List<int> { 10, 8, 7 });
bandasRegistradas.Add("Metálica", new List<int> { 6, 8, 10 });
bandasRegistradas.Add("Queen", new List<int> { 6, 8, 3 });
bandasRegistradas.Add("Clash", new List<int> { 6, 10, 3 });

//Essa div abaixo, representa os Boas Vindas do menu principal, apenas o Boas Vindas
void BoasVindas()
{
    Console.Write(@"
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░");

    Console.WriteLine("\nBoas vindas ao Screen Sound");
}

//Essa div abaixo, representa as opcções do menu principal
void OpcoesMenu() {
    {
        Console.WriteLine("\nDigite 1 para registrar uma banda");
        Console.WriteLine("Digite 2 para mostrar todas as bandas");
        Console.WriteLine("Digite 3 para avaliar uma banda");
        Console.WriteLine("Digite 4 exibir a média de uma banda");
        Console.WriteLine("Digite -1 para sair");
        Console.WriteLine("\nDigite uma opção");
    }
    string DigiteOpcao = Console.ReadLine()!;

    int DigiteOpcaoNumerica = int.Parse(DigiteOpcao);

    //if (DigiteOpcaoNumerica == 1)
    //{
    //  Console.WriteLine($"Você escolheu a opção " + DigiteOpcao);
    //}
    //else if (DigiteOpcaoNumerica == 2)
    //{
    //    Console.WriteLine($"Você escolheu a opção " + DigiteOpcao);
    //}
    //else if (DigiteOpcaoNumerica == 3)
    //{
    //    Console.WriteLine($"Você escolheu a opção " + DigiteOpcao);
    //}
    //else if (DigiteOpcaoNumerica == 4)
    //{
    //    Console.WriteLine($"Você escolheu a opção " + DigiteOpcao);
    //}
    //else if (DigiteOpcaoNumerica == -1)
    //{
    //    Console.WriteLine($"Você escolheu a opção " + DigiteOpcao);
    //}
    //(da pra fazer dessa forma, mas a de baixo é melhor e mais rapido)

    switch (DigiteOpcaoNumerica)
    {
        case 1:
            Registrarbanda();
            break;
        case 2:
            ListaBandas();
            break;
        case 3:
            AvaliarBanda();
            break;
        case 4:
            mediabandas();
            break;
        case -1:
            Console.WriteLine("Você optou por ir embora, até mais!");
            break;
        default:
            Console.WriteLine("Opção inválida");
            break;
    }
    //da pra fazer assim tb, me parece que usando o switch fica melhor e mais facil e menos código
}

//Essa div abaixo, representa a parte de registrar as bandas
void Registrarbanda()  
{
    Console.Clear();
    Console.WriteLine(@"
██████╗░███████╗░██████╗░██╗░██████╗████████╗██████╗░░█████╗░██████╗░
██╔══██╗██╔════╝██╔════╝░██║██╔════╝╚══██╔══╝██╔══██╗██╔══██╗██╔══██╗
██████╔╝█████╗░░██║░░██╗░██║╚█████╗░░░░██║░░░██████╔╝███████║██████╔╝
██╔══██╗██╔══╝░░██║░░╚██╗██║░╚═══██╗░░░██║░░░██╔══██╗██╔══██║██╔══██╗
██║░░██║███████╗╚██████╔╝██║██████╔╝░░░██║░░░██║░░██║██║░░██║██║░░██║
╚═╝░░╚═╝╚══════╝░╚═════╝░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░░╚═╝ 
██████╗░░█████╗░███╗░░██╗██████╗░░█████╗░░██████╗
██╔══██╗██╔══██╗████╗░██║██╔══██╗██╔══██╗██╔════╝
██████╦╝███████║██╔██╗██║██║░░██║███████║╚█████╗░
██╔══██╗██╔══██║██║╚████║██║░░██║██╔══██║░╚═══██╗
██████╦╝██║░░██║██║░╚███║██████╔╝██║░░██║██████╔╝
╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═════╝░╚═╝░░╚═╝╚═════╝░");
    Console.WriteLine("\nDigite uma banda: ");
    string NomeBanda = Console.ReadLine()!;
    bandasRegistradas.Add(NomeBanda, new List<int>());
    Console.WriteLine($"Booa, a banda {NomeBanda} foi registrada com sucesso");
    Thread.Sleep(2000);
    Console.Clear();
    BoasVindas();
    OpcoesMenu();
}

//Essa div abaixo, representa a parte que mostra as bandas registradas
void ListaBandas()
{
    Console.Clear();
    Console.WriteLine(@"
██████╗░░█████╗░███╗░░██╗██████╗░░█████╗░░██████╗
██╔══██╗██╔══██╗████╗░██║██╔══██╗██╔══██╗██╔════╝
██████╦╝███████║██╔██╗██║██║░░██║███████║╚█████╗░
██╔══██╗██╔══██║██║╚████║██║░░██║██╔══██║░╚═══██╗
██████╦╝██║░░██║██║░╚███║██████╔╝██║░░██║██████╔╝
╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═════╝░╚═╝░░╚═╝╚═════╝░ 
██████╗░███████╗░██████╗░██╗░██████╗████████╗██████╗░░█████╗░██████╗░░█████╗░░██████╗
██╔══██╗██╔════╝██╔════╝░██║██╔════╝╚══██╔══╝██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝
██████╔╝█████╗░░██║░░██╗░██║╚█████╗░░░░██║░░░██████╔╝███████║██║░░██║███████║╚█████╗░
██╔══██╗██╔══╝░░██║░░╚██╗██║░╚═══██╗░░░██║░░░██╔══██╗██╔══██║██║░░██║██╔══██║░╚═══██╗
██║░░██║███████╗╚██████╔╝██║██████╔╝░░░██║░░░██║░░██║██║░░██║██████╔╝██║░░██║██████╔╝
╚═╝░░╚═╝╚══════╝░╚═════╝░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░");
    Console.WriteLine("\nAqui você pode ver suas bandas registradas");
    //for (int i = 0; i < listaBandas.Count; i++)
    //{
    //    Console.WriteLine($"Banda: {listaBandas[i]}");
    //} 
    // È maia fácil de entender usando o Foreach, mais simples de entender logicamente
    // Desvantagem é que nao temos o i de Indice, pode dar problema em alguns casos
    foreach (string NomeBanda in bandasRegistradas.Keys)
    {
        Console.WriteLine($"Banda: {NomeBanda}");
    }
    Console.WriteLine("\nDigite qualquer tecla para voltar ao menu");
    Console.ReadKey();
    OpcoesMenu();



}

//void CriarTitulo(string Titulo)
//{
//    int quantidadaDeLetras = Titulo.Length;
//    string asteriscos = string.Empty.PadLeft(quantidadaDeLetras,'*');
//    Console.Write(asteriscos);
//    Console.Write(Titulo);
//    Console.Write(asteriscos + "\n");

//}
//não deu mt certo, pq to usando as letras grandes formatadas, mas daria se nao tivesse elas

//Essa div abaixo, representa a parte de avaliação de bandas
void AvaliarBanda()
{
    //Digiar qual banda quer avaliar
    //Se a banda exister ai ela ganha nota
    //Se nao vai voltar pro menu com msgm de erro
    Console.Clear();
    Console.WriteLine(@"
░█████╗░██╗░░░██╗░█████╗░██╗░░░░░██╗░█████╗░██████╗░  ██████╗░░█████╗░███╗░░██╗██████╗░░█████╗░░██████╗
██╔══██╗██║░░░██║██╔══██╗██║░░░░░██║██╔══██╗██╔══██╗  ██╔══██╗██╔══██╗████╗░██║██╔══██╗██╔══██╗██╔════╝
███████║╚██╗░██╔╝███████║██║░░░░░██║███████║██████╔╝  ██████╦╝███████║██╔██╗██║██║░░██║███████║╚█████╗░
██╔══██║░╚████╔╝░██╔══██║██║░░░░░██║██╔══██║██╔══██╗  ██╔══██╗██╔══██║██║╚████║██║░░██║██╔══██║░╚═══██╗
██║░░██║░░╚██╔╝░░██║░░██║███████╗██║██║░░██║██║░░██║  ██████╦╝██║░░██║██║░╚███║██████╔╝██║░░██║██████╔╝
╚═╝░░╚═╝░░░╚═╝░░░╚═╝░░╚═╝╚══════╝╚═╝╚═╝░░╚═╝╚═╝░░╚═╝  ╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═════╝░╚═╝░░╚═╝╚═════╝░");
    Console.Write("\nDigique uma banda para avaliar: ");
    string nomeBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeBanda))
    {
        Console.Write($"Qual a nota que a {nomeBanda} merece: ");
        int NotaBanda = int.Parse(Console.ReadLine()!);
        bandasRegistradas[nomeBanda].Add(NotaBanda);
        Console.WriteLine($"Avaliação feita para a {nomeBanda}");
        Thread.Sleep(2000);
        Console.Clear();
        OpcoesMenu();
                
    } else
    {
        Console.WriteLine($"\nA {nomeBanda} não foi encontrada!");
        Console.WriteLine("Digite qualquer tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        OpcoesMenu();
    }

}

//Essa div abaixo, representa a parte que faz e diz a média das bandas
void mediabandas()
{
    Console.Clear();
    Console.WriteLine(@"
███╗░░░███╗███████╗██████╗░██╗░█████╗░  ██████╗░░█████╗░███╗░░██╗██████╗░░█████╗░░██████╗
████╗░████║██╔════╝██╔══██╗██║██╔══██╗  ██╔══██╗██╔══██╗████╗░██║██╔══██╗██╔══██╗██╔════╝
██╔████╔██║█████╗░░██║░░██║██║███████║  ██████╦╝███████║██╔██╗██║██║░░██║███████║╚█████╗░
██║╚██╔╝██║██╔══╝░░██║░░██║██║██╔══██║  ██╔══██╗██╔══██║██║╚████║██║░░██║██╔══██║░╚═══██╗
██║░╚═╝░██║███████╗██████╔╝██║██║░░██║  ██████╦╝██║░░██║██║░╚███║██████╔╝██║░░██║██████╔╝
╚═╝░░░░░╚═╝╚══════╝╚═════╝░╚═╝╚═╝░░╚═╝  ╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═════╝░╚═╝░░╚═╝╚═════╝░");
    Console.WriteLine("\nDigite a banda: ");
    string bandaAvaliacao = Console.ReadLine()!;

    if (bandasRegistradas.ContainsKey(bandaAvaliacao))
    {
        double avaliacaoBanda = bandasRegistradas[bandaAvaliacao].Average();
        Console.WriteLine($"A média da banda {bandaAvaliacao} é {avaliacaoBanda}");
    }
     else
    {
        Console.WriteLine("Erro, essa banda não está registrada!");
    }

    Console.WriteLine("\nDigite 1 para voltar ao menu principal ou 2 para avaliar outra banda");
    string respostaMediaSair = Console.ReadLine()!;

    if (respostaMediaSair == "1")
    {
        Thread.Sleep(400);
        Console.Clear();
        OpcoesMenu();
    }
    else if (respostaMediaSair == "2")
    {
        Thread.Sleep(400);
        Console.Clear();
        mediabandas();
    }
}

BoasVindas();
OpcoesMenu();
