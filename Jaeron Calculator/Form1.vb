Imports System.Windows.Forms

Public Class Form1

    Dim calc As New Calculator()

    Private Sub AppendDigit(digit As String)
        If calc.IsNewEntry Then
            TextBox3.Clear()
            calc.IsNewEntry = False
        End If
        TextBox3.Text &= digit
    End Sub


    Private Sub Digit_Click(sender As Object, e As EventArgs) Handles Button2.Click, Button3.Click, Button4.Click,
        Button6.Click, Button7.Click, Button8.Click, Button9.Click, Button10.Click, Button11.Click, Button14.Click

        Dim btn As Button = CType(sender, Button)
        AppendDigit(btn.Text)
    End Sub


    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        If Not TextBox3.Text.Contains(".") Then
            AppendDigit(".")
        End If
    End Sub


    Private Sub Operator_Click(sender As Object, e As EventArgs) Handles Button1.Click, Button5.Click, Button17.Click, Button16.Click
        Dim btn As Button = CType(sender, Button)

        If Double.TryParse(TextBox3.Text, Nothing) Then
            calc.CurrentValue = Val(TextBox3.Text)
            calc.Operator = btn.Text.Chars(0)
            calc.IsNewEntry = True
        End If
    End Sub


    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        Try
            Dim result As Double = calc.Calculate(Val(TextBox3.Text))
            TextBox3.Text = result.ToString()
            calc.IsNewEntry = True
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        TextBox3.Clear()
        calc.Clear()
    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        If TextBox3.Text.Length > 0 Then
            TextBox3.Text = TextBox3.Text.Substring(0, TextBox3.Text.Length - 1)
        End If
    End Sub

End Class

Public Class Calculator
    Private _valueHolder As Double
    Private _operator As Char
    Private _isNewEntry As Boolean = True

    Public Property CurrentValue As Double
        Get
            Return _valueHolder
        End Get
        Set(value As Double)
            _valueHolder = value
        End Set
    End Property

    Public Property [Operator] As Char
        Get
            Return _operator
        End Get
        Set(value As Char)
            _operator = value
        End Set
    End Property

    Public Property IsNewEntry As Boolean
        Get
            Return _isNewEntry
        End Get
        Set(value As Boolean)
            _isNewEntry = value
        End Set
    End Property

    Public Function Calculate(secondValue As Double) As Double
        Select Case _operator
            Case "+"c
                _valueHolder += secondValue
            Case "-"c
                _valueHolder -= secondValue
            Case "*"c
                _valueHolder *= secondValue
            Case "/"c
                If secondValue <> 0 Then
                    _valueHolder /= secondValue
                Else
                    Throw New DivideByZeroException("Cannot divide by zero.")
                End If
        End Select

        Return _valueHolder
    End Function

    Public Sub Clear()
        _valueHolder = 0
        _operator = Nothing
        _isNewEntry = True
    End Sub
End Class
