Public Class Form1
    Private Sub btnCounter_Click(sender As Object, e As EventArgs) Handles btnCounter.Click

        Dim iMax As Integer
        Dim iEvenOrOdd As String
        Dim X As Integer

        iMax = InputBox("What number do you want to count up tp")
        iEvenOrOdd = InputBox("Do you want to count in even numbers or odd")

        If iEvenOrOdd.ToLower = "even" Then
            For X = 2 To iMax Step 2
                MsgBox(X)
            Next
        ElseIf iEvenOrOdd.ToLower = "odd" Then
            For X = 1 To iMax Step 2
                MsgBox(X)
            Next
        End If
    End Sub
End Class
