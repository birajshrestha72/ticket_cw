<%@ Page Title="Occupancy Analysis" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="MovieTheatreOccupancy.aspx.cs"
    Inherits="ticket_cw.MovieTheatreOccupancy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-title">Movie Theatre Occupancy Analysis</div>
    <p style="color: var(--text-secondary); margin-bottom: 24px;">Top 3 occupancy rates per movie (paid tickets only)</p>

    <div class="card">
        <div class="card-header">Filter by Movie</div>
        <div class="form-row">
            <div class="form-group">
                <asp:DropDownList ID="ddlMovie" runat="server" />
            </div>
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
        </div>
    </div>

    <div class="card">
        <div class="grid-wrapper">
            <asp:GridView ID="gvOccupancy" runat="server" AutoGenerateColumns="False" CssClass="GridViewStyle">
        <Columns>
            <asp:BoundField DataField="movie_title" HeaderText="Movie" />
            <asp:BoundField DataField="cinema_name" HeaderText="Cinema" />
            <asp:BoundField DataField="hall_number" HeaderText="Hall #" />
            <asp:BoundField DataField="capacity" HeaderText="Capacity" />
            <asp:BoundField DataField="tickets_sold" HeaderText="Tickets Sold" />
            <asp:BoundField DataField="occupancy_percent" HeaderText="Occupancy %" DataFormatString="{0:N2}%" />
            <asp:BoundField DataField="rank_per_movie" HeaderText="Rank" />
        </Columns>
        <EmptyDataTemplate>
            <p style="text-align:center; padding:20px;">No occupancy data available.</p>
        </EmptyDataTemplate>
    </asp:GridView>
    </div>
    </div>

</asp:Content>