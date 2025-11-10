using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
namespace CadastroPets{

class Program
{
    static void adicionarPet(List<Pet> listaDePets)
    {
        Pet novoPet = new Pet();
        Console.WriteLine("*** Cadastro de Pets ***");
        Console.Write("Nome do Pet: ");
        novoPet.nomePet = Console.ReadLine();
        Console.Write("Raça: ");
        novoPet.raca = Console.ReadLine();
        Console.Write("Espécie: ");
        novoPet.especie = Console.ReadLine();
        Console.Write("Ano de Nascimento: ");
        novoPet.anoNascimento = int.Parse(Console.ReadLine());
        Console.Write("Nome do Tutor: ");
        novoPet.nomeTutor = Console.ReadLine();
        Console.Write("Telefone do Tutor: ");
        novoPet.telefoneTutor = Console.ReadLine();
        Console.Write("Valor do Pacote Mensal de Banho: ");
        novoPet.valorPacoteBanho = double.Parse(Console.ReadLine());
        listaDePets.Add(novoPet);
        Console.WriteLine("Pet cadastrado com sucesso!");
    }

        static void listarPets(List<Pet> lista)
    {
        Console.WriteLine("Animais no petshop");
        for (int i = 0; i < lista.Count; i++)
        {
            {
                Console.WriteLine($"*** pet {i + 1} ***");
                Console.WriteLine($"Nome: {lista[i].nomePet}");
                Console.WriteLine($"raça: {lista[i].raca}");
                Console.WriteLine($"especie: {lista[i].especie}");
                Console.WriteLine($"ano de nascimento: {lista[i].anoNascimento}");
            }

        }
    }


    static void salvarDados(List<Pet> listaDePets, string nomeArquivo)
    {
        StreamWriter writer = new StreamWriter(nomeArquivo);
        foreach (Pet pet in listaDePets)
        {
            writer.WriteLine($"{pet.nomePet};{pet.raca};{pet.especie};{pet.anoNascimento};{pet.nomeTutor};{pet.telefoneTutor};{pet.valorPacoteBanho}");
        }
        Console.WriteLine("Dados salvos com sucesso!");
        writer.Dispose();
    }

    static void carregarDados(List<Pet> listaDePets, string nomeArquivo)
    {
        if (File.Exists(nomeArquivo))
        {
            string[] linhas = File.ReadAllLines(nomeArquivo);
            foreach (string linha in linhas)
            {
                string[] campos = linha.Split(';');
                Pet pet = new Pet();
                pet.nomePet = campos[0];
                pet.raca = campos[1];
                pet.especie = campos[2];
                pet.anoNascimento = int.Parse(campos[3]);
                pet.nomeTutor = campos[4];
                pet.telefoneTutor = campos[5];
                pet.valorPacoteBanho = double.Parse(campos[6]);
                listaDePets.Add(pet);
            }
            Console.WriteLine("Dados carregados com sucesso!");
        }
        else
        {
            Console.WriteLine("Arquivo não encontrado :(");
        }
    }


        



        static int menu()
        {
            Console.WriteLine("*** Sistema de Cadastro de Pets ***");
            Console.WriteLine("1 - Cadastrar pet");
            Console.WriteLine("2 - Listar todos os pets");
            Console.WriteLine("3 - Buscar pet");
            Console.WriteLine("4 - Mostrar pets com idade acima de");
            Console.WriteLine("5 - Aumentar o valor do pacote do Animal");
            Console.WriteLine("6 - Mostrar quantidade total de Pets");
            Console.WriteLine("0 - Sair");
            int op = int.Parse(Console.ReadLine());
            return op;
        }


        static void Main()
        {
            List<Pet> listaDePets = new List<Pet>();
            int op;
            carregarDados(listaDePets, "pets.txt");
            do
            {
                op = menu();
                switch (op)
                {
                    case 1:
                        adicionarPet(listaDePets);
                        break;
                    case 2:
                        listarPets(listaDePets);
                        break;
                    
                    case 0:
                        Console.WriteLine("Saindo...");
                        salvarDados(listaDePets, "pets.txt");
                        break;
                }
                Console.ReadKey();
                Console.Clear();
            } while (op != 0);
        }
    }
}
