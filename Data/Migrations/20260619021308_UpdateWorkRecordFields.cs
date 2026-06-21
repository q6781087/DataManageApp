using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataManageApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWorkRecordFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkRecords_Status",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "WorkRecords");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "WorkRecords",
                newName: "Quantity");

            migrationBuilder.AddColumn<string>(
                name: "AirValve",
                table: "WorkRecords",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BagHeight",
                table: "WorkRecords",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BagWidth",
                table: "WorkRecords",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Bottom",
                table: "WorkRecords",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Material",
                table: "WorkRecords",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrintMethod",
                table: "WorkRecords",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Process",
                table: "WorkRecords",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Style",
                table: "WorkRecords",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AirValve",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "BagHeight",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "BagWidth",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "Bottom",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "Material",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "PrintMethod",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "Process",
                table: "WorkRecords");

            migrationBuilder.DropColumn(
                name: "Style",
                table: "WorkRecords");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "WorkRecords",
                newName: "Status");

            migrationBuilder.AddColumn<int>(
                name: "Priority",
                table: "WorkRecords",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_WorkRecords_Status",
                table: "WorkRecords",
                column: "Status");
        }
    }
}
