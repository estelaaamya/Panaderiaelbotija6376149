<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Panaderiaelbotija6376149.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
                <br />
                ProductoID: 
        <asp:TextBox ID="txtId" runat="server"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
        <br /><br />

        Nombre: <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
        <br /><br />

                Tipo de Pan: 
        <asp:RadioButton ID="rbDulce" runat="server" GroupName="TipoPan" Text="Dulce" />
        <asp:RadioButton ID="rbSalado" runat="server" GroupName="TipoPan" Text="Salado" />
        <br /><br />

        Precio ($) : 
        <asp:TextBox ID="txtPrecio" runat="server"></asp:TextBox>
        <br /><br />

        Cantidad / Stock: 
        <asp:TextBox ID="txtStock" runat="server"></asp:TextBox>
        <br /><br />

        <asp:Button ID="btnNew" runat="server" Text="New" OnClick="btnNew_Click" />
        <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
        <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
        <asp:Button ID="btnShow" runat="server" Text="Show" OnClick="btnShow_Click" />
        <br /><br />

        <asp:Label ID="lblMensaje" runat="server" ForeColor="Red"></asp:Label>
        <br /><br />

        <asp:GridView ID="dgvProductos" runat="server" BackColor="White" BorderColor="#DEDFDE" BorderStyle="None" BorderWidth="1px" CellPadding="4" ForeColor="Black" GridLines="Vertical" Height="136px" Width="509px">
            <AlternatingRowStyle BackColor="White" />
            <FooterStyle BackColor="#CCCC99" />
            <HeaderStyle BackColor="#6B696B" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
            <RowStyle BackColor="#F7F7DE" />
            <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
            <SortedAscendingCellStyle BackColor="#FBFBF2" />
            <SortedAscendingHeaderStyle BackColor="#848384" />
            <SortedDescendingCellStyle BackColor="#EAEAD3" />
            <SortedDescendingHeaderStyle BackColor="#575357" />
                </asp:GridView>
            </center>
        </div>
    </form>
</body>
</html>
