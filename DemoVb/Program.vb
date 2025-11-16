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
	End Sub
End Module
