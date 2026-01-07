-- Crear base de datos si no existe
SELECT 'CREATE DATABASE useraddressdb'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'useraddressdb')\gexec

-- Conectar a la base de datos
\c useraddressdb;

-- Habilitar UUID
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";