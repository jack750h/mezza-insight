CREATE PROCEDURE spGetAPIRecipes
AS
BEGIN
	BEGIN TRY
		SELECT * FROM Recipe;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
CREATE PROCEDURE spGetAPIRecipeIngredients
AS
BEGIN
	BEGIN TRY
		SELECT * FROM RecipeIngredients;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
CREATE PROCEDURE spGetAPIPallets
AS
BEGIN
	BEGIN TRY
		SELECT * FROM Pallet;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
ALTER PROCEDURE spInsertAPIPalletLocation
    @PalletLocationID INT,
    @PalletNumber VARCHAR(50),
    @LocationID INT,
    @ScanDateTime VARCHAR(200),
    @DeleteFlag BIT,
    @DeleteReason VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM PalletLocation WHERE PalletLocationID = @PalletLocationID)
        BEGIN
            UPDATE PalletLocation
            SET PalletNumber = @PalletNumber,
                LocationID = @LocationID,
                ScanDateTime = @ScanDateTime,
                DeleteFlag = @DeleteFlag,
                DeleteReason = @DeleteReason
            WHERE PalletLocationID = @PalletLocationID;
        END
        ELSE
        BEGIN
            INSERT INTO PalletLocation (PalletLocationID, PalletNumber, LocationID, ScanDateTime, DeleteFlag, DeleteReason)
            VALUES (@PalletLocationID, @PalletNumber, @LocationID, @ScanDateTime, @DeleteFlag, @DeleteReason);
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO