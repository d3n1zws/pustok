IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Books] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Description] nvarchar(2000) NOT NULL,
    [DiscountPercent] decimal(5,2) NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [Code] nvarchar(50) NOT NULL,
    [InStock] bit NOT NULL,
    [InFeatured] bit NOT NULL,
    [IsNew] bit NOT NULL,
    [MainImageUrl] nvarchar(500) NOT NULL,
    [HoverImageUrl] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_Books] PRIMARY KEY ([Id])
);

CREATE TABLE [Tags] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Tags] PRIMARY KEY ([Id])
);

CREATE TABLE [BookTag] (
    [BookId] uniqueidentifier NOT NULL,
    [TagId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_BookTag] PRIMARY KEY ([BookId], [TagId]),
    CONSTRAINT [FK_BookTag_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_BookTag_Tags_TagId] FOREIGN KEY ([TagId]) REFERENCES [Tags] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_Books_Code] ON [Books] ([Code]);

CREATE INDEX [IX_BookTag_TagId] ON [BookTag] ([TagId]);

CREATE UNIQUE INDEX [IX_Tags_Name] ON [Tags] ([Name]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261210114149_InitialCreate', N'10.0.1');

COMMIT;
GO

BEGIN TRANSACTION;
DROP TABLE [BookTag];

ALTER TABLE [Books] ADD [AuthorId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

CREATE TABLE [Authors] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(150) NOT NULL,
    CONSTRAINT [PK_Authors] PRIMARY KEY ([Id])
);

CREATE TABLE [BookTags] (
    [Id] uniqueidentifier NOT NULL,
    [BookId] uniqueidentifier NOT NULL,
    [TagId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_BookTags] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_BookTags_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_BookTags_Tags_TagId] FOREIGN KEY ([TagId]) REFERENCES [Tags] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Images] (
    [Id] uniqueidentifier NOT NULL,
    [ImageUrl] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_Images] PRIMARY KEY ([Id])
);

CREATE TABLE [BookImages] (
    [Id] uniqueidentifier NOT NULL,
    [BookId] uniqueidentifier NOT NULL,
    [ImageId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_BookImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_BookImages_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_BookImages_Images_ImageId] FOREIGN KEY ([ImageId]) REFERENCES [Images] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Books_AuthorId] ON [Books] ([AuthorId]);

CREATE UNIQUE INDEX [IX_BookImages_BookId_ImageId] ON [BookImages] ([BookId], [ImageId]);

CREATE INDEX [IX_BookImages_ImageId] ON [BookImages] ([ImageId]);

CREATE UNIQUE INDEX [IX_BookTags_BookId_TagId] ON [BookTags] ([BookId], [TagId]);

CREATE INDEX [IX_BookTags_TagId] ON [BookTags] ([TagId]);

ALTER TABLE [Books] ADD CONSTRAINT [FK_Books_Authors_AuthorId] FOREIGN KEY ([AuthorId]) REFERENCES [Authors] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261210122944_AddAuthorsImagesAndRelations', N'10.0.1');

COMMIT;
GO

BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Authors]'))
    SET IDENTITY_INSERT [Authors] ON;
INSERT INTO [Authors] ([Id], [Name])
VALUES ('11111111-1111-1111-1111-111111111111', N'Jorge Luis Borges'),
('22222222-2222-2222-2222-222222222222', N'Robert A. Heinlein'),
('33333333-3333-3333-3333-333333333333', N'Robert Silverberg'),
('44444444-4444-4444-4444-444444444444', N'Neal Stephenson'),
('55555555-5555-5555-5555-555555555555', N'Neil Gaiman');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Authors]'))
    SET IDENTITY_INSERT [Authors] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ImageUrl') AND [object_id] = OBJECT_ID(N'[Images]'))
    SET IDENTITY_INSERT [Images] ON;
