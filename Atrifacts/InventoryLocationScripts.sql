CREATE PROCEDURE spGetInventoryLocations
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [LocationID], [LocationDescription]
    FROM [dbo].[InventoryLocation];
END
GO
CREATE PROCEDURE spGetInventoryLocation
    @LocationID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [LocationID], [LocationDescription]
    FROM [dbo].[InventoryLocation]
    WHERE [LocationID] = @LocationID;
END
GO
CREATE PROCEDURE spInsertInventoryLocation
    @LocationID INT,
    @LocationDescription VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[InventoryLocation] WHERE [LocationID] = @LocationID)
    BEGIN
        INSERT INTO [dbo].[InventoryLocation] ([LocationID], [LocationDescription])
        VALUES (@LocationID, @LocationDescription);
    END
    ELSE
    BEGIN
        RAISERROR('LocationID already exists.', 16, 1);
    END
END
GO
CREATE PROCEDURE spUpdateInventoryLocation
    @LocationID INT,
    @LocationDescription VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM [dbo].[InventoryLocation] WHERE [LocationID] = @LocationID)
    BEGIN
        UPDATE [dbo].[InventoryLocation]
        SET [LocationDescription] = @LocationDescription
        WHERE [LocationID] = @LocationID;
    END
    ELSE
    BEGIN
        RAISERROR('LocationID does not exist.', 16, 1);
    END
END
GO