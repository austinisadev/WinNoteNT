' ARCHIVED FOR NOW - WILL NOT BE UPDATED EXCEPT IN EXTREME CASES!!! 

Option Strict On
Option Infer On

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.IO
Imports System.Net.Http
Imports System.Threading.Tasks
Imports System.Xml.Linq

Public NotInheritable Class LucideIconCache
    Private Shared ReadOnly Http As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(10)}
    Private Shared ReadOnly BitmapCache As New Dictionary(Of String, Bitmap)(StringComparer.OrdinalIgnoreCase)

    Public Shared ReadOnly CacheDir As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "WinNoteNT", "icons", "lucide")

    Public Shared Async Function DownloadOnceAsync(iconNames As IEnumerable(Of String)) As Task
        Directory.CreateDirectory(CacheDir)

        For Each rawName In iconNames
            Dim name = rawName.Trim().ToLowerInvariant()
            Dim target = Path.Combine(CacheDir, $"{name}.svg")
            If File.Exists(target) Then Continue For

            Dim url = $"https://unpkg.com/lucide-static@latest/icons/{name}.svg"
            Dim svg = Await Http.GetStringAsync(url)
            File.WriteAllText(target, svg)
        Next
    End Function

    Public Shared Function GetBitmap(name As String, sizePx As Integer, strokeColor As Color) As Bitmap
        Dim key = $"{name}|{sizePx}|{strokeColor.ToArgb()}"
        Dim existing As Bitmap = Nothing
        If BitmapCache.TryGetValue(key, existing) Then Return existing

        Dim svgPath = Path.Combine(CacheDir, $"{name}.svg")
        If Not File.Exists(svgPath) Then Return Nothing

        Dim bmp As New Bitmap(sizePx, sizePx)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.Clear(Color.Transparent)

            Dim scale = sizePx / 24.0F
            g.ScaleTransform(scale, scale)

            Using pen As New Pen(strokeColor, 2.0F) With {
                .StartCap = LineCap.Round,
                .EndCap = LineCap.Round,
                .LineJoin = LineJoin.Round
            }
                DrawSvgPrimitives(g, pen, XDocument.Load(svgPath))
            End Using
        End Using

        BitmapCache(key) = bmp
        Return bmp
    End Function

    Private Shared Sub DrawSvgPrimitives(g As Graphics, pen As Pen, doc As XDocument)
        Dim root = doc.Root
        If root Is Nothing Then Return

        For Each el In root.Elements()
            Select Case el.Name.LocalName
                Case "line"
                    Dim x1 = ParseF(el.Attribute("x1")?.Value)
                    Dim y1 = ParseF(el.Attribute("y1")?.Value)
                    Dim x2 = ParseF(el.Attribute("x2")?.Value)
                    Dim y2 = ParseF(el.Attribute("y2")?.Value)
                    g.DrawLine(pen, x1, y1, x2, y2)

                Case "circle"
                    Dim cx = ParseF(el.Attribute("cx")?.Value)
                    Dim cy = ParseF(el.Attribute("cy")?.Value)
                    Dim r = ParseF(el.Attribute("r")?.Value)
                    g.DrawEllipse(pen, cx - r, cy - r, r * 2.0F, r * 2.0F)

                Case "rect"
                    Dim x = ParseF(el.Attribute("x")?.Value)
                    Dim y = ParseF(el.Attribute("y")?.Value)
                    Dim w = ParseF(el.Attribute("width")?.Value)
                    Dim h = ParseF(el.Attribute("height")?.Value)
                    g.DrawRectangle(pen, x, y, w, h)

                Case "polyline", "polygon"
                    Dim pts = ParsePoints(el.Attribute("points")?.Value)
                    If pts.Length > 1 Then
                        If el.Name.LocalName = "polygon" Then
                            g.DrawPolygon(pen, pts)
                        Else
                            g.DrawLines(pen, pts)
                        End If
                    End If

                Case "path"
                    Dim d = el.Attribute("d")?.Value
                    If Not String.IsNullOrWhiteSpace(d) Then
                        Using gp = ParseSimplePath(d)
                            If gp.PointCount > 1 Then g.DrawPath(pen, gp)
                        End Using
                    End If
            End Select
        Next
    End Sub

    Private Shared Function ParsePoints(raw As String) As PointF()
        If String.IsNullOrWhiteSpace(raw) Then Return Array.Empty(Of PointF)()
        Dim tokens = raw.Split(New Char() {" "c, ","c, ControlChars.Lf, ControlChars.Cr}, StringSplitOptions.RemoveEmptyEntries)
        Dim list As New List(Of PointF)()
        For i = 0 To tokens.Length - 2 Step 2
            list.Add(New PointF(ParseF(tokens(i)), ParseF(tokens(i + 1))))
        Next
        Return list.ToArray()
    End Function

    Private Shared Function ParseSimplePath(d As String) As GraphicsPath
        Dim gp As New GraphicsPath()
        Dim tokens = System.Text.RegularExpressions.Regex.Matches(d, "[A-Za-z]|-?\d*\.?\d+")
        Dim i = 0
        Dim cur As PointF = PointF.Empty
        Dim startPt As PointF = PointF.Empty
        Dim cmd As Char = " "c

        While i < tokens.Count
            Dim t = tokens(i).Value
            If t.Length = 1 AndAlso Char.IsLetter(t(0)) Then
                cmd = t(0)
                i += 1
                Continue While
            End If

            Select Case cmd
                Case "M"c, "L"c
                    Dim pt As New PointF(ParseF(tokens(i).Value), ParseF(tokens(i + 1).Value))
                    If cmd = "M"c Then
                        startPt = pt
                    Else
                        gp.AddLine(cur, pt)
                    End If
                    cur = pt
                    i += 2
                Case "H"c
                    Dim pt As New PointF(ParseF(tokens(i).Value), cur.Y)
                    gp.AddLine(cur, pt)
                    cur = pt
                    i += 1
                Case "V"c
                    Dim pt As New PointF(cur.X, ParseF(tokens(i).Value))
                    gp.AddLine(cur, pt)
                    cur = pt
                    i += 1
                Case "Z"c, "z"c
                    gp.AddLine(cur, startPt)
                    cur = startPt
                    i += 1
                Case Else
                    i += 1
            End Select
        End While

        Return gp
    End Function

    Private Shared Function ParseF(s As String) As Single
        Dim v As Single
        Single.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, v)
        Return v
    End Function
End Class
