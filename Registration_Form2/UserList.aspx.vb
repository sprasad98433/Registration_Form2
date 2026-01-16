Imports System.Data
Imports System.Data.SqlClient

Partial Class UserList
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindUsers()
        End If
    End Sub

    Private Sub BindUsers()

        Dim conStr As String =
            "Data Source=SHAILLAP;Initial Catalog=RegistrationDB;Integrated Security=True"

        Using con As New SqlConnection(conStr)

            Dim qry As String =
                "SELECT Id, Name, Email, Phone, Address, Gender FROM Users"

            Using da As New SqlDataAdapter(qry, con)
                Dim dt As New DataTable()
                da.Fill(dt)

                gvUsers.DataSource = dt
                gvUsers.DataBind()
            End Using

        End Using
    End Sub

End Class
