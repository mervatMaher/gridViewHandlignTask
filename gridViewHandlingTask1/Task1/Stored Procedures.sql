Create PROCEDURE userLogIn (
 @UserName VARCHAR(100),
 @Password VARCHAR(100)
)
As 
Begin
Select 
ClientName,
ClientUserName,
DateOfBirth,
GenderDescription,
UserTypeDescription,
LanguageDescription

From Client c

Inner Join dbo.Gender g
On c.GenderId  = g.Id

Inner Join dbo.UserType ut
On c.UserTypeId = ut.Id

Inner Join dbo.Language l
On c.LanguageId = l.Id

Where c.ClientUserName = @UserName And
c.UserPassword = @Password ;
END;


