-- Execute uma única vez em bancos criados antes da autenticação.
-- A API também tenta aplicar esta migração automaticamente na inicialização.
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

ALTER TABLE `simulations`
    ADD COLUMN `user_id` CHAR(36) NULL AFTER `id`;

ALTER TABLE `simulations`
    ADD INDEX `ix_simulations_user_created` (`user_id`, `created_at_utc`);

-- As simulações antigas ficam com user_id NULL e não aparecem para nenhum usuário.
-- Se você não precisar delas, pode removê-las manualmente após conferir.
