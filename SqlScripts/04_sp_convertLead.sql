-- EF Core saves enum as number thats why i am writing 0 instead of new , 1 for qualified, 2 for converted, 3 for rejected
CREATE  PROCEDURE sp_ConvertLead
                 @LeadId INT,
                 @ConvertedBy NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
    -- Validating Lead exists and is qualified
    IF NOT EXISTS(
               SELECT 1 FROM Leads
               WHERE Id = @LeadId AND Status  = 1
    )
    BEGIN
    RAISERROR('Lead not found or not in Qualified status.', 16, 1);
    ROLLBACK;
    RETURN;
    END

    -- Checking if lead is already converted
     IF NOT EXISTS(
               SELECT 1 FROM Contacts
               WHERE LeadId = @LeadId
    )
    BEGIN
    RAISERROR('Lead has already been converted.', 16, 1);
    ROLLBACK;
    RETURN;
    END

    -- inserting into contacts
    INSERT INTO Contacts (LeadId, Name, Email, Phone, CompanyName, ConvertedAt)
    SELECT 
         Id, Name, Email, Phone, CompanyName, GETUTCDATE()
    FROM Leads
    Where ID = @LeadID;

    -- updating Lead status to converted
    UPDATE Leads
    SET STATUS = 2  -- converted as mentioned on the top
    WHERE Id = @LeadId;

    -- Log Status history
    INSERT INTO LeadStatusHistories(LeadId, FromStatus, ToStatus, ChangedBy, ChangedAt)
    VALUES                  (@LeadId, 1,          2,        @ConvertedBy, GETUTCDATE())


    -- Log Activity
    INSERT INTO ActivityLogs (LeadId, Action, PerformedBy, Timestamp)
    Values (@LeadId, 'Lead Converted via sp', @ConvertedBy, GETUTCDATE());

    COMMIT;

    SELECT 'Success' AS Result, @LeadId AS LeadId;


  END TRY
  BEGIN CATCH
  ROLLBACK;

       SELECT 
        'Error' AS Result,
         ERROR_MESSAGE() AS ErrorMessage,
         ERROR_LINE() AS ErrorLine;
      
   END CATCH

END