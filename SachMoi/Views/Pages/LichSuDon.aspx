<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Masterpages/bookmaster.Master" AutoEventWireup="true" CodeBehind="LichSuDon.aspx.cs" Inherits="SachMoi.Views.Pages.LichSuDon" %>
<%@ Register TagPrefix="uc" TagName="LichSuDon" Src="~/Views/Usercontrols/LichSuDon.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>LỊCH SỬ ĐƠN HÀNG</h2>
    <uc:LichSuDon runat="server" ID="ucLichSuDon" />
</asp:Content>