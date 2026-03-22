<%@ Page Title="User Tickets" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs"
    Inherits="ticket_cw.UserTicket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-title">User Ticket Analysis (Last 6 Months)</div>
    <asp:Label ID="lblMessage" runat="server" CssClass="message" Visible="false" />

    <div class="card">
        <div class="card-header">Filter by User</div>
        <div class="form-row">
            <div class="form-group">
                <asp:DropDownList ID="ddlUser" runat="server" />
            </div>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
        </div>
    </div>

    <div class="card">
        <div class="grid-wrapper">
        <Columns>
            <asp:BoundField DataField="user_id" HeaderText="User ID" />
            <asp:BoundField DataField="full_name" HeaderText="Name" />
            <asp:BoundField DataField="email" HeaderText="Email" />
            <asp:BoundField DataField="title" HeaderText="Movie" />
            <asp:BoundField DataField="cinema_name" HeaderText="Cinema" />
            <asp:BoundField DataField="seat_number" HeaderText="Seat" />
            <asp:BoundField DataField="actual_price" HeaderText="Price (₹)" DataFormatString="{0:N2}" />
            <asp:BoundField DataField="status_name" HeaderText="Status" />
            <asp:BoundField DataField="booking_datetime" HeaderText="Booked" DataFormatString="{0:dd-MMM-yyyy}" />
        </Columns>
        <EmptyDataTemplate>
            <p style="text-align:center; padding:20px;">No tickets found for selected criteria.</p>
        </EmptyDataTemplate>
    </asp:GridView>
    </div>
    </div>

</asp:Content>