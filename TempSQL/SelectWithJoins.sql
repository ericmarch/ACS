SELECT t1.ID_Person, t1.FK_ID_PersonType, t2.PersonTypeDesc, t1.LastName, t1.PreferredName, t1.FirstName, t1.Mobile, t1.Email, t1.Flat_Floor, t1.NumberOnStreet, t1.FK_ID_Street, t1.Gender, t1.DOB_YYYYMMDD, t1.Created_YYYYMMDD, t1.Inactived_YYYYMMDD 
FROM Person AS t1
LEFT JOIN PersonType as t2 ON t1.FK_ID_PersonType = t2.ID_PersonType 
WHERE ID_Person = 3