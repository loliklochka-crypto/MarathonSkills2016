/* 1. Сначала проверим, какой ID у твоего бегуна */
DECLARE @RunnerID int;
SELECT @RunnerID = RunnerId FROM Runner WHERE Email = 'Romanbatyrgaree@gmail.com';

/* 2. Узнаем ID его регистрации (если ее нет, создадим) */
IF NOT EXISTS (SELECT * FROM Registration WHERE RunnerId = @RunnerID)
BEGIN
    INSERT INTO Registration (RunnerId, RegistrationDateTime, RaceKitOptionId, RegistrationCost, CharityId, SponsorshipTarget)
    VALUES (@RunnerID, GETDATE(), 'A', 0, 1, 0);
END

DECLARE @RegID int;
SELECT @RegID = RegistrationId FROM Registration WHERE RunnerId = @RunnerID;

/* 3. А теперь самое главное - добавляем РЕЗУЛЬТАТ в RegistrationEvent */
/* ВАЖНО: Проверь, чтобы EventId '16_6FM' существовал в таблице Event! */
INSERT INTO [RegistrationEvent] ([RegistrationId], [EventId], [BibNumber], [RaceTime])
VALUES (@RegID, '16_6FM', 101, 14400); -- Результат 4 часа

INSERT INTO [RegistrationEvent] ([RegistrationId], [EventId], [BibNumber], [RaceTime])
VALUES (@RegID, '16_6HM', 102, 7200);  -- Результат 2 часа