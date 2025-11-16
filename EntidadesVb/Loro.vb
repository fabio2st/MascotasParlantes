Public Class Loro
	Private _nombre As String
	Private _fechaNacimiento As DateTime
	Private _memoria As List(Of String)

	Public Sub New()
		_nombre = String.Empty
		_fechaNacimiento = DateTime.Today
		_memoria = New List(Of String)()
	End Sub

	Public Property Nombre As String
		Set(value As String)
			_nombre = value
		End Set
		Get
			Return _nombre
		End Get
	End Property

	Public Property FechaNacimiento As DateTime
		Set(value As DateTime)
			_fechaNacimiento = value
		End Set
		Get
			Return _fechaNacimiento
		End Get
	End Property

	Public ReadOnly Property Edad As Short
		Get
			Return CalcularEdad(FechaNacimiento)
		End Get
	End Property

	Private Function CalcularEdad(fechaNacimiento As DateTime) As Short
		Dim fechaActual As DateTime = DateTime.Today
		Dim años As Integer = fechaActual.Year - fechaNacimiento.Year
		If (fechaActual.Month < fechaNacimiento.Month) Or
		   (fechaActual.Month = fechaNacimiento.Month And fechaActual.Day < fechaNacimiento.Day) Then
			años -= 1
		End If
		Return años
	End Function

	Public Overridable Sub Escuchar(frase As String)
		_memoria.Add(frase)
	End Sub

	Private indiceHablar As Integer = 0
	Public Function Hablar() As String
		If _memoria.Count = 0 Then
			Return String.Empty
		End If
		If indiceHablar >= _memoria.Count Then
			indiceHablar = 0
		End If
		Dim resultado As String = String.Join(" ", _memoria.GetRange(0, indiceHablar + 1))
		indiceHablar += 1
		Return resultado
	End Function

	Public Overrides Function ToString() As String
		Return $"Loro {Nombre}"
	End Function
End Class
