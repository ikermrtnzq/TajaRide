-- ============================================================
-- TajaRide - Script de migración
-- Añade la columna 'estado' a MIEMBROSGRUPO para gestionar
-- el flujo de solicitudes de unión (PENDIENTE / ACEPTADO).
--
-- Ejecutar en la base de datos: TajaRide
-- ============================================================

ALTER TABLE MIEMBROSGRUPO
ADD estado VARCHAR(20) NOT NULL DEFAULT 'ACEPTADO';

-- Índice para acelerar consultas por grupo + estado
CREATE INDEX IX_MIEMBROSGRUPO_grupo_estado
    ON MIEMBROSGRUPO (idGrupo, estado);
