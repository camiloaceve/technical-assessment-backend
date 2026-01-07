-- Insertar datos de prueba para países
INSERT INTO countries (code, name) VALUES
('CO', 'Colombia'),
('US', 'Estados Unidos'),
('MX', 'México'),
('AR', 'Argentina'),
('BR', 'Brasil')
ON CONFLICT (code) DO NOTHING;

-- Insertar departamentos/estados para Colombia
INSERT INTO departments (country_id, code, name) VALUES
((SELECT id FROM countries WHERE code = 'CO'), 'ANT', 'Antioquia'),
((SELECT id FROM countries WHERE code = 'CO'), 'CUN', 'Cundinamarca'),
((SELECT id FROM countries WHERE code = 'CO'), 'VAL', 'Valle del Cauca')
ON CONFLICT (country_id, code) DO NOTHING;

-- Insertar departamentos/estados para Estados Unidos
INSERT INTO departments (country_id, code, name) VALUES
((SELECT id FROM countries WHERE code = 'US'), 'CA', 'California'),
((SELECT id FROM countries WHERE code = 'US'), 'NY', 'New York'),
((SELECT id FROM countries WHERE code = 'US'), 'TX', 'Texas')
ON CONFLICT (country_id, code) DO NOTHING;

-- Insertar municipios/ciudades para Antioquia
INSERT INTO municipalities (department_id, code, name) VALUES
((SELECT id FROM departments WHERE code = 'ANT' AND country_id = (SELECT id FROM countries WHERE code = 'CO')), 'MED', 'Medellín'),
((SELECT id FROM departments WHERE code = 'ANT' AND country_id = (SELECT id FROM countries WHERE code = 'CO')), 'BGT', 'Bello'),
((SELECT id FROM departments WHERE code = 'ANT' AND country_id = (SELECT id FROM countries WHERE code = 'CO')), 'ITG', 'Itagüí')
ON CONFLICT (department_id, code) DO NOTHING;

-- Insertar municipios/ciudades para California
INSERT INTO municipalities (department_id, code, name) VALUES
((SELECT id FROM departments WHERE code = 'CA' AND country_id = (SELECT id FROM countries WHERE code = 'US')), 'LA', 'Los Angeles'),
((SELECT id FROM departments WHERE code = 'CA' AND country_id = (SELECT id FROM countries WHERE code = 'US')), 'SF', 'San Francisco'),
((SELECT id FROM departments WHERE code = 'CA' AND country_id = (SELECT id FROM countries WHERE code = 'US')), 'SD', 'San Diego')
ON CONFLICT (department_id, code) DO NOTHING;