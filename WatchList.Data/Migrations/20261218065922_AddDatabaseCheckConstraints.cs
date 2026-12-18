using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchList.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Reviews_Rating",
                table: "Reviews",
                sql: "[Rating] BETWEEN 1 AND 10");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Movies_Duration",
                table: "Movies",
                sql: "[Duration] BETWEEN 1 AND 1000");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Movies_ReleaseYear",
                table: "Movies",
                sql: "[ReleaseYear] BETWEEN 1888 AND 2100");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Reviews_Rating",
                table: "Reviews");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Movies_Duration",
                table: "Movies");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Movies_ReleaseYear",
                table: "Movies");
        }
    }
}
