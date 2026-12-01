USE SANDBOX;

CREATE TABLE Books (
  Id INT Identity(1,1) PRIMARY KEY,
  Title Nvarchar(255) NOT NULL,
  Author Nvarchar(255) NOT NULL,
  IsRead BIT NOT NULL
  
);

INSERT INTO
	BOOKS
		(TITLE, AUTHOR, IsRead)
	VALUES
		('The Far Away Tree', 'Enid Blyton', 1);

INSERT INTO
	BOOKS
		(TITLE, AUTHOR, IsRead)
	VALUES
		('Night Of The Living Tree', 'R.L.Stine', 0);

SELECT 
	*
FROM
	Books