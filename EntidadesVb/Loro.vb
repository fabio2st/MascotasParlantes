Public Class Loro
	Private _nombre As String
	Private _fechaNacimiento As DateTime

	Sub Loro()
		_nombre = String.Empty
		_fechaNacimiento = DateTime.Today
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
		Return DateTime.Today.Subtract(fechaNacimiento).TotalDays / 365
	End Function

End Class
