
CREATE TABLE customers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    phone VARCHAR(15),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);


CREATE TABLE vehicles (
    id SERIAL PRIMARY KEY,
    customer_id INT NOT NULL,
    brand VARCHAR(50),
    type VARCHAR(50),
    plate_number VARCHAR(20),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_customer
        FOREIGN KEY(customer_id)
        REFERENCES customers(id)
        ON DELETE CASCADE
);

CREATE INDEX idx_customer_id ON vehicles(customer_id);


CREATE TABLE services (
    id SERIAL PRIMARY KEY,
    vehicle_id INT NOT NULL,
    service_date DATE,
    description TEXT,
    cost DECIMAL(10,2),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_vehicle
        FOREIGN KEY(vehicle_id)
        REFERENCES vehicles(id)
        ON DELETE CASCADE
);

CREATE INDEX idx_vehicle_id ON services(vehicle_id);



INSERT INTO customers (name, phone) VALUES
('Budi', '0811111111'),
('Siti', '0822222222'),
('Andi', '0833333333'),
('Rina', '0844444444'),
('Dewi', '0855555555');

INSERT INTO vehicles (customer_id, brand, type, plate_number) VALUES
(1, 'Honda', 'Beat', 'P1234AA'),
(2, 'Yamaha', 'NMAX', 'P2345BB'),
(3, 'Toyota', 'Avanza', 'P3456CC'),
(4, 'Suzuki', 'Ertiga', 'P4567DD'),
(5, 'Honda', 'Vario', 'P5678EE');

INSERT INTO services (vehicle_id, service_date, description, cost) VALUES
(1, '2026-04-01', 'Ganti oli', 50000),
(2, '2026-04-02', 'Servis rutin', 150000),
(3, '2026-04-03', 'Ganti ban', 300000),
(4, '2026-04-04', 'Tune up', 200000),
(5, '2026-04-05', 'Ganti aki', 250000);