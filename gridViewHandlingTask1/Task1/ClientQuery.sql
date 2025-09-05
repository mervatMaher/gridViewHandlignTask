Create Table Client (
Id Int PRIMARY KEY IDENTITY (1, 1),
ClientName VARCHAR(100),
ClientUserName VARCHAR(100),
DateOfBirth Date, 
GenderId int Not Null,
UserTypeId int Not Null,
LanguageId int Not Null,
CONSTRAINT fK_Gender FOREIGN KEY (GenderId)
REFERENCES Gender(Id), 

CONSTRAINT fK_UserType FOREIGN KEY (UserTypeId)
REFERENCES UserType(Id), 

CONSTRAINT fk_Language FOREIGN KEY (LanguageId)
REFERENCES Language(Id),
);