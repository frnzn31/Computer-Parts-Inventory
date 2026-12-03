' Remembers which admin is signed in while the app is open.
Public Module AdminSession
    Public Property CurrentAdminId As Integer?

    ''' Purpose: Helps AdminSession clear. Other code in AdminSession calls this helper while doing that screen's work.
    Public Sub Clear()
        CurrentAdminId = Nothing
    End Sub
End Module
