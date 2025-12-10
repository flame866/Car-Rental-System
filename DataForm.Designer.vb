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
        Me.cbCarList = New System.Windows.Forms.ComboBox()
        Me.btnToRenterInfo = New System.Windows.Forms.Button()
        Me.carList = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cbCarList
        '
        Me.cbCarList.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.0!)
        Me.cbCarList.FormattingEnabled = True
        Me.cbCarList.Items.AddRange(New Object() {"FERRARI", "LAMBORGHINI", "CIVIC", "VIOS", "INNOVA"})
        Me.cbCarList.Location = New System.Drawing.Point(237, 136)
        Me.cbCarList.Name = "cbCarList"
        Me.cbCarList.Size = New System.Drawing.Size(294, 46)
        Me.cbCarList.TabIndex = 2
        '
        'btnToRenterInfo
        '
        Me.btnToRenterInfo.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToRenterInfo.Location = New System.Drawing.Point(645, 403)
        Me.btnToRenterInfo.Name = "btnToRenterInfo"
        Me.btnToRenterInfo.Size = New System.Drawing.Size(143, 35)
        Me.btnToRenterInfo.TabIndex = 3
        Me.btnToRenterInfo.Text = "NEXT =>"
        Me.btnToRenterInfo.UseVisualStyleBackColor = True
        '
        'carList
        '
        Me.carList.AutoSize = True
        Me.carList.BackColor = System.Drawing.Color.White
        Me.carList.Font = New System.Drawing.Font("Century Gothic", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.carList.ForeColor = System.Drawing.Color.Black
        Me.carList.Location = New System.Drawing.Point(185, 71)
        Me.carList.Name = "carList"
        Me.carList.Size = New System.Drawing.Size(423, 49)
        Me.carList.TabIndex = 4
        Me.carList.Text = "List of Cars Available"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.Car_Rental_System.My.Resources.Resources.Download_premium_image_of_Abstract_grayish_background_illustration_by_Aum_about_silver_texture__silver_brush__white_glossy_silver__abstract__and_silver_stroke_2338305
        Me.PictureBox2.Location = New System.Drawing.Point(-2, -2)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(804, 454)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 1
        Me.PictureBox2.TabStop = False
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(12, 403)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(143, 35)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "<= BACK"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'DataForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.carList)
        Me.Controls.Add(Me.btnToRenterInfo)
        Me.Controls.Add(Me.cbCarList)
        Me.Controls.Add(Me.PictureBox2)
        Me.Name = "DataForm"
        Me.Text = "DataForm"
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents cbCarList As ComboBox
    Friend WithEvents btnToRenterInfo As Button
    Friend WithEvents carList As Label
    Friend WithEvents Button1 As Button
End Class
