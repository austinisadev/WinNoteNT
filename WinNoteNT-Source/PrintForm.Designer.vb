<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PrintForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PrintForm))
        txtPreview = New RichTextBox()
        Label2 = New Label()
        btnPrint = New Button()
        btnCancel = New Button()
        PrintDocument1 = New Printing.PrintDocument()
        PrintDialog1 = New PrintDialog()
        cboPrinter = New ComboBox()
        numCopies = New NumericUpDown()
        chkLandscape = New CheckBox()
        PictureBox1 = New PictureBox()
        CType(numCopies, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtPreview
        ' 
        txtPreview.BackColor = SystemColors.ControlLightLight
        txtPreview.BorderStyle = BorderStyle.None
        txtPreview.Location = New Point(12, 27)
        txtPreview.Name = "txtPreview"
        txtPreview.ReadOnly = True
        txtPreview.ScrollBars = RichTextBoxScrollBars.Vertical
        txtPreview.Size = New Size(272, 286)
        txtPreview.TabIndex = 22
        txtPreview.Text = ""
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        Label2.Location = New Point(12, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(486, 12)
        Label2.TabIndex = 23
        Label2.Text = "NOTICE: This page is experimental and will be updated in the near future, do not expect the best results."
        ' 
        ' btnPrint
        ' 
        btnPrint.DialogResult = DialogResult.OK
        btnPrint.Location = New Point(350, 340)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 23)
        btnPrint.TabIndex = 24
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Location = New Point(431, 340)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(75, 23)
        btnCancel.TabIndex = 25
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' PrintDocument1
        ' 
        ' 
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
        ' 
        ' cboPrinter
        ' 
        cboPrinter.DropDownStyle = ComboBoxStyle.DropDownList
        cboPrinter.FormattingEnabled = True
        cboPrinter.Location = New Point(302, 67)
        cboPrinter.Name = "cboPrinter"
        cboPrinter.Size = New Size(171, 23)
        cboPrinter.TabIndex = 26
        ' 
        ' numCopies
        ' 
        numCopies.Location = New Point(391, 108)
        numCopies.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        numCopies.Name = "numCopies"
        numCopies.Size = New Size(82, 23)
        numCopies.TabIndex = 27
        numCopies.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' chkLandscape
        ' 
        chkLandscape.AutoSize = True
        chkLandscape.Location = New Point(391, 153)
        chkLandscape.Name = "chkLandscape"
        chkLandscape.Size = New Size(82, 19)
        chkLandscape.TabIndex = 28
        chkLandscape.Text = "Landscape"
        chkLandscape.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(12, 319)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(74, 53)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 21
        PictureBox1.TabStop = False
        ' 
        ' PrintForm
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(518, 375)
        Controls.Add(chkLandscape)
        Controls.Add(numCopies)
        Controls.Add(cboPrinter)
        Controls.Add(btnCancel)
        Controls.Add(btnPrint)
        Controls.Add(Label2)
        Controls.Add(txtPreview)
        Controls.Add(PictureBox1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "PrintForm"
        Text = "WinNoteNT - Print File"
        CType(numCopies, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents txtPreview As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents cboPrinter As ComboBox
    Friend WithEvents numCopies As NumericUpDown
    Friend WithEvents chkLandscape As CheckBox
    Friend WithEvents PictureBox1 As PictureBox
End Class
