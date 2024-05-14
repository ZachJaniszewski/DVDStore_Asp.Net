BEGIN
    INSERT INTO tblMovie (ID, Title, Description, FormatId, DirectorId, RatingId, Cost, InStkQty, ImagePath)
    VALUES
        (1, 'The Dark Knight', 'Batman battles the Joker', 1, 1, 4, 9.99, 80, 'darkknight.jpg'),
        (2, 'Happy Gilmore', 'A hockey player becomes an unlikely golf star', 2, 2, 3, 19.99, 50, 'happygilmore.jpg'),
        (3, 'Forrest Gump', 'The history of the U.S. is told through the eyes of an Alabama man', 3, 3, 3, 15.99, 60, 'forrestgump.jpg');
END