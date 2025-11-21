-- ByCoders CNAB Challenge - Database Initialization Script
-- PostgreSQL Database Schema

-- Create Stores table
CREATE TABLE IF NOT EXISTS stores (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    owner VARCHAR(100) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(name, owner)
);

-- Create Transaction Types table
CREATE TABLE IF NOT EXISTS transaction_types (
    id SERIAL PRIMARY KEY,
    type_code INT NOT NULL UNIQUE,
    description VARCHAR(100) NOT NULL,
    nature VARCHAR(20) NOT NULL, -- 'Credit' or 'Debit'
    sign CHAR(1) NOT NULL -- '+' or '-'
);

-- Create Transactions table
CREATE TABLE IF NOT EXISTS transactions (
    id SERIAL PRIMARY KEY,
    type_id INT NOT NULL REFERENCES transaction_types(id),
    store_id INT NOT NULL REFERENCES stores(id),
    transaction_date DATE NOT NULL,
    transaction_time TIME NOT NULL,
    value DECIMAL(15, 2) NOT NULL,
    cpf VARCHAR(11) NOT NULL,
    card VARCHAR(12) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create indexes for better query performance
CREATE INDEX IF NOT EXISTS idx_transactions_store_id ON transactions(store_id);
CREATE INDEX IF NOT EXISTS idx_transactions_type_id ON transactions(type_id);
CREATE INDEX IF NOT EXISTS idx_transactions_date ON transactions(transaction_date);

-- Seed Transaction Types
INSERT INTO transaction_types (type_code, description, nature, sign) VALUES
    (1, 'Debit', 'Credit', '+'),
    (2, 'Bank Slip', 'Debit', '-'),
    (3, 'Financing', 'Debit', '-'),
    (4, 'Credit', 'Credit', '+'),
    (5, 'Loan Receipt', 'Credit', '+'),
    (6, 'Sales', 'Credit', '+'),
    (7, 'TED Receipt', 'Credit', '+'),
    (8, 'DOC Receipt', 'Credit', '+'),
    (9, 'Rent', 'Debit', '-')
ON CONFLICT (type_code) DO NOTHING;

-- Grant permissions (for local development)
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO bycoders;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO bycoders;

