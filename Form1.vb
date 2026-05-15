Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles submit.Click
        Dim errProvider As New ErrorProvider()

        errProvider.Clear()

        If String.IsNullOrWhiteSpace(firstname.Text) Then

            errProvider.SetError(firstname, "First Name is Required!")


        ElseIf String.IsNullOrWhiteSpace(lastname.Text) Then

            errProvider.SetError(lastname, "Last Name is Required!")


        ElseIf String.IsNullOrWhiteSpace(password.Text) Then

            errProvider.SetError(password, "Password is Required!")


        ElseIf country.SelectedIndex = -1 Then

            errProvider.SetError(country, "Please Select a Country!")


        ElseIf Not male.Checked And Not female.Checked And Not others.Checked Then

            errProvider.SetError(others, "Please Select a Gender!")


        ElseIf rememberMe.Checked = False Then

            errProvider.SetError(rememberMe, "You Must Agree to the Terms and Conditions!")

        Else

            MessageBox.Show("Registration Successful!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

        End If

    End Sub

    Private Sub clear_Click(sender As Object, e As EventArgs) Handles clear.Click
        firstname.Text = ""
        lastname.Text = ""
        email.Text = ""
        password.Text = ""
        country.SelectedIndex = -1
        rememberMe.Checked = False
        male.Checked = False
        female.Checked = False
        others.Checked = False
    End Sub
End Class
