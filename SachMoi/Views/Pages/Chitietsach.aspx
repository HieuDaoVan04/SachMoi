<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Masterpages/bookmaster.Master" AutoEventWireup="true" CodeBehind="Chitietsach.aspx.cs" Inherits="SachMoi.Views.Pages.Chitietsach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlSach" runat="server" Visible="false">
        <h2><asp:Label ID="lblTenSach" runat="server" /></h2>
        <div style="display: flex; gap: 20px;">
            <img src="~/Assets/Images/Upload/" id="imgSach" runat="server" alt="Ảnh sách" style="max-width:150px;" />
            <div>
                <p><strong>Giá:</strong> <asp:Label ID="lblGia" runat="server" /></p>
                <p><strong>Nhà xuất bản:</strong> <asp:Label ID="lblNXB" runat="server" /></p>
                <p><strong>Mô tả:</strong></p>
                <asp:Label ID="lblMoTa" runat="server" TextMode="MultiLine" />
                <br /><br />
                <asp:Button ID="btnThemGio" runat="server" Text="Thêm vào giỏ hàng" OnClick="btnThemGio_Click" />
            </div>
        </div>
    </asp:Panel>

    <asp:Label ID="lblThongBao" runat="server" ForeColor="Red" />
</asp:Content>
