namespace Aula19;
using System.IO;

public class Program
{
    public static void Main()
    {
        string path = @"C:\Users\Aluno\Documents\C#\Aula19\";
        string fileName = "Lista_de_comprar.txt";
        string filePatch = path + fileName;

        List<string> ShoppingList = new List<string>();

        if (File.Exists(filePatch))
        {
            ShoppingList.AddRange(File.ReadAllLines(filePatch));
        }

        while (true)
        {
            Console.WriteLine("\n====Lista de comprar====");
            Console.WriteLine("1. Adicionar um item");
            Console.WriteLine("2. Remover item");
            Console.WriteLine("3. Exibir lista");
            Console.WriteLine("4. Exportar lista em .txt");
            Console.WriteLine("Escolha um item para continuar:");

            string choiceUSer = Console.ReadLine();

            switch (choiceUSer)
            {
                case "1":
                    Console.WriteLine("Digite o nome do item para armazenar");
                    string itemInsert = Console.ReadLine();

                    if (!string.IsNullOrEmpty(itemInsert))
                    {
                        ShoppingList.Add(itemInsert);
                        Console.WriteLine($"Item '{itemInsert}' adicionado com sucesso");
                    }
                    else
                    {
                        Console.WriteLine("item não pode ser adicionado");
                    }
                    break;

                case "2":
                    Console.WriteLine("Digite o nome do item para remover");
                    string itemRemove = Console.ReadLine();


                    if (ShoppingList.Remove(itemRemove))
                    {
                        Console.WriteLine($" Item '{itemRemove}' Removido com sucesso");
                    }
                    else
                    {
                        Console.WriteLine("Item não encontrado");
                    }
                    break;

                case "3":
                    Console.WriteLine("\nExibir sua lista de compras");
                    if (ShoppingList.Count == 0)
                    {
                        Console.WriteLine("Sua lista esta vazia");
                    }
                    else
                    {
                        for (int i = 0; i < ShoppingList.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {ShoppingList[i]}");
                        }
                    }
                    break;
                case "4":

                    File.WriteAllLines(filePatch, ShoppingList);
                    Console.WriteLine("Lista salva com sucesso");
                    return;

                default:
                    Console.WriteLine("Opção invalida. Tente novamente");
                    break;
            }

        }
    }
}