-- Stored Procedure: Crear usuario
CREATE OR REPLACE PROCEDURE sp_create_user(
    p_name VARCHAR(200),
    p_phone VARCHAR(20),
    p_address VARCHAR(500),
    p_country_id INT,
    p_department_id INT,
    p_municipality_id INT,
    INOUT p_user_id UUID DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO users (name, phone, address, country_id, department_id, municipality_id)
    VALUES (p_name, p_phone, p_address, p_country_id, p_department_id, p_municipality_id)
    RETURNING id INTO p_user_id;
END;
$$;

-- Stored Procedure: Obtener usuario por ID
CREATE OR REPLACE FUNCTION sp_get_user_by_id(p_id UUID)
RETURNS TABLE (
    Id UUID,
    Name VARCHAR(200),
    Phone VARCHAR(20),
    Address VARCHAR(500),
    CountryId INT,
    CountryName VARCHAR(100),
    DepartmentId INT,
    DepartmentName VARCHAR(100),
    MunicipalityId INT,
    MunicipalityName VARCHAR(100),
    CreatedAt TIMESTAMP,
    UpdatedAt TIMESTAMP
)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT 
        u.id as Id,
        u.name as Name,
        u.phone as Phone,
        u.address as Address,
        c.id as CountryId,
        c.name as CountryName,
        d.id as DepartmentId,
        d.name as DepartmentName,
        m.id as MunicipalityId,
        m.name as MunicipalityName,
        u.created_at as CreatedAt,
        u.updated_at as UpdatedAt
    FROM users u
    JOIN countries c ON u.country_id = c.id
    JOIN departments d ON u.department_id = d.id
    JOIN municipalities m ON u.municipality_id = m.id
    WHERE u.id = p_id;
END;
$$;

-- Stored Procedure: Obtener todos los usuarios
DROP FUNCTION IF EXISTS sp_get_all_users();
CREATE OR REPLACE FUNCTION sp_get_all_users()
RETURNS TABLE (
    Id UUID,
    Name VARCHAR(200),
    Phone VARCHAR(20),
    Address VARCHAR(500),
    CountryId INT,
    CountryName VARCHAR(100),
    DepartmentId INT,
    DepartmentName VARCHAR(100),
    MunicipalityId INT,
    MunicipalityName VARCHAR(100),
    CreatedAt TIMESTAMP
)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT 
        u.id as Id,
        u.name as Name,
        u.phone as Phone,
        u.address as Address,
        c.id as CountryId,
        c.name as CountryName,
        d.id as DepartmentId,
        d.name as DepartmentName,
        m.id as MunicipalityId,
        m.name as MunicipalityName,
        u.created_at as CreatedAt
    FROM users u
    JOIN countries c ON u.country_id = c.id
    JOIN departments d ON u.department_id = d.id
    JOIN municipalities m ON u.municipality_id = m.id
    ORDER BY u.created_at DESC;
END;
$$;

-- Stored Procedure: Actualizar usuario
CREATE OR REPLACE PROCEDURE sp_update_user(
    p_id UUID,
    p_name VARCHAR(200),
    p_phone VARCHAR(20),
    p_address VARCHAR(500),
    p_country_id INT,
    p_department_id INT,
    p_municipality_id INT
)
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE users 
    SET 
        name = p_name,
        phone = p_phone,
        address = p_address,
        country_id = p_country_id,
        department_id = p_department_id,
        municipality_id = p_municipality_id,
        updated_at = CURRENT_TIMESTAMP
    WHERE id = p_id;
END;
$$;

-- Stored Procedure: Eliminar usuario
CREATE OR REPLACE PROCEDURE sp_delete_user(p_id UUID)
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM users WHERE id = p_id;
END;
$$;