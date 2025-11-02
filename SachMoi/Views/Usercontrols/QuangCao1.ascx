<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="QuangCao1.ascx.cs" Inherits="SachMoi.Views.Usercontrols.QuangCao1" %>
 <asp:ScriptManager ID="ScriptManager1" runat="server" />

 <asp:UpdatePanel ID="UpdatePanel1" runat="server">
     <ContentTemplate>
         <asp:Image ID="imgQC" runat="server" Width="100%" Height="100px" />
         <asp:Timer ID="tmQC" runat="server" Interval="3000" OnTick="tmQC_Tick" />
     </ContentTemplate>
 </asp:UpdatePanel>