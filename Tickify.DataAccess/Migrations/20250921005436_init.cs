using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true),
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
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDisabled = table.Column<bool>(type: "bit", nullable: false),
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
                name: "Cinemas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cinemas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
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
                name: "Actors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Actors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Actors_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Producers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Producers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Producers_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProducerId = table.Column<int>(type: "int", nullable: false),
                    CinemaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movies_Cinemas_CinemaId",
                        column: x => x.CinemaId,
                        principalTable: "Cinemas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movies_Producers_ProducerId",
                        column: x => x.ProducerId,
                        principalTable: "Producers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Actors_Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    ActorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Actors_Movies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Actors_Movies_Actors_ActorId",
                        column: x => x.ActorId,
                        principalTable: "Actors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Actors_Movies_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Discriminator", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "01979187-c392-77be-89d1-ffe5c2623fae", "01979187-c392-77be-89d1-ffe6910b4102", "ApplicationRole", false, false, "Admin", "ADMIN" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "01979187-c392-77be-89d1-ffe8850dfea6", "ApplicationRole", true, false, "Member", "MEMBER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "IsDisabled", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "01978f6e-267c-7c96-b179-d2e08d73f69b", 0, "01078f6e-267c-7c96-b179-d2e127b3bb2c", "admin@tickify.com", true, "tickify admin", false, false, null, "ADMIN@TICKIFY.COM", "ADMIN@TICKIFY.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", null, false, "35744942C16C49B9B2300A03094FAF85", false, "admin@tickify.com" });

            migrationBuilder.InsertData(
                table: "Cinemas",
                columns: new[] { "Id", "Description", "Logo", "Name" },
                values: new object[,]
                {
                    { 1, "A modern cinema located in the heart of the city with IMAX and 4DX halls.", "/uploads/cinemas/download.jpeg", "Cineplex Downtown" },
                    { 2, "One of the largest cinemas in the country, offering luxury seating and Dolby Atmos sound.", "/uploads/cinemas/download (1).jpeg", "Grand Movie House" },
                    { 3, "An open-air cinema offering a unique experience under the stars.", "/uploads/cinemas/download (2).jpeg", "Sunset Cinemas" },
                    { 4, "A multiplex with 10 screens showing the latest blockbusters.", "/uploads/cinemas/mall.jpg", "Galaxy Multiplex" },
                    { 5, "A vintage-style cinema focusing on classic films and indie productions.", "/uploads/cinemas/download (3).jpeg", "Retro Classic Theatre" }
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Aruba" },
                    { 2, "Afghanistan" },
                    { 3, "Angola" },
                    { 4, "Anguilla" },
                    { 5, "Åland Islands" },
                    { 6, "Albania" },
                    { 7, "Andorra" },
                    { 8, "United Arab Emirates" },
                    { 9, "Argentina" },
                    { 10, "Armenia" },
                    { 11, "American Samoa" },
                    { 12, "Antarctica" },
                    { 13, "French Southern Territories" },
                    { 14, "Antigua and Barbuda" },
                    { 15, "Australia" },
                    { 16, "Austria" },
                    { 17, "Azerbaijan" },
                    { 18, "Burundi" },
                    { 19, "Belgium" },
                    { 20, "Benin" },
                    { 21, "Bonaire, Sint Eustatius and Saba" },
                    { 22, "Burkina Faso" },
                    { 23, "Bangladesh" },
                    { 24, "Bulgaria" },
                    { 25, "Bahrain" },
                    { 26, "Bahamas" },
                    { 27, "Bosnia and Herzegovina" },
                    { 28, "Saint Barthélemy" },
                    { 29, "Belarus" },
                    { 30, "Belize" },
                    { 31, "Bermuda" },
                    { 32, "Bolivia, Plurinational State of" },
                    { 33, "Brazil" },
                    { 34, "Barbados" },
                    { 35, "Brunei Darussalam" },
                    { 36, "Bhutan" },
                    { 37, "Bouvet Island" },
                    { 38, "Botswana" },
                    { 39, "Central African Republic" },
                    { 40, "Canada" },
                    { 41, "Cocos (Keeling) Islands" },
                    { 42, "Switzerland" },
                    { 43, "Chile" },
                    { 44, "China" },
                    { 45, "Côte d'Ivoire" },
                    { 46, "Cameroon" },
                    { 47, "Congo, The Democratic Republic of the" },
                    { 48, "Congo" },
                    { 49, "Cook Islands" },
                    { 50, "Colombia" },
                    { 51, "Comoros" },
                    { 52, "Cabo Verde" },
                    { 53, "Costa Rica" },
                    { 54, "Cuba" },
                    { 55, "Curaçao" },
                    { 56, "Christmas Island" },
                    { 57, "Cayman Islands" },
                    { 58, "Cyprus" },
                    { 59, "Czechia" },
                    { 60, "Germany" },
                    { 61, "Djibouti" },
                    { 62, "Dominica" },
                    { 63, "Denmark" },
                    { 64, "Dominican Republic" },
                    { 65, "Algeria" },
                    { 66, "Ecuador" },
                    { 67, "Egypt" },
                    { 68, "Eritrea" },
                    { 69, "Western Sahara" },
                    { 70, "Spain" },
                    { 71, "Estonia" },
                    { 72, "Ethiopia" },
                    { 73, "Finland" },
                    { 74, "Fiji" },
                    { 75, "Falkland Islands (Malvinas)" },
                    { 76, "France" },
                    { 77, "Faroe Islands" },
                    { 78, "Micronesia, Federated States of" },
                    { 79, "Gabon" },
                    { 80, "United Kingdom" },
                    { 81, "Georgia" },
                    { 82, "Guernsey" },
                    { 83, "Ghana" },
                    { 84, "Gibraltar" },
                    { 85, "Guinea" },
                    { 86, "Guadeloupe" },
                    { 87, "Gambia" },
                    { 88, "Guinea-Bissau" },
                    { 89, "Equatorial Guinea" },
                    { 90, "Greece" },
                    { 91, "Grenada" },
                    { 92, "Greenland" },
                    { 93, "Guatemala" },
                    { 94, "French Guiana" },
                    { 95, "Guam" },
                    { 96, "Guyana" },
                    { 97, "Hong Kong" },
                    { 98, "Heard Island and McDonald Islands" },
                    { 99, "Honduras" },
                    { 100, "Croatia" },
                    { 101, "Haiti" },
                    { 102, "Hungary" },
                    { 103, "Indonesia" },
                    { 104, "Isle of Man" },
                    { 105, "India" },
                    { 106, "British Indian Ocean Territory" },
                    { 107, "Ireland" },
                    { 108, "Iran, Islamic Republic of" },
                    { 109, "Iraq" },
                    { 110, "Iceland" },
                    { 111, "Israel" },
                    { 112, "Italy" },
                    { 113, "Jamaica" },
                    { 114, "Jersey" },
                    { 115, "Jordan" },
                    { 116, "Japan" },
                    { 117, "Kazakhstan" },
                    { 118, "Kenya" },
                    { 119, "Kyrgyzstan" },
                    { 120, "Cambodia" },
                    { 121, "Kiribati" },
                    { 122, "Saint Kitts and Nevis" },
                    { 123, "Korea, Republic of" },
                    { 124, "Kuwait" },
                    { 125, "Lao People's Democratic Republic" },
                    { 126, "Lebanon" },
                    { 127, "Liberia" },
                    { 128, "Libya" },
                    { 129, "Saint Lucia" },
                    { 130, "Liechtenstein" },
                    { 131, "Sri Lanka" },
                    { 132, "Lesotho" },
                    { 133, "Lithuania" },
                    { 134, "Luxembourg" },
                    { 135, "Latvia" },
                    { 136, "Macao" },
                    { 137, "Saint Martin (French part)" },
                    { 138, "Morocco" },
                    { 139, "Monaco" },
                    { 140, "Moldova, Republic of" },
                    { 141, "Madagascar" },
                    { 142, "Maldives" },
                    { 143, "Mexico" },
                    { 144, "Marshall Islands" },
                    { 145, "North Macedonia" },
                    { 146, "Mali" },
                    { 147, "Malta" },
                    { 148, "Myanmar" },
                    { 149, "Montenegro" },
                    { 150, "Mongolia" },
                    { 151, "Northern Mariana Islands" },
                    { 152, "Mozambique" },
                    { 153, "Mauritania" },
                    { 154, "Montserrat" },
                    { 155, "Martinique" },
                    { 156, "Mauritius" },
                    { 157, "Malawi" },
                    { 158, "Malaysia" },
                    { 159, "Mayotte" },
                    { 160, "Namibia" },
                    { 161, "New Caledonia" },
                    { 162, "Niger" },
                    { 163, "Norfolk Island" },
                    { 164, "Nigeria" },
                    { 165, "Nicaragua" },
                    { 166, "Niue" },
                    { 167, "Netherlands" },
                    { 168, "Norway" },
                    { 169, "Nepal" },
                    { 170, "Nauru" },
                    { 171, "New Zealand" },
                    { 172, "Oman" },
                    { 173, "Pakistan" },
                    { 174, "Panama" },
                    { 175, "Pitcairn" },
                    { 176, "Peru" },
                    { 177, "Philippines" },
                    { 178, "Palau" },
                    { 179, "Papua New Guinea" },
                    { 180, "Poland" },
                    { 181, "Puerto Rico" },
                    { 182, "Korea, Democratic People's Republic of" },
                    { 183, "Portugal" },
                    { 184, "Paraguay" },
                    { 185, "Palestine, State of" },
                    { 186, "French Polynesia" },
                    { 187, "Qatar" },
                    { 188, "Réunion" },
                    { 189, "Romania" },
                    { 190, "Russian Federation" },
                    { 191, "Rwanda" },
                    { 192, "Saudi Arabia" },
                    { 193, "Sudan" },
                    { 194, "Senegal" },
                    { 195, "Singapore" },
                    { 196, "South Georgia and the South Sandwich Islands" },
                    { 197, "Saint Helena, Ascension and Tristan da Cunha" },
                    { 198, "Svalbard and Jan Mayen" },
                    { 199, "Solomon Islands" },
                    { 200, "Sierra Leone" },
                    { 201, "El Salvador" },
                    { 202, "San Marino" },
                    { 203, "Somalia" },
                    { 204, "Saint Pierre and Miquelon" },
                    { 205, "Serbia" },
                    { 206, "South Sudan" },
                    { 207, "Sao Tome and Principe" },
                    { 208, "Suriname" },
                    { 209, "Slovakia" },
                    { 210, "Slovenia" },
                    { 211, "Sweden" },
                    { 212, "Eswatini" },
                    { 213, "Sint Maarten (Dutch part)" },
                    { 214, "Seychelles" },
                    { 215, "Syrian Arab Republic" },
                    { 216, "Turks and Caicos Islands" },
                    { 217, "Chad" },
                    { 218, "Togo" },
                    { 219, "Thailand" },
                    { 220, "Tajikistan" },
                    { 221, "Tokelau" },
                    { 222, "Turkmenistan" },
                    { 223, "Timor-Leste" },
                    { 224, "Tonga" },
                    { 225, "Trinidad and Tobago" },
                    { 226, "Tunisia" },
                    { 227, "Turkey" },
                    { 228, "Tuvalu" },
                    { 229, "Taiwan, Province of China" },
                    { 230, "Tanzania, United Republic of" },
                    { 231, "Uganda" },
                    { 232, "Ukraine" },
                    { 233, "United States Minor Outlying Islands" },
                    { 234, "Uruguay" },
                    { 235, "United States" },
                    { 236, "Uzbekistan" },
                    { 237, "Holy See (Vatican City State)" },
                    { 238, "Saint Vincent and the Grenadines" },
                    { 239, "Venezuela, Bolivarian Republic of" },
                    { 240, "Virgin Islands, British" },
                    { 241, "Virgin Islands, U.S." },
                    { 242, "Viet Nam" },
                    { 243, "Vanuatu" },
                    { 244, "Wallis and Futuna" },
                    { 245, "Samoa" },
                    { 246, "Yemen" },
                    { 247, "South Africa" },
                    { 248, "Zambia" },
                    { 249, "Zimbabwe" }
                });

            migrationBuilder.InsertData(
                table: "Actors",
                columns: new[] { "Id", "Bio", "CountryId", "FullName", "ImagePath" },
                values: new object[,]
                {
                    { 1, "American actor and film producer, known for roles in Titanic and Inception.", 77, "Leonardo DiCaprio", "/uploads/actors/leonardo.webp" },
                    { 2, "American actress and singer, famous for Black Widow in the Marvel Cinematic Universe.", 77, "Scarlett Johansson", "/uploads/actors/scarlett.webp" },
                    { 3, "American actor, known for Forrest Gump, Cast Away, and Saving Private Ryan.", 77, "Tom Hanks", "/uploads/actors/tom.webp" },
                    { 4, "English actress, model, and activist, famous for her role as Hermione Granger in Harry Potter.", 76, "Emma Watson", "/uploads/actors/emma.jpeg" },
                    { 5, "English actor, famous for The Dark Knight trilogy and American Psycho.", 76, "Christian Bale", "/uploads/actors/bale.jpeg" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "01979187-c392-77be-89d1-ffe5c2623fae", "01978f6e-267c-7c96-b179-d2e08d73f69b" });

            migrationBuilder.InsertData(
                table: "Producers",
                columns: new[] { "Id", "Bio", "CountryId", "FullName", "ImagePath" },
                values: new object[,]
                {
                    { 1, "British-American filmmaker known for his cerebral, often nonlinear storytelling.", 76, "Christopher Nolan", "/images/producers/images.webp" },
                    { 2, "One of the most successful directors and producers in film history.", 77, "Steven Spielberg", "/images/producers/images (1).webp" },
                    { 3, "American filmmaker known for stylized storytelling and dialogue-driven films.", 77, "Quentin Tarantino", "/images/producers/images (2).webp" },
                    { 4, "American film producer and president of Lucasfilm, known for producing Star Wars films.", 77, "Kathleen Kennedy", "/images/producers/images (3).webp" },
                    { 5, "Mexican filmmaker, author, and actor, known for fantasy and horror films.", 142, "Guillermo del Toro", "/images/producers/licensed-image.webp" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Category", "CinemaId", "Description", "EndDate", "ImagePath", "Name", "Price", "ProducerId", "StartDate" },
                values: new object[,]
                {
                    { 1, 14, 1, "A skilled thief is given a chance at redemption if he can successfully perform inception.", new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "/uploads/movies/download (4).jpeg", "Inception", 12.5, 1, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 1, 1, "Batman faces the Joker, a criminal mastermind who plunges Gotham into chaos.", new DateTime(2025, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "/uploads/movies/download.jpeg", "The Dark Knight", 10.0, 1, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 11, 2, "A jazz musician and an aspiring actress fall in love while pursuing their dreams.", new DateTime(2025, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "/uploads/movies/download (1).jpeg", "La La Land", 9.5, 2, new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 7, 2, "A poor family schemes to become employed by a wealthy household.", new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "/uploads/movies/download (2).jpeg", "Parasite", 11.0, 2, new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 1, 1, "The Avengers assemble once more to undo Thanos' actions and restore balance.", new DateTime(2025, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "/uploads/movies/download (3).jpeg", "Avengers: Endgame", 15.0, 2, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Actors_Movies",
                columns: new[] { "Id", "ActorId", "MovieId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 3, 1 },
                    { 3, 5, 1 },
                    { 4, 2, 1 },
                    { 5, 2, 2 },
                    { 6, 1, 2 },
                    { 7, 3, 2 },
                    { 8, 5, 2 },
                    { 9, 3, 3 },
                    { 10, 1, 3 },
                    { 11, 2, 3 },
                    { 12, 5, 3 },
                    { 13, 4, 4 },
                    { 14, 3, 4 },
                    { 15, 1, 4 },
                    { 16, 2, 4 },
                    { 17, 5, 5 },
                    { 18, 1, 5 },
                    { 19, 3, 5 },
                    { 20, 4, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Actors_CountryId",
                table: "Actors",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Actors_Movies_ActorId",
                table: "Actors_Movies",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_Actors_Movies_MovieId",
                table: "Actors_Movies",
                column: "MovieId");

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
                name: "IX_Movies_CinemaId",
                table: "Movies",
                column: "CinemaId");

            migrationBuilder.CreateIndex(
                name: "IX_Movies_ProducerId",
                table: "Movies",
                column: "ProducerId");

            migrationBuilder.CreateIndex(
                name: "IX_Producers_CountryId",
                table: "Producers",
                column: "CountryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Actors_Movies");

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
                name: "Actors");

            migrationBuilder.DropTable(
                name: "Movies");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Cinemas");

            migrationBuilder.DropTable(
                name: "Producers");

            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
