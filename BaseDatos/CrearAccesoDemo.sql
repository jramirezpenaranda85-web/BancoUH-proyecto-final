USE BancoUH_Final;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.AccesosSistema WHERE CorreoElectronico='admin@example.com')
BEGIN
 DECLARE @id INT; SELECT @id=ISNULL(MAX(AccesoID),0)+1 FROM dbo.AccesosSistema;
 EXEC dbo.AgregarAcceso @id, 'Administrador', 'admin@example.com', 'pbkdf2$c42Gh9ORNJ2zHmKub/9IJQ==$WBRZwfbGe4+fRDGSYgyz+ALMUSr25AOrE6RDHKA/Dt4=';
END;
GO
