USE [MarafonSkills]; -- Принудительно выбираем нужную базу
GO

-- 1. Получаем ID твоего бегуна
DECLARE @RID int;
SELECT @RID = RunnerId FROM Runner WHERE Email = 'Romanbatyrgaree@gmail.com';

-- 2. Если бегун есть, создаем ему регистрацию (если её нет)
IF @RID IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT * FROM Registration WHERE RunnerId = @RID)
    BEGIN
        -- Обрати внимание: в твоем классе поле называется Cost, а не RegistrationCost
        INSERT INTO Registration (RunnerId, RegistrationDateTime, RaceKitOptionId, RegistrationStatusId, Cost, CharityId, SponsorshipTarget)
        VALUES (@RID, GETDATE(), 'A', 1, 145.00, 1, 500);
    END

    -- 3. Добавляем сами результаты в RegistrationEvent
    DECLARE @RegID int;
    SELECT @RegID = RegistrationId FROM Registration WHERE RunnerId = @RID;

    -- Проверяем, есть ли такой марафон и дистанция в твоей базе (обычно '16_6FM')
    -- Если запрос ничего не добавит, проверь ID в таблице Event
    INSERT INTO RegistrationEvent (RegistrationId, EventId, BibNumber, RaceTime)
    SELECT @RegID, EventId, 101, 15420 
    FROM Event WHERE EventId = '16_6FM' 
    AND NOT EXISTS (SELECT * FROM RegistrationEvent WHERE RegistrationId = @RegID AND EventId = '16_6FM');
END