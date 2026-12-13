<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="UI.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="f1-container">
        
        <!-- Hero Banner -->
        <section class="f1-hero">
            <span class="f1-hero-tag">2026 Official Season</span>
            <h1>Build Your Ultimate Formula 1 Team</h1>
            <p>Select your top drivers and constructors within the salary cap, track live race points, and dominate the APX Fantasy standings.</p>
            <asp:Button ID="btnHeroAction" runat="server" Text="Create Your Fantasy Team" CssClass="btn-f1" OnClick="btnHeroAction_Click" />
        </section>

        <!-- Data Grids -->
        <div class="f1-grid-2">
            
            <!-- Fantasy Standings -->
            <div class="f1-panel">
                <div class="f1-panel-header">
                    <h3>Fantasy League Standings</h3>
                </div>
                <asp:GridView ID="gvStandings" runat="server" AutoGenerateColumns="False" CssClass="f1-table" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="TeamName" HeaderText="Team Name" />
                        <asp:BoundField DataField="TheUser.UserName" HeaderText="Principal" />
                        <asp:BoundField DataField="TotalPoints" HeaderText="Points" />
                    </Columns>
                </asp:GridView>
            </div>

            <!-- Upcoming Races -->
            <div class="f1-panel">
                <div class="f1-panel-header">
                    <h3>Season Race Calendar</h3>
                </div>
                <asp:GridView ID="gvRaces" runat="server" AutoGenerateColumns="False" CssClass="f1-table" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="RaceName" HeaderText="Grand Prix" />
                        <asp:BoundField DataField="CircuitID.CircuitName" HeaderText="Circuit" />
                        <asp:BoundField DataField="RaceDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
                    </Columns>
                </asp:GridView>
            </div>

        </div>
    </div>
</asp:Content>