INSERT INTO [Images] ([Id], [ImageUrl])
VALUES ('11111111-cccc-cccc-cccc-111111111111', N'https://covers.openlibrary.org/b/id/10832290.jpg'),
('11111111-dddd-dddd-dddd-111111111111', N'https://covers.openlibrary.org/b/id/6694958.jpg'),
('22222222-cccc-cccc-cccc-222222222222', N'https://covers.openlibrary.org/b/id/6941459.jpg'),
('22222222-dddd-dddd-dddd-222222222222', N'https://covers.openlibrary.org/b/id/8758252.jpg'),
('33333333-cccc-cccc-cccc-333333333333', N'https://covers.openlibrary.org/b/id/6424001.jpg'),
('33333333-dddd-dddd-dddd-333333333333', N'https://covers.openlibrary.org/b/id/411367.jpg'),
('44444444-cccc-cccc-cccc-444444444444', N'https://covers.openlibrary.org/b/id/6754762.jpg'),
('44444444-dddd-dddd-dddd-444444444444', N'https://covers.openlibrary.org/b/id/12003991.jpg'),
('55555555-cccc-cccc-cccc-555555555555', N'https://covers.openlibrary.org/b/id/288149.jpg'),
('55555555-dddd-dddd-dddd-555555555555', N'https://covers.openlibrary.org/b/id/280246.jpg'),
('66666666-cccc-cccc-cccc-666666666666', N'https://covers.openlibrary.org/b/id/8432069.jpg'),
('66666666-dddd-dddd-dddd-666666666666', N'https://covers.openlibrary.org/b/id/6502517.jpg'),
('77777777-cccc-cccc-cccc-777777777777', N'https://covers.openlibrary.org/b/id/14630218.jpg'),
('77777777-dddd-dddd-dddd-777777777777', N'https://covers.openlibrary.org/b/id/3992233.jpg'),
('88888888-cccc-cccc-cccc-888888888888', N'https://covers.openlibrary.org/b/id/10952280.jpg'),
('88888888-dddd-dddd-dddd-888888888888', N'https://covers.openlibrary.org/b/id/14612610.jpg'),
('99999999-cccc-cccc-cccc-999999999999', N'https://covers.openlibrary.org/b/id/9546176.jpg'),
('99999999-dddd-dddd-dddd-999999999999', N'https://covers.openlibrary.org/b/id/46488.jpg'),
('aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa', N'https://covers.openlibrary.org/b/id/12639079.jpg'),
('aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa', N'https://covers.openlibrary.org/b/id/10183951.jpg'),
('bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb', N'https://covers.openlibrary.org/b/id/9501033.jpg'),
('cccccccc-cccc-cccc-cccc-cccccccccccc', N'https://covers.openlibrary.org/b/id/5543912.jpg'),
('dddddddd-cccc-cccc-cccc-dddddddddddd', N'https://covers.openlibrary.org/b/id/13258348.jpg'),
('eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee', N'https://covers.openlibrary.org/b/id/382159.jpg'),
('ffffffff-cccc-cccc-cccc-ffffffffffff', N'https://covers.openlibrary.org/b/id/9144523.jpg');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ImageUrl') AND [object_id] = OBJECT_ID(N'[Images]'))
    SET IDENTITY_INSERT [Images] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Tags]'))
    SET IDENTITY_INSERT [Tags] ON;
INSERT INTO [Tags] ([Id], [Name])
VALUES ('11111111-aaaa-aaaa-aaaa-111111111111', N'Fiction'),
('22222222-aaaa-aaaa-aaaa-222222222222', N'Science Fiction'),
('33333333-aaaa-aaaa-aaaa-333333333333', N'Fantasy'),
('44444444-aaaa-aaaa-aaaa-444444444444', N'Classic'),
('55555555-aaaa-aaaa-aaaa-555555555555', N'Short Stories'),
('66666666-aaaa-aaaa-aaaa-666666666666', N'Horror'),
('77777777-aaaa-aaaa-aaaa-777777777777', N'Writing');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Tags]'))
    SET IDENTITY_INSERT [Tags] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AuthorId', N'Code', N'Description', N'DiscountPercent', N'HoverImageUrl', N'InFeatured', N'InStock', N'IsNew', N'MainImageUrl', N'Name', N'Price') AND [object_id] = OBJECT_ID(N'[Books]'))
    SET IDENTITY_INSERT [Books] ON;
