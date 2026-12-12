using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pustok.Migrations
{
    /// <inheritdoc />
    public partial class UseLocalProductImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("11111111-bbbb-bbbb-bbbb-111111111111"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-1", "/image/products/product-details-1.jpg", "/image/products/product-1.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-bbbb-bbbb-bbbb-222222222222"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-2", "/image/products/product-details-2.jpg", "/image/products/product-2.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("33333333-bbbb-bbbb-bbbb-333333333333"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-3", "/image/products/product-details-3.jpg", "/image/products/product-3.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("44444444-bbbb-bbbb-bbbb-444444444444"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-4", "/image/products/product-details-4.jpg", "/image/products/product-4.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("55555555-bbbb-bbbb-bbbb-555555555555"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-5", "/image/products/product-details-5.jpg", "/image/products/product-5.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("66666666-bbbb-bbbb-bbbb-666666666666"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-6", "/image/products/product-details-1.jpg", "/image/products/product-6.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("77777777-bbbb-bbbb-bbbb-777777777777"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-7", "/image/products/product-details-2.jpg", "/image/products/product-7.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("88888888-bbbb-bbbb-bbbb-888888888888"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-8", "/image/products/product-details-3.jpg", "/image/products/product-8.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("99999999-bbbb-bbbb-bbbb-999999999999"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-9", "/image/products/product-details-4.jpg", "/image/products/product-9.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-product-10", "/image/products/product-details-5.jpg", "/image/products/product-10.jpg" });

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("11111111-cccc-cccc-cccc-111111111111"),
                column: "ImageUrl",
                value: "/image/products/product-1.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("11111111-dddd-dddd-dddd-111111111111"),
                column: "ImageUrl",
                value: "/image/products/product-details-3.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("22222222-cccc-cccc-cccc-222222222222"),
                column: "ImageUrl",
                value: "/image/products/product-2.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("22222222-dddd-dddd-dddd-222222222222"),
                column: "ImageUrl",
                value: "/image/products/product-details-4.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-cccc-cccc-cccc-333333333333"),
                column: "ImageUrl",
                value: "/image/products/product-3.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-dddd-dddd-dddd-333333333333"),
                column: "ImageUrl",
                value: "/image/products/product-details-5.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("44444444-cccc-cccc-cccc-444444444444"),
                column: "ImageUrl",
                value: "/image/products/product-4.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("44444444-dddd-dddd-dddd-444444444444"),
                column: "ImageUrl",
                value: "/image/products/cart-product-1.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("55555555-cccc-cccc-cccc-555555555555"),
                column: "ImageUrl",
                value: "/image/products/product-5.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("55555555-dddd-dddd-dddd-555555555555"),
                column: "ImageUrl",
                value: "/image/products/product-1.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("66666666-cccc-cccc-cccc-666666666666"),
                column: "ImageUrl",
                value: "/image/products/product-6.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("66666666-dddd-dddd-dddd-666666666666"),
                column: "ImageUrl",
                value: "/image/products/product-2.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("77777777-cccc-cccc-cccc-777777777777"),
                column: "ImageUrl",
                value: "/image/products/product-7.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("77777777-dddd-dddd-dddd-777777777777"),
                column: "ImageUrl",
                value: "/image/products/product-3.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("88888888-cccc-cccc-cccc-888888888888"),
                column: "ImageUrl",
                value: "/image/products/product-8.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("88888888-dddd-dddd-dddd-888888888888"),
                column: "ImageUrl",
                value: "/image/products/product-4.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("99999999-cccc-cccc-cccc-999999999999"),
                column: "ImageUrl",
                value: "/image/products/product-9.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("99999999-dddd-dddd-dddd-999999999999"),
                column: "ImageUrl",
                value: "/image/products/product-5.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa"),
                column: "ImageUrl",
                value: "/image/products/product-10.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa"),
                column: "ImageUrl",
                value: "/image/products/product-6.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb"),
                column: "ImageUrl",
                value: "/image/products/product-11.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "ImageUrl",
                value: "/image/products/product-12.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-cccc-cccc-cccc-dddddddddddd"),
                column: "ImageUrl",
                value: "/image/products/product-13.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee"),
                column: "ImageUrl",
                value: "/image/products/product-details-1.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-cccc-cccc-cccc-ffffffffffff"),
                column: "ImageUrl",
                value: "/image/products/product-details-2.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("11111111-bbbb-bbbb-bbbb-111111111111"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-10832290", "https://covers.openlibrary.org/b/id/10832290-M.jpg", "https://covers.openlibrary.org/b/id/10832290.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-bbbb-bbbb-bbbb-222222222222"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-6941459", "https://covers.openlibrary.org/b/id/6941459-M.jpg", "https://covers.openlibrary.org/b/id/6941459.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("33333333-bbbb-bbbb-bbbb-333333333333"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-6424001", "https://covers.openlibrary.org/b/id/6424001-M.jpg", "https://covers.openlibrary.org/b/id/6424001.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("44444444-bbbb-bbbb-bbbb-444444444444"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-6754762", "https://covers.openlibrary.org/b/id/6754762-M.jpg", "https://covers.openlibrary.org/b/id/6754762.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("55555555-bbbb-bbbb-bbbb-555555555555"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-288149", "https://covers.openlibrary.org/b/id/288149-M.jpg", "https://covers.openlibrary.org/b/id/288149.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("66666666-bbbb-bbbb-bbbb-666666666666"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-8432069", "https://covers.openlibrary.org/b/id/8432069-M.jpg", "https://covers.openlibrary.org/b/id/8432069.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("77777777-bbbb-bbbb-bbbb-777777777777"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-14630218", "https://covers.openlibrary.org/b/id/14630218-M.jpg", "https://covers.openlibrary.org/b/id/14630218.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("88888888-bbbb-bbbb-bbbb-888888888888"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-10952280", "https://covers.openlibrary.org/b/id/10952280-M.jpg", "https://covers.openlibrary.org/b/id/10952280.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("99999999-bbbb-bbbb-bbbb-999999999999"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-9546176", "https://covers.openlibrary.org/b/id/9546176-M.jpg", "https://covers.openlibrary.org/b/id/9546176.jpg" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa"),
                columns: new[] { "Code", "HoverImageUrl", "MainImageUrl" },
                values: new object[] { "FICTION-12639079", "https://covers.openlibrary.org/b/id/12639079-M.jpg", "https://covers.openlibrary.org/b/id/12639079.jpg" });

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("11111111-cccc-cccc-cccc-111111111111"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/10832290.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("11111111-dddd-dddd-dddd-111111111111"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/6694958.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("22222222-cccc-cccc-cccc-222222222222"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/6941459.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("22222222-dddd-dddd-dddd-222222222222"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/8758252.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-cccc-cccc-cccc-333333333333"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/6424001.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("33333333-dddd-dddd-dddd-333333333333"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/411367.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("44444444-cccc-cccc-cccc-444444444444"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/6754762.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("44444444-dddd-dddd-dddd-444444444444"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/12003991.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("55555555-cccc-cccc-cccc-555555555555"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/288149.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("55555555-dddd-dddd-dddd-555555555555"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/280246.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("66666666-cccc-cccc-cccc-666666666666"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/8432069.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("66666666-dddd-dddd-dddd-666666666666"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/6502517.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("77777777-cccc-cccc-cccc-777777777777"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/14630218.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("77777777-dddd-dddd-dddd-777777777777"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/3992233.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("88888888-cccc-cccc-cccc-888888888888"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/10952280.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("88888888-dddd-dddd-dddd-888888888888"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/14612610.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("99999999-cccc-cccc-cccc-999999999999"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/9546176.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("99999999-dddd-dddd-dddd-999999999999"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/46488.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/12639079.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/10183951.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/9501033.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/5543912.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-cccc-cccc-cccc-dddddddddddd"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/13258348.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/382159.jpg");

            migrationBuilder.UpdateData(
                table: "Images",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-cccc-cccc-cccc-ffffffffffff"),
                column: "ImageUrl",
                value: "https://covers.openlibrary.org/b/id/9144523.jpg");
        }
    }
}
