using System;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("entrez une adresse ip et son CIDR, ex : 192.168.1.130/26");
		//lécture du clavier
        string texte = Console.ReadLine();
		//découpage / et .
        string[] morceaux = texte.Split('/');
        string[] adresse = morceaux[0].Split('.');
		//conversion du prefixe
        int prefixe = int.Parse(morceaux[1]);
		//affichage
		for ( int i = 0; i < 4; i = i + 1 )
		{
			int valeur = int.Parse(adresse[i]);
			Console.WriteLine($"octet {i} : {valeur}");
		}
		Console.WriteLine($"préfixe : {prefixe}");
    }
}
