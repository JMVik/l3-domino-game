CREATE TABLE `Reports`(
    `rep_id` INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `combinant_id` INT UNSIGNED NOT NULL,
    `offender_id` INT UNSIGNED NOT NULL,
    `date_report` TIMESTAMP NOT NULL,
    `reason` TEXT NOT NULL
);


CREATE TABLE `Chat`(
    `message_id` INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `game_id` INT UNSIGNED NOT NULL,
    `user_id` INT UNSIGNED NOT NULL,
    `message_text` TEXT NOT NULL,
    `message_time` TIMESTAMP NOT NULL,
    `message_type` VARCHAR(255) NOT NULL,
    `recipient_id` INT UNSIGNED NULL
);

CREATE TABLE `Players`(
    `game_id` INT UNSIGNED NOT NULL,
    `player_id` INT UNSIGNED NOT NULL,
    `user_id` INT UNSIGNED NOT NULL,
    `end_time` TIMESTAMP NOT NULL,
    `status` INT NOT NULL ,
    `points` INT NOT NULL,
     PRIMARY KEY(`game_id`, `user_id`),
     UNIQUE(`game_id`, `player_id`)
);

CREATE TABLE `Bans`(
    `ban_id` INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `start_banActive` DATE NULL,
    `end_banActive` DATE NULL,
    `user_id` INT UNSIGNED NOT NULL
);

CREATE TABLE `Pieces`(
    `game_id` INT UNSIGNED NOT NULL,
    `player_id` INT UNSIGNED NOT NULL,
    `piece_id` INT UNSIGNED NOT NULL,
    `dom_id` INT UNSIGNED NOT NULL
);
    
CREATE TABLE `Users`(
    `user_id` INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `login` VARCHAR(255) NOT NULL UNIQUE,
    `password` VARCHAR(255) NOT NULL,
    `email` VARCHAR(255) NOT NULL UNIQUE,
    `date_signup` TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
    `user_avatar` VARCHAR(255),
    `birthday` DATE NOT NULL,
    `date_deletion` TIMESTAMP NULL,
     CONSTRAINT Password_check CHECK (LENGTH(password) >= 8 AND
                                      password REGEXP '[A-Za-z]' AND
                                      password REGEXP '[0-9]' AND
                                      password REGEXP '[^A-Za-z0-9]'),
     CONSTRAINT Login_check CHECK (login REGEXP '^[A-Za-z]+[A-Za-z0-9]*$'),
     CONSTRAINT Email_check CHECK (email REGEXP '^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$'),
     CONSTRAINT Birthday_check CHECK (birthday <= date_inscription AND birthday >= '1940-01-01')
);

CREATE TABLE `Friendship`(
    `user_id` INT UNSIGNED NOT NULL,
    `friend_id` INT UNSIGNED NOT NULL,
    `date_start` TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
    `date_end`TIMESTAMP NULL,
    `is_active` BOOLEAN NOT NULL DEFAULT TRUE,
    UNIQUE (`user_id`, `friend_id`)
);

CREATE TABLE `Roles`(
    `role_id` INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `role_name` VARCHAR(255) NOT NULL
);


CREATE TABLE `User_role`(
    `user_id` INT UNSIGNED NOT NULL UNIQUE,
    `role_id` INT UNSIGNED NULL,
    `role_start` TIMESTAMP DEFAULT CURRENT_TIMESTAMP NOT NULL,
    `role_end` TIMESTAMP NULL,
    `role_is_active` BOOLEAN NOT NULL DEFAULT TRUE,
    UNIQUE (`user_id`, `role_id`)
);

ALTER TABLE
    `User_role` ADD CONSTRAINT `user_role_user_id_foreing` FOREIGN KEY (`user_id`) REFERENCES `Users`(`user_id`);
    
ALTER TABLE
    `User_role` ADD CONSTRAINT `user_role_role_id_foreing` FOREIGN KEY (`role_id`) REFERENCES `Roles`(`role_id`);


CREATE TABLE `Score`(
    `user_id` INT UNSIGNED NOT NULL UNIQUE,
    `points_total` INT NOT NULL,
    `rank_id` INT UNSIGNED NOT NULL
);

CREATE TABLE `Tourney_signup`(
    `tourney_id` INT UNSIGNED NOT NULL,
    `user_id` INT UNSIGNED NOT NULL
);

CREATE TABLE `Dominos`(
    `dom_id` INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `dom_type` VARCHAR(255) NOT NULL
);

CREATE TABLE `Logins`(
    `user_id` INT UNSIGNED NOT NULL,
    `date_login` TIMESTAMP NOT NULL
);

CREATE TABLE `Tourneys`(
    `tourney_id` INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `tourney_name` VARCHAR(255) NOT NULL,
    `start_date` TIMESTAMP NOT NULL,
    `end_date` TIMESTAMP NOT NULL,
    `other_details` TEXT NULL 
);

