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
        }
	}
}
