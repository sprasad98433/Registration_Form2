<%@ Page Language="VB"
    AutoEventWireup="false"
    MasterPageFile="~/Site.Master"
    CodeFile="Registration.aspx.vb"
    Inherits="Registration" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

   <h3>Registration Page</h3>

<table cellpadding="5">
    
    <tr>
        <td>Name:</td>
        <td>
            <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
        </td>
    </tr>

    
    <tr>
        <td>Email:</td>
        <td>
            <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
        </td>
    </tr>

    
    <tr>
        <td>Phone Number:</td>
        <td>
            <asp:TextBox ID="txtPhone" runat="server" MaxLength="10"></asp:TextBox>
        </td>
    </tr>

  
    <tr>
        <td>Address:</td>
        <td>
            <asp:TextBox ID="txtAddress"
                runat="server"
                TextMode="MultiLine"
                Rows="3"
                Columns="25"></asp:TextBox>
        </td>
    </tr>

    
    <tr>
        <td>Gender:</td>
        <td>
            <asp:RadioButtonList ID="rblGender" runat="server" RepeatDirection="Horizontal">
                <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
            </asp:RadioButtonList>
        </td>
    </tr>

    
    <tr>
        <td>Password:</td>
        <td>
            <asp:TextBox ID="txtPassword"
                runat="server"
                TextMode="Password"></asp:TextBox>
        </td>
    </tr>

    
    <tr>
        <td>Confirm Password:</td>
        <td>
            <asp:TextBox ID="txtConfirmPassword"
                runat="server"
                TextMode="Password"></asp:TextBox>
        </td>
    </tr>

    
    <tr>
        <td></td>
        <td>
            <asp:Button ID="btnSubmit"
                runat="server"
                Text="Register"
                OnClientClick="return validateForm();" />
        </td>
    </tr>

   
    <tr>
        <td></td>
        <td>
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </td>
    </tr>
</table>


    <script type="text/javascript">
        function validateForm() {

            const name = document.getElementById('<%= txtName.ClientID %>').value.trim();
            const email = document.getElementById('<%= txtEmail.ClientID %>').value.trim();
            const phone = document.getElementById('<%= txtPhone.ClientID %>').value.trim();
            const address = document.getElementById('<%= txtAddress.ClientID %>').value.trim();
            const password = document.getElementById('<%= txtPassword.ClientID %>').value;
            const confirmPassword = document.getElementById('<%= txtConfirmPassword.ClientID %>').value;




        if (name === "") {
            alert("Name is required");
        return false;
        }

        if (email === "") {
            alert("Email is required");
        return false;
        }

        var emailPattern = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;
        if (!emailPattern.test(email)) {
            alert("Invalid email format");
        return false;
        }

        if (phone === "" || phone.length !== 10 || isNaN(phone)) {
            alert("Enter valid 10-digit phone number");
        return false;
        }

        if (address === "") {
            alert("Address is required");
        return false;
        }

        if (password.length < 6) {
            alert("Password must be at least 6 characters");
        return false;
        }

        if (password !== confirmPassword) {
            alert("Password and Confirm Password do not match");
        return false;
        }

        return true; 
    }
    </script>



</asp:Content>

