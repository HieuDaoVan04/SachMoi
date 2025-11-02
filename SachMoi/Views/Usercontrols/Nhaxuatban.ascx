<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Nhaxuatban.ascx.cs" Inherits="SachMoi.Views.Usercontrols.Nhaxuatban" %>
<h3 style="text-align:center ; background-color:forestgreen;color: white; ">NHA XUAT BAN</h3>
<ul class="chude-list">
    <asp:Repeater ID="rptNXB" runat="server">
        <ItemTemplate>
            <li>
                <img src="../../Assets/Images/muitendo.gif" /> <a href='<%# ResolveUrl("~/Views/Pages/Sachtheonxb.aspx?mnxb=" + Eval("Mnxb")) %>'>
                    <%# Eval("Ten_nha_xuat_ban") %>
                </a>
            </li>
        </ItemTemplate>
    </asp:Repeater>
</ul>