<%@ Page Title="Facturas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Facturas.aspx.cs" Inherits="P2ASPNet.Facturas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<h2>Listado de Facturas</h2>

<asp:GridView ID="gvFacturas" runat="server" 
    DataSourceID="dsFacturas" BorderStyle="Solid" BorderWidth="1px"
    AutoGenerateColumns="False" AllowPaging="True" BackColor="White" BorderColor="#999999" CellPadding="3" ForeColor="Black" GridLines="Vertical">

    <AlternatingRowStyle BackColor="#CCCCCC" />

    <Columns>
        <asp:BoundField DataField="idFactura" HeaderText="Factura" />
        <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
        <asp:BoundField DataField="fecha" HeaderText="Fecha" />
        <asp:BoundField DataField="Total" HeaderText="Total" />
    </Columns>

    <FooterStyle BackColor="#CCCCCC" />
    <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
    <SortedAscendingCellStyle BackColor="#F1F1F1" />
    <SortedAscendingHeaderStyle BackColor="#808080" />
    <SortedDescendingCellStyle BackColor="#CAC9C9" />
    <SortedDescendingHeaderStyle BackColor="#383838" />

</asp:GridView>

    <h3>Buscar Factura</h3>

<asp:TextBox ID="txtIdFactura" runat="server" Width="100"></asp:TextBox>
<asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />

<br /><br />


<asp:Label ID="lblCliente" runat="server"></asp:Label><br />
<asp:Label ID="lblFecha" runat="server"></asp:Label><br />
<asp:Label ID="lblTotal" runat="server" Font-Bold="true"></asp:Label>

<br /><br />


<asp:GridView ID="gvDetalleFactura" runat="server" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical">
    <AlternatingRowStyle BackColor="#CCCCCC" />
    <FooterStyle BackColor="#CCCCCC" />
    <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
    <SortedAscendingCellStyle BackColor="#F1F1F1" />
    <SortedAscendingHeaderStyle BackColor="#808080" />
    <SortedDescendingCellStyle BackColor="#CAC9C9" />
    <SortedDescendingHeaderStyle BackColor="#383838" />
    </asp:GridView>

<asp:SqlDataSource ID="dsFacturas" runat="server"
    ConnectionString="<%$ ConnectionStrings:ConexionDB %>"
    SelectCommand="
    SELECT 
    f.idFactura,
    c.nombre AS Cliente,
    f.fecha,
    SUM(d.subtotal) AS Total
FROM Factura f
INNER JOIN Cliente c ON f.idCliente = c.idCliente
INNER JOIN DetalleFactura d ON f.idFactura = d.idFactura
GROUP BY f.idFactura, c.nombre, f.fecha
ORDER BY f.idFactura DESC">
</asp:SqlDataSource>

</asp:Content>