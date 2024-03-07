##### Table Users : hachage de mot de passe 

DELIMITER //

CREATE FUNCTION bcrypt_hash(password VARCHAR(255))
RETURNS VARCHAR(255)
DETERMINISTIC
BEGIN
    DECLARE hashed_password VARCHAR(255);

    SET hashed_password = CONCAT('$2a$', LPAD(FLOOR(RAND() * 99999999), 8, '0'), '$');

    RETURN hashed_password;
END//

DELIMITER ;

    ## utilisation:

INSERT INTO Users (login, password, email, date_nais) VALUES ('test', bcrypt_hash('password1@'), 'test@example.com', '2020-01-01');

