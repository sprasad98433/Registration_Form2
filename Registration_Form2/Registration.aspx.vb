Imports System.Data.SqlClient

Public Class Registration
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub


    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        lblMessage.Text = ""
        lblMessage.ForeColor = Drawing.Color.Red

        'Server side Validation

        ' Name
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            lblMessage.Text = "Name is required"
            txtName.Focus()
            Exit Sub
        End If

        ' Email
        If String.IsNullOrWhiteSpace(txtEmail.Text) Then
            lblMessage.Text = "Email is required"
            txtEmail.Focus()
            Exit Sub
        End If

        Dim emailPattern As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"
        If Not Regex.IsMatch(txtEmail.Text.Trim(), emailPattern) Then
            lblMessage.Text = "Invalid email format"
            txtEmail.Focus()
            Exit Sub
        End If

        ' Phone
        If String.IsNullOrWhiteSpace(txtPhone.Text) OrElse
           txtPhone.Text.Length <> 10 OrElse
           Not IsNumeric(txtPhone.Text) Then
            lblMessage.Text = "Enter valid 10-digit phone number"
            txtPhone.Focus()
            Exit Sub
        End If

        ' Address
        If String.IsNullOrWhiteSpace(txtAddress.Text) Then
            lblMessage.Text = "Address is required"
            txtAddress.Focus()
            Exit Sub
        End If

        ' Gender
        If rblGender.SelectedIndex = -1 Then
            lblMessage.Text = "Please select gender"
            Exit Sub
        End If

        ' Password
        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            lblMessage.Text = "Password is required"
            txtPassword.Focus()
            Exit Sub
        End If

        If txtPassword.Text.Length < 6 Then
            lblMessage.Text = "Password must be at least 6 characters"
            txtPassword.Focus()
            Exit Sub
        End If

        ' Confirm Password
        If txtPassword.Text <> txtConfirmPassword.Text Then
            lblMessage.Text = "Password and Confirm Password do not match"
            txtConfirmPassword.Focus()
            Exit Sub
        End If

        '==============================
        ' DATABASE INSERT (SAFE ZONE)
        '==============================

        Dim conStr As String =
            "Data Source=SHAILLAP;Initial Catalog=RegistrationDB;Integrated Security=True"

        Using con As New SqlConnection(conStr)

            Dim qry As String = "
                INSERT INTO Users
                (Name, Email, Phone, Address, Gender, Password)
                VALUES
                (@Name, @Email, @Phone, @Address, @Gender, @Password)"

            Using cmd As New SqlCommand(qry, con)

                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim())
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim())
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim())
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim())
                cmd.Parameters.AddWithValue("@Gender", rblGender.SelectedValue)
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text) ' hash later

                con.Open()
                cmd.ExecuteNonQuery()

            End Using
        End Using

        lblMessage.ForeColor = Drawing.Color.Green
        lblMessage.Text = "Registration Successful"

        ' Clear fields
        txtName.Text = ""
        txtEmail.Text = ""
        txtPhone.Text = ""
        txtAddress.Text = ""
        rblGender.ClearSelection()
        txtPassword.Text = ""
        txtConfirmPassword.Text = ""
    End Sub
End Class