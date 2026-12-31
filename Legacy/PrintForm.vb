Public Class PrintForm
    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        e.Graphics.DrawString(txtPreview.Text, txtPreview.Font, Brushes.Black, e.MarginBounds)
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        PrintDocument1.PrinterSettings.PrinterName = cboPrinter.Text
        PrintDocument1.PrinterSettings.Copies = CShort(numCopies.Value)
        PrintDocument1.DefaultPageSettings.Landscape = chkLandscape.Checked
        PrintDocument1.Print()
    End Sub

    Private Sub PrintForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each p As String In Printing.PrinterSettings.InstalledPrinters
            cboPrinter.Items.Add(p)
        Next
        cboPrinter.Text = New Printing.PrinterSettings().PrinterName
    End Sub
End Class