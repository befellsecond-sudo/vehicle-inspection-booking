BEGIN;

INSERT INTO roles (code, name) VALUES
    ('Receiver', 'Принимающий'),
    ('Expert', 'Технический эксперт')
ON CONFLICT (code) DO NOTHING;

INSERT INTO statuses (code, name) VALUES
    ('New', 'Новая'),
    ('InProgress', 'В работе'),
    ('Closed', 'Закрыта'),
    ('Cancelled', 'Отменена')
ON CONFLICT (code) DO NOTHING;

INSERT INTO inspection_types (id, name) VALUES
    (2, 'Осмотр легкового автомобиля'),
    (3, 'Осмотр лёгкого грузового автомобиля');

INSERT INTO users (id, login, role, password_hash) VALUES
    (3, 'receiver.demo', 'Receiver', 'AQAAAAIAAYagAAAAEOWzSdqVgS1msPoW/n3G6uVRk7A0fqzXsurP0dvGWP78ITZ6bEKSR38bZmltLZuUrg=='),
    (5, 'expert.demo', 'Expert', 'AQAAAAIAAYagAAAAELqzZmqcRs5NTRtX2tQ9EOCyuJw/mcD1UppOJe7LzkUZ5hCDc2i4HDAaxsj0zRXrQA=='),
    (6, 'expert.second', 'Expert', 'AQAAAAIAAYagAAAAEMwk4kXpsnUYwJKEZYpFJxSk7MbH7UqNdAJwxQ65hghSlhnONtL9/IsZR9gE230omg==');

-- Closed и Cancelled — исходные учебные состояния для SQL-запросов.
INSERT INTO tickets (number, title, description, status, inspection_type_id,
                     created_by_user_id, assignee_user_id, created_at) VALUES
    ('TO-000001', 'Первичный осмотр легкового автомобиля',
     'Клиент обратился для первичного технического осмотра.', 'New', 2, 3, NULL, '2026-12-13 09:00:00+03'),
    ('TO-000002', 'Осмотр грузового автомобиля',
     'Эксперт назначен, ожидается начало технического осмотра.', 'New', 3, 3, 6, '2026-12-13 09:10:00+03'),
    ('TO-000003', 'Повторный осмотр легкового автомобиля',
     'Назначенный эксперт приступил к повторному осмотру.', 'InProgress', 2, 3, 5, '2026-12-13 08:40:00+03'),
    ('TO-000004', 'Завершённый осмотр грузового автомобиля',
     'Работы по техническому осмотру транспортного средства завершены.', 'Closed', 3, 3, 6, '2026-12-13 08:20:00+03'),
    ('TO-000005', 'Отменённый осмотр легкового автомобиля',
     'Клиент отменил заявку до начала технического осмотра.', 'Cancelled', 2, 3, NULL, '2026-12-13 08:10:00+03');

COMMIT;
