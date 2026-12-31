' 2026 WinPAD Team - All Rights Reserved
' 
' Created by AustinTechNT
' Contributors: NothingOrNoLabs
' Last updated 12/28/2026
' Version 1.0 (RELEASED WOOHOO!)

Imports System.DirectoryServices.ActiveDirectory
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Window

Public Class Form1
    Private currentFile As String = "" ' Logic that remembers what file ur even on gng
    Private Sub Button1_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Hello World!") 'LOL WHY IS TS STILL HERE XDDDD
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem.Click
        If txtContent.Modified AndAlso MessageBox.Show("Discard unsaved changes?", "WinNoteNT - Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.No Then Exit Sub

        Dim openFileDialog1 As New OpenFileDialog()
        openFileDialog1.Filter = "Text and Rich Text|*.txt;*.rtf|All Files (*.*)|*.*"
        openFileDialog1.Title = "Select a Text File"

        If openFileDialog1.ShowDialog() = DialogResult.OK Then
            Try
                If openFileDialog1.FileName.ToLower().EndsWith(".rtf") Then txtContent.LoadFile(openFileDialog1.FileName) Else txtContent.Text = IO.File.ReadAllText(openFileDialog1.FileName)
                txtContent.Modified = False
                currentFile = openFileDialog1.FileName
                Me.Text = IO.Path.GetFileName(currentFile) & " - WinNoteNT"
            Catch ex As Exception
                MessageBox.Show("Could not open file: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtContent.TextChanged

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles SaveToolStripMenuItem.Click
        If currentFile = "" Then
            SaveAsToolStripMenuItem.PerformClick() 'Code in place for the save as logic, MAN I REALLY NEED TO FIX THIS CRAP
            Exit Sub
        End If

        Try
            If currentFile.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase) Then
                txtContent.SaveFile(currentFile, RichTextBoxStreamType.RichText)
            Else
                IO.File.WriteAllText(currentFile, txtContent.Text)
            End If
            txtContent.Modified = False
        Catch ex As Exception
            MessageBox.Show("Could not save this file: " & ex.Message)
        End Try
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each family As FontFamily In FontFamily.Families
            If family.IsStyleAvailable(FontStyle.Regular) Then
                cboFont.Items.Add(family.Name)
            End If
        Next
        cboSize.Text = "11" 'Default Font Size
        cboFont.Text = "Arial" 'Default Font
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click 'About button right here
        Using box As New AboutForm()
            box.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles SaveAsToolStripMenuItem.Click
        Dim dialog As New SaveFileDialog()
        dialog.Filter = "Text Files (*.txt)|*.txt|Rich Text (*.rtf)|*.rtf" ' SAVE AS LOGIC FOR SAVE AS/SAVE IN CONTEXT

        If Dialog.ShowDialog() = DialogResult.OK Then
            If Dialog.FileName.ToLower().EndsWith(".rtf") Then
                txtContent.SaveFile(Dialog.FileName)
            Else
                IO.File.WriteAllText(Dialog.FileName, txtContent.Text)
            End If
            txtContent.Modified = False
            currentFile = Dialog.FileName
            Me.Text = IO.Path.GetFileName(currentFile) & " - WinNoteNT"
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFont.SelectedIndexChanged
        txtContent.Font = New Font(cboFont.Text, txtContent.Font.Size)
    End Sub

    Private Sub UndoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UndoToolStripMenuItem.Click
        txtContent.Undo() 'Undo Logic
    End Sub

    Private Sub RedoToolStripMenuItem_Click(sender As Object, e As EventArgs)
        txtContent.Redo() 'Redo Logic
    End Sub

    Private Sub CutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CutToolStripMenuItem.Click
        txtContent.Cut() 'Cut Logic
    End Sub

    Private Sub CopyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CopyToolStripMenuItem.Click
        txtContent.Copy() 'Copy Logic
    End Sub

    Private Sub PasteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PasteToolStripMenuItem.Click
        txtContent.Paste() 'Paste Logic
    End Sub

    Private Sub SelectAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelectAllToolStripMenuItem.Click
        txtContent.SelectAll() 'Select All Logic
    End Sub

    Private Sub ZoomInToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ZoomInToolStripMenuItem.Click
        txtContent.ZoomFactor = Math.Min(txtContent.ZoomFactor + 0.1F, 5.0F) ' Zoom In Logic
    End Sub

    Private Sub ZoomOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ZoomOutToolStripMenuItem.Click
        txtContent.ZoomFactor = Math.Max(txtContent.ZoomFactor - 0.1F, 0.5F) 'Zoom Out Logic
    End Sub

    Private Sub ResetZoomToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ResetZoomToolStripMenuItem.Click
        txtContent.ZoomFactor = 1.0F 'Reset Zoom Logic
    End Sub

    Private Sub WordWrapToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WordWrapToolStripMenuItem.Click
        txtContent.WordWrap = Not txtContent.WordWrap
        WordWrapToolStripMenuItem.Checked = txtContent.WordWrap
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not txtContent.Modified Then Exit Sub

        Dim answer = MessageBox.Show("Save your Changes?", "WinNoteNT - Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information)

        If answer = DialogResult.Yes Then
            If currentFile = "" Then SaveAsToolStripMenuItem.PerformClick() Else SaveAsToolStripMenuItem.PerformClick()
            Me.Text = "Untitled - WinNoteNT"
        End If

        e.Cancel = answer = DialogResult.Cancel OrElse (answer = DialogResult.Yes AndAlso txtContent.Modified)
    End Sub

    Private Sub NewFileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NewFileToolStripMenuItem.Click
        If txtContent.Modified AndAlso MessageBox.Show("Discard unsaved changes?", "WinNoteNT - Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Exit Sub 'Discard unsaved changes dialog when creating a new file

        txtContent.Clear()
        txtContent.Modified = False
        currentFile = ""
    End Sub

    Private Sub btnBold_Click(sender As Object, e As EventArgs) Handles btnBold.Click
        Dim f = txtContent.SelectionFont
        If f IsNot Nothing Then txtContent.SelectionFont = New Font(f, f.Style Xor FontStyle.Bold) 'Bold Button Logic
    End Sub

    Private Sub btnItalic_Click(sender As Object, e As EventArgs) Handles btnItalic.Click
        Dim f = txtContent.SelectionFont
        If f IsNot Nothing Then txtContent.SelectionFont = New Font(f, f.Style Xor FontStyle.Italic) 'Italic Button Logic
    End Sub

    Private Sub txtContent_TextChanged(sender As Object, e As EventArgs) Handles txtContent.TextChanged
        Dim words = txtContent.Text.Split({" "c, ControlChars.Lf, ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries)
        lblCount.Text = $"Lines: {txtContent.Lines.Length} - Words: {words.Length} - Characters: {txtContent.TextLength}"
    End Sub

    Private Sub FindToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FindToolStripMenuItem.Click
        Dim Word = InputBox("What would you like to find?", "Find", "", Me.Left + Me.Width \ 2 - 234, Me.Top + Me.Height \ 2 - 98)
        If Word = "" Then Exit Sub

        If txtContent.Find(Word) = -1 Then
            MessageBox.Show("Not Found!")
        Else
            txtContent.Focus()
        End If
    End Sub

    Private Sub Button1_Click_2(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f = txtContent.SelectionFont
        If f IsNot Nothing Then txtContent.SelectionFont = New Font(f, f.Style Xor FontStyle.Underline) 'Underline Button Logic
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        SaveToolStripMenuItem.PerformClick()
    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        SaveAsToolStripMenuItem.PerformClick()
    End Sub

    Private Sub TimeDateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TimeDateToolStripMenuItem.Click
        txtContent.SelectedText = DateTime.Now.ToString() 'Date/Time button!
    End Sub

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        txtContent.Focus() 'Prevents the font box from being highlighted upon startup, starts in the text box.
    End Sub

    Private Sub btnCopy_Click(sender As Object, e As EventArgs) Handles btnCopy.Click
        CopyToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnCut_Click(sender As Object, e As EventArgs) Handles btnCut.Click
        CutToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnPaste_Click(sender As Object, e As EventArgs) Handles btnPaste.Click
        PasteToolStripMenuItem.PerformClick() 'Paste function
    End Sub

    Private Sub btnUnderline_Click(sender As Object, e As EventArgs) Handles btnUnderline.Click
        Dim f = txtContent.SelectionFont
        If f IsNot Nothing Then txtContent.SelectionFont = New Font(f, f.Style Xor FontStyle.Underline) 'Underline Button Logic
    End Sub

    Private Sub btnZoomIn_Click(sender As Object, e As EventArgs) Handles btnZoomIn.Click
        ZoomInToolStripMenuItem.PerformClick()
    End Sub

    Private Sub btnZoomOut_Click(sender As Object, e As EventArgs) Handles btnZoomOut.Click
        ZoomOutToolStripMenuItem.PerformClick()
    End Sub

    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        txtContent.Redo()
    End Sub

    Private Sub btnRedo_Click(sender As Object, e As EventArgs) Handles btnRedo.Click
        UndoToolStripMenuItem.PerformClick()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub CutToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CutToolStripMenuItem1.Click
        CutToolStripMenuItem.PerformClick()
    End Sub

    Private Sub CopyToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CopyToolStripMenuItem1.Click
        CopyToolStripMenuItem.PerformClick()
    End Sub

    Private Sub PasteToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PasteToolStripMenuItem1.Click
        PasteToolStripMenuItem.PerformClick()
    End Sub

    Private Sub SelectAllToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SelectAllToolStripMenuItem1.Click
        SelectAllToolStripMenuItem.PerformClick()
    End Sub

    Private Sub UndoToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles UndoToolStripMenuItem1.Click
        UndoToolStripMenuItem.PerformClick()
    End Sub

    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        ClearToolStripMenuItem.PerformClick()
    End Sub

    Private Sub PrintToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintToolStripMenuItem.Click
        Dim printWindow As New PrintForm()
        printWindow.txtPreview.Rtf = txtContent.Rtf
        printWindow.ShowDialog()
    End Sub

    Private Sub ReplaceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReplaceToolStripMenuItem.Click
        Dim oldWord = InputBox("What would you like to find?", "Replace")
        Dim newWord = InputBox("What would you like to replace it with?", "Replace")
        If oldWord <> "" Then txtContent.Text = txtContent.Text.Replace(oldWord, newWord)
    End Sub
    Private Sub cboSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSize.SelectedIndexChanged
        Dim f = txtContent.SelectionFont
        If f IsNot Nothing Then txtContent.SelectionFont = New Font(f.FontFamily, CSng(cboSize.Text), f.Style)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Using picker As New ColorDialog()
            If picker.ShowDialog() = DialogResult.OK Then
                txtContent.SelectionColor = picker.Color
            End If
        End Using
    End Sub

    Private Sub ImportFontToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ImportFontToolStripMenuItem.Click
        Using dialog As New OpenFileDialog()
            dialog.Filter = "Fonts (*.ttf;*.otf)|*.ttf;*.otf"
            If dialog.ShowDialog() <> DialogResult.OK Then Exit Sub

            If AddFontResourceEx(dialog.FileName, &H10UI, IntPtr.Zero) = 0 Then
                MessageBox.Show("WinNoteNT was unable to load this font!")
                Exit Sub
            End If

            Dim Fonts As New System.Drawing.Text.PrivateFontCollection()
            Fonts.AddFontFile(dialog.FileName)
            Dim fontName As String = Fonts.Families(0).Name

            If Not cboFont.Items.Contains(fontName) Then cboFont.Items.Add(fontName)
            cboFont.SelectedItem = fontName
        End Using
    End Sub
    <Runtime.InteropServices.DllImport("gdi32.dll", CharSet:=Runtime.InteropServices.CharSet.Unicode)>
    Private Shared Function AddFontResourceEx(path As String, flags As UInteger, reserved As IntPtr) As Integer
    End Function
End Class
