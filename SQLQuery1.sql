DECLARE @RunnerID int;
SELECT @RunnerID = RunnerId FROM Runner WHERE Email = 'Romanbatyrgaree@gmail.com';

IF NOT EXISTS (SELECT * FROM Registration WHERE RunnerId = @RunnerID)
BEGIN
    INSERT INTO Registration (RunnerId, RegistrationDateTime, RaceKitOptionId, RegistrationCost, CharityId, SponsorshipTarget)
    VALUES (@RunnerID, GETDATE(), 'A', 0, 1, 0);
END

DECLARE @RegID int;
SELECT @RegID = RegistrationId FROM Registration WHERE RunnerId = @RunnerID;

INSERT INTO [RegistrationEvent] ([RegistrationId], [EventId], [BibNumber], [RaceTime])
VALUES (@RegID, '16_6FM', 101, 14400); 
INSERT INTO [RegistrationEvent] ([RegistrationId], [EventId], [BibNumber], [RaceTime])
VALUES (@RegID, '16_6HM', 102, 7200); 