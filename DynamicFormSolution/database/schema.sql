-- Dynamic Form Configuration Database Schema
-- SQL Server — supports versioned form definitions and extensible field types

CREATE TABLE FormDefinitions (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Name          NVARCHAR(100) NOT NULL,
    DisplayTitle  NVARCHAR(200) NOT NULL,
    Version       INT NOT NULL DEFAULT 1,
    IsActive      BIT NOT NULL DEFAULT 1,
    CreatedAt     DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt     DATETIME2 NULL,
    CONSTRAINT UQ_FormDefinitions_Name_Version UNIQUE (Name, Version)
);

CREATE INDEX IX_FormDefinitions_Name_Active ON FormDefinitions (Name, IsActive);

CREATE TABLE FormFields (
    Id                   INT IDENTITY(1,1) PRIMARY KEY,
    FormDefinitionId     INT NOT NULL,
    FieldKey             NVARCHAR(100) NOT NULL,
    Label                NVARCHAR(200) NOT NULL,
    InputType            INT NOT NULL,  -- 0=Text, 1=TextArea, 2=Dropdown, 3=Checkbox, 4=Number, etc.
    IsRequired           BIT NOT NULL DEFAULT 0,
    DefaultValue         NVARCHAR(500) NULL,
    DisplayOrder         INT NOT NULL,
    ColumnSpan           INT NOT NULL DEFAULT 1,
    SectionTitle         NVARCHAR(200) NULL,
    Placeholder          NVARCHAR(300) NULL,
    ValidationRulesJson  NVARCHAR(MAX) NULL,
    CONSTRAINT FK_FormFields_FormDefinitions FOREIGN KEY (FormDefinitionId)
        REFERENCES FormDefinitions(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_FormFields_Definition_Key UNIQUE (FormDefinitionId, FieldKey)
);

CREATE INDEX IX_FormFields_FormDefinitionId ON FormFields (FormDefinitionId);

CREATE TABLE FieldOptions (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    FormFieldId  INT NOT NULL,
    Value        NVARCHAR(200) NOT NULL,
    Label        NVARCHAR(200) NOT NULL,
    DisplayOrder INT NOT NULL,
    CONSTRAINT FK_FieldOptions_FormFields FOREIGN KEY (FormFieldId)
        REFERENCES FormFields(Id) ON DELETE CASCADE
);

CREATE TABLE FormSubmissions (
    Id                 INT IDENTITY(1,1) PRIMARY KEY,
    FormDefinitionId   INT NOT NULL,
    SubmittedDataJson  NVARCHAR(MAX) NOT NULL,
    SubmittedBy        NVARCHAR(100) NULL,
    SubmittedAt        DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsValid            BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_FormSubmissions_FormDefinitions FOREIGN KEY (FormDefinitionId)
        REFERENCES FormDefinitions(Id)
);

CREATE INDEX IX_FormSubmissions_FormDefinitionId ON FormSubmissions (FormDefinitionId);

CREATE TABLE Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    Email        NVARCHAR(256) NULL,
    Role         NVARCHAR(50) NOT NULL DEFAULT 'User',
    CONSTRAINT UQ_Users_Username UNIQUE (Username)
);
