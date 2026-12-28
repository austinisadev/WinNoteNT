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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Button2 = New Button()
        txtContent = New TextBox()
        Button1 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        ' Button2 (Open)
        '
        Button2.Location = New Point(12, 12)
        Button2.Name = "Button2"
        Button2.Size = New Size(72, 30)
        Button2.TabIndex = 1
        Button2.Text = "Open"
        Button2.UseVisualStyleBackColor = False
        '
        ' Button1 (Save)
        '
        Button1.Location = New Point(90, 12)
        Button1.Name = "Button1"
        Button1.Size = New Size(72, 30)
        Button1.TabIndex = 2
        Button1.Text = "Save"
        Button1.UseVisualStyleBackColor = False
        '
        ' Button3 (Save As)
        '
        Button3.Location = New Point(168, 12)
        Button3.Name = "Button3"
        Button3.Size = New Size(82, 30)
        Button3.TabIndex = 3
        Button3.Text = "Save As"
        Button3.UseVisualStyleBackColor = False
        '
        ' Button4 (About)
        '
        Button4.Location = New Point(256, 12)
        Button4.Name = "Button4"
        Button4.Size = New Size(72, 30)
        Button4.TabIndex = 4
        Button4.Text = "About"
        Button4.UseVisualStyleBackColor = False
        '
        ' PictureBox1
        '
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(555, 7)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(48, 38)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 8
        PictureBox1.TabStop = False
        '
        ' txtContent
        '
        txtContent.BorderStyle = BorderStyle.None
        txtContent.Location = New Point(12, 52)
        txtContent.Multiline = True
        txtContent.Name = "txtContent"
        txtContent.Size = New Size(591, 310)
        txtContent.TabIndex = 5
        '
        ' Label1
        '
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(100, 102, 108)
        Label1.Location = New Point(12, 371)
        Label1.Name = "Label1"
        Label1.Size = New Size(61, 13)
        Label1.TabIndex = 6
        Label1.Text = "WinPAD 1.0"
        '
        ' Label2
        '
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(100, 102, 108)
        Label2.Location = New Point(526, 371)
        Label2.Name = "Label2"
        Label2.Size = New Size(77, 13)
        Label2.TabIndex = 7
        Label2.Text = "Version 2026"
        '
        ' Form1
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(243, 243, 243)
        ClientSize = New Size(615, 394)
        Controls.Add(PictureBox1)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button1)
        Controls.Add(Button2)
        Controls.Add(txtContent)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        Name = "Form1"
        Text = "WinPAD"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button2 As Button
    Friend WithEvents txtContent As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class