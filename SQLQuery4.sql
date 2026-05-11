USE [Dodep]; 
GO


DECLARE @RId int = (SELECT RunnerId FROM Runner WHERE Email = 'Romanbatyrgaree@gmail.com');

IF @RId IS NOT NULL
BEGIN
   
    DECLARE @RegId int = (SELECT TOP 1 RegistrationId FROM Registration WHERE RunnerId = @RId);
    
    
    DECLARE @EvId nvarchar(10) = (SELECT TOP 1 EventId FROM Event);

    IF @RegId IS NOT NULL AND @EvId IS NOT NULL
    BEGIN
        INSERT INTO RegistrationEvent (RegistrationId, EventId, BibNumber, RaceTime)
        VALUES (@RegId, @EvId, 555, 13200);
        PRINT 'ДАННЫЕ УСПЕШНО ДОБАВЛЕНЫ В БАЗУ DODEP!';
    END
    ELSE PRINT 'ОШИБКА: У бегуна нет регистрации или таблица Event пуста.';
END
ELSE PRINT 'ОШИБКА: Бегун с таким Email не найден в базе Dodep.';