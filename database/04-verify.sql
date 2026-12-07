BEGIN;
SET LOCAL search_path = servis360, public;

DO $test$
DECLARE
    demo_vehicle bigint;
    demo_employee bigint;
    other_employee bigint;
    completed_appointment bigint;
    demo_record bigint;
    new_appointment bigint;
BEGIN
    IF current_setting('server_encoding') <> 'UTF8' THEN
        RAISE EXCEPTION 'UTF8 gerekli';
    END IF;
    IF (SELECT count(*) FROM information_schema.tables
        WHERE table_schema = 'servis360' AND table_type = 'BASE TABLE') <> 8 THEN
        RAISE EXCEPTION 'Sekiz temel tablo bekleniyor';
    END IF;

    SELECT id INTO STRICT demo_vehicle FROM vehicles WHERE license_plate = 'DEMO360';
    SELECT id INTO STRICT demo_employee FROM employees WHERE employee_code = 'DEMO-E01';
    SELECT id INTO STRICT other_employee FROM employees WHERE employee_code = 'DEMO-E02';
    SELECT a.id, r.id INTO STRICT completed_appointment, demo_record
    FROM appointments a JOIN service_records r ON r.appointment_id = a.id
    WHERE a.vehicle_id = demo_vehicle AND a.status = 'completed';

    BEGIN
        INSERT INTO customers (id, first_name, last_name) OVERRIDING SYSTEM VALUE
        SELECT customer_id, 'Demo', 'PK' FROM vehicles WHERE id = demo_vehicle;
        RAISE EXCEPTION 'Yinelenen PK kabul edildi';
    EXCEPTION WHEN unique_violation THEN NULL;
    END;

    BEGIN
        INSERT INTO customers (first_name, last_name) VALUES (NULL, 'Demo');
        RAISE EXCEPTION 'NULL ad kabul edildi';
    EXCEPTION WHEN not_null_violation THEN NULL;
    END;

    BEGIN
        INSERT INTO customers (first_name, last_name, email)
        VALUES ('Demo', 'Benzersiz', 'CUSTOMER@EXAMPLE.INVALID');
        RAISE EXCEPTION 'Yinelenen e-posta kabul edildi';
    EXCEPTION WHEN unique_violation THEN NULL;
    END;

    BEGIN
        INSERT INTO vehicles (customer_id, license_plate, make, model, model_year)
        VALUES (-1, 'DEMOBAD', 'Demo', 'Demo', 2024);
        RAISE EXCEPTION 'Sahipsiz araç kabul edildi';
    EXCEPTION WHEN foreign_key_violation THEN NULL;
    END;

    BEGIN
        INSERT INTO appointments (vehicle_id, employee_id, starts_at, ends_at)
        VALUES (demo_vehicle, demo_employee, '2026-12-07 09:30+03', '2026-12-07 09:45+03');
        RAISE EXCEPTION 'Çakışan randevu kabul edildi';
    EXCEPTION WHEN exclusion_violation THEN NULL;
    END;

    INSERT INTO appointments (vehicle_id, employee_id, starts_at, ends_at, status)
    VALUES (demo_vehicle, demo_employee, '2026-12-07 09:30+03', '2026-12-07 09:45+03', 'cancelled')
    RETURNING id INTO new_appointment;

    BEGIN
        UPDATE appointments SET status = 'scheduled' WHERE id = new_appointment;
        RAISE EXCEPTION 'Çakışan randevu yeniden etkinleştirildi';
    EXCEPTION WHEN exclusion_violation THEN NULL;
    END;

    -- Farklı çalışan aynı aralıkta çalışabilir. Bitişik aralıklar geçerlidir.
    UPDATE appointments SET employee_id = other_employee, status = 'scheduled' WHERE id = new_appointment;
    UPDATE appointments SET employee_id = demo_employee,
        starts_at = '2026-12-07 10:00+03', ends_at = '2026-12-07 10:30+03'
    WHERE id = new_appointment;

    BEGIN
        UPDATE appointments SET ends_at = starts_at WHERE id = new_appointment;
        RAISE EXCEPTION 'Boş zaman aralığı kabul edildi';
    EXCEPTION WHEN check_violation THEN NULL;
    END;

    DELETE FROM appointments WHERE id = new_appointment;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Bağsız randevu silinemedi';
    END IF;

    BEGIN
        DELETE FROM appointments WHERE id = completed_appointment;
        RAISE EXCEPTION 'Bağlı randevu silindi';
    EXCEPTION WHEN restrict_violation OR foreign_key_violation THEN NULL;
    END;

    BEGIN
        INSERT INTO service_records (appointment_id, completed_at)
        VALUES (completed_appointment, CURRENT_TIMESTAMP);
        RAISE EXCEPTION 'İkinci servis kaydı kabul edildi';
    EXCEPTION WHEN unique_violation THEN NULL;
    END;

    UPDATE service_types SET current_unit_price = current_unit_price + 100
    WHERE name = 'Demo bakım';
    IF (SELECT sum(quantity * unit_price) FROM service_details
        WHERE service_record_id = demo_record) IS DISTINCT FROM 1550.00 THEN
        RAISE EXCEPTION 'Geçmiş servis toplamı yanlış';
    END IF;

    IF (SELECT count(*) FROM payments WHERE service_record_id = demo_record) <> 2
        OR (SELECT sum(amount) FROM payments WHERE service_record_id = demo_record)
            IS DISTINCT FROM 700.00 THEN
        RAISE EXCEPTION 'Kısmi tahsilatlar yanlış';
    END IF;

    BEGIN
        INSERT INTO payments (service_record_id, amount, method) VALUES (demo_record, -10, 'cash');
        RAISE EXCEPTION 'Negatif ödeme kabul edildi';
    EXCEPTION WHEN check_violation THEN NULL;
    END;

    BEGIN
        INSERT INTO payments (service_record_id, amount, method) VALUES (demo_record, 'NaN', 'cash');
        RAISE EXCEPTION 'NaN ödeme kabul edildi';
    EXCEPTION WHEN check_violation THEN NULL;
    END;

    RAISE NOTICE 'Sekiz tablo, UTF8, PK/FK, NOT NULL, UNIQUE, CHECK, randevu kuralları, geçmiş fiyat ve kısmi ödeme doğrulandı.';
END;
$test$;

ROLLBACK;
