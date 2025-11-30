Module Articles
    Public Structure Article
        Dim code As Integer
        Dim qte As Integer
        Dim designation As String
        Dim prix As Double

    End Structure
    Public listeArticles As New List(Of Article)
    Public Sub ajouterArticle(A As Article)
        Dim x As Integer = existe(A)
        If x >= 0 Then
            Dim temp As Article = listeArticles(x)
            temp.qte += A.qte
            temp.prix = A.prix
            listeArticles(x) = temp
        Else
            listeArticles.Add(A)
        End If

    End Sub
    Private Function existe(A As Article) As Integer
        Dim p As Integer = -1
        For i As Integer = 0 To listeArticles.Count - 1
            If listeArticles(i).code = A.code Then
                p = i
            End If
        Next
        Return p
    End Function


End Module