INSERT INTO [Books] ([Id], [AuthorId], [Code], [Description], [DiscountPercent], [HoverImageUrl], [InFeatured], [InStock], [IsNew], [MainImageUrl], [Name], [Price])
VALUES ('11111111-bbbb-bbbb-bbbb-111111111111', '11111111-1111-1111-1111-111111111111', N'FICTION-10832290', N'A fiction book from Open Library: Ficciones.', 10.0, N'https://covers.openlibrary.org/b/id/10832290-M.jpg', CAST(1 AS bit), CAST(1 AS bit), CAST(0 AS bit), N'https://covers.openlibrary.org/b/id/10832290.jpg', N'Ficciones', 18.99),
('22222222-bbbb-bbbb-bbbb-222222222222', '22222222-2222-2222-2222-222222222222', N'FICTION-6941459', N'A fiction book from Open Library: Great Sf Heinlein Bxs.', 10.0, N'https://covers.openlibrary.org/b/id/6941459-M.jpg', CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N'https://covers.openlibrary.org/b/id/6941459.jpg', N'Great Sf Heinlein Bxs', 22.5),
('33333333-bbbb-bbbb-bbbb-333333333333', '33333333-3333-3333-3333-333333333333', N'FICTION-6424001', N'A fiction book from Open Library: The Science Fiction Hall of Fame - Volume One.', 10.0, N'https://covers.openlibrary.org/b/id/6424001-M.jpg', CAST(1 AS bit), CAST(1 AS bit), CAST(0 AS bit), N'https://covers.openlibrary.org/b/id/6424001.jpg', N'The Science Fiction Hall of Fame - Volume One', 24.99),
('44444444-bbbb-bbbb-bbbb-444444444444', '44444444-4444-4444-4444-444444444444', N'FICTION-6754762', N'A fiction book from Open Library: Cryptonomicon.', 10.0, N'https://covers.openlibrary.org/b/id/6754762-M.jpg', CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N'https://covers.openlibrary.org/b/id/6754762.jpg', N'Cryptonomicon', 29.99),
('55555555-bbbb-bbbb-bbbb-555555555555', '55555555-5555-5555-5555-555555555555', N'FICTION-288149', N'A fiction book from Open Library: Smoke and Mirrors.', 10.0, N'https://covers.openlibrary.org/b/id/288149-M.jpg', CAST(1 AS bit), CAST(1 AS bit), CAST(0 AS bit), N'https://covers.openlibrary.org/b/id/288149.jpg', N'Smoke and Mirrors', 16.99),
('66666666-bbbb-bbbb-bbbb-666666666666', '55555555-5555-5555-5555-555555555555', N'FICTION-8432069', N'A fiction book from Open Library: Wild Seed.', 10.0, N'https://covers.openlibrary.org/b/id/8432069-M.jpg', CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N'https://covers.openlibrary.org/b/id/8432069.jpg', N'Wild Seed', 19.99),
('77777777-bbbb-bbbb-bbbb-777777777777', '55555555-5555-5555-5555-555555555555', N'FICTION-14630218', N'A fiction book from Open Library: Trigger Warning.', 10.0, N'https://covers.openlibrary.org/b/id/14630218-M.jpg', CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N'https://covers.openlibrary.org/b/id/14630218.jpg', N'Trigger Warning', 17.5),
('88888888-bbbb-bbbb-bbbb-888888888888', '33333333-3333-3333-3333-333333333333', N'FICTION-10952280', N'A fiction book from Open Library: An Introduction to Fiction.', 10.0, N'https://covers.openlibrary.org/b/id/10952280-M.jpg', CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N'https://covers.openlibrary.org/b/id/10952280.jpg', N'An Introduction to Fiction', 21.99),
('99999999-bbbb-bbbb-bbbb-999999999999', '33333333-3333-3333-3333-333333333333', N'FICTION-9546176', N'A fiction book from Open Library: Hothouse.', 10.0, N'https://covers.openlibrary.org/b/id/9546176-M.jpg', CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), N'https://covers.openlibrary.org/b/id/9546176.jpg', N'Hothouse', 15.99),
('aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa', '33333333-3333-3333-3333-333333333333', N'FICTION-12639079', N'A fiction book from Open Library: Writing Fiction.', 10.0, N'https://covers.openlibrary.org/b/id/12639079-M.jpg', CAST(0 AS bit), CAST(1 AS bit), CAST(1 AS bit), N'https://covers.openlibrary.org/b/id/12639079.jpg', N'Writing Fiction', 27.99);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AuthorId', N'Code', N'Description', N'DiscountPercent', N'HoverImageUrl', N'InFeatured', N'InStock', N'IsNew', N'MainImageUrl', N'Name', N'Price') AND [object_id] = OBJECT_ID(N'[Books]'))
    SET IDENTITY_INSERT [Books] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BookId', N'ImageId') AND [object_id] = OBJECT_ID(N'[BookImages]'))
    SET IDENTITY_INSERT [BookImages] ON;
