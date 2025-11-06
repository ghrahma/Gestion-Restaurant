Public Class frmCommande
    Private Sub frmCommande_Load(sender As Object, e As EventArgs) Handles Me.Load
        lbBoissons.Items.Add("Café")
        lbBoissons.Items.Add("Citronade")
        lbBoissons.Items.Add("Jus d'orange")
        lbBoissons.Items.Add("Eau minéral")
    End Sub

    Private Sub btnCommander_Click(sender As Object, e As EventArgs) Handles btnCommander.Click
        Dim commande As String
        Dim prix As Integer
        If rdPizza.Checked Then
            commande = "pizza"
            prix = 10
        ElseIf rdburger.Checked Then
            commande = "burger"
            prix = 15
        Else
            commande = "pates"
            prix = 25
        End If

        For Each ctrl In gbSupplm.Controls
            If ctrl.checked Then
                commande = commande + " " + ctrl.text
                If ctrl.text = "fromage" Then
                    prix = prix + 2
                ElseIf (ctrl.text = "frites") Then
                    prix = prix + 2
                Else
                    prix = prix + 4
                End If
            End If
        Next
        commande = commande + "  " + lbBoissons.SelectedItem + "  "
        prix = prix + 10



        lblAffiche.Text = commande & "Total : " & prix
    End Sub

End Class
