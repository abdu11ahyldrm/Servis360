BEGIN;

CREATE SCHEMA servis360;
CREATE EXTENSION IF NOT EXISTS btree_gist;
SET LOCAL search_path = servis360, public;

CREATE TABLE customers (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    first_name varchar(100) NOT NULL CHECK (btrim(first_name) <> ''),
    last_name varchar(100) NOT NULL CHECK (btrim(last_name) <> ''),
    email varchar(254) CHECK (btrim(email) <> ''),
    phone varchar(30)
);

CREATE UNIQUE INDEX uq_customers_email ON customers (lower(email)) WHERE email IS NOT NULL;

CREATE TABLE vehicles (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers ON DELETE RESTRICT,
    license_plate varchar(15) NOT NULL UNIQUE CHECK (license_plate COLLATE "C" ~ '^[A-Z0-9]+$'),
    make varchar(100) NOT NULL CHECK (btrim(make) <> ''),
    model varchar(100) NOT NULL CHECK (btrim(model) <> ''),
    model_year smallint NOT NULL CHECK (model_year BETWEEN 1886 AND 9999)
);

CREATE TABLE employees (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    first_name varchar(100) NOT NULL CHECK (btrim(first_name) <> ''),
    last_name varchar(100) NOT NULL CHECK (btrim(last_name) <> ''),
    employee_code varchar(30) NOT NULL UNIQUE CHECK (btrim(employee_code) <> ''),
    is_active boolean NOT NULL DEFAULT true
);

CREATE TABLE appointments (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    vehicle_id bigint NOT NULL REFERENCES vehicles ON DELETE RESTRICT,
    employee_id bigint NOT NULL REFERENCES employees ON DELETE RESTRICT,
    starts_at timestamptz NOT NULL,
    ends_at timestamptz NOT NULL,
    status varchar(20) NOT NULL DEFAULT 'scheduled',
    notes text,
    CONSTRAINT ck_appointments_period CHECK (isfinite(starts_at) AND isfinite(ends_at) AND starts_at < ends_at),
    CONSTRAINT ck_appointments_status CHECK (status IN ('scheduled', 'in_progress', 'completed', 'cancelled')),
    -- GiST kısıtı eşzamanlı ekleme ve güncellemelerde aynı çalışanı korur.
    CONSTRAINT ex_appointments_employee_period EXCLUDE USING gist (
        employee_id WITH =,
        tstzrange(starts_at, ends_at, '[)') WITH &&
    ) WHERE (status <> 'cancelled')
);

CREATE TABLE service_types (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name varchar(120) NOT NULL UNIQUE CHECK (btrim(name) <> ''),
    current_unit_price numeric(12,2) NOT NULL CHECK (current_unit_price >= 0 AND current_unit_price <> 'NaN')
);

CREATE TABLE service_records (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    appointment_id bigint NOT NULL UNIQUE REFERENCES appointments ON DELETE RESTRICT,
    completed_at timestamptz NOT NULL CHECK (isfinite(completed_at)),
    notes text
);

CREATE TABLE service_details (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    service_record_id bigint NOT NULL REFERENCES service_records ON DELETE RESTRICT,
    service_type_id bigint NOT NULL REFERENCES service_types ON DELETE RESTRICT,
    quantity integer NOT NULL CHECK (quantity > 0),
    -- Satırdaki fiyat katalogdaki sonraki değişikliklerden bağımsızdır.
    unit_price numeric(12,2) NOT NULL CHECK (unit_price >= 0 AND unit_price <> 'NaN')
);

CREATE TABLE payments (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    service_record_id bigint NOT NULL REFERENCES service_records ON DELETE RESTRICT,
    paid_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP CHECK (isfinite(paid_at)),
    amount numeric(12,2) NOT NULL CHECK (amount > 0 AND amount <> 'NaN'),
    method varchar(20) NOT NULL CHECK (method IN ('cash', 'card', 'transfer'))
);

CREATE INDEX ix_vehicles_customer ON vehicles (customer_id);
CREATE INDEX ix_appointments_vehicle ON appointments (vehicle_id);
CREATE INDEX ix_appointments_employee_start ON appointments (employee_id, starts_at);
CREATE INDEX ix_appointments_active_start ON appointments (starts_at)
    WHERE status IN ('scheduled', 'in_progress');
CREATE INDEX ix_service_details_record ON service_details (service_record_id);
CREATE INDEX ix_service_details_type ON service_details (service_type_id);
CREATE INDEX ix_payments_record ON payments (service_record_id);
CREATE INDEX ix_payments_paid_at ON payments (paid_at);

COMMIT;
