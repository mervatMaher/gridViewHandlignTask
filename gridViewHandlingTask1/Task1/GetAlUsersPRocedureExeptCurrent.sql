Create Procedure GetAllUsersExeptCurrent(
@CurrentUserId As VarChar(100)
)
As
Begin 
Select 
c.Id,
c.ClientName,
c.ClientUserName,
c.DateOfBirth,
c.GenderId,
g.GenderDescription,
c.UserTypeId,
ut.UserTypeDescription,
c.LanguageId,
l.LanguageDescription

From Client c

Inner Join dbo.Gender g
On c.GenderId  = g.Id

Inner Join dbo.UserType ut
On c.UserTypeId = ut.Id

Inner Join dbo.Language l
On c.LanguageId = l.Id

Where c.Id <> @CurrentUserId

End;