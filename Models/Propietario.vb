Public Class Propietario
    Inherits Persona
    Private _idPropietario As Integer
    Private _numVehculos As String
    Public Sub New()
        ' Constructor por defecto
        MyBase.New()
    End Sub

    Public Sub New(idPropietario As Integer, numVehculos As String)
        Me.IdPropietario = idPropietario
        Me.NumVehculos = numVehculos
    End Sub

    Public Sub New(idPropietario As Integer, numVehculos As String, persona As Persona)
        MyBase.New(persona.IdPersona, persona.Nombre, persona.Apellido, persona.Apellido2, persona.Nacionalidad,
                   persona.FechaNacimiento, persona.Telefono)
        Me.IdPropietario = idPropietario
        Me.NumVehculos = numVehculos
    End Sub

    Public Property IdPropietario As Integer
        Get
            Return _idPropietario
        End Get
        Set(value As Integer)
            _idPropietario = value
        End Set
    End Property

    Public Property NumVehculos As String
        Get
            Return _numVehculos
        End Get
        Set(value As String)
            _numVehculos = value
        End Set
    End Property
End Class
