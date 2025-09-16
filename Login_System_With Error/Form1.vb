Public Class Form1

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            ValidateFields(txtUsername.Text, txtPassword.Text)

            If txtUsername.Text = "admin" AndAlso txtPassword.Text = "password" Then
                lblMessage.ForeColor = Color.Green
                lblMessage.Text = "Login successful!"
            Else
                lblMessage.ForeColor = Color.Red
                lblMessage.Text = "Invalid username or password."
            End If

        Catch ex As EmptyFieldException
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = ex.Message
        Catch ex As Exception
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = "An unexpected error occurred: " & ex.Message
        End Try
    End Sub

    Private Sub ValidateFields(username As String, password As String)
        If String.IsNullOrWhiteSpace(username) Then
            Throw New EmptyFieldException("Username cannot be empty.")
        End If

        If String.IsNullOrWhiteSpace(password) Then
            Throw New EmptyFieldException("Password cannot be empty.")
        End If
    End Sub

End Class

Public Class EmptyFieldException
    Inherits Exception

    Public Sub New(message As String)
        MyBase.New(message)
    End Sub
End Class