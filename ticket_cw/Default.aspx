<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" 
    AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ticket_cw._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        /* Modern Minimalistic Dashboard Styles */
        .dashboard-container {
            padding: 0;
        }

        .dashboard-header {
            margin-bottom: 30px;
        }

        .dashboard-header h3 {
            font-size: 28px;
            font-weight: 600;
            color: #1a1a2e;
            border: none;
            margin: 0 0 8px 0;
            padding: 0;
        }

        .dashboard-header p {
            color: #7a8a99;
            font-size: 14px;
            margin: 0;
            font-weight: 400;
        }

        /* Metric Cards Tabular Format */
        .metrics-grid {
            display: flex;
            flex-wrap: nowrap;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 8px;
            margin: 30px 0;
            overflow: hidden;
            box-shadow: none;
        }

        .metric-card {
            flex: 1;
            padding: 24px;
            border-right: 1px solid #e2e8f0;
            text-align: left;
            transition: background-color 0.2s ease;
            position: relative;
        }

        .metric-card:last-child {
            border-right: none;
        }

        .metric-card:hover {
            background: #f8fafc;
        }

        .metric-card--users {
            border-top: 4px solid #3b82f6;
        }

        .metric-card--movies {
            border-top: 4px solid #8b5cf6;
        }

        .metric-card--tickets {
            border-top: 4px solid #f59e0b;
        }

        .metric-card--revenue {
            border-top: 4px solid #10b981;
        }

        .metric-icon {
            font-size: 28px;
            margin-bottom: 12px;
            display: block;
        }

        .metric-card h4 {
            font-size: 14px;
            font-weight: 500;
            color: #64748b;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            margin: 0 0 12px 0;
            border: none;
        }

        .metric-value {
            font-size: 32px;
            font-weight: 600;
            color: #0f172a;
            display: block;
            margin: 0;
        }

        .metric-label {
            font-size: 13px;
            color: #94a3b8;
            margin-top: 8px;
            display: block;
            font-weight: 400;
        }

        /* Section Header */
        .section-header {
            margin: 40px 0 24px 0;
        }

        .section-header h4 {
            font-size: 18px;
            font-weight: 600;
            color: #1a1a2e;
            margin: 0;
            border: none;
            padding: 0;
        }

        /* Table Styling */
        .GridViewStyle {
            width: 100%;
            border-collapse: collapse;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 8px;
            overflow: hidden;
        }

        .GridViewStyle thead {
            background: #f8fafc;
            border-bottom: 1px solid #e2e8f0;
        }

        .GridViewStyle th {
            padding: 16px;
            text-align: left;
            font-size: 13px;
            font-weight: 600;
            color: #64748b;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            border: none;
        }

        .GridViewStyle td {
            padding: 14px 16px;
            border-bottom: 1px solid #f1f5f9;
            color: #334155;
            font-size: 14px;
        }

        .GridViewStyle tbody tr:last-child td {
            border-bottom: none;
        }

        .GridViewStyle tbody tr:hover {
            background-color: #f8fafc;
        }

        .GridViewStyle a {
            color: #3b82f6;
            text-decoration: none;
            font-weight: 500;
            transition: color 0.2s ease;
        }

        .GridViewStyle a:hover {
            color: #2563eb;
            text-decoration: underline;
        }

        /* Empty State */
        .empty-state {
            text-align: center;
            padding: 48px 20px;
            background: #f8fafc;
            border-radius: 8px;
            border: 1px solid #e2e8f0;
        }

        .empty-state p {
            color: #64748b;
            font-size: 14px;
            margin: 0;
        }

        /* Responsive Design */
        @media (max-width: 768px) {
            .metrics-grid {
                flex-direction: column;
            }

            .metric-card {
                border-right: none;
                border-bottom: 1px solid #e2e8f0;
            }

            .metric-card:last-child {
                border-bottom: none;
            }

            .metric-value {
                font-size: 28px;
            }

            .dashboard-header h3 {
                font-size: 24px;
            }
        }

        /* Divider */
        hr {
            border: none;
            height: 1px;
            background-color: #e2e8f0;
            margin: 30px 0;
        }
    </style>

    <div class="dashboard-container">
        <div class="dashboard-header">
            <h3>System Dashboard</h3>
            <p>Real-time system overview and key performance indicators</p>
        </div>

        <hr />

        <div class="metrics-grid">
            <div class="metric-card metric-card--users">
                <span class="metric-icon"></span>
                <h4>Total Users</h4>
                <asp:Label ID="lblTotalUsers" runat="server" CssClass="metric-value">0</asp:Label>
                <span class="metric-label">Active members in system</span>
            </div>

            <div class="metric-card metric-card--movies">
                <span class="metric-icon"></span>
                <h4>Total Movies</h4>
                <asp:Label ID="lblTotalMovies" runat="server" CssClass="metric-value">0</asp:Label>
                <span class="metric-label">Available in catalog</span>
            </div>

            <div class="metric-card metric-card--tickets">
                <span class="metric-icon"></span>
                <h4>Total Tickets</h4>
                <asp:Label ID="lblTotalTickets" runat="server" CssClass="metric-value">0</asp:Label>
                <span class="metric-label">Booked all time</span>
            </div>

            <div class="metric-card metric-card--revenue">
                <span class="metric-icon"></span>
                <h4>Total Revenue</h4>
                <asp:Label ID="lblTotalRevenue" runat="server" CssClass="metric-value">₹0</asp:Label>
                <span class="metric-label">From paid tickets</span>
            </div>
        </div>

        <hr />

        <div class="section-header">
            <h4>Recent Paid Tickets</h4>
        </div>

        <asp:GridView ID="gvRecentTickets" runat="server" AutoGenerateColumns="False" CssClass="GridViewStyle">
            <Columns>
                <asp:BoundField DataField="ticket_id" HeaderText="Ticket ID" />
                <asp:BoundField DataField="full_name" HeaderText="User" />
                <asp:BoundField DataField="title" HeaderText="Movie" />
                <asp:BoundField DataField="cinema" HeaderText="Cinema" />
                <asp:BoundField DataField="seat_number" HeaderText="Seat" />
                <asp:BoundField DataField="actual_price" HeaderText="Price (₹)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="payment_datetime" HeaderText="Payment Date" DataFormatString="{0:dd-MMM-yyyy}" />
            </Columns>
            <EmptyDataTemplate>
                <div class="empty-state">
                    <p>No paid tickets found yet.</p>
                </div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>

</asp:Content>
