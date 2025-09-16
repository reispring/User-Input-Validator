Public Class Form1
    Private Sub btnValidate_Click(sender As Object, e As EventArgs) Handles btnValidate.Click
        Try

            Dim age As Integer = Integer.Parse(txtAge.Text)

            If age < 0 Then
                Throw New ApplicationException("Age cannot be negative.")
            End If


            lblResult.Text = "Valid Age: " & age.ToString()

        Catch ex As FormatException
            lblResult.Text = "Please enter a valid number for age."
        Catch ex As ApplicationException
            lblResult.Text = ex.Message
        End Try

    End Sub
End Class
