<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="Panaderiaelbotija6376149.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="formulario">
            <h2>Mantenimiento de Empleados</h2>
            
            <div class="campo">
                <label>Empleado ID:</label>
                <asp:TextBox ID="txtIdEmp" runat="server"></asp:TextBox>
            </div>
            
            <div class="campo">
                <label>Nombre Completo:</label>
                <asp:TextBox ID="txtNombreEmp" runat="server"></asp:TextBox>
            </div>
            
            <div class="campo">
                <label>Género:</label>
                <asp:DropDownList ID="ddlGeneroEmp" runat="server">
                    <asp:ListItem Text="Seleccione..." Value="" />
                    <asp:ListItem Text="Masculino" Value="Masculino" />
                    <asp:ListItem Text="Femenino" Value="Femenino" />
                </asp:DropDownList>
            </div>
            
            <div class="campo">
                <label>Teléfono:</label>
                <asp:TextBox ID="txtTelefonoEmp" runat="server"></asp:TextBox>
            </div>
            
            <div class="campo">
                <label>Cargo:</label>
                <asp:TextBox ID="txtCargoEmp" runat="server"></asp:TextBox>
            </div>

            <div class="botones">
                <asp:Button ID="btnNewEmp" runat="server" Text="New" OnClick="btnNewEmp_Click" />
                <asp:Button ID="btnSaveEmp" runat="server" Text="Save" OnClick="btnSaveEmp_Click" />
                <asp:Button ID="btnUpdateEmp" runat="server" Text="Update" OnClick="btnUpdateEmp_Click" />
                <asp:Button ID="btnDeleteEmp" runat="server" Text="Delete" OnClick="btnDeleteEmp_Click" />
                <asp:Button ID="btnShowEmp" runat="server" Text="Show" OnClick="btnShowEmp_Click" />
                <asp:Button ID="btnSearchEmp" runat="server" Text="Search" OnClick="btnSearchEmp_Click" />
            </div>

            <div style="margin-top:15px; text-align:center;">
                <asp:Label ID="lblMensajeEmp" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
            </div>
        </div>

        <div class="tabla-seccion">
            <h3>Lista de Empleados</h3>
            <asp:GridView ID="dgvEmpleados" runat="server" CellPadding="2" BackColor="LightGoldenrodYellow" BorderColor="Tan" BorderWidth="1px" ForeColor="Black" GridLines="None" Width="704px">
                <AlternatingRowStyle BackColor="PaleGoldenrod" />
                <FooterStyle BackColor="Tan" />
                <HeaderStyle BackColor="Tan" Font-Bold="True" />
                <PagerStyle BackColor="PaleGoldenrod" ForeColor="DarkSlateBlue" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="DarkSlateBlue" ForeColor="GhostWhite" />
                <SortedAscendingCellStyle BackColor="#FAFAE7" />
                <SortedAscendingHeaderStyle BackColor="#DAC09E" />
                <SortedDescendingCellStyle BackColor="#E1DB9C" />
                <SortedDescendingHeaderStyle BackColor="#C2A47B" />
            </asp:GridView>
        </div>
    </form>
</body>
</html>
