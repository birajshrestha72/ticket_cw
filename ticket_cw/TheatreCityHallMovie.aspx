<%@ Page Title="Theatre-Movie View" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="TheatreCityHallMovie.aspx.cs" Inherits="ticket_cw.TheatreCityHallMovie" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

        <div class="page-title">Theatre, Cinema, Hall & Movie Mapping</div>
        <p style="color: var(--text-secondary); margin-bottom: 24px;">Shows which movies are running in which cinema and hall</p>

        <div class="card">
            <div class="card-header">Filter by Theatre/Hall</div>
            <div class="form-row">
                <div class="form-group">
                    <asp:DropDownList ID="ddlTheatreHall" runat="server" />
                </div>
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            </div>
        </div>

        <div class="card">
            <div class="grid-wrapper">
                <asp:GridView ID="gvTheatreMapping" runat="server" AutoGenerateColumns="False" CssClass="GridViewStyle">
            <Columns>
                <asp:BoundField DataField="cinema_name" HeaderText="Cinema" />
                <asp:BoundField DataField="location" HeaderText="Location" />
                <asp:BoundField DataField="hall_number" HeaderText="Hall #" />
                <asp:BoundField DataField="capacity" HeaderText="Capacity" />
                <asp:BoundField DataField="screen_type" HeaderText="Screen Type" />
                <asp:BoundField DataField="title" HeaderText="Movie" />
                <asp:BoundField DataField="show_date" HeaderText="Show Date" DataFormatString="{0:dd-MMM-yyyy}" />
                <asp:BoundField DataField="show_count" HeaderText="# Shows" />
            </Columns>
            <EmptyDataTemplate>
                <p style="text-align:center; padding:20px;">No showtimes scheduled.</p>
            </EmptyDataTemplate>
        </asp:GridView>
        </div>
        </div>

    </asp:Content>