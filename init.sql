CREATE TABLE IF NOT EXISTS Discounts (
    id SERIAL PRIMARY KEY,
    catalog_id INT NOT NULL,
    amount DOUBLE PRECISION NOT NULL
);

INSERT INTO Discounts (catalog_id, amount) VALUES (1, 15);