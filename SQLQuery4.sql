USE [Dodep]; -- Если выдаст ошибку 911, замени Dodep на имя из Шага 1
GO

-- Добавляем результат для твоего бегуна
DECLARE @RId int = (SELECT RunnerId FROM Runner WHERE Email = 'Romanbatyrgaree@gmail.com');

-- Если бегун найден, создаем запись результата
IF @RId IS NOT NULL
BEGIN
    -- Находим ID регистрации этого бегуна
    DECLARE @RegId int = (SELECT TOP 1 RegistrationId FROM Registration WHERE RunnerId = @RId);
    
    -- Находим ID любого марафона (например, '16_6FM')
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