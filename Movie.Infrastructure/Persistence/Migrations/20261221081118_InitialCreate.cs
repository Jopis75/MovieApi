using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Movie.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261221081118_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Actor",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                BirthYear = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Actor", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Genre",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Genre", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MovieDetails",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Synopsis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Language = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Budget = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MovieDetails", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Movie",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Year = table.Column<int>(type: "int", nullable: false),
                Duration = table.Column<int>(type: "int", nullable: false),
                MovieDetailsId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Movie", x => x.Id);
                table.ForeignKey(
                    name: "FK_Movie_MovieDetails_MovieDetailsId",
                    column: x => x.MovieDetailsId,
                    principalTable: "MovieDetails",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "MovieActor",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MovieId = table.Column<int>(type: "int", nullable: true),
                ActorId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MovieActor", x => x.Id);
                table.ForeignKey(
                    name: "FK_MovieActor_Actor_ActorId",
                    column: x => x.ActorId,
                    principalTable: "Actor",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_MovieActor_Movie_MovieId",
                    column: x => x.MovieId,
                    principalTable: "Movie",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "MovieGenre",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GenreId = table.Column<int>(type: "int", nullable: true),
                MovieId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MovieGenre", x => x.Id);
                table.ForeignKey(
                    name: "FK_MovieGenre_Genre_GenreId",
                    column: x => x.GenreId,
                    principalTable: "Genre",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_MovieGenre_Movie_MovieId",
                    column: x => x.MovieId,
                    principalTable: "Movie",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Review",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReviewerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Rating = table.Column<int>(type: "int", nullable: false),
                MovieId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Review", x => x.Id);
                table.ForeignKey(
                    name: "FK_Review_Movie_MovieId",
                    column: x => x.MovieId,
                    principalTable: "Movie",
                    principalColumn: "Id");
            });

        migrationBuilder.InsertData(
            table: "Actor",
            columns: new[] { "Id", "BirthYear", "Name" },
            values: new object[,]
            {
                { 1, 1973, "Seth MacFarlane" },
                { 2, 1971, "Mark Wahlberg" },
                { 3, 1983, "Mila Kunis" },
                { 4, 1971, "Joel McHale" },
                { 5, 1974, "Giovanni Ribisi" },
                { 6, 1964, "Patrick Warburton" },
                { 7, 1964, "Matt Walsh" },
                { 8, 1980, "Jessica Barth" },
                { 9, 1947, "Bill Smitrovich" },
                { 10, 1940, "Patrick Stewart" },
                { 11, 1985, "Amanda Seyfried" },
                { 12, 1937, "Morgan Freeman" },
                { 13, 1962, "John Slattery" },
                { 14, 1952, "Michael Dorn" }
            });

        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[,]
            {
                { "7cb1b150-0ac3-441b-a91c-0c70df0ea8c7", "1248cc79-5df7-44c1-8d7c-dfe64b29e446", "Administrator", "ADMINISTRATOR" },
                { "f9e06894-3b6c-4e6c-a688-91b637e54727", "b43078df-6d9c-40b2-91e6-1f43f07ccae1", "User", "USER" }
            });

        migrationBuilder.InsertData(
            table: "AspNetUsers",
            columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
            values: new object[] { "bc5df979-8ccd-4316-8269-a778b6df1f7a", 0, "7126c276-7a43-44ba-ba48-b3bca4995da6", "johan.steinrud@gmail.com", true, "Johan", "Steinrud", false, null, "JOHAN.STEINRUD@GMAIL.COM", "JOHAN.STEINRUD@GMAIL.COM", "AQAAAAIAAYagAAAAEBJSo7e0oJ6F7bh/LNrSZ7zpfJ0d0RLuRfdDimU0u2yHhPQH6BJV63WpL9RLwKr7wA==", null, false, "fb5a7cf8-f22d-4bf7-9d62-ddc54acd143d", false, "johan.steinrud@gmail.com" });

        migrationBuilder.InsertData(
            table: "Genre",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Action" },
                { 2, "Adventure" },
                { 3, "Comedy" },
                { 4, "Drama" },
                { 5, "Horror" },
                { 6, "Science Fiction" },
                { 7, "Fantasy" },
                { 8, "Romance" },
                { 9, "Thriller & Mystery" },
                { 10, "Documentary" }
            });

        migrationBuilder.InsertData(
            table: "MovieDetails",
            columns: new[] { "Id", "Budget", "Language", "Synopsis" },
            values: new object[,]
            {
                { 1, 60000000.0m, "English", "A man whose childhood wish of bringing his teddy bear to life came true must now decide whether that friendship is more important to him than his girlfriend." },
                { 2, 68000000.0m, "English", "Newlywed couple Ted and Tami-Lynn want to have a baby, but in order to qualify to be a parent, Ted will have to prove he's a person in a court of law." }
            });

        migrationBuilder.InsertData(
            table: "AspNetUserRoles",
            columns: new[] { "RoleId", "UserId" },
            values: new object[,]
            {
                { "7cb1b150-0ac3-441b-a91c-0c70df0ea8c7", "bc5df979-8ccd-4316-8269-a778b6df1f7a" },
                { "f9e06894-3b6c-4e6c-a688-91b637e54727", "bc5df979-8ccd-4316-8269-a778b6df1f7a" }
            });

        migrationBuilder.InsertData(
            table: "Movie",
            columns: new[] { "Id", "Duration", "MovieDetailsId", "Title", "Year" },
            values: new object[,]
            {
                { 1, 106, 1, "Ted", 2012 },
                { 2, 116, 2, "Ted 2", 2015 }
            });

        migrationBuilder.InsertData(
            table: "MovieActor",
            columns: new[] { "Id", "ActorId", "MovieId" },
            values: new object[,]
            {
                { 1, 1, 1 },
                { 2, 2, 1 },
                { 3, 3, 1 },
                { 4, 4, 1 },
                { 5, 5, 1 },
                { 6, 6, 1 },
                { 7, 7, 1 },
                { 8, 8, 1 },
                { 9, 9, 1 },
                { 10, 10, 1 },
                { 11, 1, 2 },
                { 12, 2, 2 },
                { 13, 11, 2 },
                { 14, 5, 2 },
                { 15, 8, 2 },
                { 16, 12, 2 },
                { 17, 13, 2 },
                { 18, 6, 2 },
                { 19, 14, 2 },
                { 20, 10, 2 }
            });

        migrationBuilder.InsertData(
            table: "MovieGenre",
            columns: new[] { "Id", "GenreId", "MovieId" },
            values: new object[,]
            {
                { 1, 3, 1 },
                { 2, 7, 1 },
                { 3, 3, 2 },
                { 4, 7, 2 }
            });

        migrationBuilder.InsertData(
            table: "Review",
            columns: new[] { "Id", "Comment", "MovieId", "Rating", "ReviewerName" },
            values: new object[,]
            {
                { 1, "En kanon film! Mycket skratt. Måste bara ses.", 1, 5, "Jopis" },
                { 2, "En fantastiskt bra uppföljare till Ted filmen. Lika rolig och spännande.", 2, 5, "Jopis" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Movie_MovieDetailsId",
            table: "Movie",
            column: "MovieDetailsId",
            unique: true,
            filter: "[MovieDetailsId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_MovieActor_ActorId",
            table: "MovieActor",
            column: "ActorId");

        migrationBuilder.CreateIndex(
            name: "IX_MovieActor_MovieId",
            table: "MovieActor",
            column: "MovieId");

        migrationBuilder.CreateIndex(
            name: "IX_MovieGenre_GenreId",
            table: "MovieGenre",
            column: "GenreId");

        migrationBuilder.CreateIndex(
            name: "IX_MovieGenre_MovieId",
            table: "MovieGenre",
            column: "MovieId");

        migrationBuilder.CreateIndex(
            name: "IX_Review_MovieId",
            table: "Review",
            column: "MovieId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "MovieActor");

        migrationBuilder.DropTable(
            name: "MovieGenre");

        migrationBuilder.DropTable(
            name: "Review");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "AspNetUsers");

        migrationBuilder.DropTable(
            name: "Actor");

        migrationBuilder.DropTable(
            name: "Genre");

        migrationBuilder.DropTable(
            name: "Movie");

        migrationBuilder.DropTable(
            name: "MovieDetails");
    }
}
