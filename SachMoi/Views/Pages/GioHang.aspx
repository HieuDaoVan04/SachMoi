<%@ Page Title="Gio Hang" Language="C#" MasterPageFile="~/Views/Masterpages/bookmaster.Master" AutoEventWireup="true" CodeBehind="GioHang.aspx.cs" Inherits="SachMoi.Views.Pages.GioHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .cart {
            width: 95%;
            background: white;
            border: 1px solid #e5e5e5;
            border-radius: 6px;
            margin-top: 20px;
            padding: 15px;
        }

        .cart-header, .cart-footer {
            display: flex;
            justify-content: space-between;
            padding: 10px 0;
            font-weight: bold;
            border-bottom: 1px solid #ddd;
        }

        .cart-item {
            display: flex;
            align-items: center;
             justify-content: space-between;
            padding: 10px 0;
            border-bottom: 1px solid #eee;
        }

            .cart-item img {
                width: 80px;
                height: 80px;
                object-fit: cover;
                border-radius: 4px;
            }

        .item-info {
            flex: 2;
            word-break: break-word;
            white-space: normal;
            padding-right: 10px;
             
   
        }

        .item-price,
        .item-qty,
        .item-total,
        .item-actions {
            flex: 1;
            text-align: center;
            display: flex;
            justify-content: center;
            align-items: center;
        }

            .item-qty input {
                width: 50px;
                text-align: center;
            }


        .btn-action {
            padding: 6px 10px;
            margin-top: 4px;
            background-color: crimson;
            color: white;
            border: none;
            border-radius: 4px;
            cursor: pointer;
        }

        .checkout-summary {
            text-align: right;
            margin-top: 15px;
            margin-right: 15px
        }

            .checkout-summary .total-amount {
                font-size: 18px;
                font-weight: bold;
                margin-bottom: 10px;
            }

        .btn-checkout {
            background-color: forestgreen;
            color: white;
            padding: 10px 20px;
            border: none;
            border-radius: 6px;
            font-size: 16px;
            cursor: pointer;
        }
    </style>

    <h2>🛒Giỏ hàng của bạn</h2>
    <div class="cart">
        <div class="cart-header">
            <span>Sản phẩm</span>
            <span>Đơn giá</span>
            <span>Số lượng</span>
            <span>Thành tiền</span>
            <span>Thao tác</span>
        </div>

        <asp:Repeater ID="rptGioHang" runat="server" OnItemCommand="rptGioHang_ItemCommand">
            <ItemTemplate>
                <div class="cart-item">

                    <div class="item-info">
                        <h4><%# Eval("TenSach") %></h4>
                    </div>
                    <div class="item-price">
                        <%# String.Format("{0:#,##0} VND", Eval("DonGia")) %>
                    </div>
                    <div class="item-qty">
                        <asp:TextBox ID="txtSoLuong" runat="server" Text='<%# Eval("SoLuong") %>' AutoPostBack="True" OnTextChanged="txtSoLuong_TextChanged" TextMode="Number" />
                    </div>
                    <div class="item-total">
                        <%# String.Format("{0:#,##0} VND", Eval("ThanhTien")) %>
                    </div>
                    <div class="item-actions">
                        <asp:Button ID="btnXoa" runat="server" Text="Xóa" CssClass="btn-action" CommandName="Xoa" CommandArgument='<%# Container.ItemIndex %>' />
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <div class="checkout-summary">
        <div class="total-amount">
            Tổng tiền:
            <asp:Label ID="lblTongTien" runat="server" />
        </div>
        <asp:Button ID="btnMuaHang" runat="server" Text="Mua hàng" CssClass="btn-checkout" OnClick="btnMuaHang_Click" />
    </div>

</asp:Content>
