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
        firstname = New TextBox()
        Label1 = New Label()
        lastname = New TextBox()
        email = New TextBox()
        password = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        country = New ComboBox()
        Label5 = New Label()
        male = New RadioButton()
        female = New RadioButton()
        others = New RadioButton()
        rememberMe = New CheckBox()
        submit = New Button()
        clear = New Button()
        SuspendLayout()
        ' 
        ' firstname
        ' 
        firstname.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        firstname.Location = New Point(296, 32)
        firstname.Name = "firstname"
        firstname.Size = New Size(245, 30)
        firstname.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(216, 40)
        Label1.Name = "Label1"
        Label1.Size = New Size(80, 20)
        Label1.TabIndex = 4
        Label1.Text = "Firstname: "
        ' 
        ' lastname
        ' 
        lastname.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lastname.Location = New Point(296, 88)
        lastname.Name = "lastname"
        lastname.Size = New Size(245, 30)
        lastname.TabIndex = 5
        ' 
        ' email
        ' 
        email.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        email.Location = New Point(296, 144)
        email.Name = "email"
        email.Size = New Size(245, 30)
        email.TabIndex = 6
        ' 
        ' password
        ' 
        password.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        password.Location = New Point(296, 200)
        password.Name = "password"
        password.PasswordChar = "*"c
        password.Size = New Size(245, 30)
        password.TabIndex = 7
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(216, 96)
        Label2.Name = "Label2"
        Label2.Size = New Size(79, 20)
        Label2.TabIndex = 8
        Label2.Text = "Lastname: "
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(232, 152)
        Label3.Name = "Label3"
        Label3.Size = New Size(53, 20)
        Label3.TabIndex = 9
        Label3.Text = "Email: "
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(208, 208)
        Label4.Name = "Label4"
        Label4.Size = New Size(77, 20)
        Label4.TabIndex = 10
        Label4.Text = "Password: "
        ' 
        ' country
        ' 
        country.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        country.FormattingEnabled = True
        country.Items.AddRange(New Object() {"Philippines ", "Japan", "Korea", "Vietnam", "Singapore"})
        country.Location = New Point(296, 256)
        country.Name = "country"
        country.Size = New Size(248, 31)
        country.TabIndex = 11
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(208, 264)
        Label5.Name = "Label5"
        Label5.Size = New Size(60, 20)
        Label5.TabIndex = 12
        Label5.Text = "Country"
        ' 
        ' male
        ' 
        male.AutoSize = True
        male.Location = New Point(296, 304)
        male.Name = "male"
        male.Size = New Size(63, 24)
        male.TabIndex = 13
        male.TabStop = True
        male.Text = "Male"
        male.UseVisualStyleBackColor = True
        ' 
        ' female
        ' 
        female.AutoSize = True
        female.Location = New Point(376, 304)
        female.Name = "female"
        female.Size = New Size(78, 24)
        female.TabIndex = 14
        female.TabStop = True
        female.Text = "Female"
        female.UseVisualStyleBackColor = True
        ' 
        ' others
        ' 
        others.AutoSize = True
        others.Location = New Point(472, 304)
        others.Name = "others"
        others.Size = New Size(73, 24)
        others.TabIndex = 15
        others.TabStop = True
        others.Text = "Others"
        others.UseVisualStyleBackColor = True
        ' 
        ' rememberMe
        ' 
        rememberMe.AutoSize = True
        rememberMe.Location = New Point(296, 344)
        rememberMe.Name = "rememberMe"
        rememberMe.Size = New Size(136, 24)
        rememberMe.TabIndex = 16
        rememberMe.Text = "Remember me?"
        rememberMe.UseVisualStyleBackColor = True
        ' 
        ' submit
        ' 
        submit.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        submit.Location = New Point(296, 376)
        submit.Name = "submit"
        submit.Size = New Size(248, 29)
        submit.TabIndex = 17
        submit.Text = "Submit"
        submit.UseVisualStyleBackColor = True
        ' 
        ' clear
        ' 
        clear.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        clear.Location = New Point(296, 424)
        clear.Name = "clear"
        clear.Size = New Size(248, 29)
        clear.TabIndex = 18
        clear.Text = "Clear"
        clear.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(836, 464)
        Controls.Add(clear)
        Controls.Add(submit)
        Controls.Add(rememberMe)
        Controls.Add(others)
        Controls.Add(female)
        Controls.Add(male)
        Controls.Add(Label5)
        Controls.Add(country)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(password)
        Controls.Add(email)
        Controls.Add(lastname)
        Controls.Add(Label1)
        Controls.Add(firstname)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents firstname As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lastname As TextBox
    Friend WithEvents email As TextBox
    Friend WithEvents password As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents country As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents male As RadioButton
    Friend WithEvents female As RadioButton
    Friend WithEvents others As RadioButton
    Friend WithEvents rememberMe As CheckBox
    Friend WithEvents submit As Button
    Friend WithEvents clear As Button

End Class
