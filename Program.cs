namespace funcao_CSharp;

class Program
{
    static void Main(string[] args)
    {
         /*
            tipoDeRetorno NomeDaFuncao(parametros) 
            {
                    comandos da função
            }
        */

        // //! sem parametros e sem retorno
        // static void MostrarMensagem()
        // {
        //     Console.WriteLine("Olá! Boa tarde!");
        // }

        // // chamando a função
        // MostrarMensagem();

        // //! função com parâmetro
        // // parâmetro -> string nome
        // static void Saudacao(string nome)
        // {
        //     Console.WriteLine($"Olá, {nome}!");
        //     // Console.WriteLine("Olá" + nome);
        // }

        // Saudacao("Késsia");

        // //! função com retorno
        // // parametros a,b 
        // // retorno é a soma
        // static int Somar(int a, int b)
        // {
        //     return a + b;
        // }

        // int resultado = Somar(10, 2);
        // Console.WriteLine(resultado);

        // static void ExibirDobro(int num)
        // {
        //     Console.WriteLine(num * 2);
        // }

        // ExibirDobro(10);

        // // Arrays -> armazena vários valores do mesmo tipo em uma única variável
        // int[] numeros = new int[5];

        // Console.WriteLine(numeros);
        
        // numeros[0] = 2;
        // numeros[1] = 5;
        // numeros[2] = 8;
        // numeros[3] = 15;
        // numeros[4] = 20;

        // Console.WriteLine(numeros);

        // // solução alternativa para mostrar o array (impresso em string)
        // Console.WriteLine(string.Join(", ", numeros));

        // string[] nomes = {"Penelope", "Juan", "Davi"};

        // // percorrendo com for
        // for(int i = 0; i < nomes.Length; i++)
        // {
        //     Console.WriteLine(nomes[i]);
        // }

        // // percorrendo com foreach
        // foreach(string nome in nomes)
        // {
        //     Console.WriteLine(nome);
        // }

        // Função + Array
        // static double CalcularMedia(double[] notas)
        // {
        //     double soma = 0;

        //     // notas = [10, 5, 2]
        //     for(int i = 0; i < notas.Length; i++)
        //     {
        //         soma += notas[i];
        //         // soma = soma + nota[posicao]
        //     }

        //     return soma / notas.Length;
        // }

        // double[] notasAluno = {8.0, 7.5, 9.0, 6.5};

        // double media = CalcularMedia(notasAluno);

        // Console.WriteLine($"Média final: {media}");

        // // outro exemplo
        // int[] numeros = new int[5];
        // int soma = 0;

        // for(int i = 0; i < numeros.Length; i++)
        // {
        //     Console.WriteLine($"Digite o {i + 1}º número: ");
        //     numeros[i] = int.Parse(Console.ReadLine());

        //     soma += numeros[i];
        // }

        // Console.WriteLine(string.Join(", ", numeros));
        // Console.WriteLine($"A soma dos números é: {soma}");

        /*
            Criar um programa que:

            1. Leia o nome de 3 alunos.
            2. Leia a nota de cada aluno.
            3. Use uma função para verificar se o aluno foi aprovado.
            4. Mostre o resultado final.
        */

        // static string VerificarSituacao(double nota)
        // {
        //     if(nota >= 7)
        //     {
        //         return "Aprovado";
        //     }
        //     else
        //     {
        //         return "Reprovado";
        //     }

        // }

        // string[] alunos = new string[3];
        // double[] notas = new double[3];

        // for(int i = 0; i < alunos.Length; i++)
        // {
        //     Console.Write("Digite o nome do aluno: ");
        //     alunos[i] = Console.ReadLine();

        //     Console.WriteLine("Digite a nota: ");
        //     notas[i] = double.Parse(Console.ReadLine());
        // }
        // // alunos = ["Samuel", "Felipe", "Lucas"]
        // // notas = [7.0, 10.0, 9.5]
        // for(int i = 0; i < alunos.Length; i++)
        // {
        //     Console.WriteLine($"Aluno: {alunos[i]} - Nota: {notas[i]} - Situação: {VerificarSituacao(notas[i])}");
        // }

        // Funções matemáticas
        // Valor absoluto -> Se tiver um valor negativo ele tranforma em positivo
        // int valor = Math.Abs(-10); //10
        // Console.WriteLine(valor);

        //Potência 
        // double potencia = Math.Pow(2,3);
        // Console.WriteLine(potencia);


        // Raiz quadradrada
        // double raiz=Math.Sqrt(25);
        // Console.Write(raiz);

        // Arredondamento
        // double numero=Math.Round(3,2);
        // Console.WriteLine(numero);

        // Números aleátorios
        // Random random = new Random();
        // // int n = random.Next(1, 101); // gerar números de 1 a 100
        // int n = random.Next(1, 101); // gerar os números começando em 0
        // Console.WriteLine(n);

        // Funções string
        // Tamanho da string
        // string text="Csharp";
        // int tamanho=text.Length;
        // Console.WriteLine(tamanho);

        // Substituir texto
        // string frase="Olá, mundo";
        // frase=frase.Replace("mundo", "C#");
        // Console.WriteLine(frase);

        // Contains
        // string frase = "Estou aprendendo c#";
        // if(frase.Contains(c#))
        // {
        //     Console.WriteLine("Tem c#");
        // }
        // bool existe=frase.Contains("c#");
        // Console.WriteLine(existe);


        // List

        // List<string> nomes = new List<string>();

        // // Adicionar nomes na lista
        // nomes.Add("Ana");
        // nomes.Add("Bruno");
        // nomes.Add("Carlos");
        // nomes.Add("Pedro");
        
        // // // Remove nomes na lista
        // nomes.Remove("Bruno");

        // // foreach(string nome in nomes)
        // // {
        // //     Console.WriteLine(nome);
        // // }

        // // Console.WriteLine(nomes[0]);

        // // Tamanho da lista
        // // Console.WriteLine(nomes.Count);


        // // Console.Write("Digite um nome: ");
        // // string nomeDigitado = Console.ReadLine();
        // // if(nomes.Contains(nomeDigitado))
        // // {
        // //     Console.WriteLine("nome encontrado");
        // // }
        // // else
        // // {
        // //     Console.WriteLine("Nome não encontrado");
        // // }

        // // inserindo nomes em posições especifícas
        // nomes.Insert(2, "Paulo");

        // // Removendo nome na posição
        // nomes.RemoveAt(3);

        // //Limpando toda lista
        // nomes.Clear();
        // foreach(string nome in nomes)
        // {
        //     Console.WriteLine(nome);
        // }


        // Sistema: Removendo item digitado 
    //     List<string> produtos = new List<string>();

    //     produtos.Add("mouse");
    //     produtos.Add("teclado");
    //     produtos.Add("monitor");

    //     Console.Write("Digite o produto para remover: ");
    //     string remover = Console.ReadLine().ToLower();

    //     if(produtos.Contains(remover))
    //     {
    //         // Vai remover o produto
    //         produtos.Remove(remover);
    //         Console.WriteLine("produto: " + remover + "Removido com sucesso");

    //         foreach(string produto in produtos);
    //         {
    //             Console.WriteLine(produto);
    //         }
    //     }
    //     else
    //     {
    //         Console.WriteLine("Produto digitado NÃO existe na lista");
    //     }


    // ATIVIDADE 

    List<string> tarefas = new List<string>();
    int opcao;

    do
   {
        Console.WriteLine("MENU");
        Console.WriteLine("------------------");
        Console.WriteLine("1 - Adicionar tarefa");
        Console.WriteLine("2 - Listar tarefa");
        Console.WriteLine("3 - Remover tarefa");
        Console.WriteLine("0 - Sair");
        opcao = int.Parse(Console.ReadLine());
  
        switch(opcao)
        {
            case 1:
                Console.WriteLine("Digite a tarefa que deseja adicionar");
                string tarefa = Console.ReadLine();
                tarefas.Add(tarefa);
                break;

            case 2:
                foreach(string tarf in tarefas)
                {
                    Console.WriteLine(tarf);
                }
                break;
            case 3:
                Console.WriteLine("Digite a tarefa que deseja remover: ");
                string remover = Console.ReadLine().ToLower();

                if(tarefas.Contains(remover))
                {
                    tarefas.Remove(remover);
                    Console.WriteLine("Produto removido com sucesso!!");
                    foreach(string tf in tarefas)
                    {
                        Console.WriteLine(tf);
                    }
                }
                else
                    {
                        Console.WriteLine("A tarefa não existe");
                    }
                break;
            case 0:
                Console.WriteLine("Saindo...");
                break;
        }
    }
   while(opcao != 0);
    
     }
}
