select * from LocationDb;
INSERT INTO Countries (Name) VALUES ('India'),('USA');
INSERT INTO States(Name,CountryId)
VALUES ('Delhi',1),('California',2);
INSERT INTO Districts(Name,StateId)
VALUES ('New Delhi',1);

SELECT * FROM Countries;
