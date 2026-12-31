Public Class AboutForm
    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Process.Start("explorer.exe", "https://github.com/austinisadev/WinNoteNT")
    End Sub
End Class