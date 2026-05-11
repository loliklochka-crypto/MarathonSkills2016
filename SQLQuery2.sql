USE [MarafonSkills];

DECLARE @RID int;
SELECT @RID = RunnerId FROM Runner WHERE Email = 'Romanbatyrgaree@gmail.com';

IF @RID IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT * FROM Registration WHERE RunnerId = @RID)
    BEGIN
      
        INSERT INTO Registration (RunnerId, RegistrationDateTime, RaceKitOptionId, RegistrationStatusId, Cost, CharityId, SponsorshipTarget)
        VALUES (@RID, GETDATE(), 'A', 1, 145.00, 1, 500);
    END

   
    DECLARE @RegID int;
    SELECT @RegID = RegistrationId FROM Registration WHERE RunnerId = @RID;

   
    INSERT INTO RegistrationEvent (RegistrationId, EventId, BibNumber, RaceTime)
    SELECT @RegID, EventId, 101, 15420 
    FROM Event WHERE EventId = '16_6FM' 
    AND NOT EXISTS (SELECT * FROM RegistrationEvent WHERE RegistrationId = @RegID AND EventId = '16_6FM');
END