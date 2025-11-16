Public Class Cotorra
    Inherits Loro

    Private _estaEscuchando As Boolean

    Public Sub New()
        MyBase.New()
        _estaEscuchando = True
    End Sub

    Public ReadOnly Property EdadHumana() As Int16
        Get
            Return Edad * 2
        End Get
    End Property

    Public Overrides Sub Escuchar(ByVal value As String)
        If _estaEscuchando Then
            MyBase.Escuchar(value)
        End If
        _estaEscuchando = Not _estaEscuchando
    End Sub

    Public Overrides Function ToString() As String
        Return "Cotorra " & Nombre
    End Function
End Class
