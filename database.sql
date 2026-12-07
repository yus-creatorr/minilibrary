-- Создание таблиц в PostgreSQL (база данных: Practice)

CREATE TABLE IF NOT EXISTS authors (
    id SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    country VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS books (
    id SERIAL PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    published_year INT NOT NULL,
    author_id INT NOT NULL REFERENCES authors(id) ON DELETE CASCADE
);

-- Тестовые данные
INSERT INTO authors (name, country) VALUES
    ('Фёдор Достоевский', 'Россия'),
    ('Джордж Оруэлл', 'Великобритания'),
    ('Харуки Мураками', 'Япония');

INSERT INTO books (title, published_year, author_id) VALUES
    ('Преступление и наказание', 1866, 1),
    ('Идиот', 1869, 1),
    ('1984', 1949, 2),
    ('Норвежский лес', 1987, 3);
