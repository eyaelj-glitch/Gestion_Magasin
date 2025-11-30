<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        txtCode = New TextBox()
        txtDes = New TextBox()
        txtPrix = New TextBox()
        txtQte = New TextBox()
        btnAjouter = New Button()
        btnAnnuler = New Button()
        btnCalculer = New Button()
        lblres = New Label()
        ErrorProvider1 = New ErrorProvider(components)
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Red
        Label1.Location = New Point(285, 27)
        Label1.Name = "Label1"
        Label1.Size = New Size(223, 35)
        Label1.TabIndex = 0
        Label1.Text = "ajouter un  article"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial Narrow", 16.2F, FontStyle.Bold)
        Label2.ForeColor = Color.Red
        Label2.Location = New Point(80, 102)
        Label2.Name = "Label2"
        Label2.Size = New Size(69, 33)
        Label2.TabIndex = 1
        Label2.Text = "code"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial Narrow", 16.2F, FontStyle.Bold)
        Label3.ForeColor = Color.Red
        Label3.Location = New Point(64, 170)
        Label3.Name = "Label3"
        Label3.Size = New Size(144, 33)
        Label3.TabIndex = 2
        Label3.Text = "designation"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial Narrow", 16.2F, FontStyle.Bold)
        Label4.ForeColor = Color.Red
        Label4.Location = New Point(94, 256)
        Label4.Name = "Label4"
        Label4.Size = New Size(57, 33)
        Label4.TabIndex = 3
        Label4.Text = "prix"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial Narrow", 16.2F, FontStyle.Bold)
        Label5.ForeColor = Color.Red
        Label5.Location = New Point(80, 338)
        Label5.Name = "Label5"
        Label5.Size = New Size(105, 33)
        Label5.TabIndex = 4
        Label5.Text = "quantité"
        ' 
        ' txtCode
        ' 
        txtCode.Font = New Font("Arial Narrow", 13.8F)
        txtCode.Location = New Point(223, 101)
        txtCode.Name = "txtCode"
        txtCode.Size = New Size(170, 34)
        txtCode.TabIndex = 5
        ' 
        ' txtDes
        ' 
        txtDes.Font = New Font("Arial Narrow", 13.8F)
        txtDes.Location = New Point(223, 172)
        txtDes.Name = "txtDes"
        txtDes.Size = New Size(170, 34)
        txtDes.TabIndex = 6
        ' 
        ' txtPrix
        ' 
        txtPrix.Font = New Font("Arial Narrow", 13.8F)
        txtPrix.Location = New Point(223, 257)
        txtPrix.Name = "txtPrix"
        txtPrix.Size = New Size(170, 34)
        txtPrix.TabIndex = 7
        ' 
        ' txtQte
        ' 
        txtQte.Font = New Font("Arial Narrow", 13.8F)
        txtQte.Location = New Point(223, 339)
        txtQte.Name = "txtQte"
        txtQte.Size = New Size(170, 34)
        txtQte.TabIndex = 8
        ' 
        ' btnAjouter
        ' 
        btnAjouter.Font = New Font("Arial Narrow", 13.8F)
        btnAjouter.Location = New Point(503, 121)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(172, 43)
        btnAjouter.TabIndex = 9
        btnAjouter.Text = "ajouter"
        btnAjouter.UseVisualStyleBackColor = True
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.Font = New Font("Arial Narrow", 13.8F)
        btnAnnuler.Location = New Point(503, 215)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(172, 36)
        btnAnnuler.TabIndex = 10
        btnAnnuler.Text = "annuler"
        btnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' btnCalculer
        ' 
        btnCalculer.Font = New Font("Arial Narrow", 13.8F)
        btnCalculer.Location = New Point(505, 170)
        btnCalculer.Name = "btnCalculer"
        btnCalculer.Size = New Size(170, 36)
        btnCalculer.TabIndex = 11
        btnCalculer.Text = "calculer total"
        btnCalculer.UseVisualStyleBackColor = True
        ' 
        ' lblres
        ' 
        lblres.AutoSize = True
        lblres.Location = New Point(369, 395)
        lblres.Name = "lblres"
        lblres.Size = New Size(0, 20)
        lblres.TabIndex = 12
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.MistyRose
        ClientSize = New Size(800, 450)
        Controls.Add(lblres)
        Controls.Add(btnCalculer)
        Controls.Add(btnAnnuler)
        Controls.Add(btnAjouter)
        Controls.Add(txtQte)
        Controls.Add(txtPrix)
        Controls.Add(txtDes)
        Controls.Add(txtCode)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "AjoutArticle"
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtCode As TextBox
    Friend WithEvents txtDes As TextBox
    Friend WithEvents txtPrix As TextBox
    Friend WithEvents txtQte As TextBox
    Friend WithEvents btnAjouter As Button
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents btnCalculer As Button
    Friend WithEvents lblres As Label
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
