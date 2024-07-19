CREATE PROCEDURE spGetRecipes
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
CREATE PROCEDURE spGetRecipe
	@RecipeID INT
AS
BEGIN
	BEGIN TRY
		SELECT * FROM Recipe WHERE RecipeID = @RecipeID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
CREATE PROCEDURE spCreateRecipe
	@RecipeName VARCHAR(200),
	@BaseQuantity INT
AS
BEGIN
	BEGIN TRY
		INSERT INTO Recipe(RecipeName, BaseQuantity) VALUES (@RecipeName, @BaseQuantity);
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
CREATE PROCEDURE spGetRecipeIngredients
	@RecipeID INT
AS
BEGIN
	BEGIN TRY
		SELECT 
			RecipeIngredients.RecipeIngredientID,
			RecipeIngredients.RecipeID,
			Recipe.RecipeName,
			RecipeIngredients.ProductID,
			Product.ProductName,
			RecipeIngredients.Quantity,
			RecipeIngredients.UnitID,
			UnitType.Unit
		FROM 
			RecipeIngredients 
			INNER JOIN Recipe ON Recipe.RecipeID = RecipeIngredients.RecipeID
			INNER JOIN Product ON Product.ProductID = RecipeIngredients.ProductID
			INNER JOIN UnitType ON UnitType.UnitID = RecipeIngredients.UnitID
		WHERE 
			RecipeIngredients.RecipeID = @RecipeID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
CREATE PROCEDURE spAddRecipeIngredient
	@RecipeID INT,
	@ProductID INT,
	@Quantity INT,
	@UnitID INT
AS
BEGIN
	BEGIN TRY
		INSERT INTO RecipeIngredients(RecipeID, ProductID, Quantity, UnitID) VALUES (@RecipeID, @ProductID, @Quantity, @UnitID);
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
CREATE PROCEDURE spGetUnitTypes
AS
BEGIN
	BEGIN TRY
		SELECT * FROM UnitType;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH	
END
GO
CREATE PROCEDURE spDeleteIngredient
	@IngredientID INT
AS
BEGIN
	BEGIN TRY
		DELETE FROM RecipeIngredients WHERE RecipeIngredientID = @IngredientID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH	
END
GO
CREATE PROCEDURE spGetInventory
AS
BEGIN
	BEGIN TRY
		SELECT
			PalletLocation.PalletLocationID,
			PalletLocation.PalletNumber,
			PalletLocation.LocationID,
			InventoryLocation.LocationDescription,
			PalletLocation.ScanDateTime,
			PalletLocation.DeleteFlag,
			PalletLocation.DeleteReason
		FROM 
			PalletLocation
			INNER JOIN InventoryLocation ON PalletLocation.LocationID = InventoryLocation.LocationID
		ORDER BY
			PalletLocation.ScanDateTime DESC;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH	
END
GO