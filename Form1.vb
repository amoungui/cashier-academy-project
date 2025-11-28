Public Class Form1
    Dim Products As New List(Of Dictionary(Of String, Object))
    Dim indexSelectionne As Integer = -1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim testProduit1 As New Dictionary(Of String, Object)
        Dim testProduit2 As New Dictionary(Of String, Object)
        testProduit1("ProductNo") = "001"
        testProduit1("ProductName") = "Test"
        testProduit1("ProductPrice") = "100"
        testProduit1("ProductDescription") = "Produit test"
        testProduit1("ProductImage") = "chemin.jpg"
        testProduit1("ProductCategory") = "Catégorie A"
        testProduit1("ProductQuantity") = "10"
        testProduit1("DateAdded") = DateTime.Now
        testProduit1("Available") = True
        Products.Add(testProduit1)
        testProduit2("ProductNo") = "002"
        testProduit2("ProductName") = "Test2"
        testProduit2("ProductPrice") = "102"
        testProduit2("ProductDescription") = "Produit test2"
        testProduit2("ProductImage") = "chemin2.jpg"
        testProduit2("ProductCategory") = "Catégorie A"
        testProduit2("ProductQuantity") = "10"
        testProduit2("DateAdded") = DateTime.Now
        testProduit2("Available") = True
        Products.Add(testProduit2)
        RafraichirDataGrid()
    End Sub

    Sub DisplayProduct(Products As List(Of Dictionary(Of String, Object)))
        For Each Product In Products
            MessageBox.Show($"product No: {Product("ProductNo").ToString()} \n Product name: {Product("ProductName").ToString()}")
        Next
    End Sub
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        indexSelectionne = e.RowIndex
        If indexSelectionne >= 0 AndAlso indexSelectionne < Products.Count Then
            Dim selectedProduct = Products(indexSelectionne)
            txt_product_number.Text = selectedProduct("ProductNo").ToString()
            txt_product_name.Text = selectedProduct("ProductName").ToString()
            txt_product_price.Text = selectedProduct("ProductPrice").ToString()
            RichTextBox_description.Text = selectedProduct("ProductDescription").ToString()
            txt_product_image.Text = selectedProduct("ProductImage").ToString()
            ComboBox_product_qty.Text = selectedProduct("ProductCategory").ToString()
            txt_product_quantity.Text = selectedProduct("ProductQuantity").ToString()
            CheckBox_available.Checked = Convert.ToBoolean(selectedProduct("Available"))
        End If
    End Sub

    ' Fonction de rafraîchissement (méthode fournie pour assurer le résultat) 
    Private Sub RafraichirDataGrid()
        ' création d'un objet datatable
        Dim table As New DataTable()

        ' ajout des colonnes dans l'objet datatable
        table.Columns.Add("ProductNo", GetType(String))
        table.Columns.Add("ProductName", GetType(String))
        table.Columns.Add("ProductPrice", GetType(String))
        table.Columns.Add("ProductDescription", GetType(String))
        table.Columns.Add("ProductImage", GetType(String))
        table.Columns.Add("ProductCategory", GetType(String))
        table.Columns.Add("ProductQuantity", GetType(Integer))
        table.Columns.Add("DateAdded", GetType(DateTime))
        table.Columns.Add("Available", GetType(Boolean))

        ' ajout des lignes dans l'objet datatable
        For Each Product In Products
            Try
                table.Rows.Add(
                    Product("ProductNo").ToString(),
                    Product("ProductName").ToString(),
                    Product("ProductPrice").ToString(),
                    Product("ProductDescription").ToString(),
                    Product("ProductImage").ToString(),
                    Product("ProductCategory").ToString(),
                    Product("ProductQuantity").ToString(),
                    Product("DateAdded").ToString(),
                    Product("Available").ToString()
                )
            Catch ex As Exception
                MessageBox.Show("Erreur lors de l'ajout du produit au tableau : " & ex.Message)
            End Try
        Next

        DataGridView1.DataSource = table
        DataGridView1.Refresh()
    End Sub

    Private Sub btn_upload_Click(sender As Object, e As EventArgs) Handles btn_upload.Click
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            txt_product_image.Text = OpenFileDialog1.FileName
        End If
    End Sub

    Private Sub NettoyerChamps()
        txt_product_number.Clear()
        txt_product_name.Clear()
        txt_product_price.Clear()
        RichTextBox_description.Clear()
        txt_product_image.Clear()
        ComboBox_product_qty.SelectedIndex = -1
        txt_product_quantity.Clear()
        CheckBox_available.Checked = False
        indexSelectionne = -1
    End Sub

    Private Sub btn_clean_Click(sender As Object, e As EventArgs) Handles btn_clean.Click
        NettoyerChamps()
    End Sub

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Dim Product As New Dictionary(Of String, Object)
        ' définition des attributs du produit
        Product("ProductNo") = txt_product_number.Text
        Product("ProductName") = txt_product_name.Text
        Product("ProductPrice") = txt_product_price.Text
        Product("ProductDescription") = RichTextBox_description.Text
        Product("ProductImage") = txt_product_image.Text
        Product("ProductCategory") = ComboBox_product_qty.Text
        Product("ProductQuantity") = txt_product_quantity.Text
        Product("DateAdded") = DateTime.Now
        Product("Available") = CheckBox_available.Checked
        Products.Add(Product)
        RafraichirDataGrid()
        MessageBox.Show("Product saved succesfully")
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        Dim Product As Dictionary(Of String, Object)
        If indexSelectionne >= 0 AndAlso indexSelectionne < Products.Count Then
            Product = Products(indexSelectionne)
            Product("ProductNo") = txt_product_number.Text
            Product("ProductName") = txt_product_name.Text
            Product("ProductPrice") = txt_product_price.Text
            Product("ProductDescription") = RichTextBox_description.Text
            Product("ProductImage") = txt_product_image.Text
            Product("ProductCategory") = ComboBox_product_qty.Text
            Product("ProductQuantity") = txt_product_quantity.Text
            Product("Available") = CheckBox_available.Checked
            RafraichirDataGrid()
            MessageBox.Show("Product updated succesfully")
        Else
            MessageBox.Show("Please select a product to update.")
        End If
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        If indexSelectionne >= 0 AndAlso indexSelectionne < Products.Count Then
            Products.RemoveAt(indexSelectionne)
            RafraichirDataGrid()
            MessageBox.Show("Product delete successfuly")
        Else
            MessageBox.Show("Please select a product to delete")
        End If
    End Sub

    Private Sub btn_search_Click(sender As Object, e As EventArgs) Handles btn_search.Click
        Dim table As New DataTable()
        Dim newTable As New DataTable()
        table = DataGridView1.DataSource ' Récupère la source de données actuelle du DataGridView

        ' Récupère le texte à rechercher (en ignorant la casse)
        Dim texteRecherche As String = txt_search.Text.Trim().ToLower()

        ' Parcourt chaque ligne du DataGridView
        For Each row As DataGridViewRow In DataGridView1.Rows
            ' Vérifie si la ligne n'est pas une ligne d'en-tête ou une ligne vide
            If Not row.IsNewRow Then
                ' Parcourt chaque cellule de la ligne
                For Each cell As DataGridViewCell In row.Cells
                    ' Vérifie si le texte de la cellule contient le terme recherché
                    If cell.Value IsNot Nothing AndAlso cell.Value.ToString().ToLower().Contains(texteRecherche) Then
                        ' Si une correspondance est trouvée, on peut marquer la ligne
                        ' (par exemple, en mettant une couleur de fond)
                        row.DefaultCellStyle.BackColor = Color.Yellow
                        DataGridView1.DataSource = GetRowProducts(row)
                        DataGridView1.Refresh()
                        ' Sort de la boucle des cellules car la ligne est déjà trouvée
                        Exit For
                    Else
                        ' Si la recherche est annulée ou qu'aucune correspondance n'est trouvée
                        ' dans cette ligne, on remet la couleur par défaut
                        row.DefaultCellStyle.BackColor = DataGridView1.DefaultCellStyle.BackColor
                    End If
                Next
            End If
        Next
        If texteRecherche = "" Then
            DataGridView1.DataSource = table
            DataGridView1.Refresh()
        End If
    End Sub

    Function GetRowProducts(row As DataGridViewRow) As DataTable
        Dim table As New DataTable()
        ' ajout des colonnes dans l'objet datatable
        table.Columns.Add("ProductNo", GetType(String))
        table.Columns.Add("ProductName", GetType(String))
        table.Columns.Add("ProductPrice", GetType(String))
        table.Columns.Add("ProductDescription", GetType(String))
        table.Columns.Add("ProductImage", GetType(String))
        table.Columns.Add("ProductCategory", GetType(String))
        table.Columns.Add("ProductQuantity", GetType(Integer))
        table.Columns.Add("DateAdded", GetType(DateTime))
        table.Columns.Add("Available", GetType(Boolean))

        ' ajout des lignes dans l'objet datatable
        table.Rows.Add(
            row.Cells("ProductNo").Value,
            row.Cells("ProductName").Value,
            row.Cells("ProductPrice").Value,
            row.Cells("ProductDescription").Value,
            row.Cells("ProductImage").Value,
            row.Cells("ProductCategory").Value,
            row.Cells("ProductQuantity").Value,
            row.Cells("DateAdded").Value,
            row.Cells("Available").Value
        )
        Return table
    End Function
End Class
