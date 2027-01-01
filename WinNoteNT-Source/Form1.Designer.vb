<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        cboFont = New ComboBox()
        MenuStrip1 = New MenuStrip()
        FileToolStripMenuItem = New ToolStripMenuItem()
        NewFileToolStripMenuItem = New ToolStripMenuItem()
        OpenToolStripMenuItem = New ToolStripMenuItem()
        SaveToolStripMenuItem = New ToolStripMenuItem()
        SaveAsToolStripMenuItem = New ToolStripMenuItem()
        PrintToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        EditToolStripMenuItem = New ToolStripMenuItem()
        UndoToolStripMenuItem = New ToolStripMenuItem()
        CutToolStripMenuItem = New ToolStripMenuItem()
        CopyToolStripMenuItem = New ToolStripMenuItem()
        PasteToolStripMenuItem = New ToolStripMenuItem()
        FindToolStripMenuItem = New ToolStripMenuItem()
        ReplaceToolStripMenuItem = New ToolStripMenuItem()
        TimeDateToolStripMenuItem = New ToolStripMenuItem()
        SelectAllToolStripMenuItem = New ToolStripMenuItem()
        ViewToolStripMenuItem = New ToolStripMenuItem()
        ZoomInToolStripMenuItem = New ToolStripMenuItem()
        ZoomOutToolStripMenuItem = New ToolStripMenuItem()
        ResetZoomToolStripMenuItem = New ToolStripMenuItem()
        ReadAloudToolStripMenuItem = New ToolStripMenuItem()
        StopReadingToolStripMenuItem = New ToolStripMenuItem()
        FocusModeToolStripMenuItem = New ToolStripMenuItem()
        DarkModeToolStripMenuItem = New ToolStripMenuItem()
        CodeModeToolStripMenuItem = New ToolStripMenuItem()
        FormatToolStripMenuItem = New ToolStripMenuItem()
        WordWrapToolStripMenuItem = New ToolStripMenuItem()
        ImportFontToolStripMenuItem = New ToolStripMenuItem()
        HelpToolStripMenuItem = New ToolStripMenuItem()
        AboutToolStripMenuItem = New ToolStripMenuItem()
        cboSize = New ComboBox()
        txtContent = New RichTextBox()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        CutToolStripMenuItem1 = New ToolStripMenuItem()
        CopyToolStripMenuItem1 = New ToolStripMenuItem()
        PasteToolStripMenuItem1 = New ToolStripMenuItem()
        UndoToolStripMenuItem1 = New ToolStripMenuItem()
        ClearToolStripMenuItem = New ToolStripMenuItem()
        SelectAllToolStripMenuItem1 = New ToolStripMenuItem()
        btnBold = New Button()
        btnItalic = New Button()
        lblCount = New Label()
        btnUnderline = New Button()
        Button2 = New Button()
        Button3 = New Button()
        PictureBox1 = New PictureBox()
        btnCopy = New Button()
        btnCut = New Button()
        btnRedo = New Button()
        btnPaste = New Button()
        btnZoomIn = New Button()
        btnZoomOut = New Button()
        Button4 = New Button()
        ToolTip1 = New ToolTip(components)
        Button5 = New Button()
        Button6 = New Button()
        Button7 = New Button()
        Button8 = New Button()
        Button9 = New Button()
        Button10 = New Button()
        Button11 = New Button()
        Button1 = New Button()
        Label1 = New Label()
        MenuStrip1.SuspendLayout()
        ContextMenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' cboFont
        ' 
        cboFont.FormattingEnabled = True
        cboFont.Location = New Point(12, 27)
        cboFont.Name = "cboFont"
        cboFont.Size = New Size(233, 23)
        cboFont.TabIndex = 9
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.Control
        MenuStrip1.Items.AddRange(New ToolStripItem() {FileToolStripMenuItem, EditToolStripMenuItem, ViewToolStripMenuItem, FormatToolStripMenuItem, HelpToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1086, 24)
        MenuStrip1.TabIndex = 10
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FileToolStripMenuItem
        ' 
        FileToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {NewFileToolStripMenuItem, OpenToolStripMenuItem, SaveToolStripMenuItem, SaveAsToolStripMenuItem, PrintToolStripMenuItem, ExitToolStripMenuItem})
        FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        FileToolStripMenuItem.Size = New Size(37, 20)
        FileToolStripMenuItem.Text = "File"
        ' 
        ' NewFileToolStripMenuItem
        ' 
        NewFileToolStripMenuItem.Name = "NewFileToolStripMenuItem"
        NewFileToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.N
        NewFileToolStripMenuItem.Size = New Size(186, 22)
        NewFileToolStripMenuItem.Text = "New File"
        ' 
        ' OpenToolStripMenuItem
        ' 
        OpenToolStripMenuItem.Name = "OpenToolStripMenuItem"
        OpenToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.O
        OpenToolStripMenuItem.Size = New Size(186, 22)
        OpenToolStripMenuItem.Text = "Open"
        ' 
        ' SaveToolStripMenuItem
        ' 
        SaveToolStripMenuItem.Name = "SaveToolStripMenuItem"
        SaveToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.S
        SaveToolStripMenuItem.Size = New Size(186, 22)
        SaveToolStripMenuItem.Text = "Save"
        ' 
        ' SaveAsToolStripMenuItem
        ' 
        SaveAsToolStripMenuItem.Name = "SaveAsToolStripMenuItem"
        SaveAsToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.Shift Or Keys.S
        SaveAsToolStripMenuItem.Size = New Size(186, 22)
        SaveAsToolStripMenuItem.Text = "Save As"
        ' 
        ' PrintToolStripMenuItem
        ' 
        PrintToolStripMenuItem.Name = "PrintToolStripMenuItem"
        PrintToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.P
        PrintToolStripMenuItem.Size = New Size(186, 22)
        PrintToolStripMenuItem.Text = "Print"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(186, 22)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' EditToolStripMenuItem
        ' 
        EditToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {UndoToolStripMenuItem, CutToolStripMenuItem, CopyToolStripMenuItem, PasteToolStripMenuItem, FindToolStripMenuItem, ReplaceToolStripMenuItem, TimeDateToolStripMenuItem, SelectAllToolStripMenuItem})
        EditToolStripMenuItem.Name = "EditToolStripMenuItem"
        EditToolStripMenuItem.Size = New Size(39, 20)
        EditToolStripMenuItem.Text = "Edit"
        ' 
        ' UndoToolStripMenuItem
        ' 
        UndoToolStripMenuItem.Name = "UndoToolStripMenuItem"
        UndoToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.Z
        UndoToolStripMenuItem.Size = New Size(164, 22)
        UndoToolStripMenuItem.Text = "Undo"
        ' 
        ' CutToolStripMenuItem
        ' 
        CutToolStripMenuItem.Name = "CutToolStripMenuItem"
        CutToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.X
        CutToolStripMenuItem.Size = New Size(164, 22)
        CutToolStripMenuItem.Text = "Cut"
        ' 
        ' CopyToolStripMenuItem
        ' 
        CopyToolStripMenuItem.Name = "CopyToolStripMenuItem"
        CopyToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.C
        CopyToolStripMenuItem.Size = New Size(164, 22)
        CopyToolStripMenuItem.Text = "Copy"
        ' 
        ' PasteToolStripMenuItem
        ' 
        PasteToolStripMenuItem.Name = "PasteToolStripMenuItem"
        PasteToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.V
        PasteToolStripMenuItem.Size = New Size(164, 22)
        PasteToolStripMenuItem.Text = "Paste"
        ' 
        ' FindToolStripMenuItem
        ' 
        FindToolStripMenuItem.Name = "FindToolStripMenuItem"
        FindToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.F
        FindToolStripMenuItem.Size = New Size(164, 22)
        FindToolStripMenuItem.Text = "Find"
        ' 
        ' ReplaceToolStripMenuItem
        ' 
        ReplaceToolStripMenuItem.Name = "ReplaceToolStripMenuItem"
        ReplaceToolStripMenuItem.Size = New Size(164, 22)
        ReplaceToolStripMenuItem.Text = "Replace"
        ' 
        ' TimeDateToolStripMenuItem
        ' 
        TimeDateToolStripMenuItem.Name = "TimeDateToolStripMenuItem"
        TimeDateToolStripMenuItem.ShortcutKeys = Keys.F5
        TimeDateToolStripMenuItem.Size = New Size(164, 22)
        TimeDateToolStripMenuItem.Text = "Time/Date"
        ' 
        ' SelectAllToolStripMenuItem
        ' 
        SelectAllToolStripMenuItem.Name = "SelectAllToolStripMenuItem"
        SelectAllToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.A
        SelectAllToolStripMenuItem.Size = New Size(164, 22)
        SelectAllToolStripMenuItem.Text = "Select All"
        ' 
        ' ViewToolStripMenuItem
        ' 
        ViewToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ZoomInToolStripMenuItem, ZoomOutToolStripMenuItem, ResetZoomToolStripMenuItem, ReadAloudToolStripMenuItem, StopReadingToolStripMenuItem, FocusModeToolStripMenuItem, DarkModeToolStripMenuItem, CodeModeToolStripMenuItem})
        ViewToolStripMenuItem.Name = "ViewToolStripMenuItem"
        ViewToolStripMenuItem.Size = New Size(44, 20)
        ViewToolStripMenuItem.Text = "View"
        ' 
        ' ZoomInToolStripMenuItem
        ' 
        ZoomInToolStripMenuItem.Name = "ZoomInToolStripMenuItem"
        ZoomInToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl++"
        ZoomInToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.Oemplus
        ZoomInToolStripMenuItem.Size = New Size(180, 22)
        ZoomInToolStripMenuItem.Text = "Zoom In"
        ' 
        ' ZoomOutToolStripMenuItem
        ' 
        ZoomOutToolStripMenuItem.Name = "ZoomOutToolStripMenuItem"
        ZoomOutToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+-"
        ZoomOutToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.OemMinus
        ZoomOutToolStripMenuItem.Size = New Size(180, 22)
        ZoomOutToolStripMenuItem.Text = "Zoom Out "
        ' 
        ' ResetZoomToolStripMenuItem
        ' 
        ResetZoomToolStripMenuItem.Name = "ResetZoomToolStripMenuItem"
        ResetZoomToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.D0
        ResetZoomToolStripMenuItem.Size = New Size(180, 22)
        ResetZoomToolStripMenuItem.Text = "Reset Zoom"
        ' 
        ' ReadAloudToolStripMenuItem
        ' 
        ReadAloudToolStripMenuItem.Name = "ReadAloudToolStripMenuItem"
        ReadAloudToolStripMenuItem.Size = New Size(180, 22)
        ReadAloudToolStripMenuItem.Text = "Read Aloud"
        ' 
        ' StopReadingToolStripMenuItem
        ' 
        StopReadingToolStripMenuItem.Name = "StopReadingToolStripMenuItem"
        StopReadingToolStripMenuItem.Size = New Size(180, 22)
        StopReadingToolStripMenuItem.Text = "Stop Reading"
        ' 
        ' FocusModeToolStripMenuItem
        ' 
        FocusModeToolStripMenuItem.Name = "FocusModeToolStripMenuItem"
        FocusModeToolStripMenuItem.Size = New Size(180, 22)
        FocusModeToolStripMenuItem.Text = "Hide User-Interface"
        ' 
        ' DarkModeToolStripMenuItem
        ' 
        DarkModeToolStripMenuItem.Name = "DarkModeToolStripMenuItem"
        DarkModeToolStripMenuItem.Size = New Size(180, 22)
        DarkModeToolStripMenuItem.Text = "Dark Mode"
        ' 
        ' CodeModeToolStripMenuItem
        ' 
        CodeModeToolStripMenuItem.Name = "CodeModeToolStripMenuItem"
        CodeModeToolStripMenuItem.Size = New Size(180, 22)
        CodeModeToolStripMenuItem.Text = "Code Mode"
        ' 
        ' FormatToolStripMenuItem
        ' 
        FormatToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {WordWrapToolStripMenuItem, ImportFontToolStripMenuItem})
        FormatToolStripMenuItem.Name = "FormatToolStripMenuItem"
        FormatToolStripMenuItem.Size = New Size(57, 20)
        FormatToolStripMenuItem.Text = "Format"
        ' 
        ' WordWrapToolStripMenuItem
        ' 
        WordWrapToolStripMenuItem.Name = "WordWrapToolStripMenuItem"
        WordWrapToolStripMenuItem.Size = New Size(137, 22)
        WordWrapToolStripMenuItem.Text = "Word Wrap"
        ' 
        ' ImportFontToolStripMenuItem
        ' 
        ImportFontToolStripMenuItem.Name = "ImportFontToolStripMenuItem"
        ImportFontToolStripMenuItem.Size = New Size(137, 22)
        ImportFontToolStripMenuItem.Text = "Import Font"
        ' 
        ' HelpToolStripMenuItem
        ' 
        HelpToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AboutToolStripMenuItem})
        HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        HelpToolStripMenuItem.Size = New Size(44, 20)
        HelpToolStripMenuItem.Text = "Help"
        ' 
        ' AboutToolStripMenuItem
        ' 
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        AboutToolStripMenuItem.Size = New Size(173, 22)
        AboutToolStripMenuItem.Text = "About WinNoteNT"
        ' 
        ' cboSize
        ' 
        cboSize.DropDownStyle = ComboBoxStyle.DropDownList
        cboSize.FormattingEnabled = True
        cboSize.Items.AddRange(New Object() {"8", "9", "10", "11", "12", "14", "16", "18", "20", "22", "24", "28", "32", "36", "48", "60", "72"})
        cboSize.Location = New Point(251, 28)
        cboSize.Name = "cboSize"
        cboSize.Size = New Size(72, 23)
        cboSize.TabIndex = 11
        ' 
        ' txtContent
        ' 
        txtContent.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtContent.BackColor = SystemColors.ControlLightLight
        txtContent.BorderStyle = BorderStyle.None
        txtContent.ContextMenuStrip = ContextMenuStrip1
        txtContent.Location = New Point(12, 56)
        txtContent.Name = "txtContent"
        txtContent.Size = New Size(1062, 600)
        txtContent.TabIndex = 12
        txtContent.Text = ""
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {CutToolStripMenuItem1, CopyToolStripMenuItem1, PasteToolStripMenuItem1, UndoToolStripMenuItem1, ClearToolStripMenuItem, SelectAllToolStripMenuItem1})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(123, 136)
        ' 
        ' CutToolStripMenuItem1
        ' 
        CutToolStripMenuItem1.Name = "CutToolStripMenuItem1"
        CutToolStripMenuItem1.Size = New Size(122, 22)
        CutToolStripMenuItem1.Text = "Cut"
        ' 
        ' CopyToolStripMenuItem1
        ' 
        CopyToolStripMenuItem1.Name = "CopyToolStripMenuItem1"
        CopyToolStripMenuItem1.Size = New Size(122, 22)
        CopyToolStripMenuItem1.Text = "Copy"
        ' 
        ' PasteToolStripMenuItem1
        ' 
        PasteToolStripMenuItem1.Name = "PasteToolStripMenuItem1"
        PasteToolStripMenuItem1.Size = New Size(122, 22)
        PasteToolStripMenuItem1.Text = "Paste"
        ' 
        ' UndoToolStripMenuItem1
        ' 
        UndoToolStripMenuItem1.Name = "UndoToolStripMenuItem1"
        UndoToolStripMenuItem1.Size = New Size(122, 22)
        UndoToolStripMenuItem1.Text = "Undo"
        ' 
        ' ClearToolStripMenuItem
        ' 
        ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        ClearToolStripMenuItem.Size = New Size(122, 22)
        ClearToolStripMenuItem.Text = "Clear"
        ' 
        ' SelectAllToolStripMenuItem1
        ' 
        SelectAllToolStripMenuItem1.Name = "SelectAllToolStripMenuItem1"
        SelectAllToolStripMenuItem1.Size = New Size(122, 22)
        SelectAllToolStripMenuItem1.Text = "Select All"
        ' 
        ' btnBold
        ' 
        btnBold.BackgroundImage = CType(resources.GetObject("btnBold.BackgroundImage"), Image)
        btnBold.BackgroundImageLayout = ImageLayout.Zoom
        btnBold.FlatAppearance.BorderSize = 0
        btnBold.FlatStyle = FlatStyle.Flat
        btnBold.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBold.Location = New Point(473, 27)
        btnBold.Name = "btnBold"
        btnBold.Size = New Size(30, 23)
        btnBold.TabIndex = 14
        ToolTip1.SetToolTip(btnBold, "Bold Text")
        btnBold.UseVisualStyleBackColor = True
        ' 
        ' btnItalic
        ' 
        btnItalic.BackgroundImage = CType(resources.GetObject("btnItalic.BackgroundImage"), Image)
        btnItalic.BackgroundImageLayout = ImageLayout.Zoom
        btnItalic.FlatAppearance.BorderSize = 0
        btnItalic.FlatStyle = FlatStyle.Flat
        btnItalic.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnItalic.Location = New Point(509, 27)
        btnItalic.Name = "btnItalic"
        btnItalic.Size = New Size(30, 23)
        btnItalic.TabIndex = 15
        ToolTip1.SetToolTip(btnItalic, "Italicize Text")
        btnItalic.UseVisualStyleBackColor = True
        ' 
        ' lblCount
        ' 
        lblCount.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        lblCount.AutoSize = True
        lblCount.Font = New Font("Segoe UI", 8.5F)
        lblCount.Location = New Point(875, 694)
        lblCount.Name = "lblCount"
        lblCount.Size = New Size(182, 15)
        lblCount.TabIndex = 16
        lblCount.Text = "Lines: 0 - Words: 0 - Characters: 0"
        ' 
        ' btnUnderline
        ' 
        btnUnderline.BackgroundImage = CType(resources.GetObject("btnUnderline.BackgroundImage"), Image)
        btnUnderline.BackgroundImageLayout = ImageLayout.Zoom
        btnUnderline.FlatAppearance.BorderSize = 0
        btnUnderline.FlatStyle = FlatStyle.Flat
        btnUnderline.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        btnUnderline.Location = New Point(535, 27)
        btnUnderline.Name = "btnUnderline"
        btnUnderline.Size = New Size(30, 23)
        btnUnderline.TabIndex = 17
        ToolTip1.SetToolTip(btnUnderline, "Underline Text")
        btnUnderline.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.BackgroundImage = CType(resources.GetObject("Button2.BackgroundImage"), Image)
        Button2.BackgroundImageLayout = ImageLayout.Zoom
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(437, 27)
        Button2.Name = "Button2"
        Button2.Size = New Size(30, 23)
        Button2.TabIndex = 18
        ToolTip1.SetToolTip(Button2, "Save")
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.BackgroundImage = CType(resources.GetObject("Button3.BackgroundImage"), Image)
        Button3.BackgroundImageLayout = ImageLayout.Zoom
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(401, 27)
        Button3.Name = "Button3"
        Button3.Size = New Size(30, 23)
        Button3.TabIndex = 19
        ToolTip1.SetToolTip(Button3, "Save As")
        Button3.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        PictureBox1.Image = My.Resources.Resources.win
        PictureBox1.Location = New Point(12, 662)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(202, 53)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 20
        PictureBox1.TabStop = False
        ' 
        ' btnCopy
        ' 
        btnCopy.BackgroundImage = CType(resources.GetObject("btnCopy.BackgroundImage"), Image)
        btnCopy.BackgroundImageLayout = ImageLayout.Zoom
        btnCopy.FlatAppearance.BorderSize = 0
        btnCopy.FlatStyle = FlatStyle.Flat
        btnCopy.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        btnCopy.Location = New Point(597, 27)
        btnCopy.Name = "btnCopy"
        btnCopy.Size = New Size(30, 23)
        btnCopy.TabIndex = 21
        ToolTip1.SetToolTip(btnCopy, "Copy Text")
        btnCopy.UseVisualStyleBackColor = True
        ' 
        ' btnCut
        ' 
        btnCut.BackgroundImage = CType(resources.GetObject("btnCut.BackgroundImage"), Image)
        btnCut.BackgroundImageLayout = ImageLayout.Zoom
        btnCut.FlatAppearance.BorderSize = 0
        btnCut.FlatStyle = FlatStyle.Flat
        btnCut.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        btnCut.Location = New Point(669, 27)
        btnCut.Name = "btnCut"
        btnCut.Size = New Size(30, 23)
        btnCut.TabIndex = 22
        ToolTip1.SetToolTip(btnCut, "Cut Text")
        btnCut.UseVisualStyleBackColor = True
        ' 
        ' btnRedo
        ' 
        btnRedo.BackgroundImage = CType(resources.GetObject("btnRedo.BackgroundImage"), Image)
        btnRedo.BackgroundImageLayout = ImageLayout.Zoom
        btnRedo.FlatAppearance.BorderSize = 0
        btnRedo.FlatStyle = FlatStyle.Flat
        btnRedo.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        btnRedo.Location = New Point(740, 27)
        btnRedo.Name = "btnRedo"
        btnRedo.Size = New Size(30, 23)
        btnRedo.TabIndex = 23
        ToolTip1.SetToolTip(btnRedo, "Redo Text")
        btnRedo.UseVisualStyleBackColor = True
        ' 
        ' btnPaste
        ' 
        btnPaste.BackgroundImage = CType(resources.GetObject("btnPaste.BackgroundImage"), Image)
        btnPaste.BackgroundImageLayout = ImageLayout.Zoom
        btnPaste.FlatAppearance.BorderSize = 0
        btnPaste.FlatStyle = FlatStyle.Flat
        btnPaste.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        btnPaste.Location = New Point(633, 27)
        btnPaste.Name = "btnPaste"
        btnPaste.Size = New Size(30, 23)
        btnPaste.TabIndex = 24
        ToolTip1.SetToolTip(btnPaste, "Paste Text")
        btnPaste.UseVisualStyleBackColor = True
        ' 
        ' btnZoomIn
        ' 
        btnZoomIn.BackgroundImage = CType(resources.GetObject("btnZoomIn.BackgroundImage"), Image)
        btnZoomIn.BackgroundImageLayout = ImageLayout.Zoom
        btnZoomIn.FlatAppearance.BorderSize = 0
        btnZoomIn.FlatStyle = FlatStyle.Flat
        btnZoomIn.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        btnZoomIn.Location = New Point(803, 27)
        btnZoomIn.Name = "btnZoomIn"
        btnZoomIn.Size = New Size(30, 23)
        btnZoomIn.TabIndex = 25
        ToolTip1.SetToolTip(btnZoomIn, "Zoom In")
        btnZoomIn.UseVisualStyleBackColor = True
        ' 
        ' btnZoomOut
        ' 
        btnZoomOut.BackgroundImage = CType(resources.GetObject("btnZoomOut.BackgroundImage"), Image)
        btnZoomOut.BackgroundImageLayout = ImageLayout.Zoom
        btnZoomOut.FlatAppearance.BorderSize = 0
        btnZoomOut.FlatStyle = FlatStyle.Flat
        btnZoomOut.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        btnZoomOut.Location = New Point(839, 27)
        btnZoomOut.Name = "btnZoomOut"
        btnZoomOut.Size = New Size(30, 23)
        btnZoomOut.TabIndex = 26
        ToolTip1.SetToolTip(btnZoomOut, "Zoom Out")
        btnZoomOut.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.BackgroundImage = CType(resources.GetObject("Button4.BackgroundImage"), Image)
        Button4.BackgroundImageLayout = ImageLayout.Zoom
        Button4.FlatAppearance.BorderSize = 0
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button4.Location = New Point(704, 27)
        Button4.Name = "Button4"
        Button4.Size = New Size(30, 23)
        Button4.TabIndex = 27
        ToolTip1.SetToolTip(Button4, "Undo Text")
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.BackgroundImage = CType(resources.GetObject("Button5.BackgroundImage"), Image)
        Button5.BackgroundImageLayout = ImageLayout.Zoom
        Button5.FlatAppearance.BorderSize = 0
        Button5.FlatStyle = FlatStyle.Flat
        Button5.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button5.Location = New Point(563, 27)
        Button5.Name = "Button5"
        Button5.Size = New Size(30, 23)
        Button5.TabIndex = 29
        ToolTip1.SetToolTip(Button5, "Color Text")
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button6
        ' 
        Button6.BackgroundImage = CType(resources.GetObject("Button6.BackgroundImage"), Image)
        Button6.BackgroundImageLayout = ImageLayout.Zoom
        Button6.FlatAppearance.BorderSize = 0
        Button6.FlatStyle = FlatStyle.Flat
        Button6.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button6.Location = New Point(911, 27)
        Button6.Name = "Button6"
        Button6.Size = New Size(30, 23)
        Button6.TabIndex = 30
        ToolTip1.SetToolTip(Button6, "Align Center")
        Button6.UseVisualStyleBackColor = True
        ' 
        ' Button7
        ' 
        Button7.BackgroundImage = CType(resources.GetObject("Button7.BackgroundImage"), Image)
        Button7.BackgroundImageLayout = ImageLayout.Zoom
        Button7.FlatAppearance.BorderSize = 0
        Button7.FlatStyle = FlatStyle.Flat
        Button7.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button7.Location = New Point(875, 27)
        Button7.Name = "Button7"
        Button7.Size = New Size(30, 23)
        Button7.TabIndex = 31
        ToolTip1.SetToolTip(Button7, "Align Left")
        Button7.UseVisualStyleBackColor = True
        ' 
        ' Button8
        ' 
        Button8.BackgroundImage = CType(resources.GetObject("Button8.BackgroundImage"), Image)
        Button8.BackgroundImageLayout = ImageLayout.Zoom
        Button8.FlatAppearance.BorderSize = 0
        Button8.FlatStyle = FlatStyle.Flat
        Button8.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button8.Location = New Point(947, 27)
        Button8.Name = "Button8"
        Button8.Size = New Size(30, 23)
        Button8.TabIndex = 32
        ToolTip1.SetToolTip(Button8, "Align Right")
        Button8.UseVisualStyleBackColor = True
        ' 
        ' Button9
        ' 
        Button9.BackgroundImage = CType(resources.GetObject("Button9.BackgroundImage"), Image)
        Button9.BackgroundImageLayout = ImageLayout.Zoom
        Button9.FlatAppearance.BorderSize = 0
        Button9.FlatStyle = FlatStyle.Flat
        Button9.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button9.Location = New Point(983, 27)
        Button9.Name = "Button9"
        Button9.Size = New Size(30, 23)
        Button9.TabIndex = 33
        ToolTip1.SetToolTip(Button9, "Bullet Text")
        Button9.UseVisualStyleBackColor = True
        ' 
        ' Button10
        ' 
        Button10.BackgroundImage = CType(resources.GetObject("Button10.BackgroundImage"), Image)
        Button10.BackgroundImageLayout = ImageLayout.Zoom
        Button10.FlatAppearance.BorderSize = 0
        Button10.FlatStyle = FlatStyle.Flat
        Button10.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button10.Location = New Point(771, 27)
        Button10.Name = "Button10"
        Button10.Size = New Size(30, 23)
        Button10.TabIndex = 34
        ToolTip1.SetToolTip(Button10, "Highlight Text")
        Button10.UseVisualStyleBackColor = True
        ' 
        ' Button11
        ' 
        Button11.BackgroundImage = CType(resources.GetObject("Button11.BackgroundImage"), Image)
        Button11.BackgroundImageLayout = ImageLayout.Zoom
        Button11.FlatAppearance.BorderSize = 0
        Button11.FlatStyle = FlatStyle.Flat
        Button11.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button11.Location = New Point(329, 27)
        Button11.Name = "Button11"
        Button11.Size = New Size(30, 23)
        Button11.TabIndex = 35
        ToolTip1.SetToolTip(Button11, "New File")
        Button11.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.BackgroundImage = CType(resources.GetObject("Button1.BackgroundImage"), Image)
        Button1.BackgroundImageLayout = ImageLayout.Zoom
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(365, 26)
        Button1.Name = "Button1"
        Button1.Size = New Size(30, 23)
        Button1.TabIndex = 36
        ToolTip1.SetToolTip(Button1, "Open File")
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 8.5F)
        Label1.Location = New Point(919, 679)
        Label1.Name = "Label1"
        Label1.Size = New Size(138, 15)
        Label1.TabIndex = 28
        Label1.Text = "WinNoteNT 1.1 (Release)"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(1086, 718)
        Controls.Add(Button1)
        Controls.Add(Button11)
        Controls.Add(Button10)
        Controls.Add(Button9)
        Controls.Add(Button8)
        Controls.Add(Button7)
        Controls.Add(Button6)
        Controls.Add(Button5)
        Controls.Add(Label1)
        Controls.Add(Button4)
        Controls.Add(btnZoomOut)
        Controls.Add(btnZoomIn)
        Controls.Add(btnPaste)
        Controls.Add(btnRedo)
        Controls.Add(btnCut)
        Controls.Add(btnCopy)
        Controls.Add(PictureBox1)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(btnUnderline)
        Controls.Add(lblCount)
        Controls.Add(btnItalic)
        Controls.Add(btnBold)
        Controls.Add(txtContent)
        Controls.Add(cboSize)
        Controls.Add(cboFont)
        Controls.Add(MenuStrip1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MainMenuStrip = MenuStrip1
        Name = "Form1"
        Text = "WinNoteNT"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ContextMenuStrip1.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents cboFont As ComboBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveAsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FormatToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents cboSize As ComboBox
    Friend WithEvents UndoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CopyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PasteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SelectAllToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtContent As RichTextBox
    Friend WithEvents ZoomInToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ZoomOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ResetZoomToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents WordWrapToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NewFileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnBold As Button
    Friend WithEvents btnItalic As Button
    Friend WithEvents lblCount As Label
    Friend WithEvents FindToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TimeDateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnCopy As Button
    Friend WithEvents btnCut As Button
    Friend WithEvents btnRedo As Button
    Friend WithEvents btnPaste As Button
    Friend WithEvents btnUnderline As Button
    Friend WithEvents btnZoomIn As Button
    Friend WithEvents btnZoomOut As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents CutToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents CopyToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents PasteToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents SelectAllToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents UndoToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents PrintToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnPrint As PrintForm
    Friend WithEvents ReplaceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button5 As Button
    Friend WithEvents ImportFontToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button6 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Button10 As Button
    Friend WithEvents Button11 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents ReadAloudToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StopReadingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FocusModeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CodeModeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DarkModeToolStripMenuItem As ToolStripMenuItem

End Class
