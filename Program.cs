using System.Globalization;
using ListaContato.Models;
using Newtonsoft.Json;

class Program
{
    static void Main()
    {
        List<Contato> contatos = new List<Contato>();
        
        int opcao = 0;
        

        do
        {
            Console.WriteLine("\n--- Agenda de Contatos ---");
            Console.WriteLine("1- Adicionar Contato");
            Console.WriteLine("2- Listar Contato");
            Console.WriteLine("3- Buscar Contato");
            Console.WriteLine("4- Remover Contato");
            Console.WriteLine("5- Editar Contato");
            Console.WriteLine("0- Sair");
            Console.WriteLine("Escolha uma opção");

            opcao = Convert.ToInt32(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.WriteLine("Digite o nome");
                    string nome = Console.ReadLine();

                    Console.WriteLine("Digite o telefone");
                    string telefone = Console.ReadLine();

                    Console.WriteLine("Digite o email");
                    string email = Console.ReadLine();

                    contatos.Add(new Contato { Nome = nome, Telefone = telefone, Email = email });
                    Console.WriteLine("Contato adicionado!");
                    break;

                case 2:
                    Console.WriteLine("/n ---- Lista de Contatos ----");

                    foreach (var contato in contatos)
                    {
                        Console.WriteLine($"Nome: {contato.Nome} Telefone: {contato.Telefone} Email: {contato.Email}");
                        
                    }
                    break;

                case 3:
                    Console.WriteLine("Digite o nome para buscar");
                    string busca = Console.ReadLine();

                    var contatoEncontrado = contatos.Find(c => c.Nome.ToLower() == busca.ToLower());
                    if (contatoEncontrado != null)
                    {
                        Console.WriteLine($"Nome {contatoEncontrado.Nome} | Telefone {contatoEncontrado.Telefone} | email {contatoEncontrado.Email}");
                    }
                    else
                    {
                        Console.WriteLine("Contato não encontrado");
                    }
                    break;

                case 4:
                    Console.WriteLine("Digite o nome para remover");
                    string remover = Console.ReadLine();
                    var contatoRemover = contatos.Find(c => c.Nome.ToLower() == remover.ToLower());

                    if (contatoRemover != null)
                    {
                        contatos.Remove(contatoRemover);
                        Console.WriteLine("Contato removido!");
                    }
                    else
                    {
                        Console.WriteLine("Contato não encontrado");
                    }
                    break;

                 case 5:
                    Console.WriteLine("Digite o nome do contato que deseja editar");
                    string editar = Console.ReadLine();
                    var contatoEditar = contatos.Find(c =>c.Nome.ToLower() == editar.ToLower());
                    if (contatoEditar != null)
                    {
                        Console.WriteLine("Novo telefone");
                        contatoEditar.Telefone=Console.ReadLine();

                        Console.WriteLine("Novo email");
                        contatoEditar.Email=Console.ReadLine();

                    }
                    else
                    {
                        Console.WriteLine("Contato não encontrado");
                    }
                    break;


                case 0:
                    Console.WriteLine("Saindo. . . ");
                    break;
                

                 default:
                    Console.WriteLine("Opção Invalida");
                    break;

            }

        }




        while (opcao != 0);

    

    }
}