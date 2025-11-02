<%@ Page Title="DangKy" Language="C#" MasterPageFile="~/Views/Masterpages/bookmaster.Master" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="SachMoi.Views.Pages.DangKy" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-table {
    border-collapse: collapse;
    margin-top: 20px;
}

.form-table td {
    padding: 8px 10px;
}

input[type="text"], input[type="password"], input[type="email"] {
    width: 250px;
    padding: 5px;
}

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Đăng ký tài khoản</h2>
    <table class="form-table">
        <tr><td>Tên đăng nhập:</td>
            <td><asp:TextBox ID="txtTenDangNhap" runat="server" /></td>
        </tr>
        <tr><td>Mật khẩu:</td>
            <td><asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" /></td>
        </tr>
        <tr><td>Họ tên:</td>
            <td><asp:TextBox ID="txtHoTen" runat="server" /></td>
        </tr>
        <tr><td>Email:</td>
            <td><asp:TextBox ID="txtEmail" runat="server" TextMode="Email" /></td>
        </tr>
        <tr><td>Điện thoại:</td>
            <td><asp:TextBox ID="txtDienThoai" runat="server" TextMode="Number" /></td>
        </tr>
        <tr><td></td>
            <td>
                <asp:Button ID="btnDangKy" runat="server" Text="Đăng ký" OnClick="btnDangKy_Click" />
            </td>
        </tr>
    </table>
    <asp:Label ID="lblThongBao" runat="server" ForeColor="Red" />
</asp:Content>
