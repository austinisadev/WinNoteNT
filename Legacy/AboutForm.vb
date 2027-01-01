Public Class AboutForm
    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Process.Start("explorer.exe", "https://github.com/austinisadev/WinNoteNT")
    End Sub

    Private Sub AboutForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Application.IsDarkModeEnabled Then PictureBox1.Image = My.Resources.logo_dark
    End Sub
End Class