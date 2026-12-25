IF DB_ID(N'evently_db') IS NOT NULL
BEGIN
    ALTER DATABASE evently_db SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE evently_db;
END;
GO

CREATE DATABASE evently_db;
GO

USE evently_db;
GO

CREATE TABLE customers (
    customer_id INT IDENTITY(1,1) PRIMARY KEY,
    full_name NVARCHAR(100) NOT NULL,
    email NVARCHAR(150) NOT NULL UNIQUE
);
GO

CREATE TABLE events (
    event_id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(150) NOT NULL,
    category NVARCHAR(50) NOT NULL,
    event_date DATETIME2 NOT NULL,
    venue NVARCHAR(100) NOT NULL,
    hall NVARCHAR(100) NOT NULL,
    base_price DECIMAL(10,2) NOT NULL,
    stage_position NVARCHAR(10) NOT NULL,
    map_width INT NOT NULL,
    map_height INT NOT NULL,
    CONSTRAINT chk_events_stage_position CHECK (stage_position IN ('Top', 'Bottom')),
    CONSTRAINT chk_events_base_price CHECK (base_price > 0),
    CONSTRAINT chk_events_map_width CHECK (map_width > 0),
    CONSTRAINT chk_events_map_height CHECK (map_height > 0)
);
GO

CREATE TABLE seats (
    seat_id INT IDENTITY(1,1) PRIMARY KEY,
    event_id INT NOT NULL,
    seat_number NVARCHAR(10) NOT NULL,
    block_name NVARCHAR(10) NOT NULL,
    row_number INT NOT NULL,
    ticket_type NVARCHAR(10) NOT NULL,
    position_x INT NOT NULL,
    position_y INT NOT NULL,
    rotation_angle REAL NOT NULL DEFAULT 0,
    CONSTRAINT uq_seats_event_seat UNIQUE (event_id, seat_number),
    CONSTRAINT fk_seats_event FOREIGN KEY (event_id) REFERENCES events(event_id) ON DELETE CASCADE,
    CONSTRAINT chk_seats_ticket_type CHECK (ticket_type IN ('Normal', 'VIP')),
    CONSTRAINT chk_seats_row_number CHECK (row_number > 0),
    CONSTRAINT chk_seats_pos_x CHECK (position_x >= 0),
    CONSTRAINT chk_seats_pos_y CHECK (position_y >= 0)
);
GO

CREATE TABLE tickets (
    ticket_id INT IDENTITY(1,1) PRIMARY KEY,
    customer_id INT NOT NULL,
    seat_id INT NOT NULL UNIQUE,
    final_price DECIMAL(10,2) NOT NULL,
    purchase_date DATETIME2 NOT NULL,
    CONSTRAINT fk_tickets_customer FOREIGN KEY (customer_id) REFERENCES customers(customer_id),
    CONSTRAINT fk_tickets_seat FOREIGN KEY (seat_id) REFERENCES seats(seat_id),
    CONSTRAINT chk_tickets_final_price CHECK (final_price > 0)
);
GO
