<%@ Page Title="Dang Nhap" Language="C#" MasterPageFile="~/Views/Masterpages/bookmaster.Master" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="SachMoi.Views.Pages.DangNhap" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-table {
    margin-top: 20px;
    border-collapse: collapse;
}

.form-table td {
    padding: 8px 10px;
}

input[type="text"], input[type="password"] {
    width: 250px;
    padding: 5px;
}

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <h2>Đăng nhập</h2>

    <table class="form-table">
        <tr>
            <td>Tên đăng nhập:</td>
            <td><asp:TextBox ID="txtTenDangNhap" runat="server" /></td>
          
        </tr>
        <tr>
            <td>Mật khẩu:</td>
            <td><asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" /></td>
        </tr>
        <tr>
            <td></td>
            <td><asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" OnClick="btnDangNhap_Click" /></td>
        </tr>
    </table>

    <asp:Label ID="lblThongBao" runat="server" ForeColor="Red" />
</asp:Content>
