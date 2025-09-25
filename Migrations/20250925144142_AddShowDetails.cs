using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TvShowTrackerAPI.Migrations
{
    
    public partial class AddShowDetails : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AirDate",
                table: "Episodes");

            migrationBuilder.RenameColumn(
                name: "SeasonNumber",
                table: "Seasons",
                newName: "Number");

            migrationBuilder.RenameColumn(
                name: "AddedAt",
                table: "Favorites",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "Summary",
                table: "Episodes",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "EpisodeNumber",
                table: "Episodes",
                newName: "Number");

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Shows",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Shows",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Network",
                table: "Shows",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Shows",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Country",
                table: "Shows");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Shows");

            migrationBuilder.DropColumn(
                name: "Network",
                table: "Shows");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Shows");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "Seasons",
                newName: "SeasonNumber");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Favorites",
                newName: "AddedAt");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "Episodes",
                newName: "EpisodeNumber");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Episodes",
                newName: "Summary");

            migrationBuilder.AddColumn<DateTime>(
                name: "AirDate",
                table: "Episodes",
                type: "TEXT",
                nullable: true);
        }
    }
}
