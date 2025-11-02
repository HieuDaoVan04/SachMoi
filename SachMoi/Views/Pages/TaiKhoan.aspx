<%@ Page Title="Tai Khoan" Language="C#" MasterPageFile="~/Views/Masterpages/bookmaster.Master" AutoEventWireup="true" CodeBehind="TaiKhoan.aspx.cs" Inherits="SachMoi.Views.Pages.TaiKhoan" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .info-table {
            width: 100%;
            max-width: 500px;
            border-collapse: collapse;
        }

            .info-table td {
                padding: 6px 10px;
                font-size: 14px;
            }

        .logout-button {
            display: inline-block;
            background-color: #d84315;
            color: white;
            padding: 8px 16px;
            text-decoration: none;
            border: none;
            border-radius: 4px;
        }

            .logout-button:hover {
                background-color: #b71c1c;
            }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Xin chào,
        <asp:Label ID="lblTen" runat="server" />!</h2>
    
    <table class="info-table">
        <tr>
            <td><strong>Họ tên:</strong></td>
            <td>
                <asp:Label ID="lblHoTen" runat="server" /></td>
        </tr>
        <tr>
            <td><strong>Email:</strong></td>
            <td>
                <asp:Label ID="lblEmail" runat="server" /></td>
        </tr>
        <tr>
            <td><strong>SĐT:</strong></td>
            <td>
                <asp:Label ID="lblDienThoai" runat="server" /></td>
        </tr>
    </table>

    <br />
    <asp:LinkButton ID="btnDangXuat" runat="server" Text="Đăng xuất" OnClick="btnDangXuat_Click" CssClass="logout-button" />
</asp:Content>
