CREATE TABLE [dbo].[AccessLevel](
	[AccessID] [int] IDENTITY(1,1) NOT NULL,
	[AccessName] [varchar](50) NOT NULL,
 CONSTRAINT [PK_AccessLevel] PRIMARY KEY CLUSTERED 
(
	[AccessID] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
CREATE TABLE [dbo].[Login](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[Username] [varchar](50) NOT NULL,
	[FirstName] [varchar](100) NOT NULL,
	[LastName] [varchar](100) NOT NULL,
	[FullName]  AS (([FirstName]+' ')+[LastName]),
	[EmailAddress] [varchar](max) NOT NULL,
	[Password] [varchar](max) NOT NULL,
	[AccessID] [int] NOT NULL,
	[LastLoggedIn] [datetime] NULL,
	[SecretKey] [varchar](max) NULL,
	[IsAuthEnabled] [bit] NOT NULL,
 CONSTRAINT [PK_Login] PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
ALTER TABLE [dbo].[Login]  WITH CHECK ADD  CONSTRAINT [FK_Login_AccessLevel] FOREIGN KEY([AccessID])
REFERENCES [dbo].[AccessLevel] ([AccessID])
GO
ALTER TABLE [dbo].[Login] CHECK CONSTRAINT [FK_Login_AccessLevel]
GO
ALTER   PROCEDURE [dbo].[spCreateAccount]
	@Username VARCHAR(50),
	@FirstName VARCHAR(100),
	@LastName VARCHAR(100),
	@Email VARCHAR(MAX),
	@Password VARCHAR(MAX),
	@AccessID INT
AS
BEGIN
	BEGIN TRY
		INSERT INTO Login(Username, FirstName, LastName, EmailAddress, Password, AccessID, LastLoggedIn, SecretKey, IsAuthEnabled)
		VALUES (@Username, @FirstName, @LastName, @Email, @Password, @AccessID, NULL, NULL, 1);
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
ALTER   PROCEDURE [dbo].[spDoesUsernameExist]
	@Username VARCHAR(50)
AS
BEGIN
	BEGIN TRY
		SELECT COUNT(*) FROM Login WHERE Username = @Username;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
ALTER   PROCEDURE [dbo].[spEditAccountAndPassword]
	@UserID INT,
	@FirstName VARCHAR(100),
	@LastName VARCHAR(100),
	@Email VARCHAR(MAX),
	@Password VARCHAR(MAX),
	@AccessID INT
AS
BEGIN
	BEGIN TRY
		UPDATE
			Login
		SET
			FirstName = @FirstName,
			LastName = @LastName,
			EmailAddress = @Email,
			Password = @Password,
			AccessID = @AccessID
		WHERE
			UserID = @UserID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
ALTER   PROCEDURE [dbo].[spEditAccountNoPassword]
	@UserID INT,
	@FirstName VARCHAR(100),
	@LastName VARCHAR(100),
	@Email VARCHAR(MAX),
	@AccessID INT
AS
BEGIN
	BEGIN TRY
		UPDATE
			Login
		SET
			FirstName = @FirstName,
			LastName = @LastName,
			EmailAddress = @Email,
			AccessID = @AccessID
		WHERE
			UserID = @UserID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
ALTER   PROCEDURE [dbo].[spGetAccount]
	@UserID INT
AS
BEGIN
	BEGIN TRY
		SELECT 
			Login.UserID,
			Login.Username,
			Login.FirstName,
			Login.LastName,
			Login.FullName,
			Login.EmailAddress,
			Login.AccessID,
			AccessLevel.AccessName,
			Login.LastLoggedIn,
			Login.SecretKey,
			Login.IsAuthEnabled
		FROM 
			Login
		INNER JOIN
			AccessLevel
			ON Login.AccessID = AccessLevel.AccessID
		WHERE
			UserID = @UserID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
ALTER   PROCEDURE [dbo].[spGetAccounts]
AS
BEGIN
	BEGIN TRY
		SELECT 
			Login.UserID,
			Login.Username,
			Login.FirstName,
			Login.LastName,
			Login.FullName,
			Login.EmailAddress,
			Login.AccessID,
			AccessLevel.AccessName,
			Login.LastLoggedIn,
			Login.SecretKey,
			Login.IsAuthEnabled
		FROM 
			Login
		INNER JOIN
			AccessLevel
			ON Login.AccessID = AccessLevel.AccessID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
ALTER   PROCEDURE [dbo].[spUpdateLoginTime]
	@DateTime DATETIME,
	@UserID INT
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION
			UPDATE
				Login
			SET
				LastLoggedIn = @DateTime
			WHERE
				UserID = @UserID;
		COMMIT TRANSACTION
	END TRY	
	BEGIN CATCH
		ROLLBACK TRANSACTION
		;THROW
	END CATCH
END
GO
ALTER PROCEDURE [dbo].[spUpdateSecretKey]
	@UserID INT,
	@Key VARCHAR(MAX)
AS
BEGIN
	BEGIN TRY
		UPDATE Login SET SecretKey = @Key WHERE UserID = @UserID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
ALTER   PROCEDURE [dbo].[spValidateUser]
	@Username VARCHAR(50),
	@Password VARCHAR(MAX)
AS
BEGIN
	BEGIN TRY
		SELECT 
			Login.UserID,
			Login.Username,
			Login.FirstName,
			Login.LastName,
			Login.FullName,
			Login.EmailAddress,
			Login.AccessID,
			AccessLevel.AccessName,
			Login.LastLoggedIn,
			Login.SecretKey,
			Login.IsAuthEnabled
		FROM 
			Login
		INNER JOIN
			AccessLevel
			ON Login.AccessID = AccessLevel.AccessID
		WHERE 
			Username = @Username 
		AND 
			Password = @Password;
	END TRY	
	BEGIN CATCH
		;THROW
	END CATCH
END
