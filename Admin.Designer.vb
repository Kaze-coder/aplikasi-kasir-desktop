<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Admin))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.b5 = New System.Windows.Forms.Button()
        Me.b4 = New System.Windows.Forms.Button()
        Me.b3 = New System.Windows.Forms.Button()
        Me.b2 = New System.Windows.Forms.Button()
        Me.b1 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.t1 = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.t2 = New System.Windows.Forms.TextBox()
        Me.t3 = New System.Windows.Forms.TextBox()
        Me.t4 = New System.Windows.Forms.TextBox()
        Me.dgv = New System.Windows.Forms.DataGridView()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Lime
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.b5)
        Me.Panel1.Controls.Add(Me.b4)
        Me.Panel1.Controls.Add(Me.b3)
        Me.Panel1.Controls.Add(Me.b2)
        Me.Panel1.Controls.Add(Me.b1)
        Me.Panel1.Location = New System.Drawing.Point(-1, -1)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(181, 704)
        Me.Panel1.TabIndex = 0
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.DarkGreen
        Me.PictureBox1.ErrorImage = CType(resources.GetObject("PictureBox1.ErrorImage"), System.Drawing.Image)
        Me.PictureBox1.InitialImage = CType(resources.GetObject("PictureBox1.InitialImage"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(43, 39)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(89, 76)
        Me.PictureBox1.TabIndex = 8
        Me.PictureBox1.TabStop = False
        '
        'b5
        '
        Me.b5.BackColor = System.Drawing.Color.DarkGreen
        Me.b5.ForeColor = System.Drawing.Color.White
        Me.b5.Location = New System.Drawing.Point(36, 436)
        Me.b5.Margin = New System.Windows.Forms.Padding(2)
        Me.b5.Name = "b5"
        Me.b5.Size = New System.Drawing.Size(99, 38)
        Me.b5.TabIndex = 7
        Me.b5.Text = "BATAL"
        Me.b5.UseVisualStyleBackColor = False
        '
        'b4
        '
        Me.b4.BackColor = System.Drawing.Color.DarkGreen
        Me.b4.ForeColor = System.Drawing.Color.White
        Me.b4.Location = New System.Drawing.Point(36, 363)
        Me.b4.Margin = New System.Windows.Forms.Padding(2)
        Me.b4.Name = "b4"
        Me.b4.Size = New System.Drawing.Size(99, 38)
        Me.b4.TabIndex = 6
        Me.b4.Text = "UBAH"
        Me.b4.UseVisualStyleBackColor = False
        '
        'b3
        '
        Me.b3.BackColor = System.Drawing.Color.DarkGreen
        Me.b3.ForeColor = System.Drawing.Color.White
        Me.b3.Location = New System.Drawing.Point(36, 295)
        Me.b3.Margin = New System.Windows.Forms.Padding(2)
        Me.b3.Name = "b3"
        Me.b3.Size = New System.Drawing.Size(99, 38)
        Me.b3.TabIndex = 5
        Me.b3.Text = "HAPUS"
        Me.b3.UseVisualStyleBackColor = False
        '
        'b2
        '
        Me.b2.BackColor = System.Drawing.Color.DarkGreen
        Me.b2.ForeColor = System.Drawing.Color.White
        Me.b2.Location = New System.Drawing.Point(36, 227)
        Me.b2.Margin = New System.Windows.Forms.Padding(2)
        Me.b2.Name = "b2"
        Me.b2.Size = New System.Drawing.Size(99, 38)
        Me.b2.TabIndex = 4
        Me.b2.Text = "SIMPAN"
        Me.b2.UseVisualStyleBackColor = False
        '
        'b1
        '
        Me.b1.BackColor = System.Drawing.Color.DarkGreen
        Me.b1.ForeColor = System.Drawing.Color.White
        Me.b1.Location = New System.Drawing.Point(36, 157)
        Me.b1.Margin = New System.Windows.Forms.Padding(2)
        Me.b1.Name = "b1"
        Me.b1.Size = New System.Drawing.Size(99, 38)
        Me.b1.TabIndex = 0
        Me.b1.Text = "TAMBAH"
        Me.b1.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(261, 137)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 15)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "ID ADMIN"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        't1
        '
        Me.t1.Location = New System.Drawing.Point(397, 135)
        Me.t1.Margin = New System.Windows.Forms.Padding(2)
        Me.t1.Name = "t1"
        Me.t1.Size = New System.Drawing.Size(229, 20)
        Me.t1.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(261, 174)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 15)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "NAMA ADMIN"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(261, 212)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(80, 15)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "PASSWORD"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(261, 249)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(64, 15)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "TELEPON"
        '
        't2
        '
        Me.t2.Location = New System.Drawing.Point(397, 174)
        Me.t2.Margin = New System.Windows.Forms.Padding(2)
        Me.t2.Name = "t2"
        Me.t2.Size = New System.Drawing.Size(229, 20)
        Me.t2.TabIndex = 8
        '
        't3
        '
        Me.t3.Location = New System.Drawing.Point(397, 210)
        Me.t3.Margin = New System.Windows.Forms.Padding(2)
        Me.t3.Name = "t3"
        Me.t3.Size = New System.Drawing.Size(229, 20)
        Me.t3.TabIndex = 12
        '
        't4
        '
        Me.t4.Location = New System.Drawing.Point(397, 247)
        Me.t4.Margin = New System.Windows.Forms.Padding(2)
        Me.t4.Name = "t4"
        Me.t4.Size = New System.Drawing.Size(229, 20)
        Me.t4.TabIndex = 13
        '
        'dgv
        '
        Me.dgv.BackgroundColor = System.Drawing.Color.YellowGreen
        Me.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv.Location = New System.Drawing.Point(259, 422)
        Me.dgv.Margin = New System.Windows.Forms.Padding(2)
        Me.dgv.Name = "dgv"
        Me.dgv.RowTemplate.Height = 28
        Me.dgv.Size = New System.Drawing.Size(437, 202)
        Me.dgv.TabIndex = 14
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Lime
        Me.Label5.Font = New System.Drawing.Font("Times New Roman", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(413, 327)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(126, 36)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "ADMIN"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(769, 702)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.dgv)
        Me.Controls.Add(Me.t4)
        Me.Controls.Add(Me.t3)
        Me.Controls.Add(Me.t2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.t1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.Panel1.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents b4 As System.Windows.Forms.Button
    Friend WithEvents b3 As System.Windows.Forms.Button
    Friend WithEvents b2 As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents t1 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents b1 As System.Windows.Forms.Button
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents b5 As System.Windows.Forms.Button
    Friend WithEvents t2 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents t3 As System.Windows.Forms.TextBox
    Friend WithEvents t4 As System.Windows.Forms.TextBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents dgv As System.Windows.Forms.DataGridView
    Friend WithEvents Label5 As System.Windows.Forms.Label

End Class
