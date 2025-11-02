<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SachMoi.ascx.cs" Inherits="SachMoi.Views.Usercontrols.SachMoi" %>

<link href="../../Assets/css/SachMoi.css" rel="stylesheet" />
<asp:Repeater ID="rptSachMoi" runat="server">
    <HeaderTemplate>
        <ul class="sachmoi-list">
    </HeaderTemplate>
    <ItemTemplate>
        <li>
            <a href='<%# ResolveUrl("~/Views/Pages/Chitietsach.aspx?ms=" + Eval("Ms")) %>'>
    <%# Eval("Ten_sach") %>
</a>
        </li>
    </ItemTemplate>
    <FooterTemplate>
        </ul>
    </FooterTemplate>
</asp:Repeater>