<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DataForm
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
        Me.dgvRecords = New System.Windows.Forms.DataGridView()
        Me.addBTN = New System.Windows.Forms.Button()
        Me.updBTN = New System.Windows.Forms.Button()
        Me.deleteBTN = New System.Windows.Forms.Button()
        CType(Me.dgvRecords, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvRecords
        '
        Me.dgvRecords.AllowUserToAddRows = False
        Me.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvRecords.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvRecords.BackgroundColor = System.Drawing.SystemColors.ActiveCaption
        Me.dgvRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRecords.GridColor = System.Drawing.SystemColors.Window
        Me.dgvRecords.Location = New System.Drawing.Point(111, 59)
        Me.dgvRecords.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvRecords.MultiSelect = False
        Me.dgvRecords.Name = "dgvRecords"
        Me.dgvRecords.RowHeadersWidth = 51
        Me.dgvRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRecords.Size = New System.Drawing.Size(1199, 578)
        Me.dgvRecords.TabIndex = 0
        '
        'addBTN
        '
        Me.addBTN.BackColor = System.Drawing.Color.Green
        Me.addBTN.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.addBTN.ForeColor = System.Drawing.Color.White
        Me.addBTN.Location = New System.Drawing.Point(265, 645)
        Me.addBTN.Margin = New System.Windows.Forms.Padding(4)
        Me.addBTN.Name = "addBTN"
        Me.addBTN.Size = New System.Drawing.Size(252, 84)
        Me.addBTN.TabIndex = 1
        Me.addBTN.Text = "ADD"
        Me.addBTN.UseVisualStyleBackColor = False
        '
        'updBTN
        '
        Me.updBTN.BackColor = System.Drawing.Color.Yellow
        Me.updBTN.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.updBTN.ForeColor = System.Drawing.Color.Black
        Me.updBTN.Location = New System.Drawing.Point(580, 646)
        Me.updBTN.Margin = New System.Windows.Forms.Padding(4)
        Me.updBTN.Name = "updBTN"
        Me.updBTN.Size = New System.Drawing.Size(250, 84)
        Me.updBTN.TabIndex = 2
        Me.updBTN.Text = "UPDATE"
        Me.updBTN.UseVisualStyleBackColor = False
        '
        'deleteBTN
        '
        Me.deleteBTN.BackColor = System.Drawing.Color.Red
        Me.deleteBTN.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deleteBTN.ForeColor = System.Drawing.Color.White
        Me.deleteBTN.Location = New System.Drawing.Point(887, 646)
        Me.deleteBTN.Margin = New System.Windows.Forms.Padding(4)
        Me.deleteBTN.Name = "deleteBTN"
        Me.deleteBTN.Size = New System.Drawing.Size(250, 85)
        Me.deleteBTN.TabIndex = 3
        Me.deleteBTN.Text = "DELETE"
        Me.deleteBTN.UseVisualStyleBackColor = False
        '
        'DataForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.ClientSize = New System.Drawing.Size(1439, 844)
        Me.Controls.Add(Me.deleteBTN)
        Me.Controls.Add(Me.updBTN)
        Me.Controls.Add(Me.addBTN)
        Me.Controls.Add(Me.dgvRecords)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "DataForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form2"
        CType(Me.dgvRecords, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvRecords As DataGridView
    Friend WithEvents addBTN As Button
    Friend WithEvents updBTN As Button
    Friend WithEvents deleteBTN As Button
End Class
