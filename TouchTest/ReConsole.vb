Public Class ReConsole
    Private Sub ReConsole_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UI.NeedThat = 2
        CustomController_Data.LoadCodeParts()
        If Environment.CommandLine.Contains("/NoShowConsole") = False Then
            Console.Show()
        End If
        Close()
    End Sub
End Class