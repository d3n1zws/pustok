using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Pustok.Migrations
{
    /// <inheritdoc />
    public partial class SeedOpenLibraryData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Jorge Luis Borges" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Robert A. Heinlein" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Robert Silverberg" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Neal Stephenson" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "Neil Gaiman" }
                });

            migrationBuilder.InsertData(
                table: "Images",
                columns: new[] { "Id", "ImageUrl" },
                values: new object[,]
                {
                    { new Guid("11111111-cccc-cccc-cccc-111111111111"), "https://covers.openlibrary.org/b/id/10832290.jpg" },
                    { new Guid("11111111-dddd-dddd-dddd-111111111111"), "https://covers.openlibrary.org/b/id/6694958.jpg" },
                    { new Guid("22222222-cccc-cccc-cccc-222222222222"), "https://covers.openlibrary.org/b/id/6941459.jpg" },
                    { new Guid("22222222-dddd-dddd-dddd-222222222222"), "https://covers.openlibrary.org/b/id/8758252.jpg" },
                    { new Guid("33333333-cccc-cccc-cccc-333333333333"), "https://covers.openlibrary.org/b/id/6424001.jpg" },
                    { new Guid("33333333-dddd-dddd-dddd-333333333333"), "https://covers.openlibrary.org/b/id/411367.jpg" },
                    { new Guid("44444444-cccc-cccc-cccc-444444444444"), "https://covers.openlibrary.org/b/id/6754762.jpg" },
                    { new Guid("44444444-dddd-dddd-dddd-444444444444"), "https://covers.openlibrary.org/b/id/12003991.jpg" },
                    { new Guid("55555555-cccc-cccc-cccc-555555555555"), "https://covers.openlibrary.org/b/id/288149.jpg" },
                    { new Guid("55555555-dddd-dddd-dddd-555555555555"), "https://covers.openlibrary.org/b/id/280246.jpg" },
                    { new Guid("66666666-cccc-cccc-cccc-666666666666"), "https://covers.openlibrary.org/b/id/8432069.jpg" },
                    { new Guid("66666666-dddd-dddd-dddd-666666666666"), "https://covers.openlibrary.org/b/id/6502517.jpg" },
                    { new Guid("77777777-cccc-cccc-cccc-777777777777"), "https://covers.openlibrary.org/b/id/14630218.jpg" },
                    { new Guid("77777777-dddd-dddd-dddd-777777777777"), "https://covers.openlibrary.org/b/id/3992233.jpg" },
                    { new Guid("88888888-cccc-cccc-cccc-888888888888"), "https://covers.openlibrary.org/b/id/10952280.jpg" },
                    { new Guid("88888888-dddd-dddd-dddd-888888888888"), "https://covers.openlibrary.org/b/id/14612610.jpg" },
                    { new Guid("99999999-cccc-cccc-cccc-999999999999"), "https://covers.openlibrary.org/b/id/9546176.jpg" },
                    { new Guid("99999999-dddd-dddd-dddd-999999999999"), "https://covers.openlibrary.org/b/id/46488.jpg" },
                    { new Guid("aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa"), "https://covers.openlibrary.org/b/id/12639079.jpg" },
                    { new Guid("aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa"), "https://covers.openlibrary.org/b/id/10183951.jpg" },
                    { new Guid("bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb"), "https://covers.openlibrary.org/b/id/9501033.jpg" },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "https://covers.openlibrary.org/b/id/5543912.jpg" },
                    { new Guid("dddddddd-cccc-cccc-cccc-dddddddddddd"), "https://covers.openlibrary.org/b/id/13258348.jpg" },
                    { new Guid("eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee"), "https://covers.openlibrary.org/b/id/382159.jpg" },
                    { new Guid("ffffffff-cccc-cccc-cccc-ffffffffffff"), "https://covers.openlibrary.org/b/id/9144523.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-aaaa-aaaa-aaaa-111111111111"), "Fiction" },
                    { new Guid("22222222-aaaa-aaaa-aaaa-222222222222"), "Science Fiction" },
                    { new Guid("33333333-aaaa-aaaa-aaaa-333333333333"), "Fantasy" },
                    { new Guid("44444444-aaaa-aaaa-aaaa-444444444444"), "Classic" },
                    { new Guid("55555555-aaaa-aaaa-aaaa-555555555555"), "Short Stories" },
                    { new Guid("66666666-aaaa-aaaa-aaaa-666666666666"), "Horror" },
                    { new Guid("77777777-aaaa-aaaa-aaaa-777777777777"), "Writing" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "Code", "Description", "DiscountPercent", "HoverImageUrl", "InFeatured", "InStock", "IsNew", "MainImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { new Guid("11111111-bbbb-bbbb-bbbb-111111111111"), new Guid("11111111-1111-1111-1111-111111111111"), "FICTION-10832290", "A fiction book from Open Library: Ficciones.", 10m, "https://covers.openlibrary.org/b/id/10832290-M.jpg", true, true, false, "https://covers.openlibrary.org/b/id/10832290.jpg", "Ficciones", 18.99m },
                    { new Guid("22222222-bbbb-bbbb-bbbb-222222222222"), new Guid("22222222-2222-2222-2222-222222222222"), "FICTION-6941459", "A fiction book from Open Library: Great Sf Heinlein Bxs.", 10m, "https://covers.openlibrary.org/b/id/6941459-M.jpg", false, true, false, "https://covers.openlibrary.org/b/id/6941459.jpg", "Great Sf Heinlein Bxs", 22.50m },
                    { new Guid("33333333-bbbb-bbbb-bbbb-333333333333"), new Guid("33333333-3333-3333-3333-333333333333"), "FICTION-6424001", "A fiction book from Open Library: The Science Fiction Hall of Fame - Volume One.", 10m, "https://covers.openlibrary.org/b/id/6424001-M.jpg", true, true, false, "https://covers.openlibrary.org/b/id/6424001.jpg", "The Science Fiction Hall of Fame - Volume One", 24.99m },
                    { new Guid("44444444-bbbb-bbbb-bbbb-444444444444"), new Guid("44444444-4444-4444-4444-444444444444"), "FICTION-6754762", "A fiction book from Open Library: Cryptonomicon.", 10m, "https://covers.openlibrary.org/b/id/6754762-M.jpg", false, true, false, "https://covers.openlibrary.org/b/id/6754762.jpg", "Cryptonomicon", 29.99m },
                    { new Guid("55555555-bbbb-bbbb-bbbb-555555555555"), new Guid("55555555-5555-5555-5555-555555555555"), "FICTION-288149", "A fiction book from Open Library: Smoke and Mirrors.", 10m, "https://covers.openlibrary.org/b/id/288149-M.jpg", true, true, false, "https://covers.openlibrary.org/b/id/288149.jpg", "Smoke and Mirrors", 16.99m },
                    { new Guid("66666666-bbbb-bbbb-bbbb-666666666666"), new Guid("55555555-5555-5555-5555-555555555555"), "FICTION-8432069", "A fiction book from Open Library: Wild Seed.", 10m, "https://covers.openlibrary.org/b/id/8432069-M.jpg", false, true, false, "https://covers.openlibrary.org/b/id/8432069.jpg", "Wild Seed", 19.99m },
                    { new Guid("77777777-bbbb-bbbb-bbbb-777777777777"), new Guid("55555555-5555-5555-5555-555555555555"), "FICTION-14630218", "A fiction book from Open Library: Trigger Warning.", 10m, "https://covers.openlibrary.org/b/id/14630218-M.jpg", false, true, true, "https://covers.openlibrary.org/b/id/14630218.jpg", "Trigger Warning", 17.50m },
                    { new Guid("88888888-bbbb-bbbb-bbbb-888888888888"), new Guid("33333333-3333-3333-3333-333333333333"), "FICTION-10952280", "A fiction book from Open Library: An Introduction to Fiction.", 10m, "https://covers.openlibrary.org/b/id/10952280-M.jpg", false, true, false, "https://covers.openlibrary.org/b/id/10952280.jpg", "An Introduction to Fiction", 21.99m },
                    { new Guid("99999999-bbbb-bbbb-bbbb-999999999999"), new Guid("33333333-3333-3333-3333-333333333333"), "FICTION-9546176", "A fiction book from Open Library: Hothouse.", 10m, "https://covers.openlibrary.org/b/id/9546176-M.jpg", false, true, false, "https://covers.openlibrary.org/b/id/9546176.jpg", "Hothouse", 15.99m },
                    { new Guid("aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa"), new Guid("33333333-3333-3333-3333-333333333333"), "FICTION-12639079", "A fiction book from Open Library: Writing Fiction.", 10m, "https://covers.openlibrary.org/b/id/12639079-M.jpg", false, true, true, "https://covers.openlibrary.org/b/id/12639079.jpg", "Writing Fiction", 27.99m }
                });

            migrationBuilder.InsertData(
                table: "BookImages",
                columns: new[] { "Id", "BookId", "ImageId" },
                values: new object[,]
                {
                    { new Guid("20000000-eeee-eeee-eeee-000000000001"), new Guid("11111111-bbbb-bbbb-bbbb-111111111111"), new Guid("11111111-cccc-cccc-cccc-111111111111") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000002"), new Guid("22222222-bbbb-bbbb-bbbb-222222222222"), new Guid("22222222-cccc-cccc-cccc-222222222222") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000003"), new Guid("33333333-bbbb-bbbb-bbbb-333333333333"), new Guid("33333333-cccc-cccc-cccc-333333333333") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000004"), new Guid("44444444-bbbb-bbbb-bbbb-444444444444"), new Guid("44444444-cccc-cccc-cccc-444444444444") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000005"), new Guid("55555555-bbbb-bbbb-bbbb-555555555555"), new Guid("55555555-cccc-cccc-cccc-555555555555") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000006"), new Guid("66666666-bbbb-bbbb-bbbb-666666666666"), new Guid("66666666-cccc-cccc-cccc-666666666666") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000007"), new Guid("77777777-bbbb-bbbb-bbbb-777777777777"), new Guid("77777777-cccc-cccc-cccc-777777777777") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000008"), new Guid("88888888-bbbb-bbbb-bbbb-888888888888"), new Guid("88888888-cccc-cccc-cccc-888888888888") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000009"), new Guid("99999999-bbbb-bbbb-bbbb-999999999999"), new Guid("99999999-cccc-cccc-cccc-999999999999") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000010"), new Guid("aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa"), new Guid("aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000011"), new Guid("11111111-bbbb-bbbb-bbbb-111111111111"), new Guid("bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000012"), new Guid("22222222-bbbb-bbbb-bbbb-222222222222"), new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000013"), new Guid("33333333-bbbb-bbbb-bbbb-333333333333"), new Guid("dddddddd-cccc-cccc-cccc-dddddddddddd") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000014"), new Guid("44444444-bbbb-bbbb-bbbb-444444444444"), new Guid("eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000015"), new Guid("55555555-bbbb-bbbb-bbbb-555555555555"), new Guid("ffffffff-cccc-cccc-cccc-ffffffffffff") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000016"), new Guid("66666666-bbbb-bbbb-bbbb-666666666666"), new Guid("11111111-dddd-dddd-dddd-111111111111") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000017"), new Guid("77777777-bbbb-bbbb-bbbb-777777777777"), new Guid("22222222-dddd-dddd-dddd-222222222222") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000018"), new Guid("88888888-bbbb-bbbb-bbbb-888888888888"), new Guid("33333333-dddd-dddd-dddd-333333333333") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000019"), new Guid("99999999-bbbb-bbbb-bbbb-999999999999"), new Guid("44444444-dddd-dddd-dddd-444444444444") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000020"), new Guid("aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa"), new Guid("55555555-dddd-dddd-dddd-555555555555") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000021"), new Guid("11111111-bbbb-bbbb-bbbb-111111111111"), new Guid("66666666-dddd-dddd-dddd-666666666666") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000022"), new Guid("22222222-bbbb-bbbb-bbbb-222222222222"), new Guid("77777777-dddd-dddd-dddd-777777777777") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000023"), new Guid("33333333-bbbb-bbbb-bbbb-333333333333"), new Guid("88888888-dddd-dddd-dddd-888888888888") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000024"), new Guid("44444444-bbbb-bbbb-bbbb-444444444444"), new Guid("99999999-dddd-dddd-dddd-999999999999") },
                    { new Guid("20000000-eeee-eeee-eeee-000000000025"), new Guid("55555555-bbbb-bbbb-bbbb-555555555555"), new Guid("aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa") }
                });

            migrationBuilder.InsertData(
                table: "BookTags",
                columns: new[] { "Id", "BookId", "TagId" },
                values: new object[,]
                {
                    { new Guid("10000000-eeee-eeee-eeee-000000000001"), new Guid("11111111-bbbb-bbbb-bbbb-111111111111"), new Guid("11111111-aaaa-aaaa-aaaa-111111111111") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000002"), new Guid("11111111-bbbb-bbbb-bbbb-111111111111"), new Guid("44444444-aaaa-aaaa-aaaa-444444444444") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000003"), new Guid("22222222-bbbb-bbbb-bbbb-222222222222"), new Guid("22222222-aaaa-aaaa-aaaa-222222222222") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000004"), new Guid("33333333-bbbb-bbbb-bbbb-333333333333"), new Guid("22222222-aaaa-aaaa-aaaa-222222222222") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000005"), new Guid("33333333-bbbb-bbbb-bbbb-333333333333"), new Guid("44444444-aaaa-aaaa-aaaa-444444444444") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000006"), new Guid("44444444-bbbb-bbbb-bbbb-444444444444"), new Guid("22222222-aaaa-aaaa-aaaa-222222222222") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000007"), new Guid("55555555-bbbb-bbbb-bbbb-555555555555"), new Guid("33333333-aaaa-aaaa-aaaa-333333333333") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000008"), new Guid("55555555-bbbb-bbbb-bbbb-555555555555"), new Guid("66666666-aaaa-aaaa-aaaa-666666666666") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000009"), new Guid("66666666-bbbb-bbbb-bbbb-666666666666"), new Guid("33333333-aaaa-aaaa-aaaa-333333333333") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000010"), new Guid("77777777-bbbb-bbbb-bbbb-777777777777"), new Guid("55555555-aaaa-aaaa-aaaa-555555555555") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000011"), new Guid("88888888-bbbb-bbbb-bbbb-888888888888"), new Guid("77777777-aaaa-aaaa-aaaa-777777777777") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000012"), new Guid("99999999-bbbb-bbbb-bbbb-999999999999"), new Guid("22222222-aaaa-aaaa-aaaa-222222222222") },
                    { new Guid("10000000-eeee-eeee-eeee-000000000013"), new Guid("aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa"), new Guid("77777777-aaaa-aaaa-aaaa-777777777777") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000001"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000002"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000003"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000004"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000005"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000006"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000007"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000008"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000009"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000010"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000011"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000012"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000013"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000014"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000015"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000016"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000017"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000018"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000019"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000020"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000021"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000022"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000023"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000024"));

            migrationBuilder.DeleteData(
                table: "BookImages",
                keyColumn: "Id",
                keyValue: new Guid("20000000-eeee-eeee-eeee-000000000025"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000001"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000002"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000003"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000004"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000005"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000006"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000007"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000008"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000009"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000010"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000011"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000012"));

            migrationBuilder.DeleteData(
                table: "BookTags",
                keyColumn: "Id",
                keyValue: new Guid("10000000-eeee-eeee-eeee-000000000013"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("11111111-bbbb-bbbb-bbbb-111111111111"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-bbbb-bbbb-bbbb-222222222222"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("33333333-bbbb-bbbb-bbbb-333333333333"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("44444444-bbbb-bbbb-bbbb-444444444444"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("55555555-bbbb-bbbb-bbbb-555555555555"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("66666666-bbbb-bbbb-bbbb-666666666666"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("77777777-bbbb-bbbb-bbbb-777777777777"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("88888888-bbbb-bbbb-bbbb-888888888888"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("99999999-bbbb-bbbb-bbbb-999999999999"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("11111111-cccc-cccc-cccc-111111111111"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("11111111-dddd-dddd-dddd-111111111111"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("22222222-cccc-cccc-cccc-222222222222"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("22222222-dddd-dddd-dddd-222222222222"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-cccc-cccc-cccc-333333333333"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-dddd-dddd-dddd-333333333333"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("44444444-cccc-cccc-cccc-444444444444"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("44444444-dddd-dddd-dddd-444444444444"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("55555555-cccc-cccc-cccc-555555555555"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("55555555-dddd-dddd-dddd-555555555555"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("66666666-cccc-cccc-cccc-666666666666"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("66666666-dddd-dddd-dddd-666666666666"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("77777777-cccc-cccc-cccc-777777777777"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("77777777-dddd-dddd-dddd-777777777777"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("88888888-cccc-cccc-cccc-888888888888"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("88888888-dddd-dddd-dddd-888888888888"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("99999999-cccc-cccc-cccc-999999999999"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("99999999-dddd-dddd-dddd-999999999999"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-cccc-cccc-cccc-dddddddddddd"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee"));

            migrationBuilder.DeleteData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-cccc-cccc-cccc-ffffffffffff"));

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("11111111-aaaa-aaaa-aaaa-111111111111"));

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("22222222-aaaa-aaaa-aaaa-222222222222"));

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("33333333-aaaa-aaaa-aaaa-333333333333"));

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("44444444-aaaa-aaaa-aaaa-444444444444"));

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("55555555-aaaa-aaaa-aaaa-555555555555"));

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("66666666-aaaa-aaaa-aaaa-666666666666"));

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("77777777-aaaa-aaaa-aaaa-777777777777"));

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));
        }
    }
}
