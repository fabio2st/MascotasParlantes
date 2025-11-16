Public Class Jaula
	Private _loro As Loro
	Private _cotorras As List(Of Cotorra)
	Public Sub New()
		_loro = Nothing
		_cotorras = New List(Of Cotorra)()
	End Sub
	Public Property Nombre As String
	Public Property Loro As Loro
		Get
			Return _loro
		End Get
		Set
			_loro = Value
		End Set
	End Property
	Public Sub AddCotorra(cotorra As Cotorra)
		If _cotorras.Count < 3 Then
			_cotorras.Add(cotorra)
		End If
	End Sub
	Public Function GetCotorras() As List(Of Cotorra)
		Return _cotorras
	End Function
	Public Sub RemoveCotorra(cotorra As Cotorra)
		_cotorras.Remove(cotorra)
	End Sub
	Public Overrides Function ToString() As String
		Return "Jaula: " & Nombre
	End Function
End Class