INSERT INTO [BookImages] ([Id], [BookId], [ImageId])
VALUES ('20000000-eeee-eeee-eeee-000000000001', '11111111-bbbb-bbbb-bbbb-111111111111', '11111111-cccc-cccc-cccc-111111111111'),
('20000000-eeee-eeee-eeee-000000000002', '22222222-bbbb-bbbb-bbbb-222222222222', '22222222-cccc-cccc-cccc-222222222222'),
('20000000-eeee-eeee-eeee-000000000003', '33333333-bbbb-bbbb-bbbb-333333333333', '33333333-cccc-cccc-cccc-333333333333'),
('20000000-eeee-eeee-eeee-000000000004', '44444444-bbbb-bbbb-bbbb-444444444444', '44444444-cccc-cccc-cccc-444444444444'),
('20000000-eeee-eeee-eeee-000000000005', '55555555-bbbb-bbbb-bbbb-555555555555', '55555555-cccc-cccc-cccc-555555555555'),
('20000000-eeee-eeee-eeee-000000000006', '66666666-bbbb-bbbb-bbbb-666666666666', '66666666-cccc-cccc-cccc-666666666666'),
('20000000-eeee-eeee-eeee-000000000007', '77777777-bbbb-bbbb-bbbb-777777777777', '77777777-cccc-cccc-cccc-777777777777'),
('20000000-eeee-eeee-eeee-000000000008', '88888888-bbbb-bbbb-bbbb-888888888888', '88888888-cccc-cccc-cccc-888888888888'),
('20000000-eeee-eeee-eeee-000000000009', '99999999-bbbb-bbbb-bbbb-999999999999', '99999999-cccc-cccc-cccc-999999999999'),
('20000000-eeee-eeee-eeee-000000000010', 'aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa', 'aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa'),
('20000000-eeee-eeee-eeee-000000000011', '11111111-bbbb-bbbb-bbbb-111111111111', 'bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb'),
('20000000-eeee-eeee-eeee-000000000012', '22222222-bbbb-bbbb-bbbb-222222222222', 'cccccccc-cccc-cccc-cccc-cccccccccccc'),
('20000000-eeee-eeee-eeee-000000000013', '33333333-bbbb-bbbb-bbbb-333333333333', 'dddddddd-cccc-cccc-cccc-dddddddddddd'),
('20000000-eeee-eeee-eeee-000000000014', '44444444-bbbb-bbbb-bbbb-444444444444', 'eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee'),
('20000000-eeee-eeee-eeee-000000000015', '55555555-bbbb-bbbb-bbbb-555555555555', 'ffffffff-cccc-cccc-cccc-ffffffffffff'),
('20000000-eeee-eeee-eeee-000000000016', '66666666-bbbb-bbbb-bbbb-666666666666', '11111111-dddd-dddd-dddd-111111111111'),
('20000000-eeee-eeee-eeee-000000000017', '77777777-bbbb-bbbb-bbbb-777777777777', '22222222-dddd-dddd-dddd-222222222222'),
('20000000-eeee-eeee-eeee-000000000018', '88888888-bbbb-bbbb-bbbb-888888888888', '33333333-dddd-dddd-dddd-333333333333'),
('20000000-eeee-eeee-eeee-000000000019', '99999999-bbbb-bbbb-bbbb-999999999999', '44444444-dddd-dddd-dddd-444444444444'),
('20000000-eeee-eeee-eeee-000000000020', 'aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa', '55555555-dddd-dddd-dddd-555555555555'),
('20000000-eeee-eeee-eeee-000000000021', '11111111-bbbb-bbbb-bbbb-111111111111', '66666666-dddd-dddd-dddd-666666666666'),
('20000000-eeee-eeee-eeee-000000000022', '22222222-bbbb-bbbb-bbbb-222222222222', '77777777-dddd-dddd-dddd-777777777777'),
('20000000-eeee-eeee-eeee-000000000023', '33333333-bbbb-bbbb-bbbb-333333333333', '88888888-dddd-dddd-dddd-888888888888'),
('20000000-eeee-eeee-eeee-000000000024', '44444444-bbbb-bbbb-bbbb-444444444444', '99999999-dddd-dddd-dddd-999999999999'),
('20000000-eeee-eeee-eeee-000000000025', '55555555-bbbb-bbbb-bbbb-555555555555', 'aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BookId', N'ImageId') AND [object_id] = OBJECT_ID(N'[BookImages]'))
    SET IDENTITY_INSERT [BookImages] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BookId', N'TagId') AND [object_id] = OBJECT_ID(N'[BookTags]'))
    SET IDENTITY_INSERT [BookTags] ON;
INSERT INTO [BookTags] ([Id], [BookId], [TagId])
VALUES ('10000000-eeee-eeee-eeee-000000000001', '11111111-bbbb-bbbb-bbbb-111111111111', '11111111-aaaa-aaaa-aaaa-111111111111'),
('10000000-eeee-eeee-eeee-000000000002', '11111111-bbbb-bbbb-bbbb-111111111111', '44444444-aaaa-aaaa-aaaa-444444444444'),
('10000000-eeee-eeee-eeee-000000000003', '22222222-bbbb-bbbb-bbbb-222222222222', '22222222-aaaa-aaaa-aaaa-222222222222'),
('10000000-eeee-eeee-eeee-000000000004', '33333333-bbbb-bbbb-bbbb-333333333333', '22222222-aaaa-aaaa-aaaa-222222222222'),
('10000000-eeee-eeee-eeee-000000000005', '33333333-bbbb-bbbb-bbbb-333333333333', '44444444-aaaa-aaaa-aaaa-444444444444'),
('10000000-eeee-eeee-eeee-000000000006', '44444444-bbbb-bbbb-bbbb-444444444444', '22222222-aaaa-aaaa-aaaa-222222222222'),
('10000000-eeee-eeee-eeee-000000000007', '55555555-bbbb-bbbb-bbbb-555555555555', '33333333-aaaa-aaaa-aaaa-333333333333'),
('10000000-eeee-eeee-eeee-000000000008', '55555555-bbbb-bbbb-bbbb-555555555555', '66666666-aaaa-aaaa-aaaa-666666666666'),
('10000000-eeee-eeee-eeee-000000000009', '66666666-bbbb-bbbb-bbbb-666666666666', '33333333-aaaa-aaaa-aaaa-333333333333'),
('10000000-eeee-eeee-eeee-000000000010', '77777777-bbbb-bbbb-bbbb-777777777777', '55555555-aaaa-aaaa-aaaa-555555555555'),
('10000000-eeee-eeee-eeee-000000000011', '88888888-bbbb-bbbb-bbbb-888888888888', '77777777-aaaa-aaaa-aaaa-777777777777'),
('10000000-eeee-eeee-eeee-000000000012', '99999999-bbbb-bbbb-bbbb-999999999999', '22222222-aaaa-aaaa-aaaa-222222222222'),
('10000000-eeee-eeee-eeee-000000000013', 'aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa', '77777777-aaaa-aaaa-aaaa-777777777777');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BookId', N'TagId') AND [object_id] = OBJECT_ID(N'[BookTags]'))
    SET IDENTITY_INSERT [BookTags] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261210130255_SeedOpenLibraryData', N'10.0.1');

COMMIT;
GO

BEGIN TRANSACTION;
UPDATE [Books] SET [Code] = N'FICTION-product-1', [HoverImageUrl] = N'/image/products/product-details-1.jpg', [MainImageUrl] = N'/image/products/product-1.jpg'
WHERE [Id] = '11111111-bbbb-bbbb-bbbb-111111111111';
SELECT @@ROWCOUNT;


UPDATE [Books] SET [Code] = N'FICTION-product-2', [HoverImageUrl] = N'/image/products/product-details-2.jpg', [MainImageUrl] = N'/image/products/product-2.jpg'
WHERE [Id] = '22222222-bbbb-bbbb-bbbb-222222222222';
SELECT @@ROWCOUNT;


UPDATE [Books] SET [Code] = N'FICTION-product-3', [HoverImageUrl] = N'/image/products/product-details-3.jpg', [MainImageUrl] = N'/image/products/product-3.jpg'
WHERE [Id] = '33333333-bbbb-bbbb-bbbb-333333333333';
SELECT @@ROWCOUNT;


UPDATE [Books] SET [Code] = N'FICTION-product-4', [HoverImageUrl] = N'/image/products/product-details-4.jpg', [MainImageUrl] = N'/image/products/product-4.jpg'
WHERE [Id] = '44444444-bbbb-bbbb-bbbb-444444444444';
SELECT @@ROWCOUNT;


UPDATE [Books] SET [Code] = N'FICTION-product-5', [HoverImageUrl] = N'/image/products/product-details-5.jpg', [MainImageUrl] = N'/image/products/product-5.jpg'
WHERE [Id] = '55555555-bbbb-bbbb-bbbb-555555555555';
SELECT @@ROWCOUNT;


UPDATE [Books] SET [Code] = N'FICTION-product-6', [HoverImageUrl] = N'/image/products/product-details-1.jpg', [MainImageUrl] = N'/image/products/product-6.jpg'
WHERE [Id] = '66666666-bbbb-bbbb-bbbb-666666666666';
SELECT @@ROWCOUNT;


UPDATE [Books] SET [Code] = N'FICTION-product-7', [HoverImageUrl] = N'/image/products/product-details-2.jpg', [MainImageUrl] = N'/image/products/product-7.jpg'
WHERE [Id] = '77777777-bbbb-bbbb-bbbb-777777777777';
SELECT @@ROWCOUNT;


UPDATE [Books] SET [Code] = N'FICTION-product-8', [HoverImageUrl] = N'/image/products/product-details-3.jpg', [MainImageUrl] = N'/image/products/product-8.jpg'
WHERE [Id] = '88888888-bbbb-bbbb-bbbb-888888888888';
SELECT @@ROWCOUNT;


UPDATE [Books] SET [Code] = N'FICTION-product-9', [HoverImageUrl] = N'/image/products/product-details-4.jpg', [MainImageUrl] = N'/image/products/product-9.jpg'
WHERE [Id] = '99999999-bbbb-bbbb-bbbb-999999999999';
SELECT @@ROWCOUNT;


