' ARCHIVED FOR NOW - WILL NOT BE UPDATED EXCEPT IN EXTREME CASES!!! 

Option Strict On
Option Infer On

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Net
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Text.Json
Imports System.Windows.Forms

' WinNoteNT v1.3 — Light + Night edge-to-edge editor with .wpd image support
Partial Public Class Form1
    Inherits Form

    ' ---------------- Win32 / DWM / Wine ----------------
    Private Const WM_NCHITTEST As Integer = &H84
    Private Const HTCAPTION As Integer = 2
    Private Const DWMWA_WINDOW_CORNER_PREFERENCE As Integer = 33
    Private Const DWMWCP_ROUND As Integer = 2
    Private Const WS_EX_NOACTIVATE As Integer = &H8000000

    <DllImport("dwmapi.dll")>
    Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef attrValue As Integer, attrSize As Integer) As Integer
    End Function

    <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SetWindowTheme(hwnd As IntPtr, pszSubAppName As String, pszSubIdList As String) As Integer
    End Function

    <DllImport("ntdll.dll", EntryPoint:="wine_get_version")>
    Private Shared Function WineGetVersion() As IntPtr
    End Function

    Private Shared ReadOnly _isWine As Boolean = DetectWine()

    Private Shared Function DetectWine() As Boolean
        Try
            Return WineGetVersion() <> IntPtr.Zero
        Catch
            Return False
        End Try
    End Function

    ' ---------------- Theme Palette ----------------
    Public NotInheritable Class ThemePalette
        Public Property WindowBg As Color
        Public Property TitleBg As Color
        Public Property ToolbarBg As Color
        Public Property FooterBg As Color
        Public Property EditorBg As Color
        Public Property Hairline As Color
        Public Property ActivePill As Color
        Public Property HoverFill As Color
        Public Property MenuBg As Color
        Public Property MenuSelected As Color
        Public Property ShortcutBg As Color
        Public Property Text As Color
        Public Property Muted As Color
        Public Property Accent As Color
        Public Property CloseHover As Color
        Public Property DialogHeader As Color
        Public Property BannerBottom As Color

        Public Shared ReadOnly Light As New ThemePalette() With {
            .WindowBg = Color.FromArgb(244, 245, 247),
            .TitleBg = Color.FromArgb(244, 245, 247),
            .ToolbarBg = Color.FromArgb(248, 249, 251),
            .FooterBg = Color.FromArgb(244, 245, 247),
            .EditorBg = Color.White,
            .Hairline = Color.FromArgb(224, 227, 233),
            .ActivePill = Color.FromArgb(34, 0, 103, 192),
            .HoverFill = Color.FromArgb(24, 24, 28),
            .MenuBg = Color.FromArgb(252, 253, 255),
            .MenuSelected = Color.FromArgb(240, 243, 248),
            .ShortcutBg = Color.FromArgb(241, 243, 247),
            .Text = Color.FromArgb(22, 24, 29),
            .Muted = Color.FromArgb(88, 94, 106),
            .Accent = Color.FromArgb(0, 103, 192),
            .CloseHover = Color.FromArgb(196, 43, 28),
            .DialogHeader = Color.FromArgb(236, 245, 255),
            .BannerBottom = Color.FromArgb(228, 241, 255)
        }

        Public Shared ReadOnly Night As New ThemePalette() With {
            .WindowBg = Color.FromArgb(20, 22, 26),
            .TitleBg = Color.FromArgb(20, 22, 26),
            .ToolbarBg = Color.FromArgb(26, 29, 34),
            .FooterBg = Color.FromArgb(20, 22, 26),
            .EditorBg = Color.FromArgb(24, 27, 32),
            .Hairline = Color.FromArgb(46, 51, 60),
            .ActivePill = Color.FromArgb(62, 56, 152, 255),
            .HoverFill = Color.FromArgb(235, 240, 248),
            .MenuBg = Color.FromArgb(30, 33, 39),
            .MenuSelected = Color.FromArgb(44, 49, 58),
            .ShortcutBg = Color.FromArgb(40, 44, 52),
            .Text = Color.White,
            .Muted = Color.FromArgb(162, 170, 184),
            .Accent = Color.FromArgb(56, 152, 255),
            .CloseHover = Color.FromArgb(196, 43, 28),
            .DialogHeader = Color.FromArgb(32, 36, 44),
            .BannerBottom = Color.FromArgb(34, 42, 56)
        }
    End Class

    Private NotInheritable Class AppSettings
        Public Property NightMode As Boolean = True
    End Class

    ' ---------------- Fluent / Fallback Icons ----------------
    Private Shared ReadOnly _hasFluentIconFont As Boolean = DetectFluentIconFont()

    Private Shared Function DetectFluentIconFont() As Boolean
        Return FontFamily.Families.Any(Function(f) _
            String.Equals(f.Name, "Segoe Fluent Icons", StringComparison.OrdinalIgnoreCase) OrElse
            String.Equals(f.Name, "Segoe MDL2 Assets", StringComparison.OrdinalIgnoreCase))
    End Function

    Private Shared ReadOnly FluentIcons As New Dictionary(Of String, String) From {
        {"Undo", If(_hasFluentIconFont, ChrW(&HE7A7), "↶")},
        {"Redo", If(_hasFluentIconFont, ChrW(&HE7A6), "↷")},
        {"AlignLeft", If(_hasFluentIconFont, ChrW(&HE8E4), "≡")},
        {"AlignCenter", If(_hasFluentIconFont, ChrW(&HE8E3), "≣")},
        {"AlignRight", If(_hasFluentIconFont, ChrW(&HE8E2), "≡")},
        {"Bullet", If(_hasFluentIconFont, ChrW(&HE8FD), "•")},
        {"Find", If(_hasFluentIconFont, ChrW(&HE721), "🔍")},
        {"ZoomIn", If(_hasFluentIconFont, ChrW(&HE710), "+")},
        {"ZoomOut", If(_hasFluentIconFont, ChrW(&H2212), "−")},
        {"Sun", If(_hasFluentIconFont, ChrW(&HE706), "☀")},
        {"Moon", If(_hasFluentIconFont, ChrW(&HE708), "☾")}
    }

    ' ---------------- .wpd Document Model ----------------
    Private NotInheritable Class WpdImageEntry
        Public Property Id As String = ""
        Public Property Base64Png As String = ""
        Public Property Width As Integer
        Public Property Height As Integer
    End Class

    Private NotInheritable Class WpdDocument
        Public Property Version As Integer = 1
        Public Property FontName As String = "Cascadia Mono"
        Public Property ZoomPercent As Integer = 100
        Public Property Rtf As String = ""
        Public Property Images As New List(Of WpdImageEntry)()
    End Class

    ' ---------------- Studio-Style Dropdown Renderer ----------------
    Private NotInheritable Class StudioMenuRenderer
        Inherits ToolStripProfessionalRenderer

        Private ReadOnly _owner As Form1

        Public Sub New(owner As Form1)
            MyBase.New(New StudioColorTable(owner))
            _owner = owner
            RoundedEdges = True
        End Sub

        Protected Overrides Sub OnRenderToolStripBackground(e As ToolStripRenderEventArgs)
            Dim p = _owner.ActivePalette
            Using b As New SolidBrush(p.MenuBg)
                e.Graphics.FillRectangle(b, e.AffectedBounds)
            End Using
        End Sub

        Protected Overrides Sub OnRenderToolStripBorder(e As ToolStripRenderEventArgs)
            Dim p = _owner.ActivePalette
            Dim r As New Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1)
            Using path As GraphicsPath = CreateRoundRectPath(r, 10)
                Using pen As New Pen(p.Hairline, 1.0F)
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                    e.Graphics.DrawPath(pen, path)
                End Using
            End Using
        End Sub

        Protected Overrides Sub OnRenderMenuItemBackground(e As ToolStripItemRenderEventArgs)
            If Not e.Item.Enabled Then Return
            Dim p = _owner.ActivePalette
            If e.Item.Selected OrElse e.Item.Pressed Then
                Dim pillRect As New Rectangle(6, 2, e.Item.Width - 12, e.Item.Height - 4)
                Using path As GraphicsPath = CreateRoundRectPath(pillRect, 7)
                    Using b As New SolidBrush(p.MenuSelected)
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                        e.Graphics.FillPath(b, path)
                    End Using
                End Using
            End If
        End Sub

        Protected Overrides Sub OnRenderItemText(e As ToolStripItemTextRenderEventArgs)
            Dim p = _owner.ActivePalette
            Dim fg As Color = If(e.Item.Enabled, p.Text, p.Muted)
            Dim shortcutText As String = TryCast(e.Item.Tag, String)
            Dim rightReserve As Integer = If(String.IsNullOrWhiteSpace(shortcutText), 24, 118)
            Dim textRect As New Rectangle(16, 0, Math.Max(40, e.Item.Width - rightReserve), e.Item.Height)

            TextRenderer.DrawText(
                e.Graphics,
                e.Text,
                e.TextFont,
                textRect,
                fg,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)

            If Not String.IsNullOrWhiteSpace(shortcutText) Then
                Dim shortcutFont As Font = ResolveUiFont(8.0F)
                Dim sz As Size = TextRenderer.MeasureText(shortcutText, shortcutFont)
                Dim pillW As Integer = sz.Width + 16
                Dim pillH As Integer = 22
                Dim pillX As Integer = e.Item.Width - pillW - 14
                Dim pillY As Integer = (e.Item.Height - pillH) \ 2
                Dim pillRect As New Rectangle(pillX, pillY, pillW, pillH)

                Using path As GraphicsPath = CreateRoundRectPath(pillRect, 6)
                    Using bg As New SolidBrush(p.ShortcutBg)
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                        e.Graphics.FillPath(bg, path)
                    End Using
                    Using borderPen As New Pen(p.Hairline, 1.0F)
                        e.Graphics.DrawPath(borderPen, path)
                    End Using
                End Using

                TextRenderer.DrawText(
                    e.Graphics,
                    shortcutText,
                    shortcutFont,
                    pillRect,
                    p.Text,
                    TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            End If
        End Sub

        Protected Overrides Sub OnRenderSeparator(e As ToolStripSeparatorRenderEventArgs)
            Dim p = _owner.ActivePalette
            Dim y As Integer = e.Item.Height \ 2
            Using pen As New Pen(p.Hairline)
                e.Graphics.DrawLine(pen, 12, y, e.Item.Width - 12, y)
            End Using
        End Sub

        Private NotInheritable Class StudioColorTable
            Inherits ProfessionalColorTable

            Private ReadOnly _owner As Form1

            Public Sub New(owner As Form1)
                _owner = owner
            End Sub

            Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
                Get
                    Return _owner.ActivePalette.MenuBg
                End Get
            End Property

            Public Overrides ReadOnly Property MenuBorder As Color
                Get
                    Return _owner.ActivePalette.Hairline
                End Get
            End Property

            Public Overrides ReadOnly Property MenuItemSelected As Color
                Get
                    Return _owner.ActivePalette.MenuSelected
                End Get
            End Property
        End Class
    End Class

    ' ---------------- Image Transform Dialog (Resize / Rotate / Flip) ----------------
    Private NotInheritable Class ImageTransformDialog
        Inherits Form

        Private ReadOnly _original As Bitmap
        Private _working As Bitmap
        Private _picPreview As PictureBox
        Private _numWidth As NumericUpDown
        Private _numHeight As NumericUpDown
        Private _chkLockRatio As CheckBox
        Private _syncingDims As Boolean = False

        Public ReadOnly Property ResultImage As Bitmap
            Get
                Return _working
            End Get
        End Property

        Public Sub New(source As Image, palette As ThemePalette)
            _original = New Bitmap(source)
            _working = New Bitmap(source)

            Text = "Edit Image"
            FormBorderStyle = FormBorderStyle.FixedDialog
            StartPosition = FormStartPosition.CenterParent
            ClientSize = New Size(560, 430)
            MaximizeBox = False
            MinimizeBox = False
            BackColor = palette.WindowBg
            ForeColor = palette.Text

            _picPreview = New PictureBox() With {
                .Location = New Point(16, 16),
                .Size = New Size(330, 340),
                .SizeMode = PictureBoxSizeMode.Zoom,
                .BorderStyle = BorderStyle.FixedSingle,
                .BackColor = palette.ToolbarBg,
                .Image = _working
            }

            Dim lblW As New Label() With {.Text = "Width (px):", .Location = New Point(366, 20), .AutoSize = True, .ForeColor = palette.Muted}
            _numWidth = New NumericUpDown() With {.Location = New Point(366, 40), .Size = New Size(82, 26), .Minimum = 16, .Maximum = 4096, .Value = _working.Width, .BackColor = palette.EditorBg, .ForeColor = palette.Text}

            Dim lblH As New Label() With {.Text = "Height (px):", .Location = New Point(458, 20), .AutoSize = True, .ForeColor = palette.Muted}
            _numHeight = New NumericUpDown() With {.Location = New Point(458, 40), .Size = New Size(82, 26), .Minimum = 16, .Maximum = 4096, .Value = _working.Height, .BackColor = palette.EditorBg, .ForeColor = palette.Text}

            _chkLockRatio = New CheckBox() With {.Text = "Keep aspect ratio", .Location = New Point(366, 74), .AutoSize = True, .Checked = True, .ForeColor = palette.Text}

            Dim makeActionBtn = Function(label As String, top As Integer) As Button
                                    Dim b As New Button() With {
                                        .Text = label,
                                        .Location = New Point(366, top),
                                        .Size = New Size(174, 32),
                                        .FlatStyle = FlatStyle.Flat,
                                        .BackColor = palette.ToolbarBg,
                                        .ForeColor = palette.Text
                                    }
                                    b.FlatAppearance.BorderColor = palette.Hairline
                                    Return b
                                End Function

            Dim btnRotL = makeActionBtn("Rotate 90° Left", 112)
            Dim btnRotR = makeActionBtn("Rotate 90° Right", 150)
            Dim btnFlipH = makeActionBtn("Flip Horizontal", 188)
            Dim btnFlipV = makeActionBtn("Flip Vertical", 226)
            Dim btnReset = makeActionBtn("Reset Original", 264)

            Dim btnOk As New Button() With {
                .Text = "Apply",
                .Location = New Point(366, 376),
                .Size = New Size(82, 34),
                .DialogResult = DialogResult.OK,
                .BackColor = palette.Accent,
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat
            }
            btnOk.FlatAppearance.BorderSize = 0

            Dim btnCancel As New Button() With {
                .Text = "Cancel",
                .Location = New Point(458, 376),
                .Size = New Size(82, 34),
                .DialogResult = DialogResult.Cancel,
                .FlatStyle = FlatStyle.Flat,
                .BackColor = palette.ToolbarBg,
                .ForeColor = palette.Text
            }
            btnCancel.FlatAppearance.BorderColor = palette.Hairline

            AddHandler _numWidth.ValueChanged, AddressOf OnWidthChanged
            AddHandler _numHeight.ValueChanged, AddressOf OnHeightChanged
            AddHandler btnRotL.Click, Sub() RotateWorking(RotateFlipType.Rotate270FlipNone)
            AddHandler btnRotR.Click, Sub() RotateWorking(RotateFlipType.Rotate90FlipNone)
            AddHandler btnFlipH.Click, Sub() RotateWorking(RotateFlipType.RotateNoneFlipX)
            AddHandler btnFlipV.Click, Sub() RotateWorking(RotateFlipType.RotateNoneFlipY)
            AddHandler btnReset.Click, Sub()
                                           _working.Dispose()
                                           _working = New Bitmap(_original)
                                           SyncDimensionsToControls()
                                           RefreshPreview()
                                       End Sub

            Controls.AddRange(New Control() {
                _picPreview, lblW, _numWidth, lblH, _numHeight, _chkLockRatio,
                btnRotL, btnRotR, btnFlipH, btnFlipV, btnReset, btnOk, btnCancel
            })
            AcceptButton = btnOk
            CancelButton = btnCancel
        End Sub

        Private Sub OnWidthChanged(sender As Object, e As EventArgs)
            If _syncingDims Then Return
            _syncingDims = True
            Try
                Dim newW As Integer = CInt(_numWidth.Value)
                Dim newH As Integer = CInt(_numHeight.Value)
                If _chkLockRatio.Checked AndAlso _working.Width > 0 Then
                    newH = Math.Max(16, Math.Min(4096, CInt(Math.Round(newW * (CDbl(_working.Height) / _working.Width)))))
                    _numHeight.Value = newH
                End If
                ResizeWorking(newW, newH)
            Finally
                _syncingDims = False
            End Try
        End Sub

        Private Sub OnHeightChanged(sender As Object, e As EventArgs)
            If _syncingDims Then Return
            _syncingDims = True
            Try
                Dim newW As Integer = CInt(_numWidth.Value)
                Dim newH As Integer = CInt(_numHeight.Value)
                If _chkLockRatio.Checked AndAlso _working.Height > 0 Then
                    newW = Math.Max(16, Math.Min(4096, CInt(Math.Round(newH * (CDbl(_working.Width) / _working.Height)))))
                    _numWidth.Value = newW
                End If
                ResizeWorking(newW, newH)
            Finally
                _syncingDims = False
            End Try
        End Sub

        Private Sub ResizeWorking(w As Integer, h As Integer)
            Dim bmp As New Bitmap(w, h)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.SmoothingMode = SmoothingMode.HighQuality
                g.DrawImage(_working, 0, 0, w, h)
            End Using
            _working.Dispose()
            _working = bmp
            RefreshPreview()
        End Sub

        Private Sub RotateWorking(flip As RotateFlipType)
            _working.RotateFlip(flip)
            SyncDimensionsToControls()
            RefreshPreview()
        End Sub

        Private Sub SyncDimensionsToControls()
            _syncingDims = True
            Try
                _numWidth.Value = Math.Max(16, Math.Min(4096, _working.Width))
                _numHeight.Value = Math.Max(16, Math.Min(4096, _working.Height))
            Finally
                _syncingDims = False
            End Try
        End Sub

        Private Sub RefreshPreview()
            _picPreview.Image = _working
            _picPreview.Invalidate()
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                _original.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub
    End Class

    ' ---------------- Searchable Font Picker With Live Previews ----------------
    Private NotInheritable Class FontPreviewPopup
        Inherits Form

        Private ReadOnly _palette As ThemePalette
        Private ReadOnly _allFonts As List(Of String)
        Private ReadOnly _txtSearch As TextBox
        Private ReadOnly _lstFonts As ListBox
        Private ReadOnly _previewCache As New Dictionary(Of String, Font)(StringComparer.OrdinalIgnoreCase)

        Public Event FontChosen(fontName As String)

        Public Sub New(allFonts As IEnumerable(Of String), currentFont As String, palette As ThemePalette)
            _palette = palette
            _allFonts = allFonts.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(Function(f) f, StringComparer.OrdinalIgnoreCase).ToList()

            FormBorderStyle = FormBorderStyle.None
            ShowInTaskbar = False
            StartPosition = FormStartPosition.Manual
            Size = New Size(310, 340)
            BackColor = palette.MenuBg
            Me.DoubleBuffered = True

            Dim outer As New Panel() With {.Dock = DockStyle.Fill, .Padding = New Padding(8), .BackColor = palette.MenuBg}
            Dim searchHost As New Panel() With {.Dock = DockStyle.Top, .Height = 28, .BackColor = palette.EditorBg}
            AddHandler searchHost.Paint, Sub(s As Object, pe As PaintEventArgs)
                                             Using pen As New Pen(palette.Hairline, 1.0F)
                                                 pe.Graphics.DrawRectangle(pen, 0, 0, searchHost.Width - 1, searchHost.Height - 1)
                                             End Using
                                         End Sub
            _txtSearch = New TextBox() With {.Location = New Point(8, 5), .Width = 276, .BorderStyle = BorderStyle.None, .Font = ResolveUiFont(9.5F), .PlaceholderText = "Search all fonts...", .BackColor = palette.EditorBg, .ForeColor = palette.Text}
            searchHost.Controls.Add(_txtSearch)

            Dim spacer As New Panel() With {.Dock = DockStyle.Top, .Height = 6, .BackColor = palette.MenuBg}
            _lstFonts = New ListBox() With {.Dock = DockStyle.Fill, .DrawMode = DrawMode.OwnerDrawFixed, .ItemHeight = 38, .BorderStyle = BorderStyle.None, .IntegralHeight = False, .BackColor = palette.MenuBg, .ForeColor = palette.Text}

            AddHandler _lstFonts.HandleCreated, Sub()
                                                    If _palette.EditorBg.GetBrightness() < 0.5F Then
                                                        SetWindowTheme(_lstFonts.Handle, "DarkMode_Explorer", Nothing)
                                                    End If
                                                End Sub

            outer.Controls.Add(_lstFonts)
            outer.Controls.Add(spacer)
            outer.Controls.Add(searchHost)
            Controls.Add(outer)

            AddHandler _txtSearch.TextChanged, AddressOf FilterFonts
            AddHandler _txtSearch.KeyDown, Sub(s As Object, e As KeyEventArgs)
                                               If e.KeyCode = Keys.Down AndAlso _lstFonts.Items.Count > 0 Then
                                                   _lstFonts.SelectedIndex = Math.Min(_lstFonts.Items.Count - 1, _lstFonts.SelectedIndex + 1)
                                                   e.Handled = True
                                               ElseIf e.KeyCode = Keys.Up AndAlso _lstFonts.Items.Count > 0 Then
                                                   _lstFonts.SelectedIndex = Math.Max(0, _lstFonts.SelectedIndex - 1)
                                                   e.Handled = True
                                               ElseIf e.KeyCode = Keys.Enter AndAlso _lstFonts.SelectedItem IsNot Nothing Then
                                                   SelectAndClose(_lstFonts.SelectedItem.ToString())
                                                   e.Handled = True
                                               ElseIf e.KeyCode = Keys.Escape Then
                                                   Close()
                                               End If
                                           End Sub
            AddHandler _lstFonts.DrawItem, AddressOf DrawFontRow
            AddHandler _lstFonts.MouseClick, Sub(s As Object, e As MouseEventArgs)
                                                 Dim idx As Integer = _lstFonts.IndexFromPoint(e.Location)
                                                 If idx >= 0 Then SelectAndClose(_lstFonts.Items(idx).ToString())
                                             End Sub
            AddHandler Me.Deactivate, Sub() Close()

            FilterFonts(Nothing, EventArgs.Empty)
            If Not String.IsNullOrWhiteSpace(currentFont) Then
                Dim matchIdx As Integer = _lstFonts.FindStringExact(currentFont)
                If matchIdx >= 0 Then
                    _lstFonts.SelectedIndex = matchIdx
                    _lstFonts.TopIndex = Math.Max(0, matchIdx - 3)
                End If
            End If
        End Sub

        Protected Overrides ReadOnly Property CreateParams As CreateParams
            Get
                Dim cp As CreateParams = MyBase.CreateParams
                cp.ExStyle = cp.ExStyle Or WS_EX_NOACTIVATE
                Return cp
            End Get
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Using p As New Pen(_palette.Hairline, 1.0F)
                e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1)
            End Using
        End Sub

        Private Sub FilterFonts(sender As Object, e As EventArgs)
            Dim query As String = If(_txtSearch.Text, "").Trim()
            Dim matches As List(Of String) = If(
                String.IsNullOrEmpty(query),
                _allFonts,
                _allFonts.Where(Function(f) f.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList())

            _lstFonts.BeginUpdate()
            _lstFonts.Items.Clear()
            For Each f As String In matches
                _lstFonts.Items.Add(f)
            Next
            _lstFonts.EndUpdate()
            If _lstFonts.Items.Count > 0 Then _lstFonts.SelectedIndex = 0
        End Sub

        Private Sub DrawFontRow(sender As Object, e As DrawItemEventArgs)
            If e.Index < 0 Then Return
            Dim name As String = _lstFonts.Items(e.Index).ToString()
            Dim selected As Boolean = (e.State And DrawItemState.Selected) = DrawItemState.Selected
            Using bg As New SolidBrush(If(selected, _palette.MenuSelected, _palette.MenuBg))
                e.Graphics.FillRectangle(bg, e.Bounds)
            End Using

            Dim previewFont As Font = GetPreviewFont(name)
            Dim labelFont As Font = ResolveUiFont(8.0F)
            TextRenderer.DrawText(e.Graphics, "Abc 123", previewFont, New Rectangle(e.Bounds.X + 8, e.Bounds.Y + 2, e.Bounds.Width - 16, 20), _palette.Text, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
            TextRenderer.DrawText(e.Graphics, name, labelFont, New Rectangle(e.Bounds.X + 8, e.Bounds.Y + 22, e.Bounds.Width - 16, 14), _palette.Muted, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
        End Sub

        Private Function GetPreviewFont(familyName As String) As Font
            Dim cached As Font = Nothing
            If _previewCache.TryGetValue(familyName, cached) Then Return cached
            Dim created As Font
            Try
                created = New Font(familyName, 11.0F, FontStyle.Regular)
            Catch
                created = ResolveUiFont(10.5F)
            End Try
            If _previewCache.Count < 48 Then _previewCache(familyName) = created
            Return created
        End Function

        Private Sub SelectAndClose(fontName As String)
            RaiseEvent FontChosen(fontName)
            Close()
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                For Each f As Font In _previewCache.Values
                    f.Dispose()
                Next
                _previewCache.Clear()
            End If
            MyBase.Dispose(disposing)
        End Sub
    End Class

    ' ---------------- Custom Size Dropdown Popup ----------------
    Private NotInheritable Class SizePickerPopup
        Inherits Form

        Private ReadOnly _palette As ThemePalette
        Private Shared ReadOnly PresetSizes As Single() = {8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 36, 48, 72}
        Public Event SizeChosen(fontSize As Single)

        Public Sub New(currentSize As Single, palette As ThemePalette)
            _palette = palette
            FormBorderStyle = FormBorderStyle.None
            ShowInTaskbar = False
            StartPosition = FormStartPosition.Manual
            Size = New Size(86, 260)
            BackColor = palette.MenuBg
            Me.DoubleBuffered = True

            Dim lst As New ListBox() With {.Dock = DockStyle.Fill, .BorderStyle = BorderStyle.None, .IntegralHeight = False, .Font = ResolveUiFont(9.5F), .BackColor = palette.MenuBg, .ForeColor = palette.Text, .ItemHeight = 24}
            AddHandler lst.HandleCreated, Sub()
                                              If _palette.EditorBg.GetBrightness() < 0.5F Then
                                                  SetWindowTheme(lst.Handle, "DarkMode_Explorer", Nothing)
                                              End If
                                          End Sub
            For Each sz As Single In PresetSizes
                lst.Items.Add(sz.ToString("0.#", CultureInfo.InvariantCulture))
            Next
            Dim idx As Integer = lst.FindStringExact(currentSize.ToString("0.#", CultureInfo.InvariantCulture))
            If idx >= 0 Then lst.SelectedIndex = idx

            AddHandler lst.MouseClick, Sub(s As Object, e As MouseEventArgs)
                                           Dim hit As Integer = lst.IndexFromPoint(e.Location)
                                           If hit >= 0 Then
                                               Dim val As Single
                                               If Single.TryParse(lst.Items(hit).ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, val) Then
                                                   RaiseEvent SizeChosen(val)
                                               End If
                                               Close()
                                           End If
                                       End Sub
            AddHandler Me.Deactivate, Sub() Close()
            Controls.Add(lst)
        End Sub

        Protected Overrides ReadOnly Property CreateParams As CreateParams
            Get
                Dim cp As CreateParams = MyBase.CreateParams
                cp.ExStyle = cp.ExStyle Or WS_EX_NOACTIVATE
                Return cp
            End Get
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Using p As New Pen(_palette.Hairline, 1.0F)
                e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1)
            End Using
        End Sub
    End Class

    ' ---------------- Controls ----------------
    Private titleBar As Panel
    Private hairlineTop As Panel
    Private formatBar As Panel
    Private hairlineToolbar As Panel
    Private findStrip As Panel
    Private hairlineFind As Panel
    Private rtbContent As RichTextBox
    Private hairlineFooter As Panel
    Private footerBar As Panel

    Private picAppIcon As PictureBox
    Private btnFile As Button
    Private btnElements As Button
    Private btnHelp As Button
    Private lblTitleDoc As Label
    Private btnNightToggle As Button
    Private btnMin As Button
    Private btnMax As Button
    Private btnClose As Button

    Private menuFileCustom As ContextMenuStrip
    Private menuElementsCustom As ContextMenuStrip
    Private menuHelpCustom As ContextMenuStrip
    Private menuEditorContext As ContextMenuStrip

    Private btnUndo As Button
    Private btnRedo As Button
    Private btnFontPicker As Button
    Private pnlSizeHost As Panel
    Private txtSizeInput As TextBox
    Private btnSizeDropdown As Button
    Private btnBold As Button
    Private btnItalic As Button
    Private btnUnderline As Button
    Private btnColor As Button
    Private btnMarker As Button
    Private btnClear As Button
    Private btnAlignL As Button
    Private btnAlignC As Button
    Private btnAlignR As Button
    Private btnBullet As Button
    Private btnFindToggle As Button
    Private btnZoomOut As Button
    Private txtZoomInput As TextBox
    Private btnZoomIn As Button

    Private pnlFindHost As Panel
    Private pnlReplaceHost As Panel
    Private txtFindBox As TextBox
    Private txtReplaceBox As TextBox
    Private btnFindNext As Button
    Private btnReplaceOne As Button
    Private btnReplaceAll As Button
    Private btnFindClose As Button
    Private lblFindInfo As Label

    Private lblFooterLeft As Label
    Private lblBrand As Label

    ' ---------------- Animation Engine ----------------
    Private _animTimer As Timer
    Private _findAnimHeight As Single = 0.0F
    Private _findTargetHeight As Single = 0.0F
    Private _hoverAlpha As New Dictionary(Of Control, Single)()

    ' ---------------- State ----------------
    Private _nightMode As Boolean = True
    Private _customColorRanges As New Dictionary(Of Tuple(Of Integer, Integer), Color)()
    Private _installedFonts As List(Of String)
    Private _currentFontName As String = "Cascadia Mono"
    Private _isRichDocument As Boolean = False
    Private _hasEmbeddedImages As Boolean = False
    Private _imageStore As New Dictionary(Of String, Bitmap)(StringComparer.OrdinalIgnoreCase)
    Private _logoImage As Image = Nothing
    Private _zoomPercent As Integer = 100
    Private _lastFindPos As Integer = 0

    Private isMaximized As Boolean = False
    Private Shadows restoreBounds As Rectangle
    Private isLoadingText As Boolean = False
    Private isDirty As Boolean = False
    Private currentFile As String = ""
    Private _syncingUi As Boolean = False
    Private _dragStart As Point
    Private _dragging As Boolean = False

    Public ReadOnly Property ActivePalette As ThemePalette
        Get
            Return If(_nightMode, ThemePalette.Night, ThemePalette.Light)
        End Get
    End Property

    Public Sub New()
        Me.DoubleBuffered = True
        KeyPreview = True
        AllowDrop = True
        FormBorderStyle = FormBorderStyle.None
        MinimumSize = New Size(860, 460)
        Size = New Size(1060, 680)
        StartPosition = FormStartPosition.CenterScreen

        _nightMode = LoadSettings().NightMode

        _installedFonts = FontFamily.Families.Select(Function(f) f.Name).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(Function(f) f, StringComparer.OrdinalIgnoreCase).ToList()
        If _installedFonts.Count = 0 Then _installedFonts.Add("Consolas")
        _currentFontName = ResolveSafeEditorFont(_installedFonts)

        LoadProjectIcon()
        LoadBrandLogo()
        BuildUi()
        BuildCustomMenus()
        ApplyTheme()
        InitAnimations()
        SeedDemoText()
        UpdateTitle()
        UpdateStatusBar()
        UpdateUndoRedoState()
    End Sub

    Private Shared Function ResolveSafeEditorFont(installed As IEnumerable(Of String)) As String
        Dim candidates As String() = If(
        _isWine,
        New String() {"Liberation Mono", "DejaVu Sans Mono", "Consolas", "Courier New", "Liberation Sans", "DejaVu Sans"},
        New String() {"Cascadia Mono", "Consolas", "Segoe UI", "Arial"})

        For Each fontName In candidates
            If installed.Any(Function(f) String.Equals(f, fontName, StringComparison.OrdinalIgnoreCase)) Then
                Return fontName
            End If
        Next
        Return installed.First()
    End Function

    Private Shared Function GetSettingsPath() As String
        Return Path.Combine(AppContext.BaseDirectory, "winnotent.settings.json")
    End Function

    Private Shared Function LoadSettings() As AppSettings
        Try
            Dim p = GetSettingsPath()
            If File.Exists(p) Then
                Dim parsed = JsonSerializer.Deserialize(Of AppSettings)(File.ReadAllText(p, Encoding.UTF8))
                If parsed IsNot Nothing Then Return parsed
            End If
        Catch
        End Try
        Return New AppSettings()
    End Function

    Private Sub SaveSettings()
        Try
            Dim s As New AppSettings() With {.NightMode = _nightMode}
            File.WriteAllText(GetSettingsPath(), JsonSerializer.Serialize(s), New UTF8Encoding(False))
        Catch
        End Try
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        ApplyRoundedWindowCorners()
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = WM_NCHITTEST AndAlso Not isMaximized Then
            Dim pt = PointToClient(New Point(CInt(CLng(m.LParam) And &HFFFFL), CInt((CLng(m.LParam) >> 16) And &HFFFFL)))
            If pt.Y <= 44 AndAlso pt.X > 220 AndAlso pt.X < Width - 190 Then
                m.Result = CType(HTCAPTION, IntPtr)
                Return
            End If
        End If
        MyBase.WndProc(m)
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        ApplyRoundedWindowCorners()
        LayoutEdgeToEdge()
    End Sub

    Private Sub ApplyRoundedWindowCorners()
        If Not IsHandleCreated Then Return
        Dim pref As Integer = DWMWCP_ROUND
        DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, pref, Marshal.SizeOf(pref))
        Region = Nothing
    End Sub

    Private Sub LoadProjectIcon()
        Dim asm As Assembly = Assembly.GetExecutingAssembly()
        Dim iconNames As String() = {"WinNoteNT-ICON.ico", "WinPAD-ICON.ico"}

        For Each iconName As String In iconNames
            Dim resName As String = asm.GetManifestResourceNames().FirstOrDefault(Function(n) n.EndsWith(iconName, StringComparison.OrdinalIgnoreCase))
            If Not String.IsNullOrEmpty(resName) Then
                Using stream As Stream = asm.GetManifestResourceStream(resName)
                    If stream IsNot Nothing Then
                        Me.Icon = New Icon(stream)
                        Return
                    End If
                End Using
            End If
        Next

        Dim roots As String() = {AppContext.BaseDirectory, Directory.GetCurrentDirectory()}
        For Each root As String In roots
            Dim dir As New DirectoryInfo(root)
            For depth As Integer = 0 To 5
                If dir Is Nothing Then Exit For
                For Each iconName As String In iconNames
                    Dim candidate As String = Path.Combine(dir.FullName, iconName)
                    If File.Exists(candidate) Then
                        Try
                            Me.Icon = New Icon(candidate)
                            Return
                        Catch
                        End Try
                    End If
                Next
                dir = dir.Parent
            Next
        Next
    End Sub

    Private Sub LoadBrandLogo()
        Dim asm As Assembly = Assembly.GetExecutingAssembly()
        Dim resName As String = asm.GetManifestResourceNames().FirstOrDefault(Function(n) n.EndsWith("WinPAD-TP.png", StringComparison.OrdinalIgnoreCase))
        If Not String.IsNullOrEmpty(resName) Then
            Using stream As Stream = asm.GetManifestResourceStream(resName)
                If stream IsNot Nothing Then
                    Using tmp As Image = Image.FromStream(stream)
                        _logoImage = New Bitmap(tmp)
                        Return
                    End Using
                End If
            End Using
        End If

        Dim roots As String() = {AppContext.BaseDirectory, Directory.GetCurrentDirectory()}
        For Each root As String In roots
            Dim dir As New DirectoryInfo(root)
            For depth As Integer = 0 To 5
                If dir Is Nothing Then Exit For
                Dim candidate As String = Path.Combine(dir.FullName, "WinPAD-TP.png")
                If File.Exists(candidate) Then
                    Try
                        Using tmp As Image = Image.FromFile(candidate)
                            _logoImage = New Bitmap(tmp)
                            Return
                        End Using
                    Catch
                    End Try
                End If
                dir = dir.Parent
            Next
        Next
    End Sub

    Private Shared Function ResolveUiFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
        Dim candidates As String() = If(
            _isWine,
            New String() {"Liberation Sans", "DejaVu Sans", "Segoe UI", "Arial"},
            New String() {"Segoe UI Variable Display", "Segoe UI", "Arial"})

        For Each familyName As String In candidates
            If FontFamily.Families.Any(Function(f) String.Equals(f.Name, familyName, StringComparison.OrdinalIgnoreCase)) Then
                Return New Font(familyName, size, style)
            End If
        Next
        Return New Font(FontFamily.GenericSansSerif, size, style)
    End Function

    Private Shared Function ResolveFluentFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
        If _hasFluentIconFont Then
            For Each familyName As String In {"Segoe Fluent Icons", "Segoe MDL2 Assets"}
                If FontFamily.Families.Any(Function(f) String.Equals(f.Name, familyName, StringComparison.OrdinalIgnoreCase)) Then
                    Return New Font(familyName, size, style)
                End If
            Next
        End If
        Return ResolveUiFont(size, style)
    End Function

    Private Shared Function CreateRoundRectPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = Math.Max(2, radius * 2)
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    ' ---------------- Animations ----------------
    Private Sub InitAnimations()
        _animTimer = New Timer() With {.Interval = 16}
        AddHandler _animTimer.Tick, AddressOf AnimationTick
        _animTimer.Start()
    End Sub

    Private Sub AnimationTick(sender As Object, e As EventArgs)
        Dim needsLayout As Boolean = False

        If Math.Abs(_findAnimHeight - _findTargetHeight) > 0.5F Then
            _findAnimHeight += (_findTargetHeight - _findAnimHeight) * 0.28F
            findStrip.Visible = (_findAnimHeight > 2.0F)
            hairlineFind.Visible = findStrip.Visible
            needsLayout = True
        ElseIf Math.Abs(_findAnimHeight - _findTargetHeight) > 0.0F Then
            _findAnimHeight = _findTargetHeight
            findStrip.Visible = (_findAnimHeight > 0.5F)
            hairlineFind.Visible = findStrip.Visible
            needsLayout = True
        End If

        If rtbContent IsNot Nothing AndAlso txtZoomInput IsNot Nothing AndAlso Not txtZoomInput.Focused Then
            Dim synced As Integer = Math.Max(50, Math.Min(250, CInt(Math.Round(rtbContent.ZoomFactor * 100.0F))))
            If synced <> _zoomPercent Then
                _zoomPercent = synced
                txtZoomInput.Text = $"{_zoomPercent}%"
            End If
        End If

        If _hoverAlpha.Count > 0 Then
            For Each ctrl As Control In _hoverAlpha.Keys.ToList()
                Dim hovered As Boolean = ctrl.Enabled AndAlso ctrl.IsHandleCreated AndAlso ctrl.Visible AndAlso ctrl.ClientRectangle.Contains(ctrl.PointToClient(Cursor.Position))
                Dim target As Single = If(hovered, 1.0F, 0.0F)
                Dim current As Single = _hoverAlpha(ctrl)
                If Math.Abs(current - target) > 0.04F Then
                    _hoverAlpha(ctrl) = current + (target - current) * 0.28F
                    ctrl.Invalidate()
                ElseIf current <> target Then
                    _hoverAlpha(ctrl) = target
                    ctrl.Invalidate()
                End If
            Next
        End If

        If needsLayout Then LayoutEdgeToEdge()
    End Sub

    ' ---------------- UI Construction ----------------
    Private Sub BuildUi()
        titleBar = New Panel() With {.Height = 44}
        hairlineTop = New Panel() With {.Height = 1}
        formatBar = New Panel() With {.Height = 46}
        hairlineToolbar = New Panel() With {.Height = 1}
        findStrip = New Panel() With {.Height = 40, .Visible = False}
        hairlineFind = New Panel() With {.Height = 1, .Visible = False}
        rtbContent = New RichTextBox() With {.BorderStyle = BorderStyle.None, .DetectUrls = True, .HideSelection = False, .AcceptsTab = True, .AllowDrop = True}
        hairlineFooter = New Panel() With {.Height = 1}
        footerBar = New Panel() With {.Height = 32}

        picAppIcon = New PictureBox() With {.Size = New Size(26, 26), .SizeMode = PictureBoxSizeMode.Zoom, .BackColor = Color.Transparent}
        If _logoImage IsNot Nothing Then
            picAppIcon.Image = _logoImage
        ElseIf Me.Icon IsNot Nothing Then
            picAppIcon.Image = Me.Icon.ToBitmap()
        End If

        btnFile = MakeGhostHoverButton("File", 56, 30)
        btnElements = MakeGhostHoverButton("Elements", 80, 30)
        btnHelp = MakeGhostHoverButton("?", 36, 30)
        lblTitleDoc = New Label() With {.AutoSize = False, .Height = 24, .TextAlign = ContentAlignment.MiddleCenter, .Font = ResolveUiFont(9.2F), .BackColor = Color.Transparent}

        btnNightToggle = MakeGhostHoverButton(If(_nightMode, FluentIcons("Sun"), FluentIcons("Moon")), 46, 44, ResolveFluentFont(11.0F))
        btnMin = MakeCaptionEdgeButton(CaptionKind.Minimize, 46, 44)
        btnMax = MakeCaptionEdgeButton(CaptionKind.Maximize, 46, 44)
        btnClose = MakeCaptionEdgeButton(CaptionKind.Close, 52, 44)

        titleBar.Controls.AddRange(New Control() {picAppIcon, btnFile, btnElements, btnHelp, lblTitleDoc, btnNightToggle, btnMin, btnMax, btnClose})

        btnUndo = MakeGhostHoverButton(FluentIcons("Undo"), 36, 30, ResolveFluentFont(10.0F))
        btnRedo = MakeGhostHoverButton(FluentIcons("Redo"), 36, 30, ResolveFluentFont(10.0F))

        btnFontPicker = MakeFontDropdownButton(_currentFontName, 206, 30)

        pnlSizeHost = New Panel() With {.Size = New Size(78, 30)}
        AddHandler pnlSizeHost.Paint, Sub(s As Object, pe As PaintEventArgs)
                                          Using p As New Pen(ActivePalette.Hairline, 1.0F)
                                              pe.Graphics.DrawRectangle(p, 0, 0, pnlSizeHost.Width - 1, pnlSizeHost.Height - 1)
                                          End Using
                                      End Sub
        txtSizeInput = New TextBox() With {.Location = New Point(7, 6), .Size = New Size(42, 18), .BorderStyle = BorderStyle.None, .Font = ResolveUiFont(9.5F), .Text = "12"}
        btnSizeDropdown = MakeCaptionEdgeButton(CaptionKind.Chevron, 26, 28)
        btnSizeDropdown.Location = New Point(51, 1)
        pnlSizeHost.Controls.AddRange(New Control() {txtSizeInput, btnSizeDropdown})

        btnBold = MakeGhostHoverButton("B", 34, 30, ResolveUiFont(10.0F, FontStyle.Bold), toggleable:=True)
        btnItalic = MakeGhostHoverButton("I", 36, 30, ResolveUiFont(10.0F, FontStyle.Italic), toggleable:=True)
        btnUnderline = MakeGhostHoverButton("U", 34, 30, ResolveUiFont(10.0F, FontStyle.Underline), toggleable:=True)
        btnColor = MakeGhostHoverButton("Color", 62, 30)
        btnMarker = MakeGhostHoverButton("Marker", 70, 30)
        btnClear = MakeGhostHoverButton("Clear", 58, 30)

        btnAlignL = MakeGhostHoverButton(FluentIcons("AlignLeft"), 34, 30, ResolveFluentFont(10.0F))
        btnAlignC = MakeGhostHoverButton(FluentIcons("AlignCenter"), 34, 30, ResolveFluentFont(10.0F))
        btnAlignR = MakeGhostHoverButton(FluentIcons("AlignRight"), 34, 30, ResolveFluentFont(10.0F))
        btnBullet = MakeGhostHoverButton(FluentIcons("Bullet"), 36, 30, ResolveFluentFont(10.0F))
        btnFindToggle = MakeGhostHoverButton(FluentIcons("Find"), 36, 30, ResolveFluentFont(10.0F))

        btnZoomOut = MakeCaptionEdgeButton(CaptionKind.Minus, 32, 30)
        txtZoomInput = New TextBox() With {.Text = "100%", .Width = 54, .BorderStyle = BorderStyle.None, .TextAlign = HorizontalAlignment.Center, .Font = ResolveUiFont(8.5F, FontStyle.Regular)}
        btnZoomIn = MakeGhostHoverButton(FluentIcons("ZoomIn"), 32, 30, ResolveFluentFont(10.0F))

        formatBar.Controls.AddRange(New Control() {
            btnUndo, btnRedo, btnFontPicker, pnlSizeHost,
            btnBold, btnItalic, btnUnderline, btnColor, btnMarker, btnClear,
            btnAlignL, btnAlignC, btnAlignR, btnBullet, btnFindToggle,
            btnZoomOut, txtZoomInput, btnZoomIn
        })

        pnlFindHost = New Panel() With {.Size = New Size(192, 28)}
        AddHandler pnlFindHost.Paint, Sub(s As Object, pe As PaintEventArgs)
                                          Dim focused As Boolean = txtFindBox.Focused
                                          Dim col As Color = If(focused, ActivePalette.Accent, ActivePalette.Hairline)
                                          Using pen As New Pen(col, 1.0F)
                                              pe.Graphics.DrawRectangle(pen, 0, 0, pnlFindHost.Width - 1, pnlFindHost.Height - 1)
                                          End Using
                                      End Sub
        txtFindBox = New TextBox() With {.Location = New Point(8, 6), .Size = New Size(176, 16), .BorderStyle = BorderStyle.None, .PlaceholderText = "Find..."}
        AddHandler txtFindBox.GotFocus, Sub() pnlFindHost.Invalidate()
        AddHandler txtFindBox.LostFocus, Sub() pnlFindHost.Invalidate()
        pnlFindHost.Controls.Add(txtFindBox)

        pnlReplaceHost = New Panel() With {.Size = New Size(192, 28)}
        AddHandler pnlReplaceHost.Paint, Sub(s As Object, pe As PaintEventArgs)
                                             Dim focused As Boolean = txtReplaceBox.Focused
                                             Dim col As Color = If(focused, ActivePalette.Accent, ActivePalette.Hairline)
                                             Using pen As New Pen(col, 1.0F)
                                                 pe.Graphics.DrawRectangle(pen, 0, 0, pnlReplaceHost.Width - 1, pnlReplaceHost.Height - 1)
                                             End Using
                                         End Sub
        txtReplaceBox = New TextBox() With {.Location = New Point(8, 6), .Size = New Size(176, 16), .BorderStyle = BorderStyle.None, .PlaceholderText = "Replace with..."}
        AddHandler txtReplaceBox.GotFocus, Sub() pnlReplaceHost.Invalidate()
        AddHandler txtReplaceBox.LostFocus, Sub() pnlReplaceHost.Invalidate()
        pnlReplaceHost.Controls.Add(txtReplaceBox)

        btnFindNext = MakeGhostHoverButton("Next", 58, 28)
        btnReplaceOne = MakeGhostHoverButton("Replace", 74, 28)
        btnReplaceAll = MakeGhostHoverButton("All", 50, 28)
        btnFindClose = MakeGhostHoverButton("×", 32, 28, ResolveUiFont(11.0F), isClose:=True)
        lblFindInfo = New Label() With {.AutoSize = True, .Font = ResolveUiFont(8.5F)}

        findStrip.Controls.AddRange(New Control() {pnlFindHost, pnlReplaceHost, btnFindNext, btnReplaceOne, btnReplaceAll, lblFindInfo, btnFindClose})

        lblFooterLeft = New Label() With {.AutoSize = True, .Font = ResolveUiFont(8.5F)}
        lblBrand = New Label() With {.AutoSize = True, .Font = ResolveUiFont(8.5F), .Text = "WinNoteNT 1.3 • 2026"}
        footerBar.Controls.AddRange(New Control() {lblFooterLeft, lblBrand})

        Controls.AddRange(New Control() {titleBar, hairlineTop, formatBar, hairlineToolbar, findStrip, hairlineFind, rtbContent, hairlineFooter, footerBar})

        AddHandler titleBar.MouseDown, AddressOf Title_MouseDown
        AddHandler titleBar.MouseMove, AddressOf Title_MouseMove
        AddHandler titleBar.MouseUp, AddressOf Title_MouseUp
        AddHandler titleBar.DoubleClick, AddressOf BtnMax_Click
        AddHandler lblTitleDoc.MouseDown, AddressOf Title_MouseDown
        AddHandler lblTitleDoc.MouseMove, AddressOf Title_MouseMove
        AddHandler lblTitleDoc.MouseUp, AddressOf Title_MouseUp
        AddHandler lblTitleDoc.DoubleClick, AddressOf BtnMax_Click

        AddHandler btnNightToggle.Click, AddressOf ToggleNightMode
        AddHandler btnMin.Click, Sub() WindowState = FormWindowState.Minimized
        AddHandler btnMax.Click, AddressOf BtnMax_Click
        AddHandler btnClose.Click, AddressOf BtnClose_Click

        AddHandler btnFile.Click, Sub() menuFileCustom.Show(btnFile, New Point(0, btnFile.Height + 4))
        AddHandler btnElements.Click, Sub() menuElementsCustom.Show(btnElements, New Point(0, btnElements.Height + 4))
        AddHandler btnHelp.Click, Sub() menuHelpCustom.Show(btnHelp, New Point(0, btnHelp.Height + 4))

        AddHandler btnUndo.Click, Sub()
                                      rtbContent.Undo()
                                      UpdateUndoRedoState()
                                  End Sub
        AddHandler btnRedo.Click, Sub()
                                      rtbContent.Redo()
                                      UpdateUndoRedoState()
                                  End Sub
        AddHandler btnFontPicker.Click, AddressOf OpenFontPickerPopup
        AddHandler btnSizeDropdown.Click, AddressOf OpenSizePickerPopup
        AddHandler txtSizeInput.KeyDown, Sub(s As Object, e As KeyEventArgs)
                                             If e.KeyCode = Keys.Enter Then
                                                 ApplyCustomSizeFromBox(s, EventArgs.Empty)
                                                 e.Handled = True
                                                 e.SuppressKeyPress = True
                                             End If
                                         End Sub
        AddHandler txtSizeInput.Leave, AddressOf ApplyCustomSizeFromBox

        AddHandler btnBold.Click, Sub() ToggleStyle(FontStyle.Bold)
        AddHandler btnItalic.Click, Sub() ToggleStyle(FontStyle.Italic)
        AddHandler btnUnderline.Click, Sub() ToggleStyle(FontStyle.Underline)
        AddHandler btnColor.Click, AddressOf PickTextColor
        AddHandler btnMarker.Click, AddressOf PickHighlight
        AddHandler btnClear.Click, AddressOf ClearFormatting
        AddHandler btnAlignL.Click, Sub() SetAlignmentAction(HorizontalAlignment.Left)
        AddHandler btnAlignC.Click, Sub() SetAlignmentAction(HorizontalAlignment.Center)
        AddHandler btnAlignR.Click, Sub() SetAlignmentAction(HorizontalAlignment.Right)
        AddHandler btnBullet.Click, Sub() ToggleBulletAction()
        AddHandler btnFindToggle.Click, Sub() ToggleFindReplaceBar()
        AddHandler btnZoomOut.Click, Sub() AdjustZoomAction(-10)
        AddHandler btnZoomIn.Click, Sub() AdjustZoomAction(10)

        AddHandler txtZoomInput.KeyDown, Sub(s As Object, e As KeyEventArgs)
                                             If e.KeyCode = Keys.Enter Then
                                                 ApplyCustomZoomFromBox(s, EventArgs.Empty)
                                                 e.Handled = True
                                                 e.SuppressKeyPress = True
                                             End If
                                         End Sub
        AddHandler txtZoomInput.Leave, AddressOf ApplyCustomZoomFromBox
        AddHandler rtbContent.MouseWheel, AddressOf RtbContent_MouseWheel
        AddHandler rtbContent.TextChanged, AddressOf RtbContent_TextChanged
        AddHandler rtbContent.SelectionChanged, AddressOf SyncSelectionUi
        AddHandler rtbContent.DragEnter, AddressOf RtbContent_DragEnter
        AddHandler rtbContent.DragDrop, AddressOf RtbContent_DragDrop

        AddHandler btnFindNext.Click, Sub() FindNextAction()
        AddHandler btnReplaceOne.Click, Sub() ReplaceCurrentAction()
        AddHandler btnReplaceAll.Click, Sub() ReplaceAllAction()
        AddHandler btnFindClose.Click, Sub() SetFindBarOpen(False)

        LayoutEdgeToEdge()
    End Sub

    Private Enum CaptionKind
        Minimize
        Maximize
        Close
        Chevron
        Minus
    End Enum

    Private Function MakeCaptionEdgeButton(kind As CaptionKind, width As Integer, height As Integer) As Button
        Dim btn As New Button With {.Size = New Size(width, height), .FlatStyle = FlatStyle.Flat, .Cursor = Cursors.Hand, .TabStop = False, .BackColor = Color.Transparent, .Text = ""}
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = Color.Transparent
        btn.FlatAppearance.MouseDownBackColor = Color.Transparent
        _hoverAlpha(btn) = 0.0F
        AddHandler btn.Paint, Sub(s As Object, pe As PaintEventArgs)
                                  Dim b As Button = DirectCast(s, Button)
                                  Dim p = ActivePalette
                                  Dim g As Graphics = pe.Graphics
                                  g.SmoothingMode = SmoothingMode.AntiAlias
                                  Dim alphaFactor As Single = If(_hoverAlpha.ContainsKey(b), _hoverAlpha(b), 0.0F)
                                  Dim isClose As Boolean = (kind = CaptionKind.Close)
                                  If alphaFactor > 0.02F Then
                                      Dim baseColor As Color = If(isClose, p.CloseHover, p.HoverFill)
                                      Dim a As Integer = Math.Max(0, Math.Min(255, CInt(Math.Round(alphaFactor * If(isClose, 235.0F, 28.0F)))))
                                      Using fill As New SolidBrush(Color.FromArgb(a, baseColor))
                                          If kind = CaptionKind.Minus Then
                                              Using path As GraphicsPath = CreateRoundRectPath(New Rectangle(1, 1, b.Width - 2, b.Height - 2), 7)
                                                  g.FillPath(fill, path)
                                              End Using
                                          Else
                                              g.FillRectangle(fill, b.ClientRectangle)
                                          End If
                                      End Using
                                  End If
                                  Dim strokeColor As Color = If(isClose AndAlso alphaFactor > 0.55F, Color.White, p.Text)
                                  Using pen As New Pen(strokeColor, 1.35F)
                                      Dim cx As Integer = b.Width \ 2
                                      Dim cy As Integer = b.Height \ 2
                                      Select Case kind
                                          Case CaptionKind.Minimize : g.DrawLine(pen, cx - 5, cy, cx + 5, cy)
                                          Case CaptionKind.Minus : g.DrawLine(pen, cx - 5, cy, cx + 5, cy)
                                          Case CaptionKind.Maximize : g.DrawRectangle(pen, cx - 5, cy - 5, 10, 10)
                                          Case CaptionKind.Close
                                              g.DrawLine(pen, cx - 5, cy - 5, cx + 5, cy + 5)
                                              g.DrawLine(pen, cx + 5, cy - 5, cx - 5, cy + 5)
                                          Case CaptionKind.Chevron : g.DrawLines(pen, New Point() {New Point(cx - 4, cy - 2), New Point(cx, cy + 2), New Point(cx + 4, cy - 2)})
                                      End Select
                                  End Using
                              End Sub
        Return btn
    End Function

    Private Function MakeFontDropdownButton(fontName As String, width As Integer, height As Integer) As Button
        Dim btn As New Button With {.Text = fontName, .Size = New Size(width, height), .FlatStyle = FlatStyle.Flat, .Font = ResolveUiFont(9.2F), .Cursor = Cursors.Hand, .TabStop = False, .TextAlign = ContentAlignment.MiddleLeft}
        btn.FlatAppearance.BorderSize = 1
        btn.FlatAppearance.MouseOverBackColor = Color.Transparent
        btn.FlatAppearance.MouseDownBackColor = Color.Transparent
        AddHandler btn.Paint, Sub(s As Object, pe As PaintEventArgs)
                                  Dim b As Button = DirectCast(s, Button)
                                  Dim p = ActivePalette
                                  Dim g As Graphics = pe.Graphics
                                  g.SmoothingMode = SmoothingMode.AntiAlias
                                  Using bg As New SolidBrush(p.EditorBg) : g.FillRectangle(bg, b.ClientRectangle) : End Using
                                  Using borderPen As New Pen(p.Hairline, 1.0F) : g.DrawRectangle(borderPen, 0, 0, b.Width - 1, b.Height - 1) : End Using
                                  TextRenderer.DrawText(g, b.Text, b.Font, New Rectangle(8, 0, b.Width - 26, b.Height), p.Text, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
                                  Dim cx As Integer = b.Width - 14
                                  Dim cy As Integer = b.Height \ 2
                                  Using pen As New Pen(p.Muted, 1.4F)
                                      g.DrawLines(pen, New Point() {New Point(cx - 4, cy - 2), New Point(cx, cy + 2), New Point(cx + 4, cy - 2)})
                                  End Using
                              End Sub
        Return btn
    End Function

    Private Function MakeGhostHoverButton(text As String, width As Integer, height As Integer, Optional font As Font = Nothing, Optional toggleable As Boolean = False, Optional isClose As Boolean = False) As Button
        Dim btn As New Button With {.Text = text, .Size = New Size(width, height), .FlatStyle = FlatStyle.Flat, .Font = If(font, ResolveUiFont(9.0F)), .Cursor = Cursors.Hand, .TabStop = False, .BackColor = Color.Transparent, .TextAlign = ContentAlignment.MiddleCenter, .Tag = toggleable}
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = Color.Transparent
        btn.FlatAppearance.MouseDownBackColor = Color.Transparent
        _hoverAlpha(btn) = 0.0F
        AddHandler btn.Paint, Sub(s As Object, pe As PaintEventArgs)
                                  Dim b As Button = DirectCast(s, Button)
                                  Dim p = ActivePalette
                                  Dim g As Graphics = pe.Graphics
                                  g.SmoothingMode = SmoothingMode.AntiAlias
                                  Dim alphaFactor As Single = If(b.Enabled AndAlso _hoverAlpha.ContainsKey(b), _hoverAlpha(b), 0.0F)
                                  Dim isActiveToggle As Boolean = b.Enabled AndAlso (TypeOf b.Tag Is Boolean AndAlso CBool(b.Tag)) AndAlso
                                                                  ((b Is btnBold AndAlso rtbContent IsNot Nothing AndAlso rtbContent.SelectionFont IsNot Nothing AndAlso rtbContent.SelectionFont.Bold) OrElse
                                                                   (b Is btnItalic AndAlso rtbContent IsNot Nothing AndAlso rtbContent.SelectionFont IsNot Nothing AndAlso rtbContent.SelectionFont.Italic) OrElse
                                                                   (b Is btnUnderline AndAlso rtbContent IsNot Nothing AndAlso rtbContent.SelectionFont IsNot Nothing AndAlso rtbContent.SelectionFont.Underline))
                                  Dim pillRect As New Rectangle(1, 1, b.Width - 2, b.Height - 2)
                                  If isActiveToggle Then
                                      Using path As GraphicsPath = CreateRoundRectPath(pillRect, 7)
                                          Using fill As New SolidBrush(p.ActivePill) : g.FillPath(fill, path) : End Using
                                      End Using
                                  End If
                                  If alphaFactor > 0.02F Then
                                      Dim baseColor As Color = If(isClose, p.CloseHover, p.HoverFill)
                                      Dim a As Integer = Math.Max(0, Math.Min(255, CInt(Math.Round(alphaFactor * If(isClose, 235.0F, 32.0F)))))
                                      Using path As GraphicsPath = CreateRoundRectPath(pillRect, 7)
                                          Using fill As New SolidBrush(Color.FromArgb(a, baseColor)) : g.FillPath(fill, path) : End Using
                                      End Using
                                  End If
                                  Dim fg As Color
                                  If Not b.Enabled Then
                                      fg = p.Muted
                                  ElseIf isClose AndAlso alphaFactor > 0.55F Then
                                      fg = Color.White
                                  Else
                                      fg = p.Text
                                  End If
                                  TextRenderer.DrawText(g, b.Text, b.Font, b.ClientRectangle, fg, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                              End Sub
        Return btn
    End Function

    Private Sub BuildCustomMenus()
        menuFileCustom = New ContextMenuStrip() With {.ShowImageMargin = False, .AutoSize = True, .Padding = New Padding(4, 6, 4, 6), .Renderer = New StudioMenuRenderer(Me)}
        AddMenuItem(menuFileCustom, "New", "Ctrl+N", Sub() NewDocumentAction())
        AddMenuItem(menuFileCustom, "Open (.wpd / .rtf / .txt)", "Ctrl+O", AddressOf OpenFileAction)
        AddMenuItem(menuFileCustom, "Save", "Ctrl+S", AddressOf SaveFileAction)
        AddMenuItem(menuFileCustom, "Save As...", "", AddressOf SaveAsFileAction)
        AddMenuItem(menuFileCustom, "Export HTML", "", AddressOf ExportHtmlAction)
        menuFileCustom.Items.Add(New ToolStripSeparator())
        AddMenuItem(menuFileCustom, "Exit", "", AddressOf BtnClose_Click)

        menuElementsCustom = New ContextMenuStrip() With {.ShowImageMargin = False, .AutoSize = True, .Padding = New Padding(4, 6, 4, 6), .Renderer = New StudioMenuRenderer(Me)}
        AddMenuItem(menuElementsCustom, "Images — Insert...", "", AddressOf InsertImageFromFile)
        AddMenuItem(menuElementsCustom, "Images — Resize / Rotate...", "", AddressOf EditSelectedImageAction)

        menuHelpCustom = New ContextMenuStrip() With {.ShowImageMargin = False, .AutoSize = True, .Padding = New Padding(4, 6, 4, 6), .Renderer = New StudioMenuRenderer(Me)}
        AddMenuItem(menuHelpCustom, "Keybinds", "", AddressOf ShowKeybindsWindow)
        AddMenuItem(menuHelpCustom, "About WinNoteNT", "", AddressOf ShowAboutWindow)

        menuEditorContext = New ContextMenuStrip() With {.ShowImageMargin = False, .AutoSize = True, .Padding = New Padding(4, 6, 4, 6), .Renderer = New StudioMenuRenderer(Me)}
        AddMenuItem(menuEditorContext, "Paste", "Ctrl+V", AddressOf PasteAction)
        AddMenuItem(menuEditorContext, "Edit / Resize / Rotate Image...", "", AddressOf EditSelectedImageAction)
        rtbContent.ContextMenuStrip = menuEditorContext
    End Sub

    Private Shared Sub AddMenuItem(menu As ContextMenuStrip, label As String, shortcutText As String, handler As EventHandler)
        menu.Items.Add(New ToolStripMenuItem(label, Nothing, handler) With {
            .Font = ResolveUiFont(9.5F),
            .AutoSize = False,
            .Size = New Size(330, 34),
            .Tag = shortcutText
        })
    End Sub

    Private Sub LayoutEdgeToEdge()
        If titleBar Is Nothing OrElse rtbContent Is Nothing Then Return
        Dim w As Integer = ClientSize.Width

        titleBar.SetBounds(0, 0, w, 44)
        picAppIcon.Location = New Point(12, 9)
        btnFile.Location = New Point(46, 7)
        btnElements.Location = New Point(108, 7)
        btnHelp.Location = New Point(194, 7)

        btnClose.SetBounds(w - 52, 0, 52, 44)
        btnMax.SetBounds(w - 98, 0, 46, 44)
        btnMin.SetBounds(w - 144, 0, 46, 44)
        btnNightToggle.SetBounds(w - 190, 0, 46, 44)

        Dim titleLeft As Integer = 238
        Dim titleRight As Integer = w - 198
        If titleRight > titleLeft + 60 Then
            lblTitleDoc.Visible = True
            lblTitleDoc.SetBounds(titleLeft, 10, titleRight - titleLeft, 24)
        Else
            lblTitleDoc.Visible = False
        End If

        hairlineTop.SetBounds(0, titleBar.Bottom, w, 1)
        formatBar.SetBounds(0, hairlineTop.Bottom, w, 46)

        Dim x As Integer = 10
        Dim place = Sub(c As Control, gap As Integer)
                        c.Location = New Point(x, (formatBar.Height - c.Height) \ 2)
                        x += c.Width + gap
                    End Sub
        place(btnUndo, 4)
        place(btnRedo, 12)
        place(btnFontPicker, 6)
        place(pnlSizeHost, 12)
        place(btnBold, 4)
        place(btnItalic, 4)
        place(btnUnderline, 12)
        place(btnColor, 6)
        place(btnMarker, 6)
        place(btnClear, 12)
        place(btnAlignL, 4)
        place(btnAlignC, 4)
        place(btnAlignR, 4)
        place(btnBullet, 6)
        place(btnFindToggle, 14)

        Dim rightX As Integer = w - 10
        btnZoomIn.Location = New Point(rightX - btnZoomIn.Width, 8)
        rightX -= btnZoomIn.Width + 4
        txtZoomInput.Location = New Point(rightX - txtZoomInput.Width, 14)
        rightX -= txtZoomInput.Width + 4
        btnZoomOut.Location = New Point(rightX - btnZoomOut.Width, 8)

        hairlineToolbar.SetBounds(0, formatBar.Bottom, w, 1)

        Dim nextTop As Integer = hairlineToolbar.Bottom
        Dim fh As Integer = CInt(Math.Round(_findAnimHeight))
        If fh > 0 Then
            findStrip.SetBounds(0, nextTop, w, fh)
            pnlFindHost.Location = New Point(12, 6)
            pnlReplaceHost.Location = New Point(210, 6)
            btnFindNext.Location = New Point(410, 6)
            btnReplaceOne.Location = New Point(474, 6)
            btnReplaceAll.Location = New Point(554, 6)
            lblFindInfo.Location = New Point(614, 12)
            btnFindClose.Location = New Point(w - 42, 6)
            hairlineFind.SetBounds(0, findStrip.Bottom, w, 1)
            nextTop = hairlineFind.Bottom
        End If

        footerBar.SetBounds(0, ClientSize.Height - 32, w, 32)
        hairlineFooter.SetBounds(0, footerBar.Top - 1, w, 1)
        lblFooterLeft.Location = New Point(12, 8)
        lblBrand.Location = New Point(Math.Max(12, w - lblBrand.PreferredWidth - 12), 8)

        rtbContent.SetBounds(0, nextTop, w, Math.Max(80, hairlineFooter.Top - nextTop))
    End Sub

    Private Sub ToggleNightMode(sender As Object, e As EventArgs)
        _nightMode = Not _nightMode
        btnNightToggle.Text = If(_nightMode, FluentIcons("Sun"), FluentIcons("Moon"))
        SaveSettings()
        ApplyTheme()
        RemapDefaultTextColorsOnThemeSwitch()
    End Sub

    Private Sub ApplyTheme()
        Dim p = ActivePalette
        Me.BackColor = p.WindowBg
        titleBar.BackColor = p.TitleBg
        formatBar.BackColor = p.ToolbarBg
        findStrip.BackColor = p.ToolbarBg
        footerBar.BackColor = p.FooterBg
        pnlSizeHost.BackColor = p.EditorBg
        pnlSizeHost.Invalidate()
        pnlFindHost.BackColor = p.EditorBg
        pnlFindHost.Invalidate()
        pnlReplaceHost.BackColor = p.EditorBg
        pnlReplaceHost.Invalidate()

        For Each h As Panel In New Panel() {hairlineTop, hairlineToolbar, hairlineFind, hairlineFooter}
            h.BackColor = p.Hairline
        Next
        For Each b As Button In New Button() {btnFile, btnElements, btnHelp, btnNightToggle, btnMin, btnMax, btnClose, btnUndo, btnRedo, btnBold, btnItalic, btnUnderline, btnColor, btnMarker, btnClear, btnAlignL, btnAlignC, btnAlignR, btnBullet, btnFindToggle, btnZoomOut, btnZoomIn, btnFindNext, btnReplaceOne, btnReplaceAll, btnFindClose, btnSizeDropdown}
            b.ForeColor = p.Text
            b.Invalidate()
        Next
        btnFontPicker.FlatAppearance.BorderColor = p.Hairline
        btnFontPicker.Invalidate()

        For Each box As Control In New Control() {txtSizeInput, txtFindBox, txtReplaceBox}
            box.BackColor = p.EditorBg
            box.ForeColor = p.Text
        Next
        txtZoomInput.BackColor = p.ToolbarBg
        txtZoomInput.ForeColor = p.Muted
        rtbContent.BackColor = p.EditorBg
        lblTitleDoc.ForeColor = p.Muted
        lblFooterLeft.ForeColor = p.Muted
        lblBrand.ForeColor = p.Muted
        lblFindInfo.ForeColor = p.Muted

        menuFileCustom?.Refresh()
        menuElementsCustom?.Refresh()
        menuHelpCustom?.Refresh()
        menuEditorContext?.Refresh()
    End Sub

    Private Sub UpdateUndoRedoState()
        If btnUndo IsNot Nothing Then
            btnUndo.Enabled = (rtbContent IsNot Nothing AndAlso rtbContent.CanUndo)
            btnUndo.Invalidate()
        End If
        If btnRedo IsNot Nothing Then
            btnRedo.Enabled = (rtbContent IsNot Nothing AndAlso rtbContent.CanRedo)
            btnRedo.Invalidate()
        End If
    End Sub

    Private Sub RemapDefaultTextColorsOnThemeSwitch()
        If rtbContent Is Nothing OrElse rtbContent.TextLength = 0 Then Return
        Dim oldDefault As Color = If(_nightMode, ThemePalette.Light.Text, ThemePalette.Night.Text)
        Dim newDefault As Color = ActivePalette.Text

        Dim savedStart As Integer = rtbContent.SelectionStart
        Dim savedLen As Integer = rtbContent.SelectionLength
        Dim savedDirty As Boolean = isDirty

        isLoadingText = True
        Try
            Dim len As Integer = rtbContent.TextLength
            Dim i As Integer = 0
            While i < len
                rtbContent.Select(i, 1)
                Dim c As Color = rtbContent.SelectionColor
                Dim isTrackedCustom As Boolean = _customColorRanges.Keys.Any(Function(r) i >= r.Item1 AndAlso i < r.Item1 + r.Item2)
                If Not isTrackedCustom AndAlso (c.ToArgb() = oldDefault.ToArgb() OrElse c.ToArgb() = Color.Black.ToArgb() OrElse c.ToArgb() = Color.White.ToArgb()) Then
                    rtbContent.SelectionColor = newDefault
                End If
                i += 1
            End While
        Finally
            rtbContent.Select(savedStart, savedLen)
            isDirty = savedDirty
            isLoadingText = False
        End Try
    End Sub

    Private Sub RefreshEditorFontMetricsUnderWine(targetFontName As String)
        If Not _isWine OrElse rtbContent Is Nothing Then Return
        Dim savedStart As Integer = rtbContent.SelectionStart
        Dim savedLen As Integer = rtbContent.SelectionLength
        Dim savedDirty As Boolean = isDirty
        isLoadingText = True
        Try
            rtbContent.ZoomFactor = 1.0F
            _zoomPercent = 100
            If txtZoomInput IsNot Nothing Then txtZoomInput.Text = "100%"
            rtbContent.Font = New Font(targetFontName, 12.0F, FontStyle.Regular)
            If rtbContent.TextLength > 0 Then
                rtbContent.SelectAll()
                rtbContent.SelectionFont = New Font(targetFontName, 12.0F, FontStyle.Regular)
                rtbContent.Select(savedStart, savedLen)
            End If
            rtbContent.Refresh()
        Finally
            isDirty = savedDirty
            isLoadingText = False
        End Try
    End Sub

    ' ---------------- Image Support, Drag/Drop & .wpd Persistence ----------------
    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        If e.Control AndAlso e.KeyCode = Keys.V Then
            e.SuppressKeyPress = True
            PasteAction(Me, EventArgs.Empty)
            Return
        ElseIf e.Control AndAlso e.KeyCode = Keys.N Then
            e.SuppressKeyPress = True
            NewDocumentAction()
            Return
        ElseIf e.Control AndAlso e.KeyCode = Keys.O Then
            e.SuppressKeyPress = True
            OpenFileAction(Me, EventArgs.Empty)
            Return
        ElseIf e.Control AndAlso e.KeyCode = Keys.S Then
            e.SuppressKeyPress = True
            SaveFileAction(Me, EventArgs.Empty)
            Return
        ElseIf e.Control AndAlso e.KeyCode = Keys.F Then
            e.SuppressKeyPress = True
            ToggleFindReplaceBar()
            Return
        ElseIf e.Control AndAlso e.KeyCode = Keys.D0 Then
            e.SuppressKeyPress = True
            _zoomPercent = 100
            rtbContent.ZoomFactor = 1.0F
            txtZoomInput.Text = "100%"
            Return
        End If
        MyBase.OnKeyDown(e)
    End Sub

    Private Sub RtbContent_DragEnter(sender As Object, e As DragEventArgs)
        If e.Data IsNot Nothing AndAlso (e.Data.GetDataPresent(DataFormats.FileDrop) OrElse e.Data.GetDataPresent(DataFormats.Bitmap)) Then
            e.Effect = DragDropEffects.Copy
        End If
    End Sub

    Private Sub RtbContent_DragDrop(sender As Object, e As DragEventArgs)
        If e.Data Is Nothing Then Return
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
            If files IsNot Nothing AndAlso files.Length > 0 Then
                Dim ext = Path.GetExtension(files(0)).ToLowerInvariant()
                If ext = ".png" OrElse ext = ".jpg" OrElse ext = ".jpeg" OrElse ext = ".bmp" OrElse ext = ".gif" Then
                    If Not ConfirmWpdImageGate() Then Return
                    Using loaded As Image = Image.FromFile(files(0))
                        InsertImageToken(New Bitmap(loaded))
                    End Using
                End If
            End If
        End If
    End Sub

    Private Function ConfirmWpdImageGate() As Boolean
        Dim confirm As DialogResult = MessageBox.Show(
            "Pasting a image will save your text file into a .wpd file which cannot be saved into a .txt since .txt file wont support images. Are you sure?",
            "WinNoteNT — .wpd Format Required",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)
        Return (confirm = DialogResult.Yes)
    End Function

    Private Sub PasteAction(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        If Clipboard.ContainsImage() Then
            Using img As Image = Clipboard.GetImage()
                If img Is Nothing Then Return
                If Not ConfirmWpdImageGate() Then Return
                InsertImageToken(New Bitmap(img))
            End Using
            Return
        End If
        rtbContent.Paste()
        UpdateUndoRedoState()
    End Sub

    Private Sub InsertImageFromFile(sender As Object, e As EventArgs)
        Using dlg As New OpenFileDialog()
            dlg.Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            If Not ConfirmWpdImageGate() Then Return
            Using loaded As Image = Image.FromFile(dlg.FileName)
                InsertImageToken(New Bitmap(loaded))
            End Using
        End Using
    End Sub

    Private Sub InsertImageToken(bmp As Bitmap)
        Dim id As String = Guid.NewGuid().ToString("N").Substring(0, 8)
        _imageStore(id) = bmp
        _hasEmbeddedImages = True
        _isRichDocument = True
        If Not String.IsNullOrEmpty(currentFile) AndAlso currentFile.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) Then
            currentFile = Path.ChangeExtension(currentFile, ".wpd")
        End If
        rtbContent.SelectedText = $"[WPD_IMG:{id}]"
        isDirty = True
        UpdateTitle()
        UpdateStatusBar()
        UpdateUndoRedoState()
    End Sub

    Private Sub EditSelectedImageAction(sender As Object, e As EventArgs)
        If _imageStore.Count = 0 Then
            MessageBox.Show("No embedded images in this document yet.", "WinNoteNT", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim targetId As String = TryFindImageIdNearCaret()
        If String.IsNullOrEmpty(targetId) Then targetId = _imageStore.Keys.First()

        Using dlg As New ImageTransformDialog(_imageStore(targetId), ActivePalette)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                _imageStore(targetId).Dispose()
                _imageStore(targetId) = New Bitmap(dlg.ResultImage)
                isDirty = True
                UpdateTitle()
                UpdateStatusBar()
            End If
        End Using
    End Sub

    Private Function TryFindImageIdNearCaret() As String
        Dim text As String = rtbContent.Text
        Dim startIdx As Integer = Math.Max(0, rtbContent.SelectionStart - 24)
        Dim windowText As String = text.Substring(startIdx, Math.Min(64, text.Length - startIdx))
        Dim markerStart As Integer = windowText.IndexOf("[WPD_IMG:", StringComparison.Ordinal)
        If markerStart < 0 Then Return ""
        Dim idStart As Integer = markerStart + 9
        Dim markerEnd As Integer = windowText.IndexOf("]"c, idStart)
        If markerEnd <= idStart Then Return ""
        Dim candidate As String = windowText.Substring(idStart, markerEnd - idStart)
        Return If(_imageStore.ContainsKey(candidate), candidate, "")
    End Function

    Private Sub OpenFileAction(sender As Object, e As EventArgs)
        Using dlg As New OpenFileDialog()
            dlg.Filter = "WinNoteNT Documents (*.wpd)|*.wpd|Supported Files (*.wpd;*.txt;*.rtf;*.log)|*.wpd;*.txt;*.rtf;*.log|Rich Text (*.rtf)|*.rtf|Text Files (*.txt)|*.txt"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return

            isLoadingText = True
            Try
                ClearImageStore()
                _customColorRanges.Clear()
                If dlg.FileName.EndsWith(".wpd", StringComparison.OrdinalIgnoreCase) Then
                    Dim json As String = File.ReadAllText(dlg.FileName, Encoding.UTF8)
                    Dim doc = JsonSerializer.Deserialize(Of WpdDocument)(json)
                    If doc IsNot Nothing Then
                        For Each entry In doc.Images
                            Dim bytes = Convert.FromBase64String(entry.Base64Png)
                            Using ms As New MemoryStream(bytes)
                                _imageStore(entry.Id) = New Bitmap(ms)
                            End Using
                        Next
                        _hasEmbeddedImages = (_imageStore.Count > 0)
                        _isRichDocument = True
                        Dim loadedFont As String = If(String.IsNullOrWhiteSpace(doc.FontName), _currentFontName, doc.FontName)
                        If _isWine AndAlso Not _installedFonts.Any(Function(f) String.Equals(f, loadedFont, StringComparison.OrdinalIgnoreCase)) Then
                            loadedFont = ResolveSafeEditorFont(_installedFonts)
                        End If
                        _currentFontName = loadedFont
                        btnFontPicker.Text = _currentFontName
                        _zoomPercent = If(_isWine, 100, Math.Max(50, Math.Min(250, If(doc.ZoomPercent = 0, 100, doc.ZoomPercent))))
                        rtbContent.ZoomFactor = _zoomPercent / 100.0F
                        txtZoomInput.Text = $"{_zoomPercent}%"
                        If Not String.IsNullOrEmpty(doc.Rtf) Then
                            rtbContent.Rtf = doc.Rtf
                        End If
                        RefreshEditorFontMetricsUnderWine(_currentFontName)
                    End If
                ElseIf dlg.FileName.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase) Then
                    rtbContent.LoadFile(dlg.FileName, RichTextBoxStreamType.RichText)
                    _isRichDocument = True
                    RefreshEditorFontMetricsUnderWine(_currentFontName)
                Else
                    rtbContent.Text = File.ReadAllText(dlg.FileName)
                    rtbContent.SelectAll()
                    rtbContent.SelectionColor = ActivePalette.Text
                    rtbContent.Select(0, 0)
                    _isRichDocument = False
                    RefreshEditorFontMetricsUnderWine(_currentFontName)
                End If
                currentFile = dlg.FileName
                isDirty = False
                UpdateTitle()
                UpdateStatusBar()
                UpdateUndoRedoState()
            Finally
                isLoadingText = False
            End Try
        End Using
    End Sub

    Private Sub SaveFileAction(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(currentFile) Then
            SaveAsFileAction(sender, e)
            Return
        End If
        If _hasEmbeddedImages AndAlso currentFile.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) Then
            SaveAsFileAction(sender, e)
            Return
        End If
        SaveToPath(currentFile)
    End Sub

    Private Sub SaveAsFileAction(sender As Object, e As EventArgs)
        Using dlg As New SaveFileDialog()
            If _hasEmbeddedImages Then
                dlg.Filter = "WinNoteNT Document (*.wpd)|*.wpd"
                dlg.DefaultExt = "wpd"
            Else
                dlg.Filter = "WinNoteNT Document (*.wpd)|*.wpd|Text Files (*.txt)|*.txt|Rich Text (*.rtf)|*.rtf"
                dlg.DefaultExt = "txt"
            End If
            dlg.AddExtension = True
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return

            Dim targetPath As String = dlg.FileName
            If _hasEmbeddedImages AndAlso targetPath.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) Then
                ConfirmWpdImageGate()
                targetPath = Path.ChangeExtension(targetPath, ".wpd")
            End If
            SaveToPath(targetPath)
        End Using
    End Sub

    Private Sub SaveToPath(pathToSave As String)
        If pathToSave.EndsWith(".wpd", StringComparison.OrdinalIgnoreCase) Then
            Dim doc As New WpdDocument() With {
                .FontName = _currentFontName,
                .ZoomPercent = _zoomPercent,
                .Rtf = rtbContent.Rtf
            }
            For Each kvp In _imageStore
                Using ms As New MemoryStream()
                    kvp.Value.Save(ms, ImageFormat.Png)
                    doc.Images.Add(New WpdImageEntry() With {
                        .Id = kvp.Key,
                        .Base64Png = Convert.ToBase64String(ms.ToArray()),
                        .Width = kvp.Value.Width,
                        .Height = kvp.Value.Height
                    })
                End Using
            Next
            File.WriteAllText(pathToSave, JsonSerializer.Serialize(doc), New UTF8Encoding(False))
        ElseIf pathToSave.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase) Then
            rtbContent.SaveFile(pathToSave, RichTextBoxStreamType.RichText)
        Else
            File.WriteAllText(pathToSave, rtbContent.Text, New UTF8Encoding(False))
        End If
        currentFile = pathToSave
        isDirty = False
        UpdateTitle()
        UpdateStatusBar()
    End Sub

    Private Sub ClearImageStore()
        For Each bmp In _imageStore.Values
            bmp.Dispose()
        Next
        _imageStore.Clear()
        _hasEmbeddedImages = False
    End Sub

    ' ---------------- Window & Dialog Actions ----------------
    Private Sub BtnMax_Click(sender As Object, e As EventArgs)
        If Not isMaximized Then
            restoreBounds = Me.Bounds
            Me.Bounds = Screen.FromHandle(Me.Handle).WorkingArea
            isMaximized = True
        Else
            Me.Bounds = restoreBounds
            isMaximized = False
        End If
        btnMax.Invalidate()
        ApplyRoundedWindowCorners()
        LayoutEdgeToEdge()
    End Sub

    Private Sub BtnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub ShowKeybindsWindow(sender As Object, e As EventArgs)
        Dim p = ActivePalette
        Using dlg As New Form()
            dlg.FormBorderStyle = FormBorderStyle.None
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.ClientSize = New Size(400, 340)
            dlg.MaximizeBox = False
            dlg.MinimizeBox = False
            dlg.BackColor = p.WindowBg
            If Me.Icon IsNot Nothing Then dlg.Icon = Me.Icon

            Dim pref As Integer = DWMWCP_ROUND
            DwmSetWindowAttribute(dlg.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, pref, Marshal.SizeOf(pref))

            Dim frameBar As New Panel() With {.Dock = DockStyle.Top, .Height = 36, .BackColor = p.DialogHeader}
            Dim lblFrameTitle As New Label() With {.Text = "Keybinds", .Location = New Point(14, 9), .AutoSize = True, .Font = ResolveUiFont(9.0F), .ForeColor = p.Text}
            Dim btnDlgClose As Button = MakeCaptionEdgeButton(CaptionKind.Close, 42, 36)
            btnDlgClose.Location = New Point(dlg.ClientSize.Width - 42, 0)
            AddHandler btnDlgClose.Click, Sub() dlg.Close()
            frameBar.Controls.AddRange(New Control() {lblFrameTitle, btnDlgClose})

            Dim binds As String(,) = {
                {"New Document", "Ctrl + N"},
                {"Open File", "Ctrl + O"},
                {"Save File", "Ctrl + S"},
                {"Paste / Image Gate", "Ctrl + V"},
                {"Find & Replace", "Ctrl + F"},
                {"Zoom In / Out", "Ctrl + Scroll Wheel"},
                {"Reset Zoom", "Ctrl + 0"}
            }
            Dim y As Integer = 52
            For i As Integer = 0 To binds.GetLength(0) - 1
                dlg.Controls.Add(New Label() With {.Text = binds(i, 0), .Location = New Point(22, y), .Size = New Size(200, 24), .Font = ResolveUiFont(9.5F), .ForeColor = p.Text})
                dlg.Controls.Add(New Label() With {.Text = binds(i, 1), .Location = New Point(230, y), .Size = New Size(148, 24), .TextAlign = ContentAlignment.MiddleRight, .Font = ResolveUiFont(9.0F, FontStyle.Bold), .ForeColor = p.Muted})
                y += 30
            Next

            Dim btnOk As New Button() With {.Text = "OK", .Size = New Size(104, 32), .Location = New Point((dlg.ClientSize.Width - 104) \ 2, 290), .FlatStyle = FlatStyle.Flat, .BackColor = p.Accent, .ForeColor = Color.White, .Font = ResolveUiFont(9.5F, FontStyle.Bold)}
            btnOk.FlatAppearance.BorderSize = 0
            AddHandler btnOk.Click, Sub() dlg.Close()
            dlg.Controls.AddRange(New Control() {frameBar, btnOk})
            dlg.AcceptButton = btnOk
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub ShowAboutWindow(sender As Object, e As EventArgs)
        Dim p = ActivePalette
        Using aboutDlg As New Form()
            aboutDlg.FormBorderStyle = FormBorderStyle.None
            aboutDlg.StartPosition = FormStartPosition.CenterParent
            aboutDlg.ClientSize = New Size(420, 310)
            aboutDlg.MaximizeBox = False
            aboutDlg.MinimizeBox = False
            aboutDlg.BackColor = p.WindowBg
            If Me.Icon IsNot Nothing Then aboutDlg.Icon = Me.Icon

            Dim pref As Integer = DWMWCP_ROUND
            DwmSetWindowAttribute(aboutDlg.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, pref, Marshal.SizeOf(pref))

            Dim frameBar As New Panel() With {.Dock = DockStyle.Top, .Height = 36, .BackColor = p.DialogHeader}
            Dim lblFrameTitle As New Label() With {.Text = "About WinNoteNT", .Location = New Point(14, 9), .AutoSize = True, .Font = ResolveUiFont(9.0F), .ForeColor = p.Text}
            Dim btnAboutClose As Button = MakeCaptionEdgeButton(CaptionKind.Close, 42, 36)
            btnAboutClose.Location = New Point(aboutDlg.ClientSize.Width - 42, 0)
            AddHandler btnAboutClose.Click, Sub() aboutDlg.Close()
            frameBar.Controls.AddRange(New Control() {lblFrameTitle, btnAboutClose})

            Dim banner As New Panel() With {.Location = New Point(0, 36), .Size = New Size(aboutDlg.ClientSize.Width, 104), .BackColor = p.WindowBg}
            AddHandler banner.Paint, Sub(s As Object, pe As PaintEventArgs)
                                         Dim rect As New Rectangle(0, 0, banner.Width, banner.Height)
                                         Using brush As New LinearGradientBrush(rect, p.WindowBg, p.BannerBottom, LinearGradientMode.Vertical)
                                             pe.Graphics.FillRectangle(brush, rect)
                                         End Using
                                     End Sub

            Dim logoBox As New PictureBox() With {
                .Size = New Size(72, 72),
                .Location = New Point((aboutDlg.ClientSize.Width - 72) \ 2, 16),
                .SizeMode = PictureBoxSizeMode.Zoom,
                .BackColor = Color.Transparent
            }
            If _logoImage IsNot Nothing Then
                logoBox.Image = _logoImage
            ElseIf Me.Icon IsNot Nothing Then
                logoBox.Image = Me.Icon.ToBitmap()
            End If
            banner.Controls.Add(logoBox)

            aboutDlg.Controls.AddRange(New Control() {
                frameBar, banner,
                New Label() With {.Text = "WinNoteNT", .Location = New Point(0, 152), .Size = New Size(aboutDlg.ClientSize.Width, 30), .TextAlign = ContentAlignment.MiddleCenter, .Font = ResolveUiFont(17.0F, FontStyle.Bold), .ForeColor = p.Text},
                New Label() With {.Text = "Version 1.3", .Location = New Point(0, 182), .Size = New Size(aboutDlg.ClientSize.Width, 20), .TextAlign = ContentAlignment.MiddleCenter, .Font = ResolveUiFont(9.5F), .ForeColor = p.Muted},
                New Label() With {.Text = "2026 WinNoteNT Team" & Environment.NewLine & "2026 NothingOrNo Labs", .Location = New Point(0, 206), .Size = New Size(aboutDlg.ClientSize.Width, 38), .TextAlign = ContentAlignment.MiddleCenter, .Font = ResolveUiFont(8.8F), .ForeColor = p.Muted}
            })

            Dim btnOk As New Button() With {.Text = "OK", .Size = New Size(116, 34), .Location = New Point((aboutDlg.ClientSize.Width - 116) \ 2, 256), .FlatStyle = FlatStyle.Flat, .BackColor = p.Accent, .ForeColor = Color.White, .Font = ResolveUiFont(9.5F, FontStyle.Bold)}
            btnOk.FlatAppearance.BorderSize = 0
            AddHandler btnOk.Paint, Sub(s As Object, pe As PaintEventArgs)
                                        Dim b As Button = DirectCast(s, Button)
                                        pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                                        Using path As GraphicsPath = CreateRoundRectPath(New Rectangle(0, 0, b.Width - 1, b.Height - 1), 8)
                                            Using fill As New SolidBrush(p.Accent) : pe.Graphics.FillPath(fill, path) : End Using
                                        End Using
                                        TextRenderer.DrawText(pe.Graphics, b.Text, b.Font, b.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                                    End Sub
            AddHandler btnOk.Click, Sub() aboutDlg.Close()
            aboutDlg.Controls.Add(btnOk)
            aboutDlg.AcceptButton = btnOk
            aboutDlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub RtbContent_TextChanged(sender As Object, e As EventArgs)
        UpdateUndoRedoState()
        If isLoadingText Then Return
        isDirty = True
        UpdateTitle()
        UpdateStatusBar()
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If _animTimer IsNot Nothing Then
            _animTimer.Stop()
            _animTimer.Dispose()
        End If
        If isDirty Then
            Dim res = MessageBox.Show("You have unsaved changes. Save before closing?", "WinNoteNT", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning)
            If res = DialogResult.Cancel Then
                e.Cancel = True
                Return
            ElseIf res = DialogResult.Yes Then
                SaveFileAction(sender, EventArgs.Empty)
                If isDirty Then
                    e.Cancel = True
                    Return
                End If
            End If
        End If
        ClearImageStore()
        If _logoImage IsNot Nothing Then
            _logoImage.Dispose()
            _logoImage = Nothing
        End If
    End Sub

    Private Sub UpdateTitle()
        Dim fileName As String = If(String.IsNullOrEmpty(currentFile), "Untitled", Path.GetFileName(currentFile))
        Dim dirtyMark As String = If(isDirty, "*", "")
        Me.Text = $"WinNoteNT — {fileName}{dirtyMark}"
        If lblTitleDoc IsNot Nothing Then
            lblTitleDoc.Text = $"{fileName}{dirtyMark}"
        End If
    End Sub

    Private Sub UpdateStatusBar()
        Dim lineCount As Integer = If(rtbContent Is Nothing, 1, Math.Max(1, rtbContent.Lines.Length))
        Dim charCount As Integer = If(rtbContent Is Nothing, 0, rtbContent.TextLength)
        Dim wordCount As Integer = If(rtbContent Is Nothing, 0, rtbContent.Text.Split(New Char() {" "c, ControlChars.Cr, ControlChars.Lf, ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries).Length)
        Dim imgSuffix As String = If(_imageStore.Count > 0, $"   •   Images: {_imageStore.Count}", "")
        If lblFooterLeft IsNot Nothing Then lblFooterLeft.Text = $"Lines: {lineCount}   •   Words: {wordCount}   •   Chars: {charCount}{imgSuffix}"
    End Sub

    Private Sub SeedDemoText()
        isLoadingText = True
        rtbContent.Font = New Font(_currentFontName, 12.0F)
        rtbContent.ForeColor = ActivePalette.Text
        rtbContent.Text = "Hello World!!"
        RefreshEditorFontMetricsUnderWine(_currentFontName)
        isDirty = False
        isLoadingText = False
    End Sub

    Private Sub NewDocumentAction()
        If isDirty Then
            Dim res = MessageBox.Show("You have unsaved changes. Save before creating a new file?", "WinNoteNT", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning)
            If res = DialogResult.Cancel Then Return
            If res = DialogResult.Yes Then SaveFileAction(Me, EventArgs.Empty)
        End If
        isLoadingText = True
        ClearImageStore()
        _customColorRanges.Clear()
        rtbContent.Clear()
        rtbContent.Font = New Font(_currentFontName, 12.0F)
        rtbContent.ForeColor = ActivePalette.Text
        currentFile = ""
        _isRichDocument = False
        isDirty = False
        isLoadingText = False
        UpdateTitle()
        UpdateStatusBar()
        UpdateUndoRedoState()
    End Sub

    Private Sub ExportHtmlAction(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        Using dlg As New SaveFileDialog()
            dlg.Filter = "HTML Files (*.html)|*.html"
            dlg.FileName = "winnotent-export.html"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim escaped As String = WebUtility.HtmlEncode(rtbContent.Text).Replace(Environment.NewLine, "<br/>")
            File.WriteAllText(dlg.FileName, $"<!doctype html><meta charset=""utf-8""><pre>{escaped}</pre>")
        End Using
    End Sub

    Private Sub OpenFontPickerPopup(sender As Object, e As EventArgs)
        Dim popup As New FontPreviewPopup(_installedFonts, _currentFontName, ActivePalette)
        popup.Location = btnFontPicker.PointToScreen(New Point(0, btnFontPicker.Height + 4))
        AddHandler popup.FontChosen, Sub(chosen As String)
                                         _currentFontName = chosen
                                         btnFontPicker.Text = _currentFontName
                                         Dim sz As Single = ReadCustomFontSize(12.0F)
                                         Dim style As FontStyle = If(rtbContent.SelectionFont IsNot Nothing, rtbContent.SelectionFont.Style, FontStyle.Regular)
                                         rtbContent.SelectionFont = New Font(_currentFontName, sz, style)
                                         _isRichDocument = True
                                         btnFontPicker.Invalidate()
                                     End Sub
        popup.Show(Me)
    End Sub

    Private Sub OpenSizePickerPopup(sender As Object, e As EventArgs)
        Dim popup As New SizePickerPopup(ReadCustomFontSize(12.0F), ActivePalette)
        popup.Location = pnlSizeHost.PointToScreen(New Point(0, pnlSizeHost.Height + 4))
        AddHandler popup.SizeChosen, Sub(chosen As Single)
                                         txtSizeInput.Text = chosen.ToString("0.#", CultureInfo.InvariantCulture)
                                         ApplyCustomSizeFromBox(Nothing, EventArgs.Empty)
                                     End Sub
        popup.Show(Me)
    End Sub

    Private Sub ApplyCustomSizeFromBox(sender As Object, e As EventArgs)
        If _syncingUi Then Return
        Dim sz As Single = ReadCustomFontSize(If(rtbContent.SelectionFont IsNot Nothing, rtbContent.SelectionFont.Size, 12.0F))
        txtSizeInput.Text = sz.ToString("0.#", CultureInfo.InvariantCulture)
        Dim familyName As String = If(rtbContent.SelectionFont IsNot Nothing, rtbContent.SelectionFont.FontFamily.Name, _currentFontName)
        Dim style As FontStyle = If(rtbContent.SelectionFont IsNot Nothing, rtbContent.SelectionFont.Style, FontStyle.Regular)
        rtbContent.SelectionFont = New Font(familyName, sz, style)
        _isRichDocument = True
    End Sub

    Private Function ReadCustomFontSize(fallback As Single) As Single
        Dim parsed As Single
        If Single.TryParse(If(txtSizeInput.Text, "").Trim().Replace(","c, "."c), NumberStyles.Float, CultureInfo.InvariantCulture, parsed) Then
            Return Math.Max(4.0F, Math.Min(200.0F, parsed))
        End If
        Return fallback
    End Function

    Private Sub ToggleStyle(flag As FontStyle)
        If _syncingUi Then Return
        Dim current = If(rtbContent.SelectionFont, rtbContent.Font)
        Dim nextStyle = If((current.Style And flag) = flag, current.Style And Not flag, current.Style Or flag)
        rtbContent.SelectionFont = New Font(current.FontFamily, current.Size, nextStyle)
        _isRichDocument = True
        SyncSelectionUi(Nothing, EventArgs.Empty)
    End Sub

    Private Sub PickTextColor(sender As Object, e As EventArgs)
        Using dlg As New ColorDialog()
            dlg.Color = rtbContent.SelectionColor
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                rtbContent.SelectionColor = dlg.Color
                If rtbContent.SelectionLength > 0 Then
                    _customColorRanges(Tuple.Create(rtbContent.SelectionStart, rtbContent.SelectionLength)) = dlg.Color
                End If
                _isRichDocument = True
            End If
        End Using
    End Sub

    Private Sub PickHighlight(sender As Object, e As EventArgs)
        Using dlg As New ColorDialog()
            dlg.Color = Color.FromArgb(254, 240, 138)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                rtbContent.SelectionBackColor = dlg.Color
                _isRichDocument = True
            End If
        End Using
    End Sub

    Private Sub ClearFormatting(sender As Object, e As EventArgs)
        Dim res = MessageBox.Show(
            "Are you sure you want to clear this whole document?",
            "WinNoteNT",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)
        If res <> DialogResult.Yes Then Return

        isLoadingText = True
        ClearImageStore()
        _customColorRanges.Clear()
        rtbContent.Clear()
        rtbContent.Font = New Font(_currentFontName, 12.0F, FontStyle.Regular)
        rtbContent.ForeColor = ActivePalette.Text
        rtbContent.BackColor = ActivePalette.EditorBg
        isDirty = True
        isLoadingText = False
        UpdateTitle()
        UpdateStatusBar()
        UpdateUndoRedoState()
    End Sub

    Private Sub SyncSelectionUi(sender As Object, e As EventArgs)
        _syncingUi = True
        Try
            If rtbContent.SelectionFont IsNot Nothing Then
                _currentFontName = rtbContent.SelectionFont.FontFamily.Name
                btnFontPicker.Text = _currentFontName
                If Not txtSizeInput.Focused Then txtSizeInput.Text = rtbContent.SelectionFont.Size.ToString("0.#", CultureInfo.InvariantCulture)
            End If
            btnBold.Invalidate()
            btnItalic.Invalidate()
            btnUnderline.Invalidate()
            btnFontPicker.Invalidate()
            UpdateUndoRedoState()
        Finally
            _syncingUi = False
        End Try
    End Sub

    Private Sub SetAlignmentAction(align As HorizontalAlignment)
        rtbContent.SelectionAlignment = align
        _isRichDocument = True
    End Sub

    Private Sub ToggleBulletAction()
        rtbContent.SelectionBullet = Not rtbContent.SelectionBullet
        _isRichDocument = True
    End Sub

    Private Sub AdjustZoomAction(deltaPercent As Integer)
        _zoomPercent = Math.Max(50, Math.Min(250, _zoomPercent + deltaPercent))
        rtbContent.ZoomFactor = _zoomPercent / 100.0F
        If Not txtZoomInput.Focused Then txtZoomInput.Text = $"{_zoomPercent}%"
    End Sub

    Private Sub ApplyCustomZoomFromBox(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        Dim parsed As Single
        If Single.TryParse(txtZoomInput.Text.Replace("%", "").Trim().Replace(","c, "."c), NumberStyles.Float, CultureInfo.InvariantCulture, parsed) Then
            _zoomPercent = Math.Max(50, Math.Min(250, CInt(Math.Round(parsed))))
            rtbContent.ZoomFactor = _zoomPercent / 100.0F
        End If
        txtZoomInput.Text = $"{_zoomPercent}%"
    End Sub

    Private Sub RtbContent_MouseWheel(sender As Object, e As MouseEventArgs)
        If (Control.ModifierKeys And Keys.Control) = Keys.Control Then
            AdjustZoomAction(If(e.Delta > 0, 10, -10))
        End If
    End Sub

    Private Sub SetFindBarOpen(open As Boolean)
        _findTargetHeight = If(open, 40.0F, 0.0F)
        If open Then
            findStrip.Visible = True
            hairlineFind.Visible = True
            LayoutEdgeToEdge()
            txtFindBox.Focus()
        End If
    End Sub

    Private Sub ToggleFindReplaceBar()
        SetFindBarOpen(_findTargetHeight < 1.0F)
    End Sub

    Private Sub FindNextAction()
        If String.IsNullOrEmpty(txtFindBox.Text) Then Return
        Dim idx As Integer = rtbContent.Find(txtFindBox.Text, _lastFindPos, RichTextBoxFinds.None)
        If idx < 0 Then idx = rtbContent.Find(txtFindBox.Text, 0, RichTextBoxFinds.None)
        If idx >= 0 Then
            rtbContent.Select(idx, txtFindBox.Text.Length)
            rtbContent.ScrollToCaret()
            _lastFindPos = idx + txtFindBox.Text.Length
            lblFindInfo.Text = $"@{idx}"
        Else
            _lastFindPos = 0
            lblFindInfo.Text = "No match"
        End If
    End Sub

    Private Sub ReplaceCurrentAction(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        If rtbContent.SelectedText.Equals(txtFindBox.Text, StringComparison.OrdinalIgnoreCase) Then
            rtbContent.SelectedText = txtReplaceBox.Text
        End If
        FindNextAction()
    End Sub

    Private Sub ReplaceAllAction(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        If String.IsNullOrEmpty(txtFindBox.Text) Then Return
        Dim count As Integer = 0
        Dim idx As Integer = 0
        While True
            idx = rtbContent.Find(txtFindBox.Text, idx, RichTextBoxFinds.None)
            If idx < 0 Then Exit While
            rtbContent.Select(idx, txtFindBox.Text.Length)
            rtbContent.SelectedText = txtReplaceBox.Text
            idx += txtReplaceBox.Text.Length
            count += 1
        End While
        lblFindInfo.Text = $"Replaced {count}"
    End Sub

    Private Sub Title_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            _dragging = True
            _dragStart = e.Location
        End If
    End Sub

    Private Sub Title_MouseMove(sender As Object, e As MouseEventArgs)
        If _dragging AndAlso Not isMaximized Then
            Location = New Point(Left + e.X - _dragStart.X, Top + e.Y - _dragStart.Y)
        End If
    End Sub

    Private Sub Title_MouseUp(sender As Object, e As MouseEventArgs)
        _dragging = False
    End Sub
End Class
