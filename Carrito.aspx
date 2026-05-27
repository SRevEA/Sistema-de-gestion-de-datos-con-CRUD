<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Carrito.aspx.cs" Inherits="P2ASPNet.Carrito" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<h2>Carrito de Compras</h2>


<asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="False" DataKeyNames="idProducto" OnRowCommand="gvProductos_RowCommand">
    <Columns>
        <asp:BoundField DataField="nombre" HeaderText="Producto" />
        <asp:BoundField DataField="precio" HeaderText="Precio" />

        <asp:TemplateField HeaderText="Cantidad">
            <ItemTemplate>
                <asp:TextBox ID="txtCantidad" runat="server" Text="1" Width="50"></asp:TextBox>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:ButtonField Text="Agregar" CommandName="Agregar" />
    </Columns>
</asp:GridView>

<br />


<asp:GridView ID="gvCarrito" runat="server" AutoGenerateColumns="False">
    <Columns>
        <asp:BoundField DataField="nombre" HeaderText="Producto" />
        <asp:BoundField DataField="precio" HeaderText="Precio" />
        <asp:BoundField DataField="cantidad" HeaderText="Cantidad" />
        <asp:BoundField DataField="subtotal" HeaderText="Subtotal" />
    </Columns>
</asp:GridView>

<br />

<asp:Label ID="lblTotal" runat="server" Font-Bold="true"></asp:Label>

<br /><br />

<asp:Button ID="btnFinalizar" runat="server" Text="Finalizar Compra" OnClick="btnFinalizar_Click" />

    </asp:Content>