CREATE TABLE `Moves`(
    `game_id` INT UNSIGNED NOT NULL,
    `mover_id` INT NOT NULL,
    `player_id` INT NOT NULL,
    `dom_type` VARCHAR(255) NOT NULL,
    `move_time` TIMESTAMP NOT NULL,
    `move_type` VARCHAR(255)
);

CREATE TABLE `Games`(
    `game_id` INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `start_time` TIMESTAMP NOT NULL,
    `game_mode` VARCHAR(255) NOT NULL 
);

CREATE TABLE `Ranks`(
    `rank_id` INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `rank_name` VARCHAR(255) NOT NULL,
    `min_points` INT NOT NULL
);
CREATE TABLE `Spectators`(
    `game_id` INT UNSIGNED NOT NULL,
    `spect_id` INT UNSIGNED NOT NULL,
    `user_id` INT UNSIGNED NOT NULL
);
    

ALTER TABLE
    `Score` ADD CONSTRAINT `score_user_id_foreign` FOREIGN KEY(`user_id`) REFERENCES `Users`(`user_id`);
    
ALTER TABLE
    `Bans` ADD CONSTRAINT `bans_user_id_foreign` FOREIGN KEY(`user_id`) REFERENCES `Users`(`user_id`);
 
ALTER TABLE `Pieces` ADD INDEX `idx_player_id`(`player_id`); 
ALTER TABLE `Players` ADD INDEX `idx_player_id`(`player_id`);

  
ALTER TABLE
    `Players` ADD CONSTRAINT `players_game_id_foreign` FOREIGN KEY(`game_id`) REFERENCES `Pieces`(`game_id`);
    
ALTER TABLE 
    `Pieces` ADD CONSTRAINT `pieces_player_id` FOREIGN KEY (`player_id`) REFERENCES `Players`(`player_id`);

    
ALTER TABLE
    `Moves` ADD CONSTRAINT `moves_game_id_foreign` FOREIGN KEY(`game_id`) REFERENCES `Games`(`game_id`);

ALTER TABLE
    `Moves` ADD CONSTRAINT `moves_player_id_foreign` FOREIGN KEY(`player_id`) REFERENCES `Players`(`player_id`);

    
ALTER TABLE
    `Tourney_signup` ADD CONSTRAINT `tourney_signup_user_id_foreign` FOREIGN KEY(`user_id`) REFERENCES `Users`(`user_id`);
 
ALTER TABLE
    `Score` ADD CONSTRAINT `score_rank_id_foreign` FOREIGN KEY(`rank_id`) REFERENCES `Ranks`(`rank_id`);
    
    
ALTER TABLE
    `Tourney_signup` ADD CONSTRAINT `tourney_signup_tourney_id_foreign` FOREIGN KEY(`tourney_id`) REFERENCES `Tourneys`(`tourney_id`);

ALTER TABLE
    `Pieces` ADD CONSTRAINT `pieces_dom_id_foreign` FOREIGN KEY(`dom_id`) REFERENCES `Dominos`(`dom_id`);

ALTER TABLE
    `Players` ADD CONSTRAINT `players_game_id_foreign` FOREIGN KEY(`game_id`) REFERENCES `Games`(`game_id`);

ALTER TABLE
    `Players` ADD CONSTRAINT `players_user_id_foreign` FOREIGN KEY(`user_id`) REFERENCES `Users`(`user_id`);

ALTER TABLE
    `Reports` ADD CONSTRAINT `reports_offender_id_foreign` FOREIGN KEY(`offender_id`) REFERENCES `Users`(`user_id`);

ALTER TABLE
    `Spectators` ADD CONSTRAINT `spectators_game_id_foreign` FOREIGN KEY(`game_id`) REFERENCES `Games`(`game_id`);

ALTER TABLE
    `Reports` ADD CONSTRAINT `reports_combinant_id_foreign` FOREIGN KEY(`combinant_id`) REFERENCES `Users`(`user_id`);

ALTER TABLE
    `Logins` ADD CONSTRAINT `logins_user_id_foreign` FOREIGN KEY(`user_id`) REFERENCES `Users`(`user_id`);

ALTER TABLE
    `Chat` ADD CONSTRAINT `chat_recipient_id_foreign` FOREIGN KEY(`recipient_id`) REFERENCES `Users`(`user_id`);
    
ALTER TABLE
    `Chat` ADD CONSTRAINT `chat_user_id_foreign` FOREIGN KEY(`user_id`) REFERENCES `Users`(`user_id`);
    

ALTER TABLE 
    `Friendship` ADD CONSTRAINT `friendship_user_id_foreing` FOREIGN KEY (`user_id`) REFERENCES `Users`(`user_id`);

ALTER TABLE
    `Friendship` ADD CONSTRAINT `friendship_friend_id_foreing` FOREIGN KEY (`friend_id`) REFERENCES `Users`(`user_id`);

