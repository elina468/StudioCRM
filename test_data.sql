-- STUDIO | MySQL 8.4 | Только для изолированной демонстрационной базы.
-- Сначала создайте пустые таблицы из studio_crm.sql на отдельном тестовом сервере.
-- ВНИМАНИЕ: studio_crm.sql пересоздаёт таблицы. Не запускайте его на рабочей базе.
-- Этот файл запускайте целиком в MySQL Workbench с правами на создание и удаление процедуры.
-- Вход в CRM: demo_admin, demo_manager, demo_anna, demo_maria, demo_daria.
-- Пароль всех демонстрационных учётных записей: StudioDemo!42
-- Это не пароль MySQL. Не используйте эти аккаунты в рабочей системе.

USE studio_crm;
SET NAMES utf8mb4;

DELIMITER $$
CREATE PROCEDURE studio_load_demo_1042_v1()
SQL SECURITY INVOKER
BEGIN
  DECLARE base_day DATE;
  DECLARE EXIT HANDLER FOR SQLEXCEPTION
  BEGIN
    ROLLBACK;
    RESIGNAL;
  END;

  START TRANSACTION;
  SET base_day = CURDATE();

  -- Если хотя бы одна таблица содержит записи, пропускаем загрузку целиком.
  IF EXISTS (SELECT 1 FROM users)
     OR EXISTS (SELECT 1 FROM masters)
     OR EXISTS (SELECT 1 FROM services)
     OR EXISTS (SELECT 1 FROM master_services)
     OR EXISTS (SELECT 1 FROM master_schedule)
     OR EXISTS (SELECT 1 FROM leads)
     OR EXISTS (SELECT 1 FROM deals)
     OR EXISTS (SELECT 1 FROM reminders) THEN
    ROLLBACK;
    SELECT 'База уже содержит данные. Загрузка пропущена.' AS result;
  ELSE
  INSERT INTO masters (id_master, full_name, is_archived) VALUES
    (1, 'Анна Волкова', 0),
    (2, 'Мария Соколова', 0),
    (3, 'Дарья Морозова', 0);

  -- В таблице users хранятся хеши BCrypt с отдельной солью для каждого пользователя.
  INSERT INTO users (id_user, full_name, login, password_hash, `role`, id_master) VALUES
    (1, 'Орлова Алиса', 'demo_admin', '$2a$11$bG.SY.fwV3vL27GRqkn9be2xCjzTmRvjFhwUX2bPYo6AAVzDP3XPe', 'Администратор', NULL),
    (2, 'Белов Денис', 'demo_manager', '$2a$11$7WRlBUJ/6JIUAuUIsXn9WesUTOOYE6OW0lZ3b0A3M7KvSZiC9k9Gq', 'Руководитель', NULL),
    (3, 'Анна Волкова', 'demo_anna', '$2a$11$wXR/a/dw3D.We0CfxCBq8Ox4nRUTWfzhuPj3LukeMMWAMqQ3zUM1.', 'Мастер', 1),
    (4, 'Мария Соколова', 'demo_maria', '$2a$11$pKs0ARamJj/K1tLreOaYXeIIGM.IX5p72h/PMIieM/kX7u0YvvTD.', 'Мастер', 2),
    (5, 'Дарья Морозова', 'demo_daria', '$2a$11$ldB78mvucc8qhMvV288GbufgK7LC22cx/JVpwtgiAbqAoT0qNQhlS', 'Мастер', 3);

  INSERT INTO services (id_service, service_name, price, duration, is_archived) VALUES
    (1, 'Маникюр', 1500, 60, 0),
    (2, 'Маникюр с покрытием', 2500, 90, 0),
    (3, 'Оформление бровей', 1000, 30, 0),
    (4, 'Ламинирование ресниц', 2000, 60, 0),
    (5, 'Наращивание ресниц', 3000, 120, 0);

  INSERT INTO master_services (id_master, id_service) VALUES
    (1,1), (1,2), (2,3), (2,4), (3,4), (3,5);

  -- Четыре недели с даты импорта. У каждого мастера два выходных в неделю.
  INSERT INTO master_schedule (id_master, work_date, start_time, end_time)
  WITH RECURSIVE days_ahead (n) AS (
    SELECT 0 UNION ALL SELECT n+1 FROM days_ahead WHERE n < 27
  )
  SELECT m.id_master, DATE_ADD(base_day, INTERVAL n DAY), '09:00:00', '19:00:00'
  FROM masters m CROSS JOIN days_ahead
  WHERE (m.id_master = 1 AND MOD(n,7) NOT IN (5,6))
     OR (m.id_master = 2 AND MOD(n,7) NOT IN (3,4))
     OR (m.id_master = 3 AND MOD(n,7) NOT IN (0,1));

  -- Условные номера для демонстрации поиска. Последняя карточка в архиве.
  INSERT INTO leads (id_leads, full_name, phone, contact_method, status, is_archived) VALUES
    (1, 'Иванова Анна', '+70000000001', 'Телефон', 'Клиент', 0),
    (2, 'Петрова Марина', '+70000000002', 'Telegram', 'Клиент', 0),
    (3, 'Смирнова Дарья', '+70000000003', 'WhatsApp', 'Клиент', 0),
    (4, 'Лебедева Вера', '+70000000004', 'Телефон', 'Клиент', 0),
    (5, 'Фролова Софья', '+70000000005', 'Telegram', 'Новый', 0),
    (6, 'Соколова Елена', '+70000000006', 'Телефон', 'Новый', 1);

  -- Время визитов относительно даты загрузки. Предоплата составляет 40%.
  INSERT INTO deals (id_deal, id_leads, id_service, id_master, appointment_datetime,
    duration, price, prepayment, remaining_payment, paid_amount, deal_status, payment_status, cancel_reason)
  SELECT a.deal_no, a.client_no, s.id_service, a.master_no,
    TIMESTAMP(DATE_ADD(base_day, INTERVAL a.offset_days DAY), a.visit_time),
    s.duration, s.price, ROUND(s.price*0.4,2), s.price-ROUND(s.price*0.4,2),
    ROUND(s.price*0.4,2), 'Запланирована', 'Предоплата внесена', ''
  FROM (
    SELECT 1 AS deal_no, 1 AS client_no, 1 AS service_no, 1 AS master_no, 0 AS offset_days, '17:00:00' AS visit_time
    UNION ALL SELECT 2, 2, 3, 2, 1, '09:00:00'
    UNION ALL SELECT 3, 3, 5, 3, 2, '11:00:00'
    UNION ALL SELECT 4, 4, 2, 1, 3, '14:00:00'
  ) a JOIN services s ON s.id_service = a.service_no;

  INSERT INTO reminders (id_deal, reminder_datetime, status, `comment`, is_closed)
  SELECT id_deal, DATE_SUB(appointment_datetime, INTERVAL 24 HOUR),
         'Ожидает подтверждения', '', 0
  FROM deals;

  COMMIT;
  SELECT 'Демонстрационные данные добавлены' AS result, base_day AS first_day;
  END IF;
END$$
DELIMITER ;

CALL studio_load_demo_1042_v1();
DROP PROCEDURE studio_load_demo_1042_v1;

-- Контрольные значения после загрузки: 5, 3, 5, 6, 60, 6, 4, 4.
SELECT (SELECT COUNT(*) FROM users) AS accounts,
       (SELECT COUNT(*) FROM masters) AS employees,
       (SELECT COUNT(*) FROM services) AS service_count,
       (SELECT COUNT(*) FROM master_services) AS links,
       (SELECT COUNT(*) FROM master_schedule) AS shifts,
       (SELECT COUNT(*) FROM leads) AS clients,
       (SELECT COUNT(*) FROM deals) AS appointments,
       (SELECT COUNT(*) FROM reminders) AS reminder_count;
