<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        cmbGender = New ComboBox()
        Label1 = New Label()
        btnSave = New Button()
        txtLastName = New TextBox()
        txtFirstName = New TextBox()
        txtMiddleName = New TextBox()
        txtCourse = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtYear = New TextBox()
        Label5 = New Label()
        txtAddress = New TextBox()
        Label6 = New Label()
        txtAge = New TextBox()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        cmbCivilStatus = New ComboBox()
        Label10 = New Label()
        SuspendLayout()
        ' 
        ' cmbGender
        ' 
        cmbGender.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbGender.FormattingEnabled = True
        cmbGender.Location = New Point(143, 329)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(151, 35)
        cmbGender.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(12, 98)
        Label1.Name = "Label1"
        Label1.Size = New Size(101, 27)
        Label1.TabIndex = 1
        Label1.Text = "Last Name"
        ' 
        ' btnSave
        ' 
        btnSave.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSave.Location = New Point(296, 375)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(94, 39)
        btnSave.TabIndex = 2
        btnSave.Text = "save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' txtLastName
        ' 
        txtLastName.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLastName.Location = New Point(12, 128)
        txtLastName.Multiline = True
        txtLastName.Name = "txtLastName"
        txtLastName.PasswordChar = "*"c
        txtLastName.Size = New Size(251, 39)
        txtLastName.TabIndex = 3
        txtLastName.UseSystemPasswordChar = True
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtFirstName.Location = New Point(269, 128)
        txtFirstName.Multiline = True
        txtFirstName.Name = "txtFirstName"
        txtFirstName.PasswordChar = "*"c
        txtFirstName.Size = New Size(251, 39)
        txtFirstName.TabIndex = 4
        txtFirstName.UseSystemPasswordChar = True
        ' 
        ' txtMiddleName
        ' 
        txtMiddleName.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtMiddleName.Location = New Point(526, 128)
        txtMiddleName.Multiline = True
        txtMiddleName.Name = "txtMiddleName"
        txtMiddleName.PasswordChar = "*"c
        txtMiddleName.Size = New Size(262, 39)
        txtMiddleName.TabIndex = 5
        txtMiddleName.UseSystemPasswordChar = True
        ' 
        ' txtCourse
        ' 
        txtCourse.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCourse.Location = New Point(12, 231)
        txtCourse.Multiline = True
        txtCourse.Name = "txtCourse"
        txtCourse.PasswordChar = "*"c
        txtCourse.Size = New Size(102, 39)
        txtCourse.TabIndex = 6
        txtCourse.UseSystemPasswordChar = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(269, 98)
        Label2.Name = "Label2"
        Label2.Size = New Size(103, 27)
        Label2.TabIndex = 7
        Label2.Text = "First Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(526, 98)
        Label3.Name = "Label3"
        Label3.Size = New Size(122, 27)
        Label3.TabIndex = 8
        Label3.Text = "Middle Name"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(12, 201)
        Label4.Name = "Label4"
        Label4.Size = New Size(71, 27)
        Label4.TabIndex = 9
        Label4.Text = "Course"
        ' 
        ' txtYear
        ' 
        txtYear.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtYear.Location = New Point(120, 231)
        txtYear.Multiline = True
        txtYear.Name = "txtYear"
        txtYear.PasswordChar = "*"c
        txtYear.Size = New Size(102, 39)
        txtYear.TabIndex = 10
        txtYear.UseSystemPasswordChar = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(120, 201)
        Label5.Name = "Label5"
        Label5.Size = New Size(51, 27)
        Label5.TabIndex = 11
        Label5.Text = "Year"
        ' 
        ' txtAddress
        ' 
        txtAddress.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAddress.Location = New Point(228, 231)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.PasswordChar = "*"c
        txtAddress.Size = New Size(459, 39)
        txtAddress.TabIndex = 12
        txtAddress.UseSystemPasswordChar = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(228, 201)
        Label6.Name = "Label6"
        Label6.Size = New Size(79, 27)
        Label6.TabIndex = 13
        Label6.Text = "Address"
        ' 
        ' txtAge
        ' 
        txtAge.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAge.Location = New Point(693, 231)
        txtAge.Multiline = True
        txtAge.Name = "txtAge"
        txtAge.PasswordChar = "*"c
        txtAge.Size = New Size(95, 39)
        txtAge.TabIndex = 14
        txtAge.UseSystemPasswordChar = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(693, 201)
        Label7.Name = "Label7"
        Label7.Size = New Size(45, 27)
        Label7.TabIndex = 15
        Label7.Text = "Age"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(143, 299)
        Label8.Name = "Label8"
        Label8.Size = New Size(73, 27)
        Label8.TabIndex = 16
        Label8.Text = "Gender"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(398, 299)
        Label9.Name = "Label9"
        Label9.Size = New Size(104, 27)
        Label9.TabIndex = 17
        Label9.Text = "Civil Status"
        ' 
        ' cmbCivilStatus
        ' 
        cmbCivilStatus.Font = New Font("Arial Narrow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbCivilStatus.FormattingEnabled = True
        cmbCivilStatus.Location = New Point(398, 329)
        cmbCivilStatus.Name = "cmbCivilStatus"
        cmbCivilStatus.Size = New Size(151, 35)
        cmbCivilStatus.TabIndex = 18
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Arial", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(179, 38)
        Label10.Name = "Label10"
        Label10.Size = New Size(425, 40)
        Label10.TabIndex = 19
        Label10.Text = "STUDENT INFORMATION"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.GradientActiveCaption
        ClientSize = New Size(800, 450)
        Controls.Add(Label10)
        Controls.Add(cmbCivilStatus)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(txtAge)
        Controls.Add(Label6)
        Controls.Add(txtAddress)
        Controls.Add(Label5)
        Controls.Add(txtYear)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtCourse)
        Controls.Add(txtMiddleName)
        Controls.Add(txtFirstName)
        Controls.Add(txtLastName)
        Controls.Add(btnSave)
        Controls.Add(Label1)
        Controls.Add(cmbGender)
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cmbGender As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents txtCourse As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtYear As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtAge As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents cmbCivilStatus As ComboBox
    Friend WithEvents Label10 As Label
End Class
