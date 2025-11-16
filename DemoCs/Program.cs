using EntidadesCs;

namespace DemoCs
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Loro loro = new Loro();
			loro.Nombre = "Pepito";
			loro.FechaNacimiento = new DateTime(2022, 10, 4);

			Console.WriteLine("Hello, " + loro.Nombre);
			Console.WriteLine("Nacio en: " + loro.FechaNacimiento);
            Console.WriteLine("Edad: " + loro.Edad);

			// test métodos
			loro.Escuchar("Papita");
			loro.Escuchar("pa el loro");
			loro.Escuchar("Juan");

			Console.WriteLine(loro.ToString() + " hablando:");
			Console.WriteLine(loro.Hablar());
			Console.WriteLine(loro.Hablar());
			Console.WriteLine(loro.Hablar());
			Console.WriteLine(loro.Hablar());

			loro.Escuchar("tengo hambre");
			Console.WriteLine(loro.Hablar());
			Console.WriteLine(loro.Hablar());
			Console.WriteLine(loro.Hablar());
			Console.WriteLine(loro.Hablar());

			Cotorra cotorra1 = new Cotorra();
			cotorra1.Nombre = "Lola";
			cotorra1.FechaNacimiento = new DateTime(2020, 5, 15);
			Console.WriteLine(Environment.NewLine + "Hello, " + cotorra1.Nombre);
			Console.WriteLine("Nacio en: " + cotorra1.FechaNacimiento);
			Console.WriteLine("Edad: " + cotorra1.Edad);
			Console.WriteLine("Edad Humana: " + cotorra1.EdadHumana);

			cotorra1.Escuchar("Hola");
			cotorra1.Escuchar("¿Cómo estás?");
			cotorra1.Escuchar("Adiós");
			Console.WriteLine(cotorra1.ToString() + " hablando:");
			Console.WriteLine(cotorra1.Hablar());
			Console.WriteLine(cotorra1.Hablar());
			Console.WriteLine(cotorra1.Hablar());
			Console.WriteLine(cotorra1.Hablar());
			cotorra1.Escuchar("Estoy feliz");
			Console.WriteLine(cotorra1.Hablar());
			Console.WriteLine(cotorra1.Hablar());
			Console.WriteLine(cotorra1.Hablar());

			Jaula jaula = new Jaula();
			jaula.Nombre = "Pajarera";
			Console.WriteLine(jaula.ToString());

			jaula.Loro = loro;
			jaula.AddCotorra(cotorra1);
			jaula.AddCotorra(new Cotorra() { Nombre = "Mimi", FechaNacimiento = new DateTime(2021, 3, 22) });
			jaula.AddCotorra(new Cotorra() { Nombre = "Kiki", FechaNacimiento = new DateTime(2019, 11, 30) });
			Cotorra cotorra4 = new Cotorra() { Nombre = "Nina", FechaNacimiento = new DateTime(2022, 1, 10) };
			jaula.AddCotorra(cotorra4); // no se agrega porque ya hay 3 cotorras
			Console.WriteLine("Loro en la jaula: " + jaula.Loro.ToString());
			MostrarCotorras(jaula);
			jaula.RemoveCotorra(cotorra1);
			jaula.AddCotorra(cotorra4);
			MostrarCotorras(jaula);
		}

		private static void MostrarCotorras(Jaula jaula)
		{
			Console.WriteLine("Cotorra en la jaula: ");
			foreach (Cotorra cotorra in jaula.GetCotorras())
			{
				Console.WriteLine("- " + cotorra.ToString());
			}
		}
	}
}
