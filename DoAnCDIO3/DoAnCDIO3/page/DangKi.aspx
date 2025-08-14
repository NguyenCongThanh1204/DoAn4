<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangKi.aspx.cs" Inherits="DoAnCDIO3.Content.DangKi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="login-wrapper">
        <h2>Đăng ký tài khoản</h2>
        <asp:Panel runat="server" CssClass="login-form" DefaultButton="btnRegister">
            
            <asp:TextBox ID="txtHoTen" runat="server" CssClass="input-field" Placeholder="Họ và tên" />

            
            <asp:TextBox ID="txtEmail" runat="server" CssClass="input-field" Placeholder="Email" TextMode="Email" />

            
            <asp:TextBox ID="txtPassword" runat="server" CssClass="input-field" Placeholder="Mật khẩu" TextMode="Password" />

            
            <asp:Button ID="btnRegister" runat="server" CssClass="btn-primary" Text="Đăng ký" OnCommand="Auth_Command" CommandName="SignUp" />

            
            <p class="signup-prompt">
                Đã có tài khoản? 
                <asp:LinkButton ID="lnkLogin" runat="server" CssClass="link-text" OnClick="lnkLogin_Click">Đăng nhập ngay</asp:LinkButton>
            </p>
        </asp:Panel>
        <link href="../Content/DangNhap.css" rel="stylesheet" />
    </div>
</asp:Content>

