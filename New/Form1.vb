' 2026 WinPAD Team - All Rights Reserved
' NOTE: If Microsoft's lawyers ever read this, yes, it's a parody. Calm down.
' Actually, we dont really give a fuck about your lawyers, but we do give a fuck about your lawyers reading this. So please, don't.
' Else you will be forced to read this entire codebase and we know you dont want to do that. It's a pain in the ass, trust us.
' And if you do want to eventually sue us for some reason, we will be more than happy to defend ourselves in court.
' But please, dont. We are just a bunch of larpers who love coding and making cool stuff.
' We dont want to get sued by Microsoft or anyone else.
' So please, just enjoy our code and have fun with it.
' That's all we ask.

' And have fun debugging this shit!!!! :)))))
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Runtime.InteropServices

Public Class Form1
    Private currentFile As String = ""
    Private isDirty As Boolean = False
    Private isLoadingText As Boolean = False
    Private isUpdatingToolbar As Boolean = False
    Private isMaximized As Boolean = False
    Private restoreBounds As Rectangle

    ' Custom titlebar, toolbar, menus & footer that need to age soon 
    Private titleBar As Panel
    Private formatBar As Panel
    Private hairlineTop As Panel
    Private hairlineToolbar As Panel
    Private footerBar As Panel
    Private lblFooterLeft As Label
    Private lblFooterRight As Label
    Private picLogo As PictureBox
    Private btnFileMenu As Button
    Private btnHelpMenu As Button
    Private btnMin As Button
    Private btnMax As Button
    Private btnClose As Button

    ' Editor (RichTextBox because standard TextBox cries whenever you ask for random ass color)
    Private rtbContent As RichTextBox

    ' Toolbar controls so your ass can format text like a real editor instead of a 1991 Notepad clone
    Private btnUndo As Button
    Private btnRedo As Button
    Private cmbFontFamily As ComboBox
    Private cmbFontSize As ComboBox
    Private btnBold As Button
    Private btnItalic As Button
    Private btnUnderline As Button
    Private btnTextColor As Button
    Private btnHighlight As Button
    Private btnClearFormat As Button
    Private btnZoomOut As Button
    Private btnZoomIn As Button
    Private currentTextColor As Color = Color.FromArgb(24, 26, 31)
    Private isHighlightActive As Boolean = False

    Private fileMenuStrip As ContextMenuStrip
    Private helpMenuStrip As ContextMenuStrip

    Private hoverFile As Boolean = False
    Private hoverHelp As Boolean = False
    Private hoverClose As Boolean = False

    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2
    Private Const DWMWA_WINDOW_CORNER_PREFERENCE As Integer = 33
    Private Const DWMWCP_DONOTROUND As Integer = 1
    Private Const DWMWCP_ROUND As Integer = 2

    <DllImport("user32.dll")>
    Private Shared Function ReleaseCapture() As Boolean
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As Integer) As IntPtr
    End Function

    <DllImport("dwmapi.dll")>
    Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef attrValue As Integer, attrSize As Integer) As Integer
    End Function

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        HideLegacyButtons()
        SetupCustomFrame()
        SetupMenus()
        SetupFormatToolbar()
        SetupWorkspace()
        ApplyTheme()
        ApplyRoundedWindowCorners()

        currentFile = ""
        isDirty = False
        UpdateTitle()
        UpdateStatusBar("Ready")
        SyncToolbarToSelection()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If Me.IsHandleCreated Then
            ApplyRoundedWindowCorners()
        End If
    End Sub

    Private Sub HideLegacyButtons()
        ' Evicting the 1991 WinForms fossils so the new UI can breathe..i mean the fossils are still there, but they are invisible and disabled. The new UI is the only one that matters now.
        ' I know right? They were soo damn ugly and outdated. I mean, who even uses those buttons anymore?
        ' Not me, that's for sure. I don't even know why they are still in the codebase.
        ' They are just taking up space and making the UI look like a relic from the past.
        ' So yeah, let's hide them and focus on the new UI. The new UI is sleek, modern, and actually usable.
        ' The old buttons were just a pain to look at and use. So yeah, let's just hide them and move on with our lives. The new UI is where it's at now.
        For Each ctrl As Control In {Button1, Button2, Button3, Button4, Label1, Label2, PictureBox1, txtContent}
            If ctrl IsNot Nothing Then
                ctrl.Visible = False
                ctrl.Enabled = False
            End If
        Next
    End Sub

    Private Sub ApplyRoundedWindowCorners()
        Dim dwmApplied As Boolean = False
        Try
            Dim pref As Integer = If(isMaximized, DWMWCP_DONOTROUND, DWMWCP_ROUND)
            If DwmSetWindowAttribute(Me.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, pref, Marshal.SizeOf(Of Integer)()) = 0 Then
                dwmApplied = True
            End If
        Catch
            ' DWM threw a tantrum; falling back to GDI Region OMG LOOK!!! A FALLBACK HOLY SHIT!!
        End Try

        ' GDI Region fallback guarantees rounded corners even when DWM ignores borderless forms..okay? this is boring??
        If isMaximized Then
            Me.Region = Nothing
            Return
        End If

        If Not dwmApplied OrElse Environment.OSVersion.Version.Major < 10 Then
            Using path As GraphicsPath = CreateRoundedRect(New Rectangle(0, 0, Me.Width, Me.Height), 10)
                Me.Region = New Region(path)
            End Using
        Else
            Me.Region = Nothing
        End If
    End Sub

    Private Function ResolveUiFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
        For Each familyName As String In {"Segoe UI Variable", "Segoe UI Variable Display", "Segoe UI"}
            Using testFont As New Font(familyName, size, style)
                If String.Equals(testFont.FontFamily.Name, familyName, StringComparison.OrdinalIgnoreCase) Then
                    Return New Font(familyName, size, style)
                End If
            End Using
        Next
        Return New Font("Segoe UI", size, style)
    End Function

    Private Function ResolveFluentIconFont(size As Single) As Font
        For Each familyName As String In {"Segoe Fluent Icons", "Segoe MDL2 Assets", "Segoe UI Symbol"}
            Using testFont As New Font(familyName, size)
                If String.Equals(testFont.FontFamily.Name, familyName, StringComparison.OrdinalIgnoreCase) Then
                    Return New Font(familyName, size)
                End If
            End Using
        Next
        Return New Font("Segoe UI", size)
    End Function

    Private Sub SetupCustomFrame()
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(980, 650)
        Me.MinimumSize = New Size(740, 460)
        Me.Padding = New Padding(1)
        restoreBounds = Me.Bounds

        If titleBar IsNot Nothing Then Return

        titleBar = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 44,
            .BackColor = Color.FromArgb(244, 245, 247)
        }

        picLogo = New PictureBox() With {
            .Location = New Point(12, 10),
            .Size = New Size(24, 24),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.Transparent
        }
        If PictureBox1 IsNot Nothing AndAlso PictureBox1.Image IsNot Nothing Then
            picLogo.Image = PictureBox1.Image
        ElseIf Me.Icon IsNot Nothing Then
            picLogo.Image = Me.Icon.ToBitmap()
        End If

        Dim uiFont As Font = ResolveUiFont(9.5F, FontStyle.Regular)

        btnFileMenu = New Button() With {
            .Location = New Point(44, 8),
            .Size = New Size(56, 28),
            .FlatStyle = FlatStyle.Flat,
            .Text = "File",
            .Font = uiFont,
            .ForeColor = Color.FromArgb(30, 32, 38),
            .BackColor = Color.Transparent,
            .TabStop = False,
            .Cursor = Cursors.Hand
        }
        btnFileMenu.FlatAppearance.BorderSize = 0
        btnFileMenu.FlatAppearance.MouseOverBackColor = Color.Transparent
        btnFileMenu.FlatAppearance.MouseDownBackColor = Color.Transparent

        btnHelpMenu = New Button() With {
            .Location = New Point(104, 8),
            .Size = New Size(34, 28),
            .FlatStyle = FlatStyle.Flat,
            .Text = "?",
            .Font = uiFont,
            .ForeColor = Color.FromArgb(30, 32, 38),
            .BackColor = Color.Transparent,
            .TabStop = False,
            .Cursor = Cursors.Hand
        }
        btnHelpMenu.FlatAppearance.BorderSize = 0
        btnHelpMenu.FlatAppearance.MouseOverBackColor = Color.Transparent
        btnHelpMenu.FlatAppearance.MouseDownBackColor = Color.Transparent

        Dim iconFont As Font = ResolveFluentIconFont(10.5F)

        btnClose = CreateCaptionButton(ChrW(&HE8BB), 46)
        btnMax = CreateCaptionButton(ChrW(&HE922), 46)
        btnMin = CreateCaptionButton(ChrW(&HE921), 46)
        btnClose.Font = iconFont
        btnMax.Font = iconFont
        btnMin.Font = iconFont

        AddHandler picLogo.MouseDown, AddressOf TitleBar_MouseDown
        AddHandler titleBar.MouseDown, AddressOf TitleBar_MouseDown
        AddHandler titleBar.DoubleClick, AddressOf BtnMax_Click

        AddHandler btnFileMenu.MouseEnter, Sub()
                                               hoverFile = True
                                               btnFileMenu.Invalidate()
                                           End Sub
        AddHandler btnFileMenu.MouseLeave, Sub()
                                               hoverFile = False
                                               btnFileMenu.Invalidate()
                                           End Sub
        AddHandler btnFileMenu.Paint, AddressOf PaintHoverPillFile
        AddHandler btnFileMenu.Click, AddressOf BtnFileMenu_Click

        AddHandler btnHelpMenu.MouseEnter, Sub()
                                               hoverHelp = True
                                               btnHelpMenu.Invalidate()
                                           End Sub
        AddHandler btnHelpMenu.MouseLeave, Sub()
                                               hoverHelp = False
                                               btnHelpMenu.Invalidate()
                                           End Sub
        AddHandler btnHelpMenu.Paint, AddressOf PaintHoverPillHelp
        AddHandler btnHelpMenu.Click, AddressOf BtnHelpMenu_Click

        AddHandler btnMin.Click, AddressOf BtnMin_Click
        AddHandler btnMax.Click, AddressOf BtnMax_Click
        AddHandler btnClose.Click, AddressOf BtnClose_Click

        AddHandler btnClose.MouseEnter, Sub()
                                            hoverClose = True
                                            btnClose.Invalidate()
                                        End Sub
        AddHandler btnClose.MouseLeave, Sub()
                                            hoverClose = False
                                            btnClose.Invalidate()
                                        End Sub
        AddHandler btnClose.Paint, AddressOf PaintCloseButton

        titleBar.Controls.AddRange({picLogo, btnFileMenu, btnHelpMenu, btnMin, btnMax, btnClose})

        hairlineTop = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 1,
            .BackColor = Color.FromArgb(224, 227, 233)
        }

        Me.Controls.Add(hairlineTop)
        Me.Controls.Add(titleBar)
    End Sub

    Private Sub SetupMenus()
        Dim menuFont As Font = ResolveUiFont(9.5F, FontStyle.Regular)

        fileMenuStrip = New ContextMenuStrip() With {
            .ShowImageMargin = False,
            .BackColor = Color.FromArgb(255, 255, 255),
            .ForeColor = Color.FromArgb(28, 30, 35),
            .Font = menuFont
        }

        Dim itemOpen As New ToolStripMenuItem("Open", Nothing, AddressOf OpenFileAction) With {
            .ShortcutKeyDisplayString = "Ctrl+O"
        }
        Dim itemSave As New ToolStripMenuItem("Save", Nothing, AddressOf SaveFileAction) With {
            .ShortcutKeyDisplayString = "Ctrl+S"
        }
        Dim itemSaveAs As New ToolStripMenuItem("Save As", Nothing, AddressOf SaveAsFileAction)
        fileMenuStrip.Items.AddRange({itemOpen, itemSave, itemSaveAs})

        helpMenuStrip = New ContextMenuStrip() With {
            .ShowImageMargin = False,
            .BackColor = Color.FromArgb(255, 255, 255),
            .ForeColor = Color.FromArgb(28, 30, 35),
            .Font = menuFont
        }
        helpMenuStrip.Items.Add(New ToolStripMenuItem("About", Nothing, AddressOf ShowAboutWindow))
    End Sub

    Private Sub SetupFormatToolbar()
        formatBar = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 42,
            .BackColor = Color.FromArgb(248, 249, 251),
            .Padding = New Padding(10, 6, 10, 6)
        }

        Dim uiFont As Font = ResolveUiFont(9.0F, FontStyle.Regular)
        Dim iconFont As Font = ResolveFluentIconFont(10.0F)
        Dim x As Integer = 12
        Dim y As Integer = 7
        Dim h As Integer = 28

        ' Fluent UI icons for Undo / Redo so you wont have to fuck up your brain remembering what u typed
        btnUndo = CreateToolButton(ChrW(&HE7A7), x, y, 36, iconFont)
        x += 40
        btnRedo = CreateToolButton(ChrW(&HE7A6), x, y, 36, iconFont)
        x += 46

        AddDivider(x, y + 3, h - 6)
        x += 12

        cmbFontFamily = New ComboBox() With {
            .Location = New Point(x, y + 2),
            .Size = New Size(175, 24),
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = uiFont,
            .FlatStyle = FlatStyle.Flat
        }
        For Each ff As FontFamily In FontFamily.Families
            If ff.IsStyleAvailable(FontStyle.Regular) Then
                cmbFontFamily.Items.Add(ff.Name)
            End If
        Next
        SelectInitialFontFamily()
        x += 183

        cmbFontSize = New ComboBox() With {
            .Location = New Point(x, y + 2),
            .Size = New Size(64, 24),
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = uiFont,
            .FlatStyle = FlatStyle.Flat
        }
        For Each sz As Integer In {8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 36}
            cmbFontSize.Items.Add(sz)
        Next
        cmbFontSize.SelectedItem = 12
        x += 74

        AddDivider(x, y + 3, h - 6)
        x += 12

        btnBold = CreateToolButton(ChrW(&HE8DD), x, y, 34, iconFont)
        x += 38
        btnItalic = CreateToolButton(ChrW(&HE8DB), x, y, 34, iconFont)
        x += 38
        btnUnderline = CreateToolButton(ChrW(&HE8DC), x, y, 34, iconFont)
        x += 44

        AddDivider(x, y + 3, h - 6)
        x += 12

        btnTextColor = CreateToolButton("Color", x, y, 58, uiFont)
        x += 62
        btnHighlight = CreateToolButton("Marker", x, y, 66, uiFont)
        x += 70
        btnClearFormat = CreateToolButton("Clear", x, y, 54, uiFont)
        x += 62

        AddDivider(x, y + 3, h - 6)
        x += 12

        btnZoomOut = CreateToolButton(ChrW(&HE71F), x, y, 32, iconFont)
        x += 36
        btnZoomIn = CreateToolButton(ChrW(&HE710), x, y, 32, iconFont)

        AddHandler btnUndo.Click, Sub()
                                      If rtbContent IsNot Nothing AndAlso rtbContent.CanUndo Then
                                          rtbContent.Undo()
                                          UpdateStatusBar("Undo")
                                          SyncToolbarToSelection()
                                      End If
                                  End Sub

        AddHandler btnRedo.Click, Sub()
                                      If rtbContent IsNot Nothing AndAlso rtbContent.CanRedo Then
                                          rtbContent.Redo()
                                          UpdateStatusBar("Redo")
                                          SyncToolbarToSelection()
                                      End If
                                  End Sub

        AddHandler cmbFontFamily.SelectedIndexChanged, AddressOf ApplySelectionFontChange
        AddHandler cmbFontSize.SelectedIndexChanged, AddressOf ApplySelectionFontChange
        AddHandler btnBold.Click, AddressOf ToggleStyleButton
        AddHandler btnItalic.Click, AddressOf ToggleStyleButton
        AddHandler btnUnderline.Click, AddressOf ToggleStyleButton
        AddHandler btnTextColor.Click, AddressOf PickTextColor
        AddHandler btnHighlight.Click, AddressOf ToggleHighlight
        AddHandler btnClearFormat.Click, AddressOf ClearFormatting
        AddHandler btnZoomOut.Click, Sub() AdjustZoom(-0.1F)
        AddHandler btnZoomIn.Click, Sub() AdjustZoom(0.1F)

        formatBar.Controls.AddRange({
            btnUndo, btnRedo, cmbFontFamily, cmbFontSize,
            btnBold, btnItalic, btnUnderline, btnTextColor,
            btnHighlight, btnClearFormat, btnZoomOut, btnZoomIn
        })

        hairlineToolbar = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 1,
            .BackColor = Color.FromArgb(228, 231, 237)
        }

        Me.Controls.Add(hairlineToolbar)
        Me.Controls.Add(formatBar)
    End Sub

    Private Sub SelectInitialFontFamily()
        If cmbFontFamily Is Nothing Then Return
        For Each preferred As String In {"Cascadia Mono", "Consolas", "Segoe UI"}
            Dim idx As Integer = cmbFontFamily.FindStringExact(preferred)
            If idx >= 0 Then
                cmbFontFamily.SelectedIndex = idx
                Return
            End If
        Next
        If cmbFontFamily.Items.Count > 0 Then cmbFontFamily.SelectedIndex = 0
    End Sub

    Private Sub AddDivider(x As Integer, y As Integer, height As Integer)
        Dim div As New Panel() With {
            .Location = New Point(x, y),
            .Size = New Size(1, height),
            .BackColor = Color.FromArgb(214, 218, 226)
        }
        formatBar.Controls.Add(div)
    End Sub

    Private Function CreateToolButton(text As String, x As Integer, y As Integer, width As Integer, font As Font) As Button
        Dim btn As New Button() With {
            .Location = New Point(x, y),
            .Size = New Size(width, 28),
            .Text = text,
            .Font = font,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.FromArgb(255, 255, 255),
            .ForeColor = Color.FromArgb(28, 30, 36),
            .TabStop = False,
            .Cursor = Cursors.Hand
        }
        btn.FlatAppearance.BorderSize = 1
        btn.FlatAppearance.BorderColor = Color.FromArgb(222, 225, 232)
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 237, 243)
        Return btn
    End Function

    Private Sub SetupWorkspace()
        Dim footerFont As Font = ResolveUiFont(8.5F, FontStyle.Regular)

        footerBar = New Panel() With {
            .Dock = DockStyle.Bottom,
            .Height = 30,
            .BackColor = Color.FromArgb(244, 245, 247),
            .Padding = New Padding(14, 0, 14, 0)
        }

        lblFooterLeft = New Label() With {
            .Dock = DockStyle.Left,
            .AutoSize = False,
            .Width = 620,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Font = footerFont,
            .ForeColor = Color.FromArgb(95, 102, 114)
        }

        lblFooterRight = New Label() With {
            .Dock = DockStyle.Right,
            .AutoSize = False,
            .Width = 220,
            .TextAlign = ContentAlignment.MiddleRight,
            .Text = "WinPAD 1.0  •  2026",
            .Font = footerFont,
            .ForeColor = Color.FromArgb(95, 102, 114)
        }

        footerBar.Controls.Add(lblFooterLeft)
        footerBar.Controls.Add(lblFooterRight)

        Dim initialFamily As String = If(cmbFontFamily?.SelectedItem?.ToString(), "Cascadia Mono")
        Dim initialSize As Single = If(cmbFontSize?.SelectedItem IsNot Nothing, CSng(cmbFontSize.SelectedItem), 12.0F)

        rtbContent = New RichTextBox() With {
            .Dock = DockStyle.Fill,
            .BorderStyle = BorderStyle.None,
            .AcceptsTab = True,
            .WordWrap = True,
            .HideSelection = False,
            .Font = New Font(initialFamily, initialSize, FontStyle.Regular),
            .BackColor = Color.FromArgb(255, 255, 255),
            .ForeColor = currentTextColor
        }

        AddHandler rtbContent.TextChanged, AddressOf RtbContent_TextChanged
        AddHandler rtbContent.SelectionChanged, AddressOf RtbContent_SelectionChanged

        Me.Controls.Add(footerBar)
        Me.Controls.Add(rtbContent)

        titleBar.BringToFront()
        hairlineTop.BringToFront()
        formatBar.BringToFront()
        hairlineToolbar.BringToFront()
        footerBar.BringToFront()
        rtbContent.BringToFront()
    End Sub

    Private Sub ApplySelectionFontChange(sender As Object, e As EventArgs)
        If isUpdatingToolbar OrElse rtbContent Is Nothing Then Return
        If cmbFontFamily?.SelectedItem Is Nothing OrElse cmbFontSize?.SelectedItem Is Nothing Then Return

        Dim familyName As String = cmbFontFamily.SelectedItem.ToString()
        Dim sizeVal As Single = CSng(cmbFontSize.SelectedItem)
        Dim style As FontStyle = CurrentStyleFromButtons()

        Try
            rtbContent.SelectionFont = New Font(familyName, sizeVal, style)
            isDirty = True
            UpdateTitle()
        Catch
            ' Some fonts refuse to cooperate with certain styles
            ' Whoever refuses to cooperate is a pain in the ass, but we will just ignore it and move on i guess.
        End Try
    End Sub

    Private Sub ToggleStyleButton(sender As Object, e As EventArgs)
        If isUpdatingToolbar OrElse rtbContent Is Nothing Then Return

        Dim btn = TryCast(sender, Button)
        If btn IsNot Nothing Then
            SetButtonActive(btn, Not IsButtonActive(btn))
        End If

        Dim style As FontStyle = CurrentStyleFromButtons()
        Dim baseFont As Font = If(rtbContent.SelectionFont, rtbContent.Font)
        rtbContent.SelectionFont = New Font(baseFont.FontFamily, baseFont.Size, style)
        UpdateToggleVisuals()
        isDirty = True
        UpdateTitle()
    End Sub

    Private Function CurrentStyleFromButtons() As FontStyle
        Dim s As FontStyle = FontStyle.Regular
        If btnBold IsNot Nothing AndAlso IsButtonActive(btnBold) Then s = s Or FontStyle.Bold
        If btnItalic IsNot Nothing AndAlso IsButtonActive(btnItalic) Then s = s Or FontStyle.Italic
        If btnUnderline IsNot Nothing AndAlso IsButtonActive(btnUnderline) Then s = s Or FontStyle.Underline
        Return s
    End Function

    Private Sub PickTextColor(sender As Object, e As EventArgs)
        If rtbContent Is Nothing Then Return
        Using dlg As New ColorDialog()
            dlg.Color = currentTextColor
            dlg.FullOpen = True
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                currentTextColor = dlg.Color
                rtbContent.SelectionColor = currentTextColor
                btnTextColor.ForeColor = currentTextColor
                isDirty = True
                UpdateTitle()
            End If
        End Using
    End Sub

    Private Sub ToggleHighlight(sender As Object, e As EventArgs)
        If rtbContent Is Nothing Then Return
        isHighlightActive = Not isHighlightActive
        rtbContent.SelectionBackColor = If(isHighlightActive, Color.FromArgb(255, 243, 168), rtbContent.BackColor)
        UpdateToggleVisuals()
        isDirty = True
        UpdateTitle()
    End Sub

    Private Sub ClearFormatting(sender As Object, e As EventArgs)
        If rtbContent Is Nothing Then Return
        currentTextColor = Color.FromArgb(24, 26, 31)
        isHighlightActive = False
        rtbContent.SelectionColor = currentTextColor
        rtbContent.SelectionBackColor = rtbContent.BackColor
        rtbContent.SelectionFont = New Font("Cascadia Mono", 12.0F, FontStyle.Regular)
        btnTextColor.ForeColor = currentTextColor
        SyncToolbarToSelection()
        isDirty = True
        UpdateTitle()
    End Sub

    Private Sub AdjustZoom(delta As Single)
        If rtbContent Is Nothing Then Return
        Dim nextZoom As Single = Math.Max(0.5F, Math.Min(3.0F, rtbContent.ZoomFactor + delta))
        rtbContent.ZoomFactor = nextZoom
        UpdateStatusBar($"Zoom: {CInt(Math.Round(nextZoom * 100))}%")
    End Sub

    Private Sub RtbContent_SelectionChanged(sender As Object, e As EventArgs)
        SyncToolbarToSelection()
        UpdateStatusBar()
    End Sub

    Private Sub SyncToolbarToSelection()
        If rtbContent Is Nothing Then Return
        isUpdatingToolbar = True
        Try
            Dim f As Font = If(rtbContent.SelectionFont, rtbContent.Font)
            If f IsNot Nothing Then
                If cmbFontFamily IsNot Nothing Then
                    Dim idx As Integer = cmbFontFamily.FindStringExact(f.FontFamily.Name)
                    If idx >= 0 Then cmbFontFamily.SelectedIndex = idx
                End If
                If cmbFontSize IsNot Nothing Then
                    Dim nearest As Integer = 12
                    Dim bestDiff As Single = Single.MaxValue
                    For Each item In cmbFontSize.Items
                        Dim val As Integer = CInt(item)
                        Dim diff As Single = Math.Abs(f.Size - val)
                        If diff < bestDiff Then
                            bestDiff = diff
                            nearest = val
                        End If
                    Next
                    cmbFontSize.SelectedItem = nearest
                End If

                SetButtonActive(btnBold, f.Bold)
                SetButtonActive(btnItalic, f.Italic)
                SetButtonActive(btnUnderline, f.Underline)
            End If

            isHighlightActive = (rtbContent.SelectionBackColor.ToArgb() = Color.FromArgb(255, 243, 168).ToArgb())
            UpdateToggleVisuals()

            If btnUndo IsNot Nothing Then btnUndo.Enabled = rtbContent.CanUndo
            If btnRedo IsNot Nothing Then btnRedo.Enabled = rtbContent.CanRedo
        Finally
            isUpdatingToolbar = False
        End Try
    End Sub

    Private Sub SetButtonActive(btn As Button, active As Boolean)
        If btn Is Nothing Then Return
        btn.Tag = active
    End Sub

    Private Function IsButtonActive(btn As Button) As Boolean
        Return btn IsNot Nothing AndAlso TypeOf btn.Tag Is Boolean AndAlso CBool(btn.Tag)
    End Function

    Private Sub UpdateToggleVisuals()
        For Each b In {btnBold, btnItalic, btnUnderline}
            If b Is Nothing Then Continue For
            Dim active As Boolean = IsButtonActive(b)
            b.BackColor = If(active, Color.FromArgb(219, 231, 255), Color.FromArgb(255, 255, 255))
            b.FlatAppearance.BorderColor = If(active, Color.FromArgb(0, 103, 192), Color.FromArgb(222, 225, 232))
        Next

        If btnHighlight IsNot Nothing Then
            btnHighlight.BackColor = If(isHighlightActive, Color.FromArgb(255, 243, 168), Color.FromArgb(255, 255, 255))
            btnHighlight.FlatAppearance.BorderColor = If(isHighlightActive, Color.FromArgb(212, 175, 55), Color.FromArgb(222, 225, 232))
        End If
    End Sub

    Private Sub PaintHoverPillFile(sender As Object, e As PaintEventArgs)
        PaintHoverPill(DirectCast(sender, Button), e, hoverFile)
    End Sub

    Private Sub PaintHoverPillHelp(sender As Object, e As PaintEventArgs)
        PaintHoverPill(DirectCast(sender, Button), e, hoverHelp)
    End Sub

    Private Sub PaintHoverPill(btn As Button, e As PaintEventArgs, isHovered As Boolean)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        If isHovered Then
            Using path As GraphicsPath = CreateRoundedRect(New Rectangle(0, 1, btn.Width - 1, btn.Height - 2), 6)
                Using brush As New SolidBrush(Color.FromArgb(228, 230, 235))
                    e.Graphics.FillPath(brush, path)
                End Using
            End Using
        End If

        TextRenderer.DrawText(
            e.Graphics,
            btn.Text,
            btn.Font,
            btn.ClientRectangle,
            btn.ForeColor,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding
        )
    End Sub

    Private Sub PaintCloseButton(sender As Object, e As PaintEventArgs)
        Dim bg As Color = If(hoverClose, Color.FromArgb(196, 43, 28), Color.Transparent)
        Dim fg As Color = If(hoverClose, Color.White, Color.FromArgb(30, 32, 38))

        Using b As New SolidBrush(bg)
            e.Graphics.FillRectangle(b, btnClose.ClientRectangle)
        End Using

        TextRenderer.DrawText(
            e.Graphics,
            btnClose.Text,
            btnClose.Font,
            btnClose.ClientRectangle,
            fg,
            TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding
        )
    End Sub

    Private Function CreateRoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = Math.Max(2, radius * 2)
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Private Function CreateCaptionButton(glyph As String, width As Integer) As Button
        Dim btn As New Button() With {
            .Dock = DockStyle.Right,
            .Width = width,
            .FlatStyle = FlatStyle.Flat,
            .Text = glyph,
            .TabStop = False,
            .BackColor = Color.Transparent,
            .ForeColor = Color.FromArgb(30, 32, 38)
        }
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(228, 230, 235)
        Return btn
    End Function

    Private Sub BtnFileMenu_Click(sender As Object, e As EventArgs)
        fileMenuStrip.Show(btnFileMenu, New Point(0, btnFileMenu.Height + 4))
    End Sub

    Private Sub BtnHelpMenu_Click(sender As Object, e As EventArgs)
        helpMenuStrip.Show(btnHelpMenu, New Point(0, btnHelpMenu.Height + 4))
    End Sub

    Private Sub TitleBar_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        ReleaseCapture()
        SendMessage(Me.Handle, WM_NCLBUTTONDOWN, CType(HTCAPTION, IntPtr), IntPtr.Zero)
    End Sub

    Private Sub BtnMin_Click(sender As Object, e As EventArgs)
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub BtnMax_Click(sender As Object, e As EventArgs)
        If Not isMaximized Then
            restoreBounds = Me.Bounds
            Me.Bounds = Screen.FromHandle(Me.Handle).WorkingArea
            isMaximized = True
            If btnMax IsNot Nothing Then btnMax.Text = ChrW(&HE923)
        Else
            Me.Bounds = restoreBounds
            isMaximized = False
            If btnMax IsNot Nothing Then btnMax.Text = ChrW(&HE922)
        End If
        ApplyRoundedWindowCorners()
    End Sub

    Private Sub BtnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub ApplyTheme()
        Me.BackColor = Color.FromArgb(208, 213, 222)
        If titleBar IsNot Nothing Then titleBar.BackColor = Color.FromArgb(244, 245, 247)
        If formatBar IsNot Nothing Then formatBar.BackColor = Color.FromArgb(248, 249, 251)
        If footerBar IsNot Nothing Then footerBar.BackColor = Color.FromArgb(244, 245, 247)
        If hairlineTop IsNot Nothing Then hairlineTop.BackColor = Color.FromArgb(224, 227, 233)
        If hairlineToolbar IsNot Nothing Then hairlineToolbar.BackColor = Color.FromArgb(228, 231, 237)
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.Control AndAlso e.KeyCode = Keys.O Then
            e.SuppressKeyPress = True
            OpenFileAction(Me, EventArgs.Empty)
            Return
        ElseIf e.Control AndAlso e.KeyCode = Keys.S Then
            e.SuppressKeyPress = True
            SaveFileAction(Me, EventArgs.Empty)
            Return
        End If
        MyBase.OnKeyDown(e)
    End Sub

    Private Sub OpenFileAction(sender As Object, e As EventArgs)
        Using openFileDialog1 As New OpenFileDialog()
            openFileDialog1.Filter = "Text Files (*.txt)|*.txt|Log Files (*.log)|*.log|All Files (*.*)|*.*"
            openFileDialog1.Title = "Select a Text File"

            If openFileDialog1.ShowDialog() = DialogResult.OK Then
                Try
                    isLoadingText = True
                    rtbContent.Text = File.ReadAllText(openFileDialog1.FileName)
                    currentFile = openFileDialog1.FileName
                    isDirty = False
                    UpdateTitle()
                    UpdateStatusBar("Opened")
                Catch ex As Exception
                    MessageBox.Show("Could not open file: " & ex.Message, "WinPAD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    isLoadingText = False
                End Try
            End If
        End Using
    End Sub

    Private Sub SaveFileAction(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(currentFile) Then
            SaveAsFileAction(sender, e)
            Return
        End If
        SaveToPath(currentFile)
    End Sub

    Private Sub SaveAsFileAction(sender As Object, e As EventArgs)
        Using dialog As New SaveFileDialog()
            dialog.Filter = "Text Files (*.txt)|*.txt"
            dialog.DefaultExt = "txt"
            dialog.AddExtension = True
            dialog.Title = "Save As — WinPAD"

            If dialog.ShowDialog() = DialogResult.OK Then
                Dim targetPath As String = Path.ChangeExtension(dialog.FileName, ".txt")
                SaveToPath(targetPath)
            End If
        End Using
    End Sub

    Private Sub SaveToPath(pathToSave As String)
        Try
            File.WriteAllText(pathToSave, rtbContent.Text)
            currentFile = pathToSave
            isDirty = False
            UpdateTitle()
            UpdateStatusBar("Saved")
            MessageBox.Show("Saved text file successfully!", "WinPAD", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Could not save file: " & ex.Message, "WinPAD", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ShowAboutWindow(sender As Object, e As EventArgs)
        Using aboutDlg As New Form()
            aboutDlg.Text = "About WinPAD"
            aboutDlg.FormBorderStyle = FormBorderStyle.FixedDialog
            aboutDlg.StartPosition = FormStartPosition.CenterParent
            aboutDlg.ClientSize = New Size(420, 220)
            aboutDlg.MaximizeBox = False
            aboutDlg.MinimizeBox = False
            aboutDlg.BackColor = Color.FromArgb(248, 249, 251)

            Dim accentBar As New Panel() With {
                .Dock = DockStyle.Top,
                .Height = 6,
                .BackColor = Color.FromArgb(0, 103, 192)
            }

            Dim lblTitle As New Label() With {
                .Location = New Point(24, 24),
                .Size = New Size(370, 34),
                .Text = "WinPAD 1.0",
                .Font = ResolveUiFont(16.0F, FontStyle.Bold),
                .ForeColor = Color.FromArgb(22, 24, 29)
            }

            Dim lblInfo As New Label() With {
                .Location = New Point(24, 66),
                .Size = New Size(370, 84),
                .Text = "Created by AustinTechNT & WinPAD Team" & Environment.NewLine &
                        "Credited by NothingOrNo Labs" & Environment.NewLine &
                        "2026 WinPAD Team — All Rights Reserved",
                .Font = ResolveUiFont(9.5F, FontStyle.Regular),
                .ForeColor = Color.FromArgb(82, 88, 100)
            }

            Dim btnOk As New Button() With {
                .Text = "Close",
                .Size = New Size(96, 32),
                .Location = New Point(300, 166),
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(0, 103, 192),
                .ForeColor = Color.White,
                .Font = ResolveUiFont(9.0F, FontStyle.Regular),
                .Cursor = Cursors.Hand
            }
            btnOk.FlatAppearance.BorderSize = 0
            AddHandler btnOk.Click, Sub() aboutDlg.Close()

            aboutDlg.Controls.AddRange({accentBar, lblTitle, lblInfo, btnOk})
            aboutDlg.AcceptButton = btnOk
            aboutDlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub RtbContent_TextChanged(sender As Object, e As EventArgs)
        If isLoadingText Then Return
        isDirty = True
        UpdateTitle()
        UpdateStatusBar()
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not isDirty Then Return

        Dim res As DialogResult = MessageBox.Show(
            "You have unsaved changes. Save before closing?",
            "WinPAD",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Warning
        )

        If res = DialogResult.Cancel Then
            e.Cancel = True
        ElseIf res = DialogResult.Yes Then
            If String.IsNullOrEmpty(currentFile) Then
                SaveAsFileAction(sender, EventArgs.Empty)
                If isDirty Then e.Cancel = True
            Else
                SaveToPath(currentFile)
                If isDirty Then e.Cancel = True
            End If
        End If
    End Sub

    Private Sub UpdateTitle()
        Dim fileName As String = If(String.IsNullOrEmpty(currentFile), "Untitled", Path.GetFileName(currentFile))
        Dim dirtyMarker As String = If(isDirty, "*", "")
        Me.Text = $"WinPAD — {fileName}{dirtyMarker}"
    End Sub

    Private Sub UpdateStatusBar(Optional note As String = "Ready")
        Dim lineCount As Integer = If(rtbContent Is Nothing, 1, Math.Max(1, rtbContent.Lines.Length))
        Dim charCount As Integer = If(rtbContent Is Nothing, 0, rtbContent.TextLength)
        If lblFooterLeft IsNot Nothing Then
            lblFooterLeft.Text = $"{note}   •   Lines: {lineCount}   •   Chars: {charCount}"
        End If
    End Sub
End Class