<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Giohang.ascx.cs" Inherits="SachMoi.Views.Usercontrols.Giohang" %>
<link href="../../Assets/css/Giohang.css" rel="stylesheet" />
<div class="gio-hang-box">
    <h2>
        <img src="../../Assets/Images/Giohang.gif" />
        Giỏ Hàng </h2>
    <p>
        Giỏ hàng:
        <asp:Label ID="lblSoLuong" runat="server" />
        cuốn
        <br />
        Tổng tiền:
        <asp:Label ID="lblTongTien" runat="server" />
        VND
        <br />
        Đơn hàng đã đặt:
        <asp:Label ID="lblSoDonHang" runat="server" />
        đơn
    </p>

    <p>
        <a href='<%= ResolveUrl("~/Views/Pages/Giohang.aspx") %>'>Xem giỏ hàng</a>
        <a href='<%= ResolveUrl("~/Views/Pages/LichSuDon.aspx") %>'>DH Đã Đặt </a>

    </p>
</div>
