<%@ Page Title="Thanh Toan" Language="C#" MasterPageFile="~/Views/Masterpages/bookmaster.Master" AutoEventWireup="true" CodeBehind="XacNhanDonHang.aspx.cs" Inherits="SachMoi.Views.Pages.XacNhanDonHang" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .cart-container {
            display: flex;
            flex-direction: column;
            gap: 16px;
            margin-top: 20px;
        }

        .cart-item {
            display: flex;
            align-items: center;
            border: 1px solid #ccc;
            border-radius: 8px;
            padding: 10px;
            background-color: #fff;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        .cart-item img {
            width: 100px;
            height: auto;
            margin-right: 20px;
        }

        .cart-info {
            flex: 1;
        }

        .cart-info h4 {
            margin: 0 0 8px;
        }

        .cart-actions {
            margin-top: 20px;
            text-align: right;
        }

        .btn-mua {
            padding: 8px 16px;
            background-color: forestgreen;
            color: white;
            border: none;
            border-radius: 4px;
            font-weight: bold;
            cursor: pointer;
        }

        .btn-mua:hover {
            background-color: darkgreen;
        }

        .total-summary {
            font-size: 18px;
            font-weight: bold;
            margin-top: 10px;
            color: darkred;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>XÁC NHẬN ĐƠN HÀNG</h2>

    <asp:Repeater ID="rptGioHang" runat="server">
        <ItemTemplate>
            <div class="cart-item">
          
                <div class="cart-info">
                    <h4><%# Eval("TenSach") %></h4>
                    <p>Đơn giá: <%# Eval("DonGia", "{0:#,##0} VND") %></p>
                    <p>Số lượng: <%# Eval("SoLuong") %></p>
                    <p>Thành tiền: <%# Eval("ThanhTien", "{0:#,##0} VND") %></p>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <div class="total-summary">
        Tổng tiền: <asp:Label ID="lblTongTien" runat="server" />
    </div>

    <div class="cart-actions">
        <asp:Button ID="btnDatHang" runat="server" Text="Xác nhận đặt hàng" CssClass="btn-mua" OnClick="btnDatHang_Click" />
    </div>

    <asp:Label ID="lblThongBao" runat="server" ForeColor="Green" />
</asp:Content>