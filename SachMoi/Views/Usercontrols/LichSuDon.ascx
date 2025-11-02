<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LichSuDon.ascx.cs" Inherits="SachMoi.Views.Usercontrols.LichSuDon" %>
<style>
    .don-card {
        border: 1px solid #ccc;
        padding: 15px;
        margin-bottom: 10px;
        border-radius: 6px;
        background: #f9f9f9;
    }

        .don-card h4 {
            margin: 0;
            font-size: 16px;
        }

        .don-card p {
            margin: 6px 0;
        }

        .don-card a {
            color: forestgreen;
            text-decoration: none;
            font-weight: bold;
        }

            .don-card a:hover {
                text-decoration: underline;
            }
</style>

<asp:Repeater ID="rptDonHang" runat="server">
    <ItemTemplate>
        <div class="don-card">
            <h4>Đơn hàng số: <%# Eval("Sdh") %></h4>
            <p><strong>Ngày đặt:</strong> <%# String.Format("{0:dd/MM/yyyy}", Eval("Ngay_dat_hang")) %></p>
            <p><strong>Trị giá:</strong> <%# String.Format("{0:#,##0} VND", Eval("Tri_gia")) %></p>
            <p><strong>Trạng thái:</strong> <%# Convert.ToBoolean(Eval("Da_giao_hang")) ? "Đã giao" : "Chưa giao" %></p>
            <a href='<%# ResolveUrl("~/Views/Pages/ChitietDonHang.aspx?sdh=" + Eval("Sdh")) %>'>Chi tiết đơn hàng</a>
            <br /><br />
            <asp:Button ID="btnThanhToan" runat="server" Text="Thanh toán" CommandName="ThanhToan" CommandArgument='<%# Eval("Sdh") %>' />
            <asp:Button ID="btnHuy" runat="server" Text="Hủy đơn" CommandName="HuyDon" CommandArgument='<%# Eval("Sdh") %>' OnClientClick="return confirm('Bạn có chắc chắn muốn hủy đơn hàng này?');" />
        
        </div>
         <hr />
    </ItemTemplate>
</asp:Repeater>
