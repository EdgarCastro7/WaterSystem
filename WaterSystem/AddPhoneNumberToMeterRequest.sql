BEGIN TRANSACTION;
GO

ALTER TABLE [MeterRequests] ADD [PhoneNumber] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261129041855_AddPhoneNumberToMeterRequest', N'8.0.31');
GO

COMMIT;
GO

