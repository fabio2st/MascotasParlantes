Imports System
Imports EntidadesVb

Module Program
	Sub Main(args As String())
		Dim loro As New Loro()

		loro.Nombre = "Pepito"
		loro.FechaNacimiento = New DateTime(2022, 10, 4)

		Console.WriteLine("Hello, " & loro.Nombre)
		Console.WriteLine("Nacio en: " & loro.FechaNacimiento)
		Console.WriteLine("Edad: " & loro.Edad)

		' test métodos
		loro.Escuchar("Papita")
		loro.Escuchar("pa el loro")
		loro.Escuchar("Juan")

		Console.WriteLine(loro.ToString() & " hablando:")
		Console.WriteLine(loro.Hablar())
		Console.WriteLine(loro.Hablar())
		Console.WriteLine(loro.Hablar())
		Console.WriteLine(loro.Hablar())

		loro.Escuchar("tengo hambre")
		Console.WriteLine(loro.Hablar())
		Console.WriteLine(loro.Hablar())
		Console.WriteLine(loro.Hablar())
		Console.WriteLine(loro.Hablar())

		Dim cotorra1 As New Cotorra()
		cotorra1.Nombre = "Lola"
		cotorra1.FechaNacimiento = New DateTime(2020, 5, 15)
		Console.WriteLine(vbCrLf & "Hello, " & cotorra1.Nombre)
		Console.WriteLine("Nacio en: " & cotorra1.FechaNacimiento)
		Console.WriteLine("Edad: " & cotorra1.Edad)
		Console.WriteLine("Edad Humana: " & cotorra1.EdadHumana)
		' test métodos
		cotorra1.Escuchar("Hola")
		cotorra1.Escuchar("¿Cómo estás?")
		cotorra1.Escuchar("Adiós")
		Console.WriteLine(cotorra1.ToString() & " hablando:")
		Console.WriteLine(cotorra1.Hablar())
		Console.WriteLine(cotorra1.Hablar())
		Console.WriteLine(cotorra1.Hablar())
		Console.WriteLine(cotorra1.Hablar())
		cotorra1.Escuchar("Estoy feliz")
		Console.WriteLine(cotorra1.Hablar())
		Console.WriteLine(cotorra1.Hablar())
		Console.WriteLine(cotorra1.Hablar())

		Dim jaula As New Jaula()
		jaula.Nombre = "Pajarera"
		Console.WriteLine(jaula.ToString())

		jaula.Loro = loro
		jaula.AddCotorra(cotorra1)
		jaula.AddCotorra(New Cotorra() With {.Nombre = "Mimi", .FechaNacimiento = New DateTime(2021, 3, 10)})
		jaula.AddCotorra(New Cotorra() With {.Nombre = "Kiki", .FechaNacimiento = New DateTime(2019, 7, 22)})
		Dim cotorra4 As Cotorra = New Cotorra() With {.Nombre = "Nina", .FechaNacimiento = New DateTime(2022, 1, 5)}
		jaula.AddCotorra(cotorra4) ' No se agrega
		Console.WriteLine("Loro en la jaula: " & jaula.Loro.ToString())
		MostrarCotorras(jaula)
		jaula.RemoveCotorra(cotorra1)
		jaula.AddCotorra(cotorra4)
		MostrarCotorras(jaula)
	End Sub

	Private Sub MostrarCotorras(jaula As Jaula)
		Console.WriteLine("Cotorras en la jaula:")
		For Each cotorra As Cotorra In jaula.GetCotorras()
			Console.WriteLine("- " & cotorra.ToString())
		Next
	End Sub
End Module
