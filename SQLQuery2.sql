CREATE TRIGGER updatevigilantes
ON supervisores
AFTER  INSERT
NOT FOR REPLICATION
AS
BEGIN
set NOCOUNT ON;
DECLARE @ZonaId int
DECLARE @supervisorId int

select @ZonaId = inserted.ZonaId,@supervisorId = inserted.Id
FROM inserted

update Vigilantes
set SupervisorId = @supervisorId 
where ZonaId = @ZonaId
END;



CREATE TRIGGER updateSupervisores
on Vigilantes 
after update 
NOT FOR REPLICATION
AS
BEGIN 
SET NOCOUNT ON;
