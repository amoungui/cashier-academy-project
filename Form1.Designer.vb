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
        txt_product_number = New TextBox()
        Label1 = New Label()
        txt_product_name = New TextBox()
        Label2 = New Label()
        txt_product_price = New TextBox()
        Label3 = New Label()
        RichTextBox_description = New RichTextBox()
        Label4 = New Label()
        txt_product_image = New TextBox()
        btn_upload = New Button()
        Label5 = New Label()
        ComboBox_product_qty = New ComboBox()
        txt_product_quantity = New TextBox()
        DateTimePicker1 = New DateTimePicker()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        CheckBox_available = New CheckBox()
        OpenFileDialog1 = New OpenFileDialog()
        btn_save = New Button()
        btn_update = New Button()
        btn_delete = New Button()
        btn_clean = New Button()
        DataGridView1 = New DataGridView()
        txt_search = New TextBox()
        Label9 = New Label()
        btn_search = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txt_product_number
        ' 
        txt_product_number.Location = New Point(31, 83)
        txt_product_number.Name = "txt_product_number"
        txt_product_number.Size = New Size(396, 27)
        txt_product_number.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(31, 58)
        Label1.Name = "Label1"
        Label1.Size = New Size(84, 20)
        Label1.TabIndex = 1
        Label1.Text = "Product No"
        ' 
        ' txt_product_name
        ' 
        txt_product_name.Location = New Point(31, 153)
        txt_product_name.Name = "txt_product_name"
        txt_product_name.Size = New Size(396, 27)
        txt_product_name.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(33, 128)
        Label2.Name = "Label2"
        Label2.Size = New Size(104, 20)
        Label2.TabIndex = 3
        Label2.Text = "Product Name"
        ' 
        ' txt_product_price
        ' 
        txt_product_price.Location = New Point(31, 222)
        txt_product_price.Name = "txt_product_price"
        txt_product_price.Size = New Size(396, 27)
        txt_product_price.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(33, 198)
        Label3.Name = "Label3"
        Label3.Size = New Size(96, 20)
        Label3.TabIndex = 5
        Label3.Text = "Product Price"
        ' 
        ' RichTextBox_description
        ' 
        RichTextBox_description.Location = New Point(31, 293)
        RichTextBox_description.Name = "RichTextBox_description"
        RichTextBox_description.Size = New Size(396, 99)
        RichTextBox_description.TabIndex = 6
        RichTextBox_description.Text = ""
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(33, 265)
        Label4.Name = "Label4"
        Label4.Size = New Size(140, 20)
        Label4.TabIndex = 7
        Label4.Text = "Product Description"
        ' 
        ' txt_product_image
        ' 
        txt_product_image.Location = New Point(31, 429)
        txt_product_image.Name = "txt_product_image"
        txt_product_image.Size = New Size(268, 27)
        txt_product_image.TabIndex = 8
        ' 
        ' btn_upload
        ' 
        btn_upload.Location = New Point(305, 429)
        btn_upload.Name = "btn_upload"
        btn_upload.Size = New Size(122, 29)
        btn_upload.TabIndex = 9
        btn_upload.Text = "Parcourir..."
        btn_upload.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(33, 406)
        Label5.Name = "Label5"
        Label5.Size = New Size(106, 20)
        Label5.TabIndex = 10
        Label5.Text = "Product Image"
        ' 
        ' ComboBox_product_qty
        ' 
        ComboBox_product_qty.FormattingEnabled = True
        ComboBox_product_qty.Items.AddRange(New Object() {"Plantes d'intérieur", "Plantes succulentes", "Plantes fleuries", "Plantes aromatiques"})
        ComboBox_product_qty.Location = New Point(31, 497)
        ComboBox_product_qty.Name = "ComboBox_product_qty"
        ComboBox_product_qty.Size = New Size(396, 28)
        ComboBox_product_qty.TabIndex = 11
        ' 
        ' txt_product_quantity
        ' 
        txt_product_quantity.Location = New Point(31, 564)
        txt_product_quantity.Name = "txt_product_quantity"
        txt_product_quantity.Size = New Size(396, 27)
        txt_product_quantity.TabIndex = 12
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(31, 639)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(394, 27)
        DateTimePicker1.TabIndex = 13
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(33, 474)
        Label6.Name = "Label6"
        Label6.Size = New Size(124, 20)
        Label6.TabIndex = 14
        Label6.Text = "Product Category"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(31, 541)
        Label7.Name = "Label7"
        Label7.Size = New Size(120, 20)
        Label7.TabIndex = 15
        Label7.Text = "Product Quantity"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(31, 613)
        Label8.Name = "Label8"
        Label8.Size = New Size(90, 20)
        Label8.TabIndex = 16
        Label8.Text = "Date Added"
        ' 
        ' CheckBox_available
        ' 
        CheckBox_available.AutoSize = True
        CheckBox_available.Location = New Point(33, 693)
        CheckBox_available.Name = "CheckBox_available"
        CheckBox_available.Size = New Size(93, 24)
        CheckBox_available.TabIndex = 17
        CheckBox_available.Text = "Available"
        CheckBox_available.UseVisualStyleBackColor = True
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' btn_save
        ' 
        btn_save.Location = New Point(31, 749)
        btn_save.Name = "btn_save"
        btn_save.Size = New Size(191, 29)
        btn_save.TabIndex = 18
        btn_save.Text = "Save"
        btn_save.UseVisualStyleBackColor = True
        ' 
        ' btn_update
        ' 
        btn_update.Location = New Point(238, 749)
        btn_update.Name = "btn_update"
        btn_update.Size = New Size(189, 29)
        btn_update.TabIndex = 19
        btn_update.Text = "Update"
        btn_update.UseVisualStyleBackColor = True
        ' 
        ' btn_delete
        ' 
        btn_delete.Location = New Point(33, 804)
        btn_delete.Name = "btn_delete"
        btn_delete.Size = New Size(191, 29)
        btn_delete.TabIndex = 20
        btn_delete.Text = "Delete"
        btn_delete.UseVisualStyleBackColor = True
        ' 
        ' btn_clean
        ' 
        btn_clean.ForeColor = SystemColors.ActiveCaptionText
        btn_clean.Location = New Point(238, 804)
        btn_clean.Name = "btn_clean"
        btn_clean.Size = New Size(189, 29)
        btn_clean.TabIndex = 21
        btn_clean.Text = "Clean"
        btn_clean.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = SystemColors.ButtonHighlight
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(502, 83)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(835, 188)
        DataGridView1.TabIndex = 22
        ' 
        ' txt_search
        ' 
        txt_search.Location = New Point(502, 50)
        txt_search.Name = "txt_search"
        txt_search.Size = New Size(396, 27)
        txt_search.TabIndex = 23
        txt_search.Text = "Search..."
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(502, 27)
        Label9.Name = "Label9"
        Label9.Size = New Size(53, 20)
        Label9.TabIndex = 24
        Label9.Text = "Search"
        ' 
        ' btn_search
        ' 
        btn_search.Location = New Point(922, 48)
        btn_search.Name = "btn_search"
        btn_search.Size = New Size(94, 29)
        btn_search.TabIndex = 25
        btn_search.Text = "Search"
        btn_search.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1544, 878)
        Controls.Add(btn_search)
        Controls.Add(Label9)
        Controls.Add(txt_search)
        Controls.Add(DataGridView1)
        Controls.Add(btn_clean)
        Controls.Add(btn_delete)
        Controls.Add(btn_update)
        Controls.Add(btn_save)
        Controls.Add(CheckBox_available)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(DateTimePicker1)
        Controls.Add(txt_product_quantity)
        Controls.Add(ComboBox_product_qty)
        Controls.Add(Label5)
        Controls.Add(btn_upload)
        Controls.Add(txt_product_image)
        Controls.Add(Label4)
        Controls.Add(RichTextBox_description)
        Controls.Add(Label3)
        Controls.Add(txt_product_price)
        Controls.Add(Label2)
        Controls.Add(txt_product_name)
        Controls.Add(Label1)
        Controls.Add(txt_product_number)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txt_product_number As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_product_name As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_product_price As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents RichTextBox_description As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_product_image As TextBox
    Friend WithEvents btn_upload As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents ComboBox_product_qty As ComboBox
    Friend WithEvents txt_product_quantity As TextBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents CheckBox_available As CheckBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents btn_save As Button
    Friend WithEvents btn_update As Button
    Friend WithEvents btn_delete As Button
    Friend WithEvents btn_clean As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txt_search As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents btn_search As Button

End Class
