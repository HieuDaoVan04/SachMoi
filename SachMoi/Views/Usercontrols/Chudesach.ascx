<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Chudesach.ascx.cs" Inherits="SachMoi.Chudesach" %>
<h3 style="text-align:center ; background-color:forestgreen; color: white; ">CHU DE SACH</h3>
<asp:Repeater ID="rptChuDe" runat="server">
    <HeaderTemplate>
        <ul class="chude-list" >
    </HeaderTemplate>
    <ItemTemplate>
        <li>
            <img src="../../Assets/Images/muitendo.gif" /> <a href='<%# ResolveUrl("~/Views/Pages/Sachtheochude.aspx?mcd=" + Eval("Mcd")) %>'><%# Eval("Ten_chu_de") %></a>

        </li>
    </ItemTemplate>
    <FooterTemplate>
        </ul>
    </FooterTemplate>
</asp:Repeater>