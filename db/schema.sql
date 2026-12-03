SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'emp') IS NULL EXEC(N'CREATE SCHEMA [emp];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'usr') IS NULL EXEC(N'CREATE SCHEMA [usr];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    CREATE TABLE [emp].[departments] (
        [DepartmentId] uniqueidentifier NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_departments] PRIMARY KEY ([DepartmentId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    CREATE TABLE [emp].[employeeStatuses] (
        [EmployeeStatusId] uniqueidentifier NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Color] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_employeeStatuses] PRIMARY KEY ([EmployeeStatusId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    CREATE TABLE [usr].[users] (
        [UserId] uniqueidentifier NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [Username] nvarchar(max) NULL,
        [Password] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_users] PRIMARY KEY ([UserId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    CREATE TABLE [emp].[employees] (
        [EmployeeId] uniqueidentifier NOT NULL,
        [FirstName] nvarchar(max) NOT NULL,
        [MiddleName] nvarchar(max) NULL,
        [PaternalLastName] nvarchar(max) NOT NULL,
        [MaternalLastName] nvarchar(max) NULL,
        [HireDate] datetime2 NOT NULL,
        [BirthDate] datetime2 NOT NULL,
        [Photo] nvarchar(max) NULL,
        [UserId] uniqueidentifier NULL,
        [Dni] nvarchar(max) NOT NULL,
        [Gender] int NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [Phone] nvarchar(max) NULL,
        [StatusId] uniqueidentifier NOT NULL,
        [DepartmentId] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_employees] PRIMARY KEY ([EmployeeId]),
        CONSTRAINT [FK_employees_departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [emp].[departments] ([DepartmentId]),
        CONSTRAINT [FK_employees_employeeStatuses_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [emp].[employeeStatuses] ([EmployeeStatusId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_employees_users_UserId] FOREIGN KEY ([UserId]) REFERENCES [usr].[users] ([UserId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EmployeeStatusId', N'Code', N'Color', N'Name') AND [object_id] = OBJECT_ID(N'[emp].[employeeStatuses]'))
        SET IDENTITY_INSERT [emp].[employeeStatuses] ON;
    EXEC(N'INSERT INTO [emp].[employeeStatuses] ([EmployeeStatusId], [Code], [Color], [Name])
    VALUES (''7d2e9f1a-3c4b-4e8f-b2a5-6d1c0e7f8a9b'', N''INA'', N''#DC3545'', N''Inactive''),
    (''a5b8c3e1-6f2d-4a9e-c7b4-1e3d5f2a8c6b'', N''PEN'', N''#FFC107'', N''Pending''),
    (''f3a1c2d4-8b5e-4f7a-9c6d-2e1b0a3f4e5d'', N''ACT'', N''#28A745'', N''Active'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EmployeeStatusId', N'Code', N'Color', N'Name') AND [object_id] = OBJECT_ID(N'[emp].[employeeStatuses]'))
        SET IDENTITY_INSERT [emp].[employeeStatuses] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_employees_DepartmentId] ON [emp].[employees] ([DepartmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_employees_StatusId] ON [emp].[employees] ([StatusId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_employees_UserId] ON [emp].[employees] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904054942_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260904054942_InitialCreate', N'10.0.11');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904055102_AddMenus'
)
BEGIN
    IF SCHEMA_ID(N'mnu') IS NULL EXEC(N'CREATE SCHEMA [mnu];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904055102_AddMenus'
)
BEGIN
    CREATE TABLE [mnu].[menus] (
        [MenuId] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Order] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_menus] PRIMARY KEY ([MenuId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904055102_AddMenus'
)
BEGIN
    CREATE TABLE [Role] (
        [RoleId] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Role] PRIMARY KEY ([RoleId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904055102_AddMenus'
)
BEGIN
    CREATE TABLE [mnu].[menuItems] (
        [MenuItemId] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Url] nvarchar(max) NOT NULL,
        [Order] int NOT NULL,
        [Icon] nvarchar(max) NOT NULL,
        [ParentId] uniqueidentifier NULL,
        [MenuId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_menuItems] PRIMARY KEY ([MenuItemId]),
        CONSTRAINT [FK_menuItems_menuItems_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [mnu].[menuItems] ([MenuItemId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_menuItems_menus_MenuId] FOREIGN KEY ([MenuId]) REFERENCES [mnu].[menus] ([MenuId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904055102_AddMenus'
)
BEGIN
    CREATE TABLE [mnu].[menuItemRoles] (
        [MenuItemId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_menuItemRoles] PRIMARY KEY ([MenuItemId], [RoleId]),
        CONSTRAINT [FK_menuItemRoles_Role_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Role] ([RoleId]) ON DELETE CASCADE,
        CONSTRAINT [FK_menuItemRoles_menuItems_MenuItemId] FOREIGN KEY ([MenuItemId]) REFERENCES [mnu].[menuItems] ([MenuItemId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904055102_AddMenus'
)
BEGIN
    CREATE INDEX [IX_menuItemRoles_RoleId] ON [mnu].[menuItemRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904055102_AddMenus'
)
BEGIN
    CREATE INDEX [IX_menuItems_MenuId] ON [mnu].[menuItems] ([MenuId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904055102_AddMenus'
)
BEGIN
    CREATE INDEX [IX_menuItems_ParentId] ON [mnu].[menuItems] ([ParentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904055102_AddMenus'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260904055102_AddMenus', N'10.0.11');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904061556_AddUserRoles'
)
BEGIN
    CREATE TABLE [usr].[userRoles] (
        [UserId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_userRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_userRoles_Role_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Role] ([RoleId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_userRoles_users_UserId] FOREIGN KEY ([UserId]) REFERENCES [usr].[users] ([UserId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904061556_AddUserRoles'
)
BEGIN
    CREATE INDEX [IX_userRoles_RoleId] ON [usr].[userRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904061556_AddUserRoles'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260904061556_AddUserRoles', N'10.0.11');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904062045_AddRoles'
)
BEGIN
    ALTER TABLE [mnu].[menuItemRoles] DROP CONSTRAINT [FK_menuItemRoles_Role_RoleId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904062045_AddRoles'
)
BEGIN
    ALTER TABLE [usr].[userRoles] DROP CONSTRAINT [FK_userRoles_Role_RoleId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904062045_AddRoles'
)
BEGIN
    ALTER TABLE [Role] DROP CONSTRAINT [PK_Role];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904062045_AddRoles'
)
BEGIN
    EXEC sp_rename N'[Role]', N'roles', 'OBJECT';
    ALTER SCHEMA [usr] TRANSFER [roles];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904062045_AddRoles'
)
BEGIN
    ALTER TABLE [usr].[roles] ADD CONSTRAINT [PK_roles] PRIMARY KEY ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904062045_AddRoles'
)
BEGIN
    ALTER TABLE [mnu].[menuItemRoles] ADD CONSTRAINT [FK_menuItemRoles_roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [usr].[roles] ([RoleId]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904062045_AddRoles'
)
BEGIN
    ALTER TABLE [usr].[userRoles] ADD CONSTRAINT [FK_userRoles_roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [usr].[roles] ([RoleId]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904062045_AddRoles'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260904062045_AddRoles', N'10.0.11');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904064708_AddMenuItemsAudit'
)
BEGIN
    ALTER TABLE [mnu].[menuItems] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904064708_AddMenuItemsAudit'
)
BEGIN
    ALTER TABLE [mnu].[menuItems] ADD [DeletedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904064708_AddMenuItemsAudit'
)
BEGIN
    ALTER TABLE [mnu].[menuItems] ADD [UpdatedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260904064708_AddMenuItemsAudit'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260904064708_AddMenuItemsAudit', N'10.0.11');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260915035822_AddCountries'
)
BEGIN
    CREATE TABLE [emp].[Countries] (
        [CountryId] uniqueidentifier NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [IsoCode] nvarchar(max) NOT NULL,
        [IsoCode3] nvarchar(max) NOT NULL,
        [PhoneCode] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Countries] PRIMARY KEY ([CountryId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260915035822_AddCountries'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260915035822_AddCountries', N'10.0.11');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    ALTER TABLE [emp].[employees] DROP CONSTRAINT [FK_employees_departments_DepartmentId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    EXEC sp_rename N'[emp].[employees].[DepartmentId]', N'PositionId', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    EXEC sp_rename N'[emp].[employees].[IX_employees_DepartmentId]', N'IX_employees_PositionId', 'INDEX';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[emp].[employees]') AND [c].[name] = N'HireDate');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [emp].[employees] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [emp].[employees] ALTER COLUMN [HireDate] date NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[emp].[employees]') AND [c].[name] = N'BirthDate');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [emp].[employees] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [emp].[employees] ALTER COLUMN [BirthDate] date NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    ALTER TABLE [emp].[employees] ADD [CountryId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    ALTER TABLE [emp].[employees] ADD [TerminationDate] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    CREATE TABLE [emp].[Areas] (
        [AreaId] uniqueidentifier NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [DepartmentId] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Areas] PRIMARY KEY ([AreaId]),
        CONSTRAINT [FK_Areas_departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [emp].[departments] ([DepartmentId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    CREATE TABLE [emp].[Positions] (
        [PositionId] uniqueidentifier NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [AreaId] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Positions] PRIMARY KEY ([PositionId]),
        CONSTRAINT [FK_Positions_Areas_AreaId] FOREIGN KEY ([AreaId]) REFERENCES [emp].[Areas] ([AreaId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    CREATE INDEX [IX_employees_CountryId] ON [emp].[employees] ([CountryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    CREATE INDEX [IX_Areas_DepartmentId] ON [emp].[Areas] ([DepartmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    CREATE INDEX [IX_Positions_AreaId] ON [emp].[Positions] ([AreaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    ALTER TABLE [emp].[employees] ADD CONSTRAINT [FK_employees_Countries_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [emp].[Countries] ([CountryId]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    ALTER TABLE [emp].[employees] ADD CONSTRAINT [FK_employees_Positions_PositionId] FOREIGN KEY ([PositionId]) REFERENCES [emp].[Positions] ([PositionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260920235007_AddPositionAndArea'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260920235007_AddPositionAndArea', N'10.0.11');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    CREATE TABLE [emp].[Teams] (
        [TeamId] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [ParentTeamId] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Teams] PRIMARY KEY ([TeamId]),
        CONSTRAINT [FK_Teams_Teams_ParentTeamId] FOREIGN KEY ([ParentTeamId]) REFERENCES [emp].[Teams] ([TeamId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    CREATE TABLE [emp].[TeamLeaders] (
        [TeamLeaderId] uniqueidentifier NOT NULL,
        [TeamId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [Type] int NOT NULL,
        [Reason] nvarchar(200) NULL,
        [ValidFrom] date NOT NULL,
        [ValidTo] date NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_TeamLeaders] PRIMARY KEY ([TeamLeaderId]),
        CONSTRAINT [CK_TeamLeaders_Dates] CHECK ([ValidTo] IS NULL OR [ValidTo] >= [ValidFrom]),
        CONSTRAINT [FK_TeamLeaders_Teams_TeamId] FOREIGN KEY ([TeamId]) REFERENCES [emp].[Teams] ([TeamId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TeamLeaders_employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [emp].[employees] ([EmployeeId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    CREATE TABLE [emp].[TeamMembers] (
        [TeamMemberId] uniqueidentifier NOT NULL,
        [TeamId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [ValidFrom] date NOT NULL,
        [ValidTo] date NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_TeamMembers] PRIMARY KEY ([TeamMemberId]),
        CONSTRAINT [CK_TeamMembers_Dates] CHECK ([ValidTo] IS NULL OR [ValidTo] >= [ValidFrom]),
        CONSTRAINT [FK_TeamMembers_Teams_TeamId] FOREIGN KEY ([TeamId]) REFERENCES [emp].[Teams] ([TeamId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TeamMembers_employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [emp].[employees] ([EmployeeId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    CREATE INDEX [IX_TeamLeaders_EmployeeId] ON [emp].[TeamLeaders] ([EmployeeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    CREATE INDEX [IX_TeamLeaders_TeamId] ON [emp].[TeamLeaders] ([TeamId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    CREATE INDEX [IX_TeamMembers_TeamId] ON [emp].[TeamMembers] ([TeamId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UX_TeamMembers_Employee_Active] ON [emp].[TeamMembers] ([EmployeeId]) WHERE [ValidTo] IS NULL AND [DeletedAt] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Teams_Name] ON [emp].[Teams] ([Name]) WHERE [DeletedAt] IS NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    CREATE INDEX [IX_Teams_ParentTeamId] ON [emp].[Teams] ([ParentTeamId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260929165752_AddTeams'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260929165752_AddTeams', N'10.0.11');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203234051_AddEmployeeStatisticsProcedure'
)
BEGIN
    EXEC(N'
    CREATE OR ALTER PROCEDURE emp.sp_GetEmployeeStatistics
    AS
    BEGIN
        SET NOCOUNT ON;

        -- TOTAL EMPLOYEES
        SELECT
            COUNT(*) AS Total,
            COUNT(CASE WHEN es.Code = ''ACT'' THEN 1 END) AS Active,
            COUNT(CASE WHEN es.Code = ''PEN'' THEN 1 END) AS Pending,
            COUNT(CASE WHEN es.Code = ''INA'' THEN 1 END) AS Inactive
        FROM emp.employees e
        JOIN emp.employeeStatuses es
            ON e.StatusId = es.EmployeeStatusId
        WHERE e.DeletedAt IS NULL;

        -- GENDERS
        SELECT
            CAST(
                COUNT(CASE WHEN e.Gender = 1 THEN 1 END) * 100.0
                / COUNT(*)
                AS DECIMAL(5,2)
            ) AS Male,

            CAST(
                COUNT(CASE WHEN e.Gender = 0 THEN 1 END) * 100.0
                / COUNT(*)
                AS DECIMAL(5,2)
            ) AS Female
        FROM emp.employees e
        WHERE e.DeletedAt IS NULL;

        -- INCIDENTS
        SELECT
            WithoutUser,
            Expired,
            ExpiringSoon,
            WithoutUser + Expired + ExpiringSoon AS Total
        FROM (
            SELECT
                COUNT(CASE
                    WHEN e.UserId IS NULL THEN 1
                END) AS WithoutUser,

                COUNT(CASE
                    WHEN e.TerminationDate < CAST(GETDATE() AS DATE) THEN 1
                END) AS Expired,

                COUNT(CASE
                    WHEN e.TerminationDate >= CAST(GETDATE() AS DATE)
                     AND e.TerminationDate <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE))
                    THEN 1
                END) AS ExpiringSoon
            FROM emp.employees e
            WHERE e.DeletedAt IS NULL
        ) x;
    END
    ')
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203234051_AddEmployeeStatisticsProcedure'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203234051_AddEmployeeStatisticsProcedure', N'10.0.11');
END;

COMMIT;
GO

