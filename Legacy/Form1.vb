' 2026 WinPAD Team - All Rights Reserved
' Created by AustinTechNT
' Contributors: NothingOrNoLabs

Public Class Form1
    Private currentFile As String = "" ' Logic that remembers what file ur even on gng
    Private Sub Button1_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Hello World!")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem.Click
        Dim openFileDialog1 As New OpenFileDialog()
        openFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
        openFileDialog1.Title = "Select a Text File"

        If openFileDialog1.ShowDialog() = DialogResult.OK Then
            Try
                txtContent.Text = System.IO.File.ReadAllText(openFileDialog1.FileName)
                currentFile = openFileDialog1.FileName
            Catch ex As Exception
                MessageBox.Show("Could not open file: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtContent.TextChanged

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles SaveToolStripMenuItem.Click
        If currentFile = "" Then
            MessageBox.Show("Use Save As first!")
        Else
            IO.File.WriteAllText(currentFile, txtContent.Text)
            MessageBox.Show("Saved text file successfully!")
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each family As FontFamily In FontFamily.Families
            If family.IsStyleAvailable(FontStyle.Regular) Then
                cboFont.Items.Add(family.Name)
            End If
        Next
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        MessageBox.Show("WinPAD Version 1.1 | Version 2026" & vbCrLf & "Created by AustinTechNT & WinPAD Team" & vbCrLf & "Credited by NothingOrNo Labs")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles SaveAsToolStripMenuItem.Click
        Dim dialog As New SaveFileDialog()
        dialog.Filter = "Text Files (*.txt) |*.txt" ' File Extension Logic for Save As!

        If dialog.ShowDialog() = DialogResult.OK Then
            dialog.FileName = IO.Path.ChangeExtension(dialog.FileName, ".txt") ' Windows Explorer logic so when you save as, you can ONLY do .txt, nothing else.
            IO.File.WriteAllText(dialog.FileName, txtContent.Text) ' no idea whats going on hereeee xD
            currentFile = dialog.FileName
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFont.SelectedIndexChanged
        txtContent.Font = New Font(cboFont.Text, txtContent.Font.Size)
    End Sub
End Class
