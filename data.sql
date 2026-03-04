SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
SET time_zone = "+00:00";

START TRANSACTION;

--
-- Base de données: consommation
--
DROP DATABASE IF EXISTS consommation;
CREATE DATABASE consommation DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE consommation;
-- --------------------------------------------------------

--
-- Utilisateur:  u_conso
-- Mot de passe: mZTCucb92GrfbURt
--
DROP USER IF EXISTS 'u_conso'@'localhost';
CREATE USER 'u_conso'@'localhost' IDENTIFIED WITH caching_sha2_password BY 'mZTCucb92GrfbURt';
GRANT USAGE ON *.* TO 'u_conso'@'localhost';
ALTER USER 'u_conso'@'localhost' REQUIRE NONE WITH MAX_QUERIES_PER_HOUR 0 MAX_CONNECTIONS_PER_HOUR 0 MAX_UPDATES_PER_HOUR 0 MAX_USER_CONNECTIONS 0;
GRANT SELECT, INSERT, UPDATE, DELETE, EXECUTE ON consommation.* TO 'u_conso'@'localhost';
ALTER USER 'u_conso'@'localhost';
-- --------------------------------------------------------

CREATE TABLE appareil
(
  id int NOT NULL,
  denomination varchar(80) COLLATE utf8mb4_unicode_ci NOT NULL,
  ref_type int NOT NULL,
  ref_zone int NOT NULL,
  quantite smallint NOT NULL,
  puissance decimal(10,3) NULL,
  consommation decimal(10,6) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE type_appareil
(
  id int NOT NULL,
  nom varchar(80) COLLATE utf8mb4_unicode_ci NOT NULL,
  commentaire text COLLATE utf8mb4_unicode_ci NOT NULL,
  facteur_de_marche double NOT NULL,
  puissance decimal(10,3) DEFAULT NULL,
  consommation decimal(10,6) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE utilisation
(
  id int NOT NULL,
  ref_appareil int NOT NULL,
  quantite smallint NOT NULL,
  pourcentage double NOT NULL,
  debut_periode datetime NOT NULL,
  fin_periode datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `zone`
(
  id int NOT NULL,
  nom varchar(40) COLLATE utf8mb4_unicode_ci NOT NULL,
  commentaire text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;


ALTER TABLE appareil
  ADD PRIMARY KEY (id),
  ADD KEY ref_type (ref_type),
  ADD KEY ref_zone (ref_zone);

ALTER TABLE type_appareil
  ADD PRIMARY KEY (id),
  ADD UNIQUE KEY nom (nom);

ALTER TABLE utilisation
  ADD PRIMARY KEY (id),
  ADD KEY ref_appareil (ref_appareil);

ALTER TABLE zone
  ADD PRIMARY KEY (id),
  ADD UNIQUE KEY nom (nom);


ALTER TABLE appareil
  MODIFY id int NOT NULL AUTO_INCREMENT;

ALTER TABLE type_appareil
  MODIFY id int NOT NULL AUTO_INCREMENT;

ALTER TABLE utilisation
  MODIFY id int NOT NULL AUTO_INCREMENT;

ALTER TABLE zone
  MODIFY id int NOT NULL AUTO_INCREMENT;


ALTER TABLE appareil
  ADD CONSTRAINT appareil_ibfk_1 FOREIGN KEY (ref_type) REFERENCES type_appareil (id) ON DELETE RESTRICT ON UPDATE RESTRICT,
  ADD CONSTRAINT appareil_ibfk_2 FOREIGN KEY (ref_zone) REFERENCES `zone` (id) ON DELETE RESTRICT ON UPDATE RESTRICT;

ALTER TABLE utilisation
  ADD CONSTRAINT utilisation_ibfk_1 FOREIGN KEY (ref_appareil) REFERENCES appareil (id) ON DELETE RESTRICT ON UPDATE RESTRICT;

COMMIT;
