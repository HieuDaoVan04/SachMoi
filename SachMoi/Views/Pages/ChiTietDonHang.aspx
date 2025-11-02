<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Masterpages/bookmaster.Master" AutoEventWireup="true" CodeBehind="ChiTietDonHang.aspx.cs" Inherits="SachMoi.Views.Pages.ChiTietDonHang" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .order-summary {
            margin-bottom: 20px;
        }

        .card-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
            gap: 20px;
        }

        .order-card {
            border: 1px solid #ccc;
            padding: 15px;
            border-radius: 8px;
            background-color: #fff;
            box-shadow: 2px 2px 10px rgba(0,0,0,0.05);
            display: flex;
            flex-direction: column;
            align-items: center;
        }

        .order-card img {
            width: 120px;
            height: 160px;
            object-fit: cover;
            border-radius: 4px;
            margin-bottom: 10px;
        }

        .order-card h4 {
            margin: 0;
            font-size: 18px;
            text-align: center;
            color: #2c3e50;
        }

        .order-card p {
            margin: 4px 0;
            text-align: center;
        }
      
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>CHI TIẾT ĐƠN HÀNG</h2>

    <div class="order-summary">
        <p><strong>Mã đơn hàng:</strong> <asp:Label ID="lblSdh" runat="server" /></p>
        <p><strong>Ngày đặt:</strong> <asp:Label ID="lblNgayDat" runat="server" /></p>
        <p><strong>Tổng tiền:</strong> <asp:Label ID="lblTriGia" runat="server" /> VND</p>
    </div>

    <div class="card-grid">
        <asp:Repeater ID="rptChiTiet" runat="server">
            <ItemTemplate>
                <div class="order-card">
                    <img src='<%# ResolveUrl("~/Assets/Images/Upload/" + Eval("Hinh_minh_hoa")+ ".jpg") %>' alt="Ảnh sách" />
                    <h4><%# Eval("Ten_sach") %></h4>
                    <p><strong>Đơn giá:</strong> <%# String.Format("{0:#,##0} VND", Eval("Don_gia")) %></p>
                    <p><strong>Số lượng:</strong> <%# Eval("So_luong") %></p>
                    <p><strong>Thành tiền:</strong> <%# String.Format("{0:#,##0} VND", Eval("Thanh_tien")) %></p>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

</asp:Content>
