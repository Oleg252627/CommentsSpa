-- CommentsSpa | MySQL Workbench modeling script
-- Source: PostgreSQL 17 schema-only exports.
-- Model equivalents: UUID = CHAR(36), timestamptz = DATETIME(6),
-- bytea = LONGBLOB, text = LONGTEXT, identity = AUTO_INCREMENT.
-- comment_attachments.AttachmentId references the attachments service logically.

CREATE SCHEMA IF NOT EXISTS `comments`;
USE `comments`;

CREATE TABLE `comments`.`__EFMigrationsHistory` (
    `MigrationId` VARCHAR(150) NOT NULL,
    `ProductVersion` VARCHAR(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `comments`.`comments` (
    `Id` BIGINT NOT NULL AUTO_INCREMENT,
    `ParentId` BIGINT,
    `UserName` LONGTEXT NOT NULL,
    `Email` LONGTEXT NOT NULL,
    `HomePage` LONGTEXT,
    `Text` LONGTEXT NOT NULL,
    `CreatedAt` DATETIME(6) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_comments_comments_ParentId` FOREIGN KEY (`ParentId`) REFERENCES `comments`.`comments`(`Id`) ON DELETE RESTRICT,
    KEY `IX_comments_ParentId_CreatedAt_Id` (`ParentId`, `CreatedAt`, `Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
  COMMENT='PostgreSQL partial B-tree indexes (WHERE "ParentId" IS NULL): ix_comments_roots_email_id ("Email", "Id"); ix_comments_roots_username_id ("UserName", "Id"); ix_comments_roots_created_at_id ("CreatedAt", "Id").';

CREATE TABLE `comments`.`comment_attachments` (
    `CommentId` BIGINT NOT NULL,
    `AttachmentId` CHAR(36) NOT NULL,
    `Position` INT NOT NULL,
    PRIMARY KEY (`CommentId`, `AttachmentId`),
    CONSTRAINT `FK_comment_attachments_comments_CommentId` FOREIGN KEY (`CommentId`) REFERENCES `comments`.`comments`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `comments`.`InboxState` (
    `Id` BIGINT NOT NULL AUTO_INCREMENT,
    `MessageId` CHAR(36) NOT NULL,
    `ConsumerId` CHAR(36) NOT NULL,
    `LockId` CHAR(36) NOT NULL,
    `RowVersion` LONGBLOB,
    `Received` DATETIME(6) NOT NULL,
    `ReceiveCount` INT NOT NULL,
    `ExpirationTime` DATETIME(6),
    `Consumed` DATETIME(6),
    `Delivered` DATETIME(6),
    `LastSequenceNumber` BIGINT,
    CONSTRAINT `AK_InboxState_MessageId_ConsumerId` UNIQUE (`MessageId`, `ConsumerId`),
    PRIMARY KEY (`Id`),
    KEY `IX_InboxState_Delivered` (`Delivered`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `comments`.`OutboxState` (
    `OutboxId` CHAR(36) NOT NULL,
    `LockId` CHAR(36) NOT NULL,
    `RowVersion` LONGBLOB,
    `Created` DATETIME(6) NOT NULL,
    `Delivered` DATETIME(6),
    `LastSequenceNumber` BIGINT,
    PRIMARY KEY (`OutboxId`),
    KEY `IX_OutboxState_Created` (`Created`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `comments`.`OutboxMessage` (
    `SequenceNumber` BIGINT NOT NULL AUTO_INCREMENT,
    `EnqueueTime` DATETIME(6),
    `SentTime` DATETIME(6) NOT NULL,
    `Headers` LONGTEXT,
    `Properties` LONGTEXT,
    `InboxMessageId` CHAR(36),
    `InboxConsumerId` CHAR(36),
    `OutboxId` CHAR(36),
    `MessageId` CHAR(36) NOT NULL,
    `ContentType` VARCHAR(256) NOT NULL,
    `MessageType` LONGTEXT NOT NULL,
    `Body` LONGTEXT NOT NULL,
    `ConversationId` CHAR(36),
    `CorrelationId` CHAR(36),
    `InitiatorId` CHAR(36),
    `RequestId` CHAR(36),
    `SourceAddress` VARCHAR(256),
    `DestinationAddress` VARCHAR(256),
    `ResponseAddress` VARCHAR(256),
    `FaultAddress` VARCHAR(256),
    `ExpirationTime` DATETIME(6),
    PRIMARY KEY (`SequenceNumber`),
    CONSTRAINT `FK_OutboxMessage_InboxState_InboxMessageId_InboxConsumerId` FOREIGN KEY (`InboxMessageId`, `InboxConsumerId`) REFERENCES `comments`.`InboxState`(`MessageId`, `ConsumerId`),
    CONSTRAINT `FK_OutboxMessage_OutboxState_OutboxId` FOREIGN KEY (`OutboxId`) REFERENCES `comments`.`OutboxState`(`OutboxId`),
    KEY `IX_OutboxMessage_EnqueueTime` (`EnqueueTime`),
    KEY `IX_OutboxMessage_ExpirationTime` (`ExpirationTime`),
    UNIQUE KEY `IX_OutboxMessage_InboxMessageId_InboxConsumerId_SequenceNumber` (`InboxMessageId`, `InboxConsumerId`, `SequenceNumber`),
    UNIQUE KEY `IX_OutboxMessage_OutboxId_SequenceNumber` (`OutboxId`, `SequenceNumber`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE SCHEMA IF NOT EXISTS `attachments`;
USE `attachments`;

CREATE TABLE `attachments`.`__EFMigrationsHistory` (
    `MigrationId` VARCHAR(150) NOT NULL,
    `ProductVersion` VARCHAR(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `attachments`.`attachments` (
    `Id` CHAR(36) NOT NULL,
    `FileName` LONGTEXT NOT NULL,
    `ContentType` LONGTEXT NOT NULL,
    `Content` LONGBLOB NOT NULL,
    `CreatedAt` DATETIME(6) NOT NULL,
    PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `attachments`.`attachment_drafts` (
    `AttachmentId` CHAR(36) NOT NULL,
    `TokenHash` LONGTEXT NOT NULL,
    `ReservationId` CHAR(36),
    PRIMARY KEY (`AttachmentId`),
    CONSTRAINT `FK_attachment_drafts_attachments_AttachmentId` FOREIGN KEY (`AttachmentId`) REFERENCES `attachments`.`attachments`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
