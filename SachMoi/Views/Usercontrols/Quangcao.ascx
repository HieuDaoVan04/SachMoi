<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Quangcao.ascx.cs" Inherits="SachMoi.Views.Usercontrols.Quangcao" %>
<link href="../../Assets/css/Quangcao.css" rel="stylesheet" />
<asp:Repeater ID="rptQC" runat="server">
    <ItemTemplate>
        <div class="quangcao-item">
            <a href='<%# Eval("HREF") %>' target="_blank">
                <img src='<%#ResolveUrl( "~/Assets/Images/Upload/" + Eval("Hinh_minh_hoa") ) %>' alt='<%# Eval("TenCTy") %>' style="width: 100%; max-width: 250px;" />
            </a>
        </div>
    </ItemTemplate>
</asp:Repeater>