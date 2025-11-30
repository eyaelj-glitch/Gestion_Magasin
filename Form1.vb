Imports System.Drawing.Text
Imports System.Xml.Schema

Public Class Form1
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click

        Dim A As article
        If valideArticle(A) Then
            ajouterArticle(A)
            init()
            MessageBox.Show("Article ajouté avec succès!", "Information")
        End If

    End Sub

    Private Function valideArticle(ByRef A As article) As Boolean
        Dim code, qte As Integer
        Dim prix As Double
        Dim valide As Boolean = True
        ErrorProvider1.Clear()
        If Not Integer.TryParse(txtCode.Text, code) Then
            ErrorProvider1.SetError(txtCode, "le code doit etre un nombre entier")
            valide = False
        Else
            A.code = code
        End If
        If String.IsNullOrWhiteSpace(txtDes.Text) Then
            ErrorProvider1.SetError(txtDes, "la designation est obligatoire ")
            valide = False
        Else
            A.designation = txtDes.Text.Trim()
        End If
        If Not Double.TryParse(txtPrix.Text, prix) Then
            ErrorProvider1.SetError(txtPrix, "Le prix doit etre un nombre réel.")
            valide = False
        Else
            A.prix = prix
        End If
        If Not Integer.TryParse(txtQte.Text, qte) Then
            ErrorProvider1.SetError(txtQte, "La quantité doit etre un nombre entier.")
            valide = False
        Else
            A.qte = qte
        End If
        Return valide


    End Function
    Private Sub init()
        txtCode.Clear()
        txtDes.Clear()
        txtPrix.Clear()
        txtQte.Clear()
        lblres.Text = ""
    End Sub

    Private Sub btnCalculer_Click(sender As Object, e As EventArgs) Handles btnCalculer.Click
        Dim total As Double = 0
        For Each article As Article In listeArticles
            total += article.prix * article.qte
        Next
        lblres.Text = "Total= " & total.ToString & "DT"
        If listeArticles.Count = 0 Then
            ErrorProvider1.SetError(lblres, "0 Articles dans le Magasin")
        End If


    End Sub
    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        init()
    End Sub

End Class
