<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCommande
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
        gbChoix = New GroupBox()
        rbPates = New RadioButton()
        rdburger = New RadioButton()
        rdPizza = New RadioButton()
        gbSupplm = New GroupBox()
        chkDessert = New CheckBox()
        chkFrites = New CheckBox()
        chkFromage = New CheckBox()
        lbBoissons = New ListBox()
        Label1 = New Label()
        lblAffiche = New Label()
        btnCommander = New Button()
        btnAnnuler = New Button()
        gbChoix.SuspendLayout()
        gbSupplm.SuspendLayout()
        SuspendLayout()
        ' 
        ' gbChoix
        ' 
        gbChoix.Controls.Add(rbPates)
        gbChoix.Controls.Add(rdburger)
        gbChoix.Controls.Add(rdPizza)
        gbChoix.Location = New Point(12, 12)
        gbChoix.Name = "gbChoix"
        gbChoix.Size = New Size(250, 190)
        gbChoix.TabIndex = 0
        gbChoix.TabStop = False
        gbChoix.Text = "choix du plat"
        ' 
        ' rbPates
        ' 
        rbPates.AutoSize = True
        rbPates.Location = New Point(43, 136)
        rbPates.Name = "rbPates"
        rbPates.Size = New Size(64, 24)
        rbPates.TabIndex = 2
        rbPates.TabStop = True
        rbPates.Text = "Pates"
        rbPates.UseVisualStyleBackColor = True
        ' 
        ' rdburger
        ' 
        rdburger.AutoSize = True
        rdburger.Location = New Point(43, 90)
        rdburger.Name = "rdburger"
        rdburger.Size = New Size(74, 24)
        rdburger.TabIndex = 1
        rdburger.TabStop = True
        rdburger.Text = "Burger"
        rdburger.UseVisualStyleBackColor = True
        ' 
        ' rdPizza
        ' 
        rdPizza.AutoSize = True
        rdPizza.Location = New Point(43, 42)
        rdPizza.Name = "rdPizza"
        rdPizza.Size = New Size(64, 24)
        rdPizza.TabIndex = 0
        rdPizza.TabStop = True
        rdPizza.Text = "Pizza"
        rdPizza.UseVisualStyleBackColor = True
        ' 
        ' gbSupplm
        ' 
        gbSupplm.Controls.Add(chkDessert)
        gbSupplm.Controls.Add(chkFrites)
        gbSupplm.Controls.Add(chkFromage)
        gbSupplm.Location = New Point(12, 228)
        gbSupplm.Name = "gbSupplm"
        gbSupplm.Size = New Size(250, 190)
        gbSupplm.TabIndex = 1
        gbSupplm.TabStop = False
        gbSupplm.Text = "Supplements"
        ' 
        ' chkDessert
        ' 
        chkDessert.AutoSize = True
        chkDessert.Location = New Point(25, 127)
        chkDessert.Name = "chkDessert"
        chkDessert.Size = New Size(80, 24)
        chkDessert.TabIndex = 6
        chkDessert.Text = "Dessert"
        chkDessert.UseVisualStyleBackColor = True
        ' 
        ' chkFrites
        ' 
        chkFrites.AutoSize = True
        chkFrites.Location = New Point(25, 81)
        chkFrites.Name = "chkFrites"
        chkFrites.Size = New Size(66, 24)
        chkFrites.TabIndex = 5
        chkFrites.Text = "Frites"
        chkFrites.UseVisualStyleBackColor = True
        ' 
        ' chkFromage
        ' 
        chkFromage.AutoSize = True
        chkFromage.Location = New Point(25, 34)
        chkFromage.Name = "chkFromage"
        chkFromage.Size = New Size(90, 24)
        chkFromage.TabIndex = 4
        chkFromage.Text = "Fromage"
        chkFromage.UseVisualStyleBackColor = True
        ' 
        ' lbBoissons
        ' 
        lbBoissons.FormattingEnabled = True
        lbBoissons.Location = New Point(456, 54)
        lbBoissons.Name = "lbBoissons"
        lbBoissons.Size = New Size(222, 44)
        lbBoissons.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(384, 58)
        Label1.Name = "Label1"
        Label1.Size = New Size(66, 20)
        Label1.TabIndex = 3
        Label1.Text = "Boissons"
        ' 
        ' lblAffiche
        ' 
        lblAffiche.AutoSize = True
        lblAffiche.Location = New Point(384, 166)
        lblAffiche.Name = "lblAffiche"
        lblAffiche.Size = New Size(62, 20)
        lblAffiche.TabIndex = 4
        lblAffiche.Text = "Facteurs"
        ' 
        ' btnCommander
        ' 
        btnCommander.Location = New Point(374, 267)
        btnCommander.Name = "btnCommander"
        btnCommander.Size = New Size(94, 29)
        btnCommander.TabIndex = 5
        btnCommander.Text = "commander"
        btnCommander.UseVisualStyleBackColor = True
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.Location = New Point(552, 267)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(94, 29)
        btnAnnuler.TabIndex = 6
        btnAnnuler.Text = "Annuler"
        btnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' frmCommande
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnAnnuler)
        Controls.Add(btnCommander)
        Controls.Add(lblAffiche)
        Controls.Add(Label1)
        Controls.Add(lbBoissons)
        Controls.Add(gbSupplm)
        Controls.Add(gbChoix)
        Name = "frmCommande"
        Text = "commande"
        gbChoix.ResumeLayout(False)
        gbChoix.PerformLayout()
        gbSupplm.ResumeLayout(False)
        gbSupplm.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents gbChoix As GroupBox
    Friend WithEvents rbPates As RadioButton
    Friend WithEvents rdburger As RadioButton
    Friend WithEvents rdPizza As RadioButton
    Friend WithEvents gbSupplm As GroupBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents chkFrites As CheckBox
    Friend WithEvents chkFromage As CheckBox
    Friend WithEvents lbBoissons As ListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblAffiche As Label
    Friend WithEvents btnCommander As Button
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents chkDessert As CheckBox

End Class
