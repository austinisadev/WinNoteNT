<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AboutForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AboutForm))
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Button1 = New Button()
        LinkLabel1 = New LinkLabel()
        Label7 = New Label()
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(12, 112)
        Label2.Name = "Label2"
        Label2.Size = New Size(271, 20)
        Label2.TabIndex = 8
        Label2.Text = "WinNoteNT 1.0 for Microsoft Windows"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 8F)
        Label3.Location = New Point(12, 153)
        Label3.Name = "Label3"
        Label3.Size = New Size(266, 13)
        Label3.TabIndex = 9
        Label3.Text = "Created by AustinTechNT and the WinNoteNT Team" & vbCrLf
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 8F)
        Label4.Location = New Point(12, 166)
        Label4.Name = "Label4"
        Label4.Size = New Size(176, 13)
        Label4.TabIndex = 10
        Label4.Text = "Contributors: NothingOrNo Labs"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 8F)
        Label5.Location = New Point(12, 189)
        Label5.Name = "Label5"
        Label5.Size = New Size(183, 13)
        Label5.TabIndex = 11
        Label5.Text = "Built with Visual Basic and .NET 10"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 8F)
        Label6.Location = New Point(12, 202)
        Label6.Name = "Label6"
        Label6.Size = New Size(115, 13)
        Label6.TabIndex = 12
        Label6.Text = "© 2026 AustinTechNT"
        ' 
        ' Button1
        ' 
        Button1.DialogResult = DialogResult.OK
        Button1.Location = New Point(270, 268)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 13
        Button1.Text = "OK"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.Location = New Point(12, 276)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.RightToLeft = RightToLeft.No
        LinkLabel1.Size = New Size(247, 15)
        LinkLabel1.TabIndex = 14
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "https://github.com/austinisadev/WinNoteNT"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        Label7.Location = New Point(12, 261)
        Label7.Name = "Label7"
        Label7.Size = New Size(190, 15)
        Label7.TabIndex = 15
        Label7.Text = "Support the WinNoteNT Project!"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(12, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(333, 79)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 8F)
        Label1.Location = New Point(12, 230)
        Label1.Name = "Label1"
        Label1.Size = New Size(289, 13)
        Label1.TabIndex = 16
        Label1.Text = "Free software under the GNU General Public License v3"
        ' 
        ' AboutForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(357, 300)
        Controls.Add(Label1)
        Controls.Add(Label7)
        Controls.Add(LinkLabel1)
        Controls.Add(Button1)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "AboutForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "About WinNoteNT"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
End Class
