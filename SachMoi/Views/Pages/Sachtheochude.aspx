<%@ Page Title="Sach Theo Chu De" Language="C#" MasterPageFile="~/Views/Masterpages/bookmaster.Master" AutoEventWireup="true" CodeBehind="Sachtheochude.aspx.cs" Inherits="SachMoi.Views.Pages.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .grid-container {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
            gap: 20px;
            margin-top: 20px;
        }

        .product-card {
            display: flex;
            flex-direction: column;
            justify-content: flex-start;
            border: 1px solid #ccc;
            border-radius: 8px;
            padding: 15px;
            background-color: #fff;
            height: 100%;
            box-sizing: border-box;
            transition: box-shadow 0.3s;
        }

            .product-card:hover {
                box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2);
            }

            .product-card img {
                max-width: 100%;
                height: 150px;
                object-fit: cover;
                border-radius: 4px;
                margin-bottom: 10px;
            }

            .product-card h4 {
                margin: 8px 0;
                font-size: 18px;
                color: #2c3e50;
            }

            .product-card p {
                margin: 4px 0;
                font-size: 14px;
            }

        /* ✅ Nút ở vị trí cố định dưới cùng */
        .btn-detail {
            margin-top: auto;
            align-self: center; /* căn giữa theo chiều ngang */
            padding: 8px 16px;
            background-color: forestgreen;
            color: white;
            border-radius: 4px;
            text-decoration: none;
            font-weight: bold;
            transition: background-color 0.2s;
        }

            .btn-detail:hover {
                background-color: darkgreen;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Sách thuộc chủ đề:
        <asp:Literal ID="litChuDe" runat="server" /></h2>

    <div class="grid-container">
        <asp:Repeater ID="rptSach" runat="server">
            <ItemTemplate>
                <div class="product-card">
                    <img src='<%# ResolveUrl("~/Assets/Images/Upload/" + Eval("Hinh_minh_hoa") + ".jpg") %>' alt="Ảnh sách" />
                    <h4><%# Eval("Ten_sach") %></h4>
                    <p><strong>Giá:</strong> <%# String.Format("{0:#,##0} VND", Eval("Don_gia")) %></p>
                    <p><strong>Đơn vị:</strong> <%# Eval("Don_vi_tinh") %></p>
                    <p><strong>Ngày cập nhật:</strong> <%# Eval("Ngay_cap_nhat", "{0:dd/MM/yyyy}") %></p>
                    <a class="btn-detail" href='<%# ResolveUrl("~/Views/Pages/Chitietsach.aspx?ms=" + Eval("Ms")) %>'>Chi tiết</a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

</asp:Content>
