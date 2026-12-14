Imports TouchTest
Imports TouchTest.CustomController_Data



Public Class Class1
    Implements TouchTest.CustomController_Data.CustomController_Interface

    Public Shared UI As TouchTest.UI
    Public Shared TryController As TouchTest.TryController

    Public Shared Hoster As CustomController_Handler
    Public Shared FormCollection As Windows.Forms.FormCollection

    Public ReadOnly Property Name As String Implements CustomController_Interface.Name
        Get
            Return "TestCode"
        End Get
    End Property

    Public ReadOnly Property VerifyedCode_ID As String Implements CustomController_Interface.VerifyedCode_ID
        Get
            Return "825162"
        End Get
    End Property

    Public ReadOnly Property RemoveTaskbar As Boolean Implements CustomController_Interface.RemoveTaskbar
        Get
            Return False
        End Get
    End Property

    Public Sub ExecuteForm1Subs(Form1_Form As Form1) Implements CustomController_Interface.ExecuteForm1Subs
    End Sub

    Public Sub ExecuteUISubs(UI_Form As UI) Implements CustomController_Interface.ExecuteUISubs
        UI = UI_Form

        Dim jj As New Windows.Forms.Form
        jj.Show()
    End Sub

    Public Sub ExecuteTryControllerSubs(TryController_Form As TryController) Implements CustomController_Interface.ExecuteTryControllerSubs
        TryController = TryController_Form
    End Sub

    Public Sub Initialize(host As CustomController_UI_Handler) Implements CustomController_Interface.Initialize
        Hoster = host
    End Sub

    Public Sub ConfigFormCollection(Collection As Windows.Forms.FormCollection) Implements CustomController_Interface.ConfigFormCollection
        FormCollection = Collection
    End Sub
End Class
