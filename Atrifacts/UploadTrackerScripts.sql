CREATE TABLE [dbo].[UploadTracker](
	[UploadID] [int] IDENTITY(1,1) NOT NULL,
	[RecordCount] [int] NOT NULL,
	[State] [int] NOT NULL,
	[AndroidID] [varchar](max) NOT NULL,
	[InsDateTime] [datetime] NOT NULL,
 CONSTRAINT [PK_UploadTracker] PRIMARY KEY CLUSTERED 
(
	[UploadID] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
ALTER TABLE [dbo].[UploadTracker] ADD  CONSTRAINT [DF_UploadTracker_InsDateTime]  DEFAULT (getdate()) FOR [InsDateTime]
GO
CREATE PROCEDURE [dbo].[spValidateUpload]
	@UploadID INT
AS
BEGIN
	BEGIN TRY
		SELECT COALESCE(RecordCount, 0) FROM UploadTracker WHERE UploadID = @UploadID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
CREATE PROCEDURE [dbo].[spInitializeUpload]
    @RecordCount INT,
	@DeviceID VARCHAR(MAX),
    @UploadID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO UploadTracker(RecordCount, State, AndroidID) 
        VALUES (@RecordCount, 0, @DeviceID);
        
        SET @UploadID = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
CREATE PROCEDURE [dbo].[spMarkUploadComplete]
	@UploadID INT
AS
BEGIN
	BEGIN TRY
		UPDATE UploadTracker SET State = 1 WHERE UploadID = @UploadID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
CREATE PROCEDURE [dbo].[spMarkUploadIncomplete]
	@UploadID INT
AS
BEGIN
	BEGIN TRY
		UPDATE UploadTracker SET State = -1 WHERE UploadID = @UploadID;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO