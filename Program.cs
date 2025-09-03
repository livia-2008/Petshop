using System;
using System.Drawing;
using System.Collections.Generic;

class program 
{
 static void Main ()
 {      
        Petshop L = new Petshop();

        Cachorro dog1 = new Cachorro("Rex", 3, "pitbull");
        Gato cat1 = new Gato("Marrie", 2, "Branca");
        Cachorro dog2 = new Cachorro("Bob", 5, "Bulldog");

        L.AdicionarAnimal(dog1);
        L.AdicionarAnimal(cat1);
        L.AdicionarAnimal(dog2);

        L.ListarAnimais();

        Console.ReadLine();
 }
}

class Animal 
{  
    public string Nome;
    public int Idade;

    public Animal(string n,int i)
    {
        Nome = n;
        Idade = i;
    }

    public virtual void EmitirSom()
    {
      Console.WriteLine("som genérico");
    }

    public virtual void ExibirInfo()
    {
       Console.WriteLine($"Nome: {Nome}, Idade: {Idade}");
    }

  }
  
class Cachorro: Animal
{
    public string Raca;

    public Cachorro (string n, int i, string r) : base(n,i)
    {
        Raca = r;
    }

 public override void EmitirSom()
 {
      Console.WriteLine("au-au");
    
 }

   public override void ExibirInfo()
   {
     Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Raca:{Raca} ");
   }
}

class Gato: Animal 
{
    public string Cor;
    public Gato (string n, int i,string c) : base (n,i)
    {
        Cor = c;
    }

    public override void EmitirSom()
    {
      Console.WriteLine(" Miau");
    }

   public override void ExibirInfo()
   {
    Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Cor:{Cor} ");
    
   }
}

class Petshop
{
    List<Animal> animais = new List<Animal>();

    public void AdicionarAnimal(Animal a )
    {
        animais.Add(a);
    }
    public void ListarAnimais ()
    {
        foreach ( Animal a in animais)
        {
            a.ExibirInfo();
            a.EmitirSom();
            Console.WriteLine();
        }
    }
}
