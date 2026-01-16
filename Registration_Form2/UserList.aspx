<%@ Page Language="VB"
    AutoEventWireup="false"
    MasterPageFile="~/Site.Master"
    CodeFile="UserList.aspx.vb" Inherits="UserList" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <h3>Registered Users</h3>

    <asp:GridView ID="gvUsers"
        runat="server"
        AutoGenerateColumns="False"
        BorderWidth="1"
        CellPadding="5"
        Width="100%">

        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" />
            <asp:BoundField DataField="Name" HeaderText="Name" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="Phone" HeaderText="Phone" />
            <asp:BoundField DataField="Address" HeaderText="Address" />
            <asp:BoundField DataField="Gender" HeaderText="Gender" />
        </Columns>

    </asp:GridView>

</asp:Content>
