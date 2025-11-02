<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Sachbanchay.ascx.cs" Inherits="SachMoi.Views.Usercontrols.Sachbanchay" %>
<asp:Repeater ID="rptBanChay" runat="server">
    <HeaderTemplate>
        <h3>Sách bán chạy</h3>
        <ul class="sachbanchay-list">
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