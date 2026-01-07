-- Tabla paramétrica: País
CREATE TABLE IF NOT EXISTS countries (
    id SERIAL PRIMARY KEY,
    code VARCHAR(10) NOT NULL UNIQUE,
    name VARCHAR(100) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabla paramétrica: Departamento/Estado
CREATE TABLE IF NOT EXISTS departments (
    id SERIAL PRIMARY KEY,
    country_id INT NOT NULL,
    code VARCHAR(10) NOT NULL,
    name VARCHAR(100) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (country_id) REFERENCES countries(id) ON DELETE CASCADE,
    UNIQUE(country_id, code)
);

-- Tabla paramétrica: Municipio/Ciudad
CREATE TABLE IF NOT EXISTS municipalities (
    id SERIAL PRIMARY KEY,
    department_id INT NOT NULL,
    code VARCHAR(10) NOT NULL,
    name VARCHAR(100) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (department_id) REFERENCES departments(id) ON DELETE CASCADE,
    UNIQUE(department_id, code)
);

-- Tabla principal: Usuario
CREATE TABLE IF NOT EXISTS users (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name VARCHAR(200) NOT NULL,
    phone VARCHAR(20) NOT NULL,
    address VARCHAR(500) NOT NULL,
    country_id INT NOT NULL,
    department_id INT NOT NULL,
    municipality_id INT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (country_id) REFERENCES countries(id),
    FOREIGN KEY (department_id) REFERENCES departments(id),
    FOREIGN KEY (municipality_id) REFERENCES municipalities(id)
);

-- Índices para mejorar performance
CREATE INDEX idx_users_phone ON users(phone);
CREATE INDEX idx_users_country ON users(country_id);
CREATE INDEX idx_users_department ON users(department_id);
CREATE INDEX idx_users_municipality ON users(municipality_id);