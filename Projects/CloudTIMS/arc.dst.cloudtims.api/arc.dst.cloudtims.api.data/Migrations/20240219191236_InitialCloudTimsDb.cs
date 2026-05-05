using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Arc.Dst.CloudTims.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCloudTimsDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Activities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApiKeys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OwnerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiKeys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditEntries",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeStamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Changes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DisasterResponses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Number = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisasterResponses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DrStaffGaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    GapId = table.Column<int>(type: "int", nullable: false),
                    StaffDeploymentId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrStaffGaps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonnelClassifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonnelClassifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Staff",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Initials = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MemberNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PreferredName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    VCPhoneNumber = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaffingCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffingCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "States",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Abbreviation = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_States", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleColors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleColors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleMakes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleMakes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    ActivityId = table.Column<int>(type: "int", nullable: true),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    PositionId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gaps_Activities_ActivityId",
                        column: x => x.ActivityId,
                        principalTable: "Activities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Gaps_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gaps_Positions_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Positions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StaffDeployments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    DeployDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DisasterResponseId = table.Column<int>(type: "int", nullable: false),
                    DrEmailAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DrPhoneNumber = table.Column<long>(type: "bigint", nullable: true),
                    HotelId = table.Column<int>(type: "int", nullable: true),
                    LastDayOff = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextDayOff = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OutProcessedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PersonnelClassificationId = table.Column<int>(type: "int", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    StaffingCategoryId = table.Column<int>(type: "int", nullable: true),
                    VehicleId = table.Column<int>(type: "int", nullable: true),
                    WorkLocationId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffDeployments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaffDeployments_Staff_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VehicleModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    MakeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleModels_VehicleMakes_MakeId",
                        column: x => x.MakeId,
                        principalTable: "VehicleMakes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Activities",
                columns: new[] { "Id", "Active", "Code", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "GEN", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Generalist" },
                    { 2, true, "DI", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Disability Integration" },
                    { 3, true, "DAT", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Disaster Action Team" },
                    { 4, true, "FF", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Feeding" },
                    { 5, true, "SH", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Sheltering" },
                    { 6, true, "DES", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Distribution of Emergency Supplies" },
                    { 7, true, "REU", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Reunification" },
                    { 8, true, "DSC", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Disaster Spiritual Care" },
                    { 9, true, "DMH", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Disaster Mental Health" },
                    { 10, true, "DHS", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Disaster Health Services" },
                    { 11, true, "CARE", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Client Care Program" },
                    { 12, true, "CM", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Community Recovery" },
                    { 13, true, "REV", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Reviewer" },
                    { 14, true, "TR", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Training" },
                    { 15, true, "LCV", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Local Community Volunteer" },
                    { 16, true, "SPS", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Staff Planning & Support" },
                    { 17, true, "EBV", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Event-Based Volunteer" },
                    { 18, true, "SR", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Staff Relations" },
                    { 19, true, "FAC", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Facilities" },
                    { 20, true, "TRA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Transportation" },
                    { 21, true, "SU", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Supply" },
                    { 22, true, "IKD", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "In-Kind Donations" },
                    { 23, true, "PRO", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Procurement" },
                    { 24, true, "LSAP", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Life, Safety & Asset Protection" },
                    { 25, true, "WH", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Warehousing" },
                    { 26, true, "CM", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Communications" },
                    { 27, true, "CO", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Computer Operations" },
                    { 28, true, "NET", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Networking" },
                    { 29, true, "CS", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Customer Service" },
                    { 30, true, "DA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Disaster Assessment" },
                    { 31, true, "GO", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Government Operations" },
                    { 32, true, "PA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Public Affairs" },
                    { 33, true, "CEP", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Community Engagement & Partnerships" },
                    { 34, true, "APAT", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Advanced Public Affairs Team" },
                    { 35, true, "FR", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Fundraising" }
                });

            migrationBuilder.InsertData(
                table: "ApiKeys",
                columns: new[] { "Id", "Active", "CreatedBy", "CreatedDate", "Deleted", "DeletedBy", "DeletedDate", "Key", "ModifiedBy", "ModifiedDate", "OwnerName" },
                values: new object[] { 1, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, "tYMIVDrxDw0PWXd33xVrpTER3zE4KYfEFOLUnPzz17ZrenTz", null, null, "Cloud TIMS UI" });

            migrationBuilder.InsertData(
                table: "DocumentTypes",
                columns: new[] { "Id", "Active", "CreatedBy", "CreatedDate", "Description", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Disaster Technology Procedure", null, null, "DTP" },
                    { 2, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Manual supplied by the manufacturer", null, null, "Manual" },
                    { 3, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Photo showing the item in some way.", null, null, "Image" }
                });

            migrationBuilder.InsertData(
                table: "Groups",
                columns: new[] { "Id", "Active", "Code", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "OM", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Operations Management" },
                    { 2, true, "RES", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Response" },
                    { 3, true, "MC", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Mass Care" },
                    { 4, true, "IDC", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Individual Disaster Care" },
                    { 5, true, "REC", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Recovery" },
                    { 6, true, "SS", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Staff Services" },
                    { 7, true, "LOG", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Logistics" },
                    { 8, true, "DST", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Disaster Services Technology" },
                    { 9, true, "IP", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Information Planning" },
                    { 10, true, "ER", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "External Relations" },
                    { 11, true, "FIN", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Finance" }
                });

            migrationBuilder.InsertData(
                table: "PersonnelClassifications",
                columns: new[] { "Id", "Active", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Volunteer" },
                    { 2, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Chapter Employee" },
                    { 3, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "National Employee" },
                    { 4, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "National Disaster Reserve" },
                    { 5, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Other" }
                });

            migrationBuilder.InsertData(
                table: "Positions",
                columns: new[] { "Id", "Active", "Code", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "DIR", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "DRO Director" },
                    { 2, true, "DD", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Deputy Director" },
                    { 3, true, "RCCO", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Red Cross Corrdinating Officer" },
                    { 4, true, "COS", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Chief of Staff" },
                    { 5, true, "EOL", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Elected Official Liaison" },
                    { 6, true, "STA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Staff Advocate" },
                    { 7, true, "AD", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Assistant Director" },
                    { 8, true, "CH", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Chief" },
                    { 9, true, "MN", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Manager" },
                    { 10, true, "SV", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Supervisor" },
                    { 11, true, "SA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Service Associate" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Active", "Code", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "LFC", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Access for people working in the LFC" },
                    { 2, true, "DST Lead", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Access for a DR lead" },
                    { 3, true, "DST Site Lead", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Access for a DR site lead" },
                    { 4, true, "DST CS SA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Access for a DR CS Associate" }
                });

            migrationBuilder.InsertData(
                table: "StaffingCategories",
                columns: new[] { "Id", "Active", "Code", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "Visiting", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Deployment via VC system (T&M)" },
                    { 2, true, "Local", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Local/Spontaneous volunteers (non-T&M)" },
                    { 3, true, "Affiliate", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Non-ARC volunteer from a parner agency" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "Abbreviation", "Active", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, "AL", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Alabama" },
                    { 2, "AK", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Alaska" },
                    { 3, "AZ", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Arizona" },
                    { 4, "AR", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Arkansas" },
                    { 5, "CA", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "California" },
                    { 6, "CO", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Colorado" },
                    { 7, "CT", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Connecticut" },
                    { 8, "DE", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Deleware" },
                    { 9, "FL", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Florida" },
                    { 10, "GA", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Georgia" },
                    { 11, "HI", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Hawaii" },
                    { 12, "ID", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Idaho" },
                    { 13, "IL", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Illinios" },
                    { 14, "IN", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Indiana" },
                    { 15, "IA", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Iowa" },
                    { 16, "KS", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Kansas" },
                    { 17, "KY", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Kentucky" },
                    { 18, "LA", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Louisiana" },
                    { 19, "ME", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Maine" },
                    { 20, "MD", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Maryland" },
                    { 21, "MA", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Massachussetts" },
                    { 22, "MI", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Michigan" },
                    { 23, "MN", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Minnesota" },
                    { 24, "MS", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Mississippi" },
                    { 25, "MO", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Missouri" },
                    { 26, "MT", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Montana" },
                    { 27, "NE", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Nebraska" },
                    { 28, "NV", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Nevada" },
                    { 29, "NH", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "New Hampshire" },
                    { 30, "NJ", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "New Jersey" },
                    { 31, "NM", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "New Mexico" },
                    { 32, "NY", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "New York" },
                    { 33, "NC", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "North Carolina" },
                    { 34, "ND", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "North Dakota" },
                    { 35, "OH", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Ohio" },
                    { 36, "OK", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Oklahoma" },
                    { 37, "OR", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Oregon" },
                    { 38, "PA", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Pennsylvania" },
                    { 39, "RI", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Rhode Island" },
                    { 40, "SC", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "South Carolina" },
                    { 41, "SD", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "South Dakota" },
                    { 42, "TN", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Tennessee" },
                    { 43, "TX", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Texas" },
                    { 44, "UT", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Utah" },
                    { 45, "VT", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Vermont" },
                    { 46, "VA", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Virginia" },
                    { 47, "WA", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Washington" },
                    { 48, "WV", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "West Virginia" },
                    { 49, "WI", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Wisconsin" },
                    { 50, "WY", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Wyoming" },
                    { 51, "DC", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "District of Columbia" },
                    { 52, "AZ", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "American Samoa" },
                    { 53, "GU", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Guam" },
                    { 54, "MP", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Northern Mariana Islands" },
                    { 55, "PR", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Puerto Rico" },
                    { 56, "VI", true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "U.S. Virgin Islands" }
                });

            migrationBuilder.InsertData(
                table: "VehicleColors",
                columns: new[] { "Id", "Active", "Code", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "AM", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Amethyst" },
                    { 2, true, "BG", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Beige" },
                    { 3, true, "BL", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Black" },
                    { 4, true, "BU", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Blue" },
                    { 5, true, "DB", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Blue, Dark" },
                    { 6, true, "LB", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Blue, Light" },
                    { 7, true, "BZ", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Bronze" },
                    { 8, true, "BR", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Brown" },
                    { 9, true, "CA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Camouflage" },
                    { 10, true, "CH", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Chrome" },
                    { 11, true, "CO", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Copper" },
                    { 12, true, "CR", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Cream" },
                    { 13, true, "GO", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Gold" },
                    { 14, true, "GA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Gray" },
                    { 15, true, "GR", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Green" },
                    { 16, true, "DG", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Green, Dark" },
                    { 17, true, "LG", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Green, Light" },
                    { 18, true, "LA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Lavender" },
                    { 19, true, "MA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Maroon" },
                    { 20, true, "MU", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Mauve" },
                    { 21, true, "MC", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Multi-Color" },
                    { 22, true, "OR", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Orange" },
                    { 23, true, "PI", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Pink" },
                    { 24, true, "PR", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Purple" },
                    { 25, true, "RD", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Red" },
                    { 26, true, "SL", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Silver" },
                    { 27, true, "TA", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Tan" },
                    { 28, true, "TP", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Taupe" },
                    { 29, true, "TL", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Teal" },
                    { 30, true, "TW", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Turquoise" },
                    { 31, true, "WH", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "White" },
                    { 32, true, "YL", "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Yellow" }
                });

            migrationBuilder.InsertData(
                table: "VehicleMakes",
                columns: new[] { "Id", "Active", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Acura" },
                    { 2, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Audi" },
                    { 3, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "BMW" },
                    { 4, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Buick" },
                    { 5, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Chevrolet" },
                    { 6, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Chrysler" },
                    { 7, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Dodge" },
                    { 8, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Ford" },
                    { 9, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Geo" },
                    { 10, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "GMC" },
                    { 11, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Honda" },
                    { 12, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Hyundai" },
                    { 13, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Jeep" },
                    { 14, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Kia" },
                    { 15, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Land Rover" },
                    { 16, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Lincoln" },
                    { 17, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "MAZDA" },
                    { 18, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Mercury" },
                    { 19, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "MINI" },
                    { 20, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Mitsubishi" },
                    { 21, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Nissan" },
                    { 22, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Oldsmobile" },
                    { 23, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Plymouth" },
                    { 24, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Pontiac" },
                    { 25, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Saab" },
                    { 26, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Saturn" },
                    { 27, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Suburu" },
                    { 28, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Toyota" },
                    { 29, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Volkswagen" },
                    { 30, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Volvo" }
                });

            migrationBuilder.InsertData(
                table: "Gaps",
                columns: new[] { "Id", "Active", "ActivityId", "CreatedBy", "CreatedDate", "Deleted", "DeletedBy", "DeletedDate", "GroupId", "ModifiedBy", "ModifiedDate", "PositionId" },
                values: new object[,]
                {
                    { 1, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, null, null, 1 },
                    { 2, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, null, null, 2 },
                    { 3, true, 1, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, null, null, 9 },
                    { 4, true, 1, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, null, null, 10 },
                    { 5, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, null, null, 3 },
                    { 6, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, null, null, 4 },
                    { 7, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, null, null, 5 },
                    { 8, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, null, null, 6 },
                    { 9, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 1, null, null, 7 },
                    { 10, true, 2, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 2, null, null, 9 },
                    { 11, true, 2, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 2, null, null, 10 },
                    { 12, true, 2, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 2, null, null, 11 },
                    { 13, true, 3, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 2, null, null, 9 },
                    { 14, true, 3, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 2, null, null, 10 },
                    { 15, true, 3, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 2, null, null, 11 },
                    { 16, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 8 },
                    { 17, true, 1, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 9 },
                    { 18, true, 4, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 9 },
                    { 19, true, 4, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 10 },
                    { 20, true, 4, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 11 },
                    { 21, true, 5, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 9 },
                    { 22, true, 5, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 10 },
                    { 23, true, 5, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 11 },
                    { 24, true, 6, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 9 },
                    { 25, true, 6, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 10 },
                    { 26, true, 6, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 11 },
                    { 27, true, 7, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 9 },
                    { 28, true, 7, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 10 },
                    { 29, true, 7, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 3, null, null, 11 },
                    { 30, true, 8, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 9 },
                    { 31, true, 8, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 10 },
                    { 32, true, 8, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 11 },
                    { 33, true, 9, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 8 },
                    { 34, true, 9, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 9 },
                    { 35, true, 9, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 10 },
                    { 36, true, 9, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 11 },
                    { 37, true, 10, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 8 },
                    { 38, true, 10, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 9 },
                    { 39, true, 10, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 10 },
                    { 40, true, 10, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 4, null, null, 11 },
                    { 41, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, null, null, 8 },
                    { 42, true, 11, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, null, null, 9 },
                    { 43, true, 11, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, null, null, 10 },
                    { 44, true, 11, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, null, null, 11 },
                    { 45, true, 12, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, null, null, 9 },
                    { 46, true, 12, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, null, null, 10 },
                    { 47, true, 12, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, null, null, 11 },
                    { 48, true, 13, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 5, null, null, 11 },
                    { 49, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 8 },
                    { 50, true, 1, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 9 },
                    { 51, true, 14, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 9 },
                    { 52, true, 14, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 10 },
                    { 53, true, 14, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 11 },
                    { 54, true, 15, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 9 },
                    { 55, true, 15, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 10 },
                    { 56, true, 15, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 11 },
                    { 57, true, 16, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 9 },
                    { 58, true, 16, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 10 },
                    { 59, true, 16, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 11 },
                    { 60, true, 17, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 9 },
                    { 61, true, 17, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 10 },
                    { 62, true, 17, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 11 },
                    { 63, true, 18, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 9 },
                    { 64, true, 18, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 10 },
                    { 65, true, 18, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 6, null, null, 11 },
                    { 66, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 8 },
                    { 67, true, 1, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 9 },
                    { 68, true, 19, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 9 },
                    { 69, true, 19, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 10 },
                    { 70, true, 19, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 11 },
                    { 71, true, 20, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 9 },
                    { 72, true, 20, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 10 },
                    { 73, true, 20, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 11 },
                    { 74, true, 21, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 9 },
                    { 75, true, 21, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 10 },
                    { 76, true, 21, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 11 },
                    { 77, true, 22, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 9 },
                    { 78, true, 22, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 10 },
                    { 79, true, 22, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 11 },
                    { 80, true, 23, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 9 },
                    { 81, true, 23, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 10 },
                    { 82, true, 23, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 11 },
                    { 83, true, 24, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 9 },
                    { 84, true, 24, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 10 },
                    { 85, true, 24, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 11 },
                    { 86, true, 25, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 9 },
                    { 87, true, 25, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 10 },
                    { 88, true, 25, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 7, null, null, 11 },
                    { 89, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 8 },
                    { 90, true, 1, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 9 },
                    { 91, true, 26, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 9 },
                    { 92, true, 26, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 10 },
                    { 93, true, 26, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 11 },
                    { 94, true, 27, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 9 },
                    { 95, true, 27, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 10 },
                    { 96, true, 27, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 11 },
                    { 97, true, 28, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 9 },
                    { 98, true, 28, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 10 },
                    { 99, true, 28, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 11 },
                    { 100, true, 29, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 9 },
                    { 101, true, 29, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 10 },
                    { 102, true, 29, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 8, null, null, 11 },
                    { 103, true, 1, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 9, null, null, 9 },
                    { 104, true, 1, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 9, null, null, 10 },
                    { 105, true, 1, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 9, null, null, 11 },
                    { 106, true, 30, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 9, null, null, 9 },
                    { 107, true, 30, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 9, null, null, 10 },
                    { 108, true, 30, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 9, null, null, 11 },
                    { 109, true, 31, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 8 },
                    { 110, true, 31, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 9 },
                    { 111, true, 31, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 10 },
                    { 112, true, 31, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 11 },
                    { 113, true, 32, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 8 },
                    { 114, true, 32, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 9 },
                    { 115, true, 32, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 10 },
                    { 116, true, 32, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 11 },
                    { 117, true, 33, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 8 },
                    { 118, true, 33, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 9 },
                    { 119, true, 33, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 10 },
                    { 120, true, 33, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 11 },
                    { 121, true, 34, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 8 },
                    { 122, true, 34, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 9 },
                    { 123, true, 34, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 10 },
                    { 124, true, 34, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 11 },
                    { 125, true, 35, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 8 },
                    { 126, true, 35, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 9 },
                    { 127, true, 35, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 10 },
                    { 128, true, 35, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 10, null, null, 11 },
                    { 129, true, null, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, null, null, 11, null, null, 8 }
                });

            migrationBuilder.InsertData(
                table: "VehicleModels",
                columns: new[] { "Id", "Active", "CreatedBy", "CreatedDate", "MakeId", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "CL" },
                    { 2, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "ILX" },
                    { 3, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "Integra" },
                    { 4, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "Legend" },
                    { 5, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "MDX" },
                    { 6, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "MDX Sport Hybrid" },
                    { 7, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "NSX" },
                    { 8, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "RDX" },
                    { 9, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "RL" },
                    { 10, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "RLX" },
                    { 11, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "RLX Sport Hybrid" },
                    { 12, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "RSX" },
                    { 13, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "SLX" },
                    { 14, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "TL" },
                    { 15, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "TLX" },
                    { 16, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "TSX" },
                    { 17, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "Vigor" },
                    { 18, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "ZDX" },
                    { 19, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "100" },
                    { 20, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "80" },
                    { 21, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "90" },
                    { 22, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "A3" },
                    { 23, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "A4" },
                    { 24, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "A4 allroad" },
                    { 25, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "A5" },
                    { 26, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "A5 Sport" },
                    { 27, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "A6" },
                    { 28, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "A6 allroad" },
                    { 29, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "A7" },
                    { 30, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "A8" },
                    { 31, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "Cabiolet" },
                    { 32, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "Q3" },
                    { 33, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "Q5" },
                    { 34, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "Q7" },
                    { 35, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "Q8" },
                    { 36, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "Quatro" },
                    { 37, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "R8" },
                    { 38, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "RS 3" },
                    { 39, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "RS 4" },
                    { 40, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "RS 5" },
                    { 41, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "RS 6" },
                    { 42, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "RS 7" },
                    { 43, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "S3" },
                    { 44, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "S4" },
                    { 45, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "S5" },
                    { 46, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "S6" },
                    { 47, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "S7" },
                    { 48, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "S8" },
                    { 49, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "SQ5" },
                    { 50, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "TT" },
                    { 51, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "allroad" },
                    { 52, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "e-tron" },
                    { 53, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "1 Series" },
                    { 54, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "2 Series" },
                    { 55, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "3 Series" },
                    { 56, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "4 Series" },
                    { 57, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "5 Series" },
                    { 58, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "6 Series" },
                    { 59, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "7 Series" },
                    { 60, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "8 Series" },
                    { 61, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "Alpina B7" },
                    { 62, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "M" },
                    { 63, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "M2" },
                    { 64, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "M3" },
                    { 65, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "M4" },
                    { 66, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "M5" },
                    { 67, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "M6" },
                    { 68, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "X1" },
                    { 69, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "X2" },
                    { 70, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "X3" },
                    { 71, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "X4" },
                    { 72, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "X5" },
                    { 73, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "X5 M" },
                    { 74, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "X6" },
                    { 75, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "X6 M" },
                    { 76, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "X7" },
                    { 77, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "Z3" },
                    { 78, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "Z4" },
                    { 79, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "Z4 M" },
                    { 80, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "Z8" },
                    { 81, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "i3" },
                    { 82, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "i8" },
                    { 83, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Cascada" },
                    { 84, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Century" },
                    { 85, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Enclave" },
                    { 86, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Encore" },
                    { 87, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Encore GX" },
                    { 88, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Envision" },
                    { 89, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "LaCrosse" },
                    { 90, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "LeSabre" },
                    { 91, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Lucerne" },
                    { 92, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Park Avenue" },
                    { 93, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Rainier" },
                    { 94, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Regal" },
                    { 95, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Regal Sportback" },
                    { 96, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Regal TourX" },
                    { 97, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Rendezvous" },
                    { 98, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Riviera" },
                    { 99, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Roadmaster" },
                    { 100, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Skylark" },
                    { 101, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Terraza" },
                    { 102, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "Verano" },
                    { 103, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "1500 Extended Cab" },
                    { 104, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "1500 Regular Cab" },
                    { 105, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "2500 Crew Cab" },
                    { 106, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "2500 Extended Cab" },
                    { 107, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "2500 HD Extended Cab" },
                    { 108, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "2500 HD Regular Cab" },
                    { 109, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "2500 Regular Cab" },
                    { 110, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "3500 Crew Cab" },
                    { 111, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "3500 Extended Cab" },
                    { 112, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "3500 HD Extended Cab" },
                    { 113, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "3500 HD Regular Cab" },
                    { 114, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "3500 Regular Cab" },
                    { 115, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "APV Cargo" },
                    { 116, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Astro Cargo" },
                    { 117, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Astro Passenger" },
                    { 118, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Avalanche" },
                    { 119, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Avalanche 1500" },
                    { 120, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Avalanche 2500" },
                    { 121, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Aveo" },
                    { 122, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Beretta" },
                    { 123, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Blazer" },
                    { 124, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Bolt EV" },
                    { 125, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Camaro" },
                    { 126, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Caprice" },
                    { 127, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Caprice Classic" },
                    { 128, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Captiva Sport" },
                    { 129, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Cavalier" },
                    { 130, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "City Express" },
                    { 131, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Classic" },
                    { 132, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Cobalt" },
                    { 133, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Colorado Crew Cab" },
                    { 134, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Colorado Extended Cab" },
                    { 135, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Colordo Regular Cab" },
                    { 136, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Corsica" },
                    { 137, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Corvette" },
                    { 138, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Cruze" },
                    { 139, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Cruze Limited" },
                    { 140, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Equinox" },
                    { 141, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Express 1500 Cargo" },
                    { 142, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Express 1500 Passenger" },
                    { 143, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Express 2500 Cargo" },
                    { 144, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Express 2500 Passenger" },
                    { 145, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Express 3500 Cargo" },
                    { 146, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Express 3500 Passenger" },
                    { 147, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "G-Series 1500" },
                    { 148, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "G-Series 2500" },
                    { 149, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "G-Series 3500" },
                    { 150, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "G-Series G10" },
                    { 151, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "G-Series G20" },
                    { 152, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "G-Series G30" },
                    { 153, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "HHR" },
                    { 154, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Impala" },
                    { 155, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Impala Limited" },
                    { 156, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Lumina" },
                    { 157, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Lumina APV" },
                    { 158, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Lumina Cargo" },
                    { 159, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Lumina Passenger" },
                    { 160, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Malibu" },
                    { 161, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Malibu (Classic)" },
                    { 162, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Malibu Limited" },
                    { 163, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Metro" },
                    { 164, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Monte Carlo" },
                    { 165, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Prizm" },
                    { 166, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "S10 Blazor" },
                    { 167, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "S10 Crew Cab" },
                    { 168, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "S10 Extended Cab" },
                    { 169, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "S10 Regular Cab" },
                    { 170, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "SS" },
                    { 171, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "SSR" },
                    { 172, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 1500 Crew Cab" },
                    { 173, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 1500 Extended Cab" },
                    { 174, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 1500 HD Crew Cab" },
                    { 175, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 1500 Regular Cab" },
                    { 176, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 2500 HD Crew Cab" },
                    { 177, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 2500 HD Extended Cab" },
                    { 178, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 2500 HD Regular Cab" },
                    { 179, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 3500 Crew Cab" },
                    { 180, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 3500 Extended Cab" },
                    { 181, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Silverado 3500 Regular Cab" },
                    { 182, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Spark" },
                    { 183, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Spark EV" },
                    { 184, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Sportvan G10" },
                    { 185, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Sportvan G20" },
                    { 186, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Sportvan G30" },
                    { 187, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Suburban" },
                    { 188, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Suburban 1500" },
                    { 189, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Suburban 2500" },
                    { 190, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Suburban 3500HD" },
                    { 191, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Tahoe" },
                    { 192, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Tracker" },
                    { 193, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "TrailBlazer" },
                    { 194, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Traverse" },
                    { 195, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Trax" },
                    { 196, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Uplander Cargo" },
                    { 197, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Uplander Passenger" },
                    { 198, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Venture Cargo" },
                    { 199, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Venture Passender" },
                    { 200, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "Volt" },
                    { 201, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "200" },
                    { 202, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "300" },
                    { 203, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "300M" },
                    { 204, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Aspen" },
                    { 205, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Cirrus" },
                    { 206, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Concorde" },
                    { 207, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Crossfire" },
                    { 208, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Fifth Ave" },
                    { 209, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Grand Voyager" },
                    { 210, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Imperial" },
                    { 211, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "LHS" },
                    { 212, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "LeBaron" },
                    { 213, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "New Yorker" },
                    { 214, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "PT Cruiser" },
                    { 215, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Pacifica" },
                    { 216, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Pacifica Hybrid" },
                    { 217, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Prowler" },
                    { 218, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Sebring" },
                    { 219, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Town & Country" },
                    { 220, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "Voyager" },
                    { 221, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Avenger" },
                    { 222, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Caliber" },
                    { 223, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Caravan Cargo" },
                    { 224, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Caravan Passenger" },
                    { 225, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Challenger" },
                    { 226, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Charger" },
                    { 227, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Colt" },
                    { 228, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "D150 Club Cab" },
                    { 229, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "D150 Regular Cab" },
                    { 230, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "D250 Club Cab" },
                    { 231, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "D250 Regular Cab" },
                    { 232, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "D350 Club Cab" },
                    { 233, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "D350 Regular Cab" },
                    { 234, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Dakota Club Cab" },
                    { 235, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Dakota Crew Cab" },
                    { 236, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Dakota Extended Cab" },
                    { 237, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Dakota Quad Cab" },
                    { 238, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Dakota Regular Cab" },
                    { 239, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Dart" },
                    { 240, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Daytona" },
                    { 241, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Durango" },
                    { 242, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Dynasty" },
                    { 243, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Grand Caravan Cargo" },
                    { 244, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Grand Caravan Passenger" },
                    { 245, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Intrepid" },
                    { 246, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Journey" },
                    { 247, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Magnum" },
                    { 248, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Monaco" },
                    { 249, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Neon" },
                    { 250, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Nitro" },
                    { 251, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 1500 Club Cab" },
                    { 252, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 1500 Crew Cab" },
                    { 253, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 1500 Mega Cab" },
                    { 254, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 1500 Quad Cab" },
                    { 255, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 1500 Regular Cab" },
                    { 256, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 2500 Club Cab" },
                    { 257, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 2500 Crew Cab" },
                    { 258, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 2500 Mega Cab" },
                    { 259, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 2500 Quad Cab" },
                    { 260, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 2500 Regular Cab" },
                    { 261, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 3500 Club Cab" },
                    { 262, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 3500 Crew Cab" },
                    { 263, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 3500 Mega Cab" },
                    { 264, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 3500 Quad Cab" },
                    { 265, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 3500 Regular Cab" },
                    { 266, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram 50 Regular Cab" },
                    { 267, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Van 1500" },
                    { 268, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Van 2500" },
                    { 269, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Van 3500" },
                    { 270, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Van B150" },
                    { 271, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Van B250" },
                    { 272, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Van B350" },
                    { 273, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Wagon 1500" },
                    { 274, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Wagon 2500" },
                    { 275, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Wagon 3500" },
                    { 276, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Wagon B150" },
                    { 277, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Wagon B250" },
                    { 278, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ram Wagon B350" },
                    { 279, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Ramcharger" },
                    { 280, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Shadow" },
                    { 281, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Spirit" },
                    { 282, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Sprinter 2500 Cargo" },
                    { 283, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Sprinter 2500 Passenger" },
                    { 284, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Sprinter 3500 Cargo" },
                    { 285, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Stealth" },
                    { 286, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Stratus" },
                    { 287, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "Viper" },
                    { 288, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Aerostar Cargo" },
                    { 289, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Aerostar Passenger" },
                    { 290, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Aspirce" },
                    { 291, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Bronco" },
                    { 292, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Bronco Sport" },
                    { 293, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "C-MAX Energi" },
                    { 294, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "C-MAX Hybrid" },
                    { 295, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Club Wagon" },
                    { 296, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Contour" },
                    { 297, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Crown Victoria" },
                    { 298, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "E150 Cargo" },
                    { 299, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "E150 Passenger" },
                    { 300, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "E150 Super Duty Cargo" },
                    { 301, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "E150 Super Duty Passenger" },
                    { 302, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "E250 Cargo" },
                    { 303, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "E250 Super Duty Cargo" },
                    { 304, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "E350 Super Duty Cargo" },
                    { 305, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "E350 Super Duty Passenger" },
                    { 306, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "EcoSport" },
                    { 307, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Econoline E150 Cargo" },
                    { 308, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Econoline E250 Cargo" },
                    { 309, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Econoline E350 Cargo" },
                    { 310, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Econoline E350 Super Duty Cargo" },
                    { 311, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Econoline E350 Super Duty Passenger" },
                    { 312, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Edge" },
                    { 313, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Escape" },
                    { 314, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Escort" },
                    { 315, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Excursion" },
                    { 316, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Expedition" },
                    { 317, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Expedition EL" },
                    { 318, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Expedition MAX" },
                    { 319, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Explorer" },
                    { 320, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Explorer Sport" },
                    { 321, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Explorer Sport Trac" },
                    { 322, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F150 Regular Cab" },
                    { 323, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F150 Super Cab" },
                    { 324, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F150 SuperCrew Cab" },
                    { 325, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F250 Crew Cab" },
                    { 326, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F250 Regular Cab" },
                    { 327, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F250 Super Cab" },
                    { 328, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F250 Super Duty Crew Cab" },
                    { 329, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F250 Super Duty Regular Cab" },
                    { 330, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F250 Super Duty Super Cab" },
                    { 331, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F350 Crew Cab" },
                    { 332, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F350 Regular Cab" },
                    { 333, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F350 Super Cab" },
                    { 334, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F350 Super Duty Crew Cab" },
                    { 335, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F350 Super Duty Regular Cab" },
                    { 336, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F350 Super Duty Super Cab" },
                    { 337, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "F450 Super Duty Crew Cab" },
                    { 338, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Festiva" },
                    { 339, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Fiesta" },
                    { 340, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Five Hundred" },
                    { 341, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Flex" },
                    { 342, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Focus" },
                    { 343, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Focus ST" },
                    { 344, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Freestar Cargo" },
                    { 345, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Freestar Passenger" },
                    { 346, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Freestyle" },
                    { 347, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Fusion" },
                    { 348, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Fusion Energi" },
                    { 349, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "GT" },
                    { 350, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Mustang" },
                    { 351, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Probe" },
                    { 352, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Ranger Regular Cab" },
                    { 353, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Ranger Super Cab" },
                    { 354, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Ranger SuperCrew" },
                    { 356, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Taurus" },
                    { 357, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Taurus X" },
                    { 358, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Tempo" },
                    { 359, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Thunderbird" },
                    { 360, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Transit 150 Van" },
                    { 361, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Transit 150 Wagon" },
                    { 362, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Transit 250 Van" },
                    { 363, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Transit 350 HD Van" },
                    { 364, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Transit 350 Van" },
                    { 365, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Transit 350 Wagon" },
                    { 366, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Transit Connect Cargo" },
                    { 367, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Transit Connect Passenger" },
                    { 368, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Windstar Cargo" },
                    { 369, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "Windstar Passenger" },
                    { 370, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "ZX2" },
                    { 371, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, null, null, "Metro" },
                    { 372, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, null, null, "Prizm" },
                    { 373, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, null, null, "Storm" },
                    { 374, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, null, null, "Tracker" },
                    { 375, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "1500 Club Coupe" },
                    { 376, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "1500 Regular Cab" },
                    { 377, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "2500 Club Coupe" },
                    { 378, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "2500 Regular Cab" },
                    { 379, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "3500 Club Coupe" },
                    { 380, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "3500 Regular Cab" },
                    { 381, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Acadia" },
                    { 382, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Acadia Limited" },
                    { 383, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Canyon Crew Cab" },
                    { 384, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Canyon Extended Cab" },
                    { 385, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Canyon Regular Cab" },
                    { 386, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Envoy" },
                    { 387, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Envoy XL" },
                    { 388, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Envoy XUV" },
                    { 389, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Hummer EV" },
                    { 390, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Jimmy" },
                    { 391, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Rally Wagon 1500" },
                    { 392, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Rally Wagon 2500" },
                    { 393, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Rally Wagon 3500" },
                    { 394, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Rally Wagon G2500" },
                    { 395, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Rally Wagon G3500" },
                    { 396, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Safari Cargo" },
                    { 397, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Safari Passenger" },
                    { 398, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Savana 1500 Cargo" },
                    { 399, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Savana 1500 Passenger" },
                    { 400, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Savana 2500 Cargo" },
                    { 401, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Savana 2500 Passenger" },
                    { 402, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Savana 3500 Cargo" },
                    { 403, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Savana 3500 Passenger" },
                    { 404, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 1500 Crew Cab" },
                    { 405, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 1500 Extended Cab" },
                    { 406, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 1500 HD Crew Cab" },
                    { 407, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 2500 Crew Cab" },
                    { 408, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 2500 HD Crew Cab" },
                    { 409, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 2500 HD Extended Cab" },
                    { 410, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 2500 Regular Cab" },
                    { 411, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 3500 Crew Cab" },
                    { 412, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 3500 Extended Cab" },
                    { 413, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 3500 HD Crew Cab" },
                    { 414, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 3500 HD Double Cab" },
                    { 415, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 3500 HD Extended Cab" },
                    { 416, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 3500 HD Regular Cab" },
                    { 417, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sierra 3500 Regular Cab" },
                    { 418, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sonoma Club Cab" },
                    { 419, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sonoma Club Coupe Cab" },
                    { 420, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sonoma Crew Cab" },
                    { 421, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sonoma Extended Cab" },
                    { 422, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Sonoma Regular Cab" },
                    { 423, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Suburban 1500" },
                    { 424, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Suburban 2500" },
                    { 425, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Terrain" },
                    { 426, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Vandura 1500" },
                    { 427, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Vandura 2500" },
                    { 428, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Vandura 3500" },
                    { 429, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Vandura G1500" },
                    { 430, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Vandura G2500" },
                    { 431, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Vandura G3500" },
                    { 432, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Yukon" },
                    { 433, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Yukon XL" },
                    { 434, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Yukon XL 1500" },
                    { 435, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "Yukon XL 2500" },
                    { 436, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Accord" },
                    { 437, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Accord Crosstour" },
                    { 438, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Accord Hybrid" },
                    { 439, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "CR-V" },
                    { 440, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "CR-V Hybrid" },
                    { 441, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "CR-Z" },
                    { 442, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Civic" },
                    { 443, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Civic Type R" },
                    { 444, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Clarity Electric" },
                    { 445, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Clarity Fuel Cell" },
                    { 446, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Clarity Plug-In Hybrid" },
                    { 447, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Crosstour" },
                    { 448, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Element" },
                    { 449, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Fit" },
                    { 450, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "HR-V" },
                    { 451, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Insight" },
                    { 452, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Odyssey" },
                    { 453, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Passport" },
                    { 454, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Pilot" },
                    { 455, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Prelude" },
                    { 456, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "Ridgeline" },
                    { 457, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "S2000" },
                    { 458, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, null, null, "del Sol" },
                    { 459, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Accent" },
                    { 460, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Azera" },
                    { 461, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Elantra" },
                    { 462, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Elantra GT" },
                    { 463, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Entourage" },
                    { 464, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Equus" },
                    { 465, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Excel" },
                    { 466, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Genesis" },
                    { 467, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Genesis Coupe" },
                    { 468, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Ioniq Electric" },
                    { 469, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Ioniq Hybrid" },
                    { 470, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Inoiq Plug-in Hybrid" },
                    { 471, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Kona Electric" },
                    { 472, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "NEXO" },
                    { 473, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Palisade" },
                    { 474, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Santa Fe" },
                    { 475, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Sante Fe Sport" },
                    { 476, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Sante Fe XL" },
                    { 477, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Scoupe" },
                    { 478, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Sonata" },
                    { 479, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Sonata Hybrid" },
                    { 480, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Sonata Plug-in Hybrid" },
                    { 481, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Tiburon" },
                    { 482, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Tucson" },
                    { 483, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Tucson Fuel Cell" },
                    { 484, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Veloster" },
                    { 485, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "Veracruz" },
                    { 486, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, null, null, "XG350" },
                    { 487, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Cherokee" },
                    { 488, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Comanche Regular Cab" },
                    { 489, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Commander" },
                    { 490, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Compass" },
                    { 491, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Gladiator" },
                    { 492, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Grand Cherokee" },
                    { 493, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Grand Cherokee L" },
                    { 494, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Grand Wagoneer" },
                    { 495, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Liberty" },
                    { 496, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Patriot" },
                    { 497, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Renegade" },
                    { 498, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Wrangler" },
                    { 499, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, null, null, "Wrangler Unlimited" },
                    { 500, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Amanti" },
                    { 501, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Cadenza" },
                    { 502, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Forte" },
                    { 503, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Forte Koup" },
                    { 504, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Forte5" },
                    { 505, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "K5" },
                    { 506, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "K900" },
                    { 507, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Niro" },
                    { 508, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Niro EV" },
                    { 509, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Niro Plug-in Hybrid" },
                    { 510, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Optima" },
                    { 511, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Optima Hybrid" },
                    { 512, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Optima Plug-in Hybrid" },
                    { 513, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Rio" },
                    { 514, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Rondo" },
                    { 515, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Sedona" },
                    { 516, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Seltos" },
                    { 517, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Sephia" },
                    { 518, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Sorento" },
                    { 519, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Soul" },
                    { 520, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Soul EV" },
                    { 521, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Spectra" },
                    { 522, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Sportage" },
                    { 523, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Stinger" },
                    { 524, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, null, null, "Telluride" },
                    { 525, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Defender 110" },
                    { 526, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Defender 90" },
                    { 527, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Discovery" },
                    { 528, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Discovery Series II" },
                    { 529, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Discovery Sport" },
                    { 530, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Freelander" },
                    { 531, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "LR2" },
                    { 532, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "LR3" },
                    { 533, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "LR4" },
                    { 534, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Range Rover" },
                    { 535, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Range Rover Evoque" },
                    { 536, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Range Rover Sport" },
                    { 537, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, null, null, "Range Rover Velar" },
                    { 538, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Aviator" },
                    { 539, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Blackwood" },
                    { 540, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Continental" },
                    { 541, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Corsair" },
                    { 542, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "LS" },
                    { 543, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "MKC" },
                    { 544, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "MKS" },
                    { 545, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "MKT" },
                    { 546, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "MKX" },
                    { 547, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "MKZ" },
                    { 548, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Mark LT" },
                    { 549, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Mark VII" },
                    { 550, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Mark VIII" },
                    { 551, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Nautilus" },
                    { 552, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Navigator" },
                    { 553, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Navigator L" },
                    { 554, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Town Car" },
                    { 555, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, null, null, "Zephyr" },
                    { 556, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "323" },
                    { 557, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "626" },
                    { 558, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "929" },
                    { 559, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "B-Series Cab Plus" },
                    { 560, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "B-Series Extended Cab" },
                    { 561, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "B-Series Regular Cab" },
                    { 562, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "CX-3" },
                    { 563, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "CX-30" },
                    { 564, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "CX-5" },
                    { 565, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "CX-7" },
                    { 566, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "CX-9" },
                    { 567, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "MAZDA2" },
                    { 568, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "MAZDA3" },
                    { 569, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "MAZDA5" },
                    { 570, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "MAZDA6" },
                    { 571, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "MPV" },
                    { 572, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "MX-3" },
                    { 573, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "MX-5 Miata" },
                    { 574, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "MX-5 Miata RF" },
                    { 575, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "MX-6" },
                    { 576, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "Millenia" },
                    { 577, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "Navajo" },
                    { 578, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "Protege" },
                    { 579, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "RX-7" },
                    { 580, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "RX-8" },
                    { 581, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, null, null, "Tribute" },
                    { 582, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Capri" },
                    { 583, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Cougar" },
                    { 584, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Grand Marquis" },
                    { 585, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Marauder" },
                    { 586, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Mariner" },
                    { 587, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Milan" },
                    { 588, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Montego" },
                    { 589, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Monterey" },
                    { 590, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Mountaineer" },
                    { 591, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Mystique" },
                    { 592, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Sable" },
                    { 593, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Topaz" },
                    { 594, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Tracer" },
                    { 595, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, null, null, "Villager" },
                    { 596, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, null, null, "Clubman" },
                    { 597, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, null, null, "Convertible" },
                    { 598, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, null, null, "Cooper" },
                    { 599, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, null, null, "Countryman" },
                    { 600, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, null, null, "Hardtop" },
                    { 601, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, null, null, "Hardtop 2 Door" },
                    { 602, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, null, null, "Hardtop 4 Door" },
                    { 603, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, null, null, "Pacer" },
                    { 604, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, null, null, "Roadster" },
                    { 605, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "3000GT" },
                    { 606, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Diamante" },
                    { 607, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Eclipse" },
                    { 608, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Eclipse Cross" },
                    { 609, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Endeavor" },
                    { 610, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Expo" },
                    { 611, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Galant" },
                    { 612, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Lancer" },
                    { 613, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Lancer Evolotion" },
                    { 614, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Might Max Macro Cab" },
                    { 615, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Mirage" },
                    { 616, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Mirage G4" },
                    { 617, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Montero" },
                    { 618, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Montero Sport" },
                    { 619, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Outlander" },
                    { 620, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Outlander Sport" },
                    { 621, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Precis" },
                    { 622, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Raider Double Cab" },
                    { 623, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "Raider Extended Cab" },
                    { 624, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, null, null, "i-MiEV" },
                    { 625, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "200SX" },
                    { 626, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "240SX" },
                    { 627, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "300ZX" },
                    { 628, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "350Z" },
                    { 629, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "370Z" },
                    { 630, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Altima" },
                    { 631, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Armada" },
                    { 632, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Frontier Crew Cab" },
                    { 633, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Frontier King Cab" },
                    { 634, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Frontier Regular Cab" },
                    { 635, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "GT-R" },
                    { 636, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "JUKE" },
                    { 637, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Kicks" },
                    { 638, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "King Cab" },
                    { 639, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "LEAF" },
                    { 640, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Maxima" },
                    { 641, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Murano" },
                    { 642, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "NV1500 Cargo" },
                    { 643, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "NV200" },
                    { 644, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "NV200 Taxi" },
                    { 645, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "NV2500 HD Cargo" },
                    { 646, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "NV3500 HD Cargo" },
                    { 647, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "NV3500 HD Passenger" },
                    { 648, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "NX" },
                    { 649, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Pathfinder" },
                    { 650, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Pathfinder Armada" },
                    { 651, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Quest" },
                    { 652, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Regular Cab" },
                    { 653, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Rogue" },
                    { 654, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Rogue Select" },
                    { 655, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Rogue Sport" },
                    { 656, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Sentra" },
                    { 657, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "TITAN Single Cab" },
                    { 658, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "TITAN XD Crew Cab" },
                    { 659, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "TITAN XD King Cab" },
                    { 660, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "TITAN XD Single Cab" },
                    { 661, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Titan Crew Cab" },
                    { 662, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Titan King Cab" },
                    { 663, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Versa" },
                    { 664, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "Versa Note" },
                    { 665, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "XTerra" },
                    { 666, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, null, null, "cube" },
                    { 667, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "88" },
                    { 668, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "98" },
                    { 669, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Achieva" },
                    { 670, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Alero" },
                    { 671, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Aurora" },
                    { 672, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Bravada" },
                    { 673, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Ciera" },
                    { 674, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Custom Cruiser" },
                    { 675, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Cutlass" },
                    { 676, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Cutlass Ciera" },
                    { 677, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Cutlass Cruiser" },
                    { 678, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Cutlass Supreme" },
                    { 679, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Intrigue" },
                    { 680, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "LSS" },
                    { 681, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Regency" },
                    { 682, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Silhouette" },
                    { 683, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, null, null, "Tornado" },
                    { 684, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Acclaim" },
                    { 685, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Breeze" },
                    { 686, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Colt" },
                    { 687, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Colt Vista" },
                    { 688, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Grand Voyager" },
                    { 689, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Laser" },
                    { 690, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Neon" },
                    { 691, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Prowler" },
                    { 692, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Sundance" },
                    { 693, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, null, null, "Voyager" },
                    { 694, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Aztek" },
                    { 695, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Bonneville" },
                    { 696, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Firebird" },
                    { 697, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "G3" },
                    { 698, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "G5" },
                    { 699, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "G6" },
                    { 700, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "G8" },
                    { 701, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "GTO" },
                    { 702, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Grand Am" },
                    { 703, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Grand Prix" },
                    { 704, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "LeMans" },
                    { 705, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Montana" },
                    { 706, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Montana SV6" },
                    { 707, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Solstice" },
                    { 708, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Sunbird" },
                    { 709, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Sunfire" },
                    { 710, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Torrent" },
                    { 711, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Trans Sport" },
                    { 712, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, null, null, "Vibe" },
                    { 713, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, null, null, "3-Sep" },
                    { 714, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, null, null, "5-Sep" },
                    { 715, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, null, null, "9-2X" },
                    { 716, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, null, null, "9-4X" },
                    { 717, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, null, null, "9-7X" },
                    { 718, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, null, null, "900" },
                    { 719, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, null, null, "9000" },
                    { 720, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, null, null, "Astra" },
                    { 721, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, null, null, "Aura" },
                    { 722, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, null, null, "Ion" },
                    { 723, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, null, null, "L-Series" },
                    { 724, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, null, null, "Outlook" },
                    { 725, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, null, null, "Relay" },
                    { 726, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, null, null, "S-Series" },
                    { 727, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, null, null, "SKY" },
                    { 728, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, null, null, "VUE" },
                    { 729, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Ascent" },
                    { 730, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "B9 Tribeca" },
                    { 731, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "BRZ" },
                    { 732, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Baja" },
                    { 733, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Crosstrek" },
                    { 734, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Forester" },
                    { 735, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Impreza" },
                    { 736, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Justy" },
                    { 737, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Legacy" },
                    { 738, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Loyale" },
                    { 739, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Outback" },
                    { 740, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "SVX" },
                    { 741, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "Tribeca" },
                    { 742, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "WRX" },
                    { 743, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, null, null, "XV Crosstrek" },
                    { 744, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "4Runner" },
                    { 745, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "86" },
                    { 746, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Avalon" },
                    { 747, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Avalon Hybrid" },
                    { 748, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "C-HR" },
                    { 749, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Camry" },
                    { 750, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Camry Hybrid" },
                    { 751, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Celica" },
                    { 752, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Corolla" },
                    { 753, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Corolla Hatchback" },
                    { 754, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Corolla Hybrid" },
                    { 755, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Corolla iM" },
                    { 756, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Echo" },
                    { 757, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "FJ Cruiser" },
                    { 758, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "GR Supra" },
                    { 759, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Highlander" },
                    { 760, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Highlander Hybrid" },
                    { 761, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Land Cruiser" },
                    { 762, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "MR2" },
                    { 763, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Matrix" },
                    { 764, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Mirai" },
                    { 765, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Paseo" },
                    { 766, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Previa" },
                    { 767, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Prius" },
                    { 768, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Prius Plug-in Hybrid" },
                    { 769, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Prius Prime" },
                    { 770, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Prius c" },
                    { 771, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Prius v" },
                    { 772, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "RAV4" },
                    { 773, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "RAV4 Hybrid" },
                    { 774, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Regular Cab" },
                    { 775, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Sequoia" },
                    { 776, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Sienna" },
                    { 777, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Solara" },
                    { 778, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Supra" },
                    { 779, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "T100 Regular Cab" },
                    { 780, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "T100 Xtracab" },
                    { 781, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Tacoma Access Cab" },
                    { 782, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Tacoma Double Cab" },
                    { 783, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Tacoma Regular Cab" },
                    { 784, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Tacoma Xtracab" },
                    { 785, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Tercel" },
                    { 786, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Tundra Access Cab" },
                    { 787, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Tundra CrewMax" },
                    { 788, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Tundra Double Cab" },
                    { 789, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Tundra Regular Cab" },
                    { 790, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Venza" },
                    { 791, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Xtra Cab" },
                    { 792, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Yaris" },
                    { 793, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Yaris Hatchback" },
                    { 794, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, null, null, "Yaris iA" },
                    { 795, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Arteon" },
                    { 796, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Atlas" },
                    { 797, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Atlas Cross Sport" },
                    { 798, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Beetle" },
                    { 799, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "CC" },
                    { 800, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Cabrio" },
                    { 801, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Cabriolet" },
                    { 802, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Corrado" },
                    { 803, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Eos" },
                    { 804, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Eurovan" },
                    { 805, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Fox" },
                    { 806, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "GLI" },
                    { 807, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "GTI" },
                    { 808, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Golf" },
                    { 809, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Golf Alltrack" },
                    { 810, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Golf GTI" },
                    { 811, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Golf III" },
                    { 812, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Golf R" },
                    { 813, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Golf SportWagen" },
                    { 814, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Jetta" },
                    { 815, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Jetta GLI" },
                    { 816, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Jetta III" },
                    { 817, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Jetta SportWagen" },
                    { 818, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "New Beetle" },
                    { 819, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Passat" },
                    { 820, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Phaeton" },
                    { 821, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "R32" },
                    { 822, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Rabbit" },
                    { 823, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Routan" },
                    { 824, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Tiguan" },
                    { 825, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Tiguan Limited" },
                    { 826, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Touareg" },
                    { 827, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "Touareg 2" },
                    { 828, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, null, null, "e-Golf" },
                    { 829, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "240" },
                    { 830, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "740" },
                    { 831, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "850" },
                    { 832, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "940" },
                    { 833, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "960" },
                    { 834, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "C30" },
                    { 835, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "C70" },
                    { 836, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "S40" },
                    { 837, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "S60" },
                    { 838, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "S70" },
                    { 839, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "S80" },
                    { 840, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "S90" },
                    { 841, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "V40" },
                    { 842, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "V50" },
                    { 843, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "V60" },
                    { 844, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "V70" },
                    { 845, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "V90" },
                    { 846, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "XC40" },
                    { 847, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "XC60" },
                    { 848, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "XC70" },
                    { 849, true, "dbseeder", new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, null, null, "XC90" }
                });

            migrationBuilder.CreateIndex(
                name: "UC_Activities_NameCode",
                table: "Activities",
                columns: new[] { "Name", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_ApiKeys_Name",
                table: "ApiKeys",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_DisasterResponses_Number",
                table: "DisasterResponses",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_DocumentTypes_Name",
                table: "DocumentTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_DrGaps_StaffDeploymentIdGapId",
                table: "DrStaffGaps",
                columns: new[] { "StaffDeploymentId", "GapId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gaps_GroupId",
                table: "Gaps",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Gaps_PositionId",
                table: "Gaps",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "UC_Gaps_ActivityIdGroupIdPositionId",
                table: "Gaps",
                columns: new[] { "ActivityId", "GroupId", "PositionId" },
                unique: true,
                filter: "[ActivityId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UC_Groups_Code",
                table: "Groups",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_PersonnelClassifications_Name",
                table: "PersonnelClassifications",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_Positions_Code",
                table: "Positions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_Roles_Code",
                table: "Roles",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_StaffDeployments_StaffIdDeployDateDisasterResponseId",
                table: "StaffDeployments",
                columns: new[] { "StaffId", "DeployDate", "DisasterResponseId" },
                unique: true,
                filter: "[DeployDate] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UC_StaffingCategories_Name",
                table: "StaffingCategories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_States_NameAbbreviation",
                table: "States",
                columns: new[] { "Name", "Abbreviation" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_VehicleColors_CodeName",
                table: "VehicleColors",
                columns: new[] { "Code", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UC_VehicleMakes_Name",
                table: "VehicleMakes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_MakeId",
                table: "VehicleModels",
                column: "MakeId");

            migrationBuilder.CreateIndex(
                name: "UC_VehicleModels_NameMakeId",
                table: "VehicleModels",
                columns: new[] { "Name", "MakeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApiKeys");

            migrationBuilder.DropTable(
                name: "AuditEntries");

            migrationBuilder.DropTable(
                name: "DisasterResponses");

            migrationBuilder.DropTable(
                name: "DocumentTypes");

            migrationBuilder.DropTable(
                name: "DrStaffGaps");

            migrationBuilder.DropTable(
                name: "Gaps");

            migrationBuilder.DropTable(
                name: "PersonnelClassifications");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "StaffDeployments");

            migrationBuilder.DropTable(
                name: "StaffingCategories");

            migrationBuilder.DropTable(
                name: "States");

            migrationBuilder.DropTable(
                name: "VehicleColors");

            migrationBuilder.DropTable(
                name: "VehicleModels");

            migrationBuilder.DropTable(
                name: "Activities");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Positions");

            migrationBuilder.DropTable(
                name: "Staff");

            migrationBuilder.DropTable(
                name: "VehicleMakes");
        }
    }
}
