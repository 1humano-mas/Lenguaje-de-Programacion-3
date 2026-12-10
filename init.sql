CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

CREATE TABLE personas (
    uuid UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    nombre VARCHAR(120) NOT NULL,
    correo VARCHAR(150) NOT NULL UNIQUE,
    activo BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE tareas (
    uuid UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    titulo VARCHAR(150) NOT NULL,
    descripcion TEXT NOT NULL,
    estado VARCHAR(40) NOT NULL DEFAULT 'Pendiente',
    persona_uuid UUID NULL,
    CONSTRAINT fk_tareas_personas
        FOREIGN KEY (persona_uuid)
        REFERENCES personas (uuid)
        ON DELETE SET NULL
);

CREATE INDEX idx_tareas_persona_uuid ON tareas (persona_uuid);