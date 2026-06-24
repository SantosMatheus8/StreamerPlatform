using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Streamer.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAudioBlobToSong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AudioBlobName",
                table: "Songs",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AudioUrl",
                table: "Songs",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AudioBlobName", "AudioUrl" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AudioBlobName",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "AudioUrl",
                table: "Songs");
        }
    }
}
