CREATE DATABASE IF NOT EXISTS `custo_por_dia`
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE `custo_por_dia`;

CREATE TABLE IF NOT EXISTS `users` (
    `id` CHAR(36) NOT NULL,
    `name` VARCHAR(120) NOT NULL,
    `email` VARCHAR(255) NOT NULL,
    `password_hash` VARCHAR(255) NOT NULL,
    `created_at_utc` DATETIME(6) NOT NULL,
    PRIMARY KEY (`id`),
    UNIQUE KEY `ux_users_email` (`email`)
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `simulations` (
    `id` CHAR(36) NOT NULL,
    `user_id` CHAR(36) NOT NULL,
    `label` VARCHAR(120) NOT NULL,
    `gross_monthly_salary` DECIMAL(18,2) NOT NULL,
    `working_days_per_month` INT NOT NULL,
    `hours_per_day` DECIMAL(4,2) NOT NULL,
    `discount_percent` DECIMAL(5,2) NOT NULL,
    `employer_charges_percent` DECIMAL(5,2) NOT NULL,
    `item_price` DECIMAL(18,2) NULL,
    `created_at_utc` DATETIME(6) NOT NULL,
    PRIMARY KEY (`id`),
    KEY `ix_simulations_user_created` (`user_id`, `created_at_utc`),
    CONSTRAINT `fk_simulations_users`
        FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;

CREATE USER IF NOT EXISTS 'custo_app'@'localhost' IDENTIFIED BY 'custo_app';
GRANT SELECT, INSERT, UPDATE, DELETE ON `custo_por_dia`.* TO 'custo_app'@'localhost';

CREATE USER IF NOT EXISTS 'custo_app'@'%' IDENTIFIED BY 'custo_app';
GRANT SELECT, INSERT, UPDATE, DELETE ON `custo_por_dia`.* TO 'custo_app'@'%';

FLUSH PRIVILEGES;
