BEGIN;
SET LOCAL search_path = servis360, public;

-- Tamamı sentetik örneklerdir. Yeniden kurulumda çakışma işlemi durdurur.
WITH customer AS (
    INSERT INTO customers (first_name, last_name, email)
    VALUES ('Demo', 'Müşteri', 'customer@example.invalid')
    RETURNING id
)
INSERT INTO vehicles (customer_id, license_plate, make, model, model_year)
SELECT id, 'DEMO360', 'Demo Marka', 'Demo Model', 2024 FROM customer;

INSERT INTO employees (first_name, last_name, employee_code)
VALUES ('Demo', 'Çalışan', 'DEMO-E01'), ('Demo', 'Teknisyen', 'DEMO-E02');

INSERT INTO service_types (name, current_unit_price)
VALUES ('Demo bakım', 1200.00), ('Demo kontrol', 350.00);

INSERT INTO appointments (vehicle_id, employee_id, starts_at, ends_at, status)
SELECT v.id, e.id, '2026-12-07 09:00+03', '2026-12-07 10:00+03', 'completed'
FROM vehicles v CROSS JOIN employees e
WHERE v.license_plate = 'DEMO360' AND e.employee_code = 'DEMO-E01';

INSERT INTO appointments (vehicle_id, employee_id, starts_at, ends_at)
SELECT v.id, e.id, '2026-12-08 10:00+03', '2026-12-08 11:00+03'
FROM vehicles v CROSS JOIN employees e
WHERE v.license_plate = 'DEMO360' AND e.employee_code = 'DEMO-E02';

WITH record AS (
    INSERT INTO service_records (appointment_id, completed_at)
    SELECT a.id, a.ends_at
    FROM appointments a JOIN vehicles v ON v.id = a.vehicle_id
    WHERE v.license_plate = 'DEMO360' AND a.status = 'completed'
    RETURNING id
), details AS (
    INSERT INTO service_details (service_record_id, service_type_id, quantity, unit_price)
    SELECT r.id, t.id, 1, t.current_unit_price
    FROM record r CROSS JOIN service_types t
    WHERE t.name IN ('Demo bakım', 'Demo kontrol')
)
INSERT INTO payments (service_record_id, paid_at, amount, method)
SELECT r.id, p.paid_at, p.amount, p.method
FROM record r CROSS JOIN (VALUES
    ('2026-12-07 10:05+03'::timestamptz, 400.00, 'card'),
    ('2026-12-07 10:15+03'::timestamptz, 300.00, 'transfer')
) AS p(paid_at, amount, method);

COMMIT;
