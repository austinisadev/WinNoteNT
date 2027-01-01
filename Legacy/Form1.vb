' 2026 WinNoteNT Team & AustinTechNT - All Rights Reserved
' 
' Created by AustinTechNT
' Contributors: NothingOrNoLabs
' Last updated 12/28/2026
' Version 1.1 (RELEASED WOOHOO!)

Imports System.DirectoryServices.ActiveDirectory
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Window

Public Class Form1
    Private voice As Object = CreateObject("SAPI.SpVoice")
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

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load 'Form1_Load code, i have been looking for this lol
        For Each family As FontFamily In FontFamily.Families
            If family.IsStyleAvailable(FontStyle.Regular) Then
                cboFont.Items.Add(family.Name)
            End If
        Next
        cboSize.Text = "11" 'Default Font Size
        cboFont.Text = "Arial" 'Default Font
        If Application.IsDarkModeEnabled Then PictureBox1.Image = My.Resources.logo_dark
        For Each b In Me.Controls.OfType(Of Button)()
            If Application.IsDarkModeEnabled Then txtContent.BackColor = Color.FromArgb(45, 45, 45)
            b.FlatStyle = FlatStyle.Flat
            b.FlatAppearance.BorderSize = 0
            b.FlatAppearance.BorderColor = Me.BackColor
            DarkModeToolStripMenuItem.Checked = Application.IsDarkModeEnabled
        Next
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click 'About button right here
        Using box As New AboutForm()
            box.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles SaveAsToolStripMenuItem.Click
        Dim dialog As New SaveFileDialog()
        dialog.Filter = "Text Files (*.txt)|*.txt|Rich Text (*.rtf)|*.rtf" ' SAVE AS LOGIC FOR SAVE AS/SAVE IN CONTEXT

        If dialog.ShowDialog() = DialogResult.OK Then
            If dialog.FileName.ToLower().EndsWith(".rtf") Then
                txtContent.SaveFile(dialog.FileName)
            Else
                IO.File.WriteAllText(dialog.FileName, txtContent.Text)
            End If
            txtContent.Modified = False
            currentFile = dialog.FileName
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
        If Application.IsDarkModeEnabled Then printWindow.txtPreview.BackColor = Color.FromArgb(45, 45, 45)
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

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        txtContent.SelectionAlignment = HorizontalAlignment.Center
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        txtContent.SelectionAlignment = HorizontalAlignment.Right
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        txtContent.SelectionAlignment = HorizontalAlignment.Left
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Dim dialog As New ColorDialog()
        dialog.Color = Color.Yellow

        If dialog.ShowDialog() = DialogResult.OK Then
            txtContent.SelectionBackColor = dialog.Color
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        txtContent.SelectionBullet = Not txtContent.SelectionBullet
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        NewFileToolStripMenuItem.PerformClick()
    End Sub

    Private Sub Button1_Click_3(sender As Object, e As EventArgs) Handles Button1.Click
        OpenToolStripMenuItem.PerformClick()
    End Sub

    Private Sub ReadAloudToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReadAloudToolStripMenuItem.Click
        Dim words = txtContent.SelectedText
        If words = "" Then words = txtContent.Text
        voice.Speak(words, 3)
    End Sub

    Private Sub StopReadingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StopReadingToolStripMenuItem.Click
        voice.Speak("", 3)
    End Sub

    Private Sub FocusModeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FocusModeToolStripMenuItem.Click
        FocusModeToolStripMenuItem.Checked = Not FocusModeToolStripMenuItem.Checked
        Dim show = Not FocusModeToolStripMenuItem.Checked 'Focus mode button, context menu!

        btnBold.Visible = show
        lblCount.Visible = show
        Button11.Visible = show
        Button1.Visible = show
        Button3.Visible = show
        Button2.Visible = show
        btnItalic.Visible = show
        btnUnderline.Visible = show
        Button5.Visible = show
        btnCopy.Visible = show
        btnPaste.Visible = show
        btnCut.Visible = show
        Button4.Visible = show
        btnRedo.Visible = show
        Button10.Visible = show
        btnZoomIn.Visible = show
        btnZoomOut.Visible = show
        Button7.Visible = show
        Button6.Visible = show
        Button8.Visible = show
        Button9.Visible = show
        PictureBox1.Visible = show
        Label1.Visible = show
        cboFont.Visible = show
        cboSize.Visible = show

        If show Then
            txtContent.Top = cboFont.Bottom + 6
            txtContent.Height = PictureBox1.Top - 6 - txtContent.Top
        Else
            txtContent.Top = MenuStrip1.Bottom + 3
            txtContent.Height = ClientSize.Height - txtContent.Top - 12
        End If
    End Sub

    Private Sub CodeModeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CodeModeToolStripMenuItem.Click
        CodeModeToolStripMenuItem.Checked = Not CodeModeToolStripMenuItem.Checked
        Dim coding = CodeModeToolStripMenuItem.Checked

        txtContent.Font = New Font(If(coding, "Consolas", cboFont.Text), CSng(cboSize.Text))
        txtContent.BackColor = If(Application.IsDarkModeEnabled, Color.FromArgb(45, 45, 45), If(coding, Color.FromArgb(30, 30, 30), Color.White))
        txtContent.ForeColor = If(Application.IsDarkModeEnabled OrElse coding, Color.Gainsboro, Color.Black)
        txtContent.WordWrap = Not coding
        txtContent.AcceptsTab = coding
        WordWrapToolStripMenuItem.Checked = txtContent.WordWrap

        If coding Then ColorCode()

    End Sub
    Private Sub ColorCode()
        Dim Start = txtContent.SelectionStart
        Dim length = txtContent.SelectionLength

        txtContent.SelectAll()
        txtContent.SelectionColor = Color.Gainsboro

        Dim keywords = "\b(If|Then|Else|End|Sub|Dim|For|Next|While|Function|Public|Private|Class|As|Integer|Return|To)\b"
        For Each m As System.Text.RegularExpressions.Match In System.Text.RegularExpressions.Regex.Matches(txtContent.Text, keywords)
            txtContent.Select(m.Index, m.Length)
            txtContent.SelectionColor = Color.LightSkyBlue
        Next
        txtContent.Select(Start, length)
        txtContent.SelectionColor = Color.Gainsboro
    End Sub

    Private Sub txtContent_KeyUp(sender As Object, e As KeyEventArgs) Handles txtContent.KeyUp
        If Not CodeModeToolStripMenuItem.Checked Then Exit Sub
        If e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter OrElse (e.Control AndAlso e.KeyCode = Keys.V) Then
            ColorCode()
        End If
    End Sub 'Guess were here for tonight ;) 12/31/2026 11:27 pm

    Private Sub DarkModeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DarkModeToolStripMenuItem.Click
        Dim turningOn As Boolean = Not Application.IsDarkModeEnabled
        Dim action As String = If(turningOn, "enable", "disable")

        Dim restartButton As New TaskDialogButton("Restart")

        Dim page As New TaskDialogPage() With {
            .Caption = "Dark Mode",
            .Text = $"WinNoteNT must be restarted to {action} Dark Mode",
            .Icon = TaskDialogIcon.Information,
            .AllowCancel = True
        }

        page.Buttons.Add(restartButton)
        page.Buttons.Add(TaskDialogButton.Cancel)

        If TaskDialog.ShowDialog(Me, page) IsNot restartButton Then Return

        Dim settingFile = IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WinNoteNT_theme.txt")
        IO.File.WriteAllText(settingFile, If(turningOn, "dark", "light"))

        Application.Restart()
    End Sub
End Class