UPDATE [Books] SET [Code] = N'FICTION-product-10', [HoverImageUrl] = N'/image/products/product-details-5.jpg', [MainImageUrl] = N'/image/products/product-10.jpg'
WHERE [Id] = 'aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-1.jpg'
WHERE [Id] = '11111111-cccc-cccc-cccc-111111111111';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-details-3.jpg'
WHERE [Id] = '11111111-dddd-dddd-dddd-111111111111';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-2.jpg'
WHERE [Id] = '22222222-cccc-cccc-cccc-222222222222';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-details-4.jpg'
WHERE [Id] = '22222222-dddd-dddd-dddd-222222222222';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-3.jpg'
WHERE [Id] = '33333333-cccc-cccc-cccc-333333333333';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-details-5.jpg'
WHERE [Id] = '33333333-dddd-dddd-dddd-333333333333';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-4.jpg'
WHERE [Id] = '44444444-cccc-cccc-cccc-444444444444';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/cart-product-1.jpg'
WHERE [Id] = '44444444-dddd-dddd-dddd-444444444444';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-5.jpg'
WHERE [Id] = '55555555-cccc-cccc-cccc-555555555555';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-1.jpg'
WHERE [Id] = '55555555-dddd-dddd-dddd-555555555555';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-6.jpg'
WHERE [Id] = '66666666-cccc-cccc-cccc-666666666666';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-2.jpg'
WHERE [Id] = '66666666-dddd-dddd-dddd-666666666666';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-7.jpg'
WHERE [Id] = '77777777-cccc-cccc-cccc-777777777777';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-3.jpg'
WHERE [Id] = '77777777-dddd-dddd-dddd-777777777777';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-8.jpg'
WHERE [Id] = '88888888-cccc-cccc-cccc-888888888888';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-4.jpg'
WHERE [Id] = '88888888-dddd-dddd-dddd-888888888888';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-9.jpg'
WHERE [Id] = '99999999-cccc-cccc-cccc-999999999999';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-5.jpg'
WHERE [Id] = '99999999-dddd-dddd-dddd-999999999999';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-10.jpg'
WHERE [Id] = 'aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-6.jpg'
WHERE [Id] = 'aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-11.jpg'
WHERE [Id] = 'bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-12.jpg'
WHERE [Id] = 'cccccccc-cccc-cccc-cccc-cccccccccccc';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-13.jpg'
WHERE [Id] = 'dddddddd-cccc-cccc-cccc-dddddddddddd';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-details-1.jpg'
WHERE [Id] = 'eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee';
SELECT @@ROWCOUNT;


UPDATE [Images] SET [ImageUrl] = N'/image/products/product-details-2.jpg'
WHERE [Id] = 'ffffffff-cccc-cccc-cccc-ffffffffffff';
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261210131224_UseLocalProductImages', N'10.0.1');

COMMIT;
GO

BEGIN TRANSACTION;
DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000001';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000002';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000003';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000004';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000005';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000006';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000007';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000008';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000009';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000010';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000011';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000012';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000013';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000014';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000015';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000016';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000017';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000018';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000019';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000020';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000021';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000022';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000023';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000024';
SELECT @@ROWCOUNT;


DELETE FROM [BookImages]
WHERE [Id] = '20000000-eeee-eeee-eeee-000000000025';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000001';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000002';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000003';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000004';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000005';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000006';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000007';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000008';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000009';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000010';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000011';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000012';
SELECT @@ROWCOUNT;


DELETE FROM [BookTags]
WHERE [Id] = '10000000-eeee-eeee-eeee-000000000013';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = '11111111-bbbb-bbbb-bbbb-111111111111';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = '22222222-bbbb-bbbb-bbbb-222222222222';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = '33333333-bbbb-bbbb-bbbb-333333333333';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = '44444444-bbbb-bbbb-bbbb-444444444444';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = '55555555-bbbb-bbbb-bbbb-555555555555';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = '66666666-bbbb-bbbb-bbbb-666666666666';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = '77777777-bbbb-bbbb-bbbb-777777777777';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = '88888888-bbbb-bbbb-bbbb-888888888888';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = '99999999-bbbb-bbbb-bbbb-999999999999';
SELECT @@ROWCOUNT;


