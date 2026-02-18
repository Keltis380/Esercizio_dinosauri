using System;
using static System.Console;

namespace MercatoDinosauri
{
	// Enum dei tipi di dinosauro disponibili
	enum TipoDinosauro
	{
		Brontosauro,
		Triceratopo,
		Pterodattilo,
		TRex,
		Stegosauro
	}

	// Enum delle taglie dei dinosauri
	enum Taglia
	{
		Piccolo,
		Medio,
		Grande
	}

	struct Dinosauro
	{
		public int codice;          // identificativo unico del dinosauro
		public TipoDinosauro tipo;  // tipo di dinosauro
		public Taglia taglia;       // taglia (piccolo, medio, grande)
		public int age;             // età in anni
		public int forza;           // forza (1-100)
		public string proprietario; // nome del proprietario

		// Costruttore per inizializzare il dinosauro
		public Dinosauro(int codice, TipoDinosauro tipo, Taglia taglia, int age, int forza, string proprietario)
		{
			this.codice = codice;
			this.tipo = tipo;
			this.taglia = taglia;
			this.age = age;
			this.forza = forza;
			this.proprietario = proprietario;
		}

		// Restituisce una stringa descrittiva del dinosauro
		public string Descrizione()
		{
			return "Codice: " + codice +
				   " | Tipo: " + tipo +
				   " | Taglia: " + taglia +
				   " | Age: " + age +
				   " | Forza: " + forza +
				   " | Proprietario: " + proprietario;
		}

		// Cambia il proprietario del dinosauro
		public void CambiaProprietario(string nuovo)
		{
			proprietario = nuovo;
		}
	}

	class Program
	{
		static Dinosauro[] recinto = new Dinosauro[100]; // array che contiene i dinosauri nel recinto
		static int quanti = 0; // numero di dinosauri inseriti nel recinto

		static void Main(string[] args)
		{
			int scelta = 0;

			// Menu principale: ripete finché l'utente non sceglie "Esci"
			while (scelta != 7)
			{
				WriteLine("\n1 Inserisci dinosauro");
				WriteLine("2 Sostituisci dinosauro");
				WriteLine("3 Scambia proprietari");
				WriteLine("4 Visualizza tutti");
				WriteLine("5 Filtra per tipo");
				WriteLine("6 Filtra per taglia");
				WriteLine("7 Esci");

				int.TryParse(ReadLine(), out scelta);

				if (scelta == 1) Inserisci();
				if (scelta == 2) Sostituisci();
				if (scelta == 3) Scambia();
				if (scelta == 4) Visualizza();
				if (scelta == 5) FiltraTipo();
				if (scelta == 6) FiltraTaglia();
			}
		}

		// Inserisce un nuovo dinosauro nel recinto
		static void Inserisci()
		{
			WriteLine("Codice:");
			int codice = int.Parse(ReadLine());

			WriteLine("Tipo (0=Brontosauro, 1=Triceratopo, 2=Pterodattilo, 3=TRex, 4=Stegosauro):");
			int tipo = int.Parse(ReadLine());

			WriteLine("Taglia (0=Piccolo, 1=Medio, 2=Grande):");
			int taglia = int.Parse(ReadLine());

			WriteLine("Age del dinosauro (anni):");
			int age = int.Parse(ReadLine());

			WriteLine("Forza (1-100):");
			int forza = int.Parse(ReadLine());

			WriteLine("Proprietario:");
			string proprietario = ReadLine();

			// Inserisce il dinosauro nell'array
			recinto[quanti] = new Dinosauro(
				codice,
				(TipoDinosauro)tipo,
				(Taglia)taglia,
				age,
				forza,
				proprietario
			);

			quanti++; 
		}

		// Sostituisce un dinosauro cercandolo per codice
		static void Sostituisci()
		{
			WriteLine("Codice del dinosauro da sostituire:");
			int codice = int.Parse(ReadLine());

			for (int i = 0; i < quanti; i++)
			{
				if (recinto[i].codice == codice)
				{
					WriteLine("Inserisci i dati del nuovo dinosauro:");
					Inserisci();

					// Sostituisce il dinosauro vecchio con l'ultimo inserito
					recinto[i] = recinto[quanti - 1];
					quanti--; // riduce il contatore perché abbiamo copiato l'ultimo in posizione i
					break;
				}
			}
		}

		// Scambia i proprietari tra due dinosauri
		static void Scambia()
		{
			WriteLine("Codice primo dinosauro:");
			int c1 = int.Parse(ReadLine());

			WriteLine("Codice secondo dinosauro:");
			int c2 = int.Parse(ReadLine());

			int i1 = -1;
			int i2 = -1;

			// Cerca gli indici dei dinosauri
			for (int i = 0; i < quanti; i++)
			{
				if (recinto[i].codice == c1) i1 = i;
				if (recinto[i].codice == c2) i2 = i;
			}

			// Se entrambi trovati, scambia i proprietari
			if (i1 != -1 && i2 != -1)
			{
				string temp = recinto[i1].proprietario;

				Dinosauro d1 = recinto[i1];
				Dinosauro d2 = recinto[i2];

				d1.CambiaProprietario(d2.proprietario);
				d2.CambiaProprietario(temp);

				recinto[i1] = d1;
				recinto[i2] = d2;
			}
		}

		// Visualizza tutti i dinosauri
		static void Visualizza()
		{
			for (int i = 0; i < quanti; i++)
			{
				WriteLine(recinto[i].Descrizione());
			}
		}

		// Filtra dinosauri per tipo
		static void FiltraTipo()
		{
			WriteLine("Tipo (0-4):");
			int tipo = int.Parse(ReadLine());

			for (int i = 0; i < quanti; i++)
			{
				if (recinto[i].tipo == (TipoDinosauro)tipo)
					WriteLine(recinto[i].Descrizione());
			}
		}

		// Filtra dinosauri per taglia
		static void FiltraTaglia()
		{
			WriteLine("Taglia (0-2):");
			int taglia = int.Parse(ReadLine());

			for (int i = 0; i < quanti; i++)
			{
				if (recinto[i].taglia == (Taglia)taglia)
					WriteLine(recinto[i].Descrizione());
			}
		}
	}
}
