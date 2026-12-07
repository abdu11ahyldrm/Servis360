BEGIN;
SET LOCAL search_path = servis360, public;

-- INSERT, UPDATE ve DELETE örneği, yalnızca bu oturumun eklediği satırı etkiler.
INSERT INTO appointments (vehicle_id, employee_id, starts_at, ends_at, notes)
SELECT v.id, e.id, '2026-12-09 09:00+03', '2026-12-09 09:30+03', 'SQL örneği'
FROM vehicles v CROSS JOIN employees e
WHERE v.license_plate = 'DEMO360' AND e.employee_code = 'DEMO-E02'
RETURNING id AS demo_appointment_id \gset

UPDATE appointments SET notes = 'SQL örneği güncellendi'
WHERE id = :demo_appointment_id RETURNING id, notes;
DELETE FROM appointments WHERE id = :demo_appointment_id RETURNING id;

SELECT a.id, a.starts_at, a.status, v.license_plate, c.first_name, e.employee_code
FROM appointments a
JOIN vehicles v ON v.id = a.vehicle_id
JOIN customers c ON c.id = v.customer_id
JOIN employees e ON e.id = a.employee_id
ORDER BY a.starts_at;

-- Detay ve ödeme toplamları önce ayrı hesaplanır; JOIN satırları tutarları çoğaltmaz.
WITH charges AS (
    SELECT service_record_id, sum(quantity * unit_price) AS total
    FROM service_details GROUP BY service_record_id
), collections AS (
    SELECT service_record_id, sum(amount) AS total
    FROM payments GROUP BY service_record_id
)
SELECT sr.id, coalesce(c.total, 0) AS service_total,
       coalesce(p.total, 0) AS paid_total,
       coalesce(c.total, 0) - coalesce(p.total, 0) AS balance
FROM service_records sr
LEFT JOIN charges c ON c.service_record_id = sr.id
LEFT JOIN collections p ON p.service_record_id = sr.id;

SELECT date_trunc('month', paid_at AT TIME ZONE 'Europe/Istanbul')::date AS month,
       sum(amount) AS revenue
FROM payments
GROUP BY 1 ORDER BY 1;

SELECT e.employee_code, count(a.id) AS active_appointments
FROM employees e
LEFT JOIN appointments a ON a.employee_id = e.id AND a.status IN ('scheduled', 'in_progress')
GROUP BY e.employee_code ORDER BY e.employee_code;

ROLLBACK;