DELETE FROM [Books]
WHERE [Id] = 'aaaaaaaa-bbbb-bbbb-bbbb-aaaaaaaaaaaa';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '11111111-cccc-cccc-cccc-111111111111';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '11111111-dddd-dddd-dddd-111111111111';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '22222222-cccc-cccc-cccc-222222222222';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '22222222-dddd-dddd-dddd-222222222222';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '33333333-cccc-cccc-cccc-333333333333';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '33333333-dddd-dddd-dddd-333333333333';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '44444444-cccc-cccc-cccc-444444444444';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '44444444-dddd-dddd-dddd-444444444444';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '55555555-cccc-cccc-cccc-555555555555';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '55555555-dddd-dddd-dddd-555555555555';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '66666666-cccc-cccc-cccc-666666666666';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '66666666-dddd-dddd-dddd-666666666666';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '77777777-cccc-cccc-cccc-777777777777';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '77777777-dddd-dddd-dddd-777777777777';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '88888888-cccc-cccc-cccc-888888888888';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '88888888-dddd-dddd-dddd-888888888888';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '99999999-cccc-cccc-cccc-999999999999';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = '99999999-dddd-dddd-dddd-999999999999';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = 'aaaaaaaa-cccc-cccc-cccc-aaaaaaaaaaaa';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = 'aaaaaaaa-dddd-dddd-dddd-aaaaaaaaaaaa';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = 'bbbbbbbb-cccc-cccc-cccc-bbbbbbbbbbbb';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = 'cccccccc-cccc-cccc-cccc-cccccccccccc';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = 'dddddddd-cccc-cccc-cccc-dddddddddddd';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = 'eeeeeeee-cccc-cccc-cccc-eeeeeeeeeeee';
SELECT @@ROWCOUNT;


DELETE FROM [Images]
WHERE [Id] = 'ffffffff-cccc-cccc-cccc-ffffffffffff';
SELECT @@ROWCOUNT;


DELETE FROM [Tags]
WHERE [Id] = '11111111-aaaa-aaaa-aaaa-111111111111';
SELECT @@ROWCOUNT;


DELETE FROM [Tags]
WHERE [Id] = '22222222-aaaa-aaaa-aaaa-222222222222';
SELECT @@ROWCOUNT;


DELETE FROM [Tags]
WHERE [Id] = '33333333-aaaa-aaaa-aaaa-333333333333';
SELECT @@ROWCOUNT;


DELETE FROM [Tags]
WHERE [Id] = '44444444-aaaa-aaaa-aaaa-444444444444';
SELECT @@ROWCOUNT;


DELETE FROM [Tags]
WHERE [Id] = '55555555-aaaa-aaaa-aaaa-555555555555';
SELECT @@ROWCOUNT;


DELETE FROM [Tags]
WHERE [Id] = '66666666-aaaa-aaaa-aaaa-666666666666';
SELECT @@ROWCOUNT;


DELETE FROM [Tags]
WHERE [Id] = '77777777-aaaa-aaaa-aaaa-777777777777';
SELECT @@ROWCOUNT;


DELETE FROM [Authors]
WHERE [Id] = '11111111-1111-1111-1111-111111111111';
SELECT @@ROWCOUNT;


DELETE FROM [Authors]
WHERE [Id] = '22222222-2222-2222-2222-222222222222';
SELECT @@ROWCOUNT;


DELETE FROM [Authors]
WHERE [Id] = '33333333-3333-3333-3333-333333333333';
SELECT @@ROWCOUNT;


DELETE FROM [Authors]
WHERE [Id] = '44444444-4444-4444-4444-444444444444';
SELECT @@ROWCOUNT;


DELETE FROM [Authors]
WHERE [Id] = '55555555-5555-5555-5555-555555555555';
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261211144604_AlignNavigationSeedMetadata', N'10.0.1');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261213201920_RestoreSeedData', N'10.0.1');

COMMIT;
GO

