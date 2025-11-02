<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Menu.ascx.cs" Inherits="SachMoi.Menu" %>
<link href="../../Assets/css/Menu.css" rel="stylesheet" />

<nav class="navbar">
    <ul class="menu-left">
        <li>
            <asp:HyperLink ID="lnkHome" runat="server" NavigateUrl="~/Views/Pages/Index.aspx" Text="Trang chủ" /></li>
        <li>
            <asp:HyperLink ID="lnkAbout" runat="server" NavigateUrl="~/GioiThieu.aspx" Text="Giới thiệu" /></li>
    </ul>
    
   


    <ul class="menu-right">
        <li>
            <asp:HyperLink ID="lnkRegister" runat="server" NavigateUrl="~/Views/Pages/DangKy.aspx" Text="Đăng ký" /></li>
        <li>
            <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="~/Views/Pages/DangNhap.aspx" Text="Đăng nhập" /></li>
        <li>
            <asp:HyperLink ID="lnkAccount" runat="server" NavigateUrl="~/Views/Pages/TaiKhoan.aspx" Text="Tài khoản" Visible="false" />
        </li>
        <li>
            <asp:LinkButton ID="btnLogout" runat="server" Text="Đăng xuất" OnClick="btnLogout_Click" Visible="false" CssClass="logout-button" />
        </li>
    </ul>
</nav>
