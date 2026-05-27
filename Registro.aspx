<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="P2ASPNet.Registro" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
<h2>Registro de Usuario</h2>

<asp:Label Text="Nombre:" runat="server" />
<asp:TextBox ID="txtNombre" runat="server" /><br />

<asp:Label Text="Usuario:" runat="server" />
<asp:TextBox ID="txtUsuario" runat="server" /><br />

<asp:Label Text="Password:" runat="server" />
<asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /><br />

<asp:Label Text="Tipo de Usuario:" runat="server" />
<asp:DropDownList ID="ddlTipo" runat="server">
    <asp:ListItem Text="Cliente" Value="cliente" />
    <asp:ListItem Text="Empleado" Value="empleado" />
</asp:DropDownList><br /><br />

<asp:Button ID="btnRegistrar" runat="server" Text="Registrar" OnClick="btnRegistrar_Click" />

<br />
<asp:Label ID="lblMensaje" runat="server" ForeColor="Green" />

</asp:Content>