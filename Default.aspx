<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="P2ASPNet._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

      <asp:Repeater ID="rpProductos" runat="server" DataSourceID="dsProductos">
    <ItemTemplate>
        <div style="border:1px solid #ccc; padding:10px; margin:10px;">
            <h3><%# Eval("nombre") %></h3>
             <p><%# Eval("descripcion") %></p>
        </div>
    </ItemTemplate>
</asp:Repeater>

    <asp:SqlDataSource ID="dsProductos" runat="server"
    ConnectionString="<%$ ConnectionStrings:ConexionDB %>"
    SelectCommand="SELECT * FROM dbo.Producto">
</asp:SqlDataSource>

</asp:Content>
