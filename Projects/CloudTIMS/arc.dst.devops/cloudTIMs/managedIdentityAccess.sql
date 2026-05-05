CREATE USER [uai-cloudTIMs] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [uai-cloudTIMs];
ALTER ROLE db_datawriter ADD MEMBER [uai-cloudTIMs];