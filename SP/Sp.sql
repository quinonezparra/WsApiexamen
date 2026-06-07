/*

/*Base de datos*/
create database BdiExamen;

/*Tabla*/
CREATE TABLE tblExamen (
    idExamen INT NOT NULL PRIMARY KEY,
    Nombre VARCHAR(255) NULL,
    Descripcion VARCHAR(255) NULL
);;

/*SP: Agregar*/

CREATE PROCEDURE spAgregar
(
    @Id INT,
    @Nombre VARCHAR(255),
    @Descripcion VARCHAR(255)
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;
            INSERT INTO tblExamen
            (idExamen, Nombre, Descripcion)
            VALUES(@Id, @Nombre, @Descripcion);

            COMMIT TRANSACTION;
            SELECT 0 AS CodigoRetorno, 
                'Registro insertado satisfactoriamente' AS DescripcionRetorno;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END
        SELECT 
            ERROR_NUMBER() AS CodigoRetorno, 
            ERROR_MESSAGE() AS DescripcionRetorno;
    END CATCH
END;
GO

/*SP Actualizar*/
CREATE PROCEDURE spActualizar
(
    @Id INT,
    @Nombre VARCHAR(255),
    @Descripcion VARCHAR(255)
)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @FilasActualizadas INT;

    BEGIN TRY
        BEGIN TRANSACTION;
            UPDATE tblExamen
            SET 
                Nombre = @Nombre,
                Descripcion = @Descripcion
            WHERE idExamen = @Id;

            SET @FilasActualizadas = @@ROWCOUNT;

            IF @FilasActualizadas = 0
            BEGIN
                IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                SELECT 
                    1 AS CodigoRetorno,
                    'No se encontró el registro a actualizar' AS DescripcionRetorno;
            END
            ELSE
            BEGIN
                COMMIT TRANSACTION;
                SELECT 
                    0 AS CodigoRetorno,
                    'Registro actualizado satisfactoriamente' AS DescripcionRetorno; -- <-- Mensaje corregido
            END
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0
            BEGIN
                ROLLBACK TRANSACTION;
            END
            SELECT 
                ERROR_NUMBER() AS CodigoRetorno,
                ERROR_MESSAGE() AS DescripcionRetorno;
        END CATCH
END;
GO


/*SP Eliminar*/
CREATE PROCEDURE spEliminar
(@Id INT)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FilasEliminadas INT;

    BEGIN TRY
        BEGIN TRANSACTION;
        DELETE FROM tblExamen
        WHERE idExamen = @Id;

        SET @FilasEliminadas = @@ROWCOUNT;

        IF @FilasEliminadas = 0
        BEGIN
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

            SELECT 
                1 AS CodigoRetorno,
                'No se encontró el registro a eliminar' AS DescripcionRetorno;
        END
        ELSE
        BEGIN
            COMMIT TRANSACTION;
            SELECT 
                0 AS CodigoRetorno,
                'Registro eliminado satisfactoriamente' AS DescripcionRetorno;
        END
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END
        SELECT 
            ERROR_NUMBER() AS CodigoRetorno,
            ERROR_MESSAGE() AS DescripcionRetorno;
    END CATCH
END;
GO

/*SP Consultar*/

CREATE PROCEDURE dbo.spConsultar
(
    @Id INT = NULL,
    @Nombre VARCHAR(255) = NULL,
    @Descripcion VARCHAR(255) = NULL
)
AS
BEGIN

    SET NOCOUNT ON;

    SELECT
        idExamen AS Id,
        Nombre,
        Descripcion
    FROM tblExamen
    WHERE
        (@Id IS NULL OR idExamen = @Id)
        AND
        (@Nombre IS NULL OR Nombre LIKE '%' + @Nombre + '%')
        AND
        (@Descripcion IS NULL OR Descripcion LIKE '%' + @Descripcion + '%');

END;
GO
*/