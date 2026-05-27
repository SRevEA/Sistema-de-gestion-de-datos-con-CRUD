<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="P2ASPNet.WebForm1" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">


<asp:TextBox ID="txtUsuario" runat="server" Placeholder="Usuario"></asp:TextBox>
<asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
<asp:Button ID="btnLogin" runat="server" Text="Ingresar" OnClick="btnLogin_Click" />
<asp:Label ID="lblMensaje" runat="server"></asp:Label>
<asp:Button ID="btnIrRegistro" runat="server" Text="Registrarse" PostBackUrl="~/Registro.aspx" />
</asp:Content>