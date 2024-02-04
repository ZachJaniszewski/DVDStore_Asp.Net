BEGIN
	INSERT INTO tblMovie (ID, Title, Description, FormatId, DirectorId, RatingId, Cost, InStkQty, ImagePath)
	VALUES
	(1, 'The DarkKnight', 'Batman battles the Joker', 1, 1, 4, 9.99, 2, 'Insert image'),
	(2, 'Happy Gilmore', 'A hockey player becomes an unlikely golf star', 2, 2, 3, 19.99, 2, 'Insert image'),
	(3, 'Forest Gump', 'The history of the U.S. is told through the eyes of an Alabama man', 3, 3, 3, 15.99, 2, 'Insert image')
END