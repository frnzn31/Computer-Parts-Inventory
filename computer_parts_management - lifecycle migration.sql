-- Lifecycle fields migration for the existing computer_parts_management database.
-- Target: MariaDB 10.4.32 (the version noted in the current project schema).
--
-- Before running:
--   1. Export/backup the database.
--   2. Ensure the existing inventory_tbl does not already have these columns.
-- Run this migration once against the existing database. MariaDB DDL statements
-- commit implicitly, so the whole migration cannot be rolled back as one transaction.

USE `computer_parts_management`;

-- Initially allow NULL asset tags so existing inventory rows can be backfilled.
ALTER TABLE `inventory_tbl`
  ADD COLUMN `asset_tag` varchar(50) DEFAULT NULL AFTER `inventory_id`,
  ADD COLUMN `status` enum('In Use','Spare','Under Repair','Retired') NOT NULL DEFAULT 'In Use' AFTER `asset_tag`,
  ADD COLUMN `purchase_date` date DEFAULT NULL AFTER `status`,
  ADD COLUMN `warranty_end_date` date DEFAULT NULL AFTER `purchase_date`,
  ADD COLUMN `last_maintenance_date` date DEFAULT NULL AFTER `warranty_end_date`;

-- Give existing computers stable unique tags based on their immutable database IDs.
-- Example: inventory_id 17 becomes INV-PC-000017.
UPDATE `inventory_tbl`
SET `asset_tag` = CONCAT('INV-PC-', LPAD(`inventory_id`, 6, '0'))
WHERE `asset_tag` IS NULL OR TRIM(`asset_tag`) = '';

-- Require unique, non-empty asset tags after existing rows have been backfilled.
ALTER TABLE `inventory_tbl`
  MODIFY COLUMN `asset_tag` varchar(50) NOT NULL,
  ADD UNIQUE KEY `uq_inventory_asset_tag` (`asset_tag`),
  ADD CONSTRAINT `chk_inventory_warranty_after_purchase`
    CHECK (`purchase_date` IS NULL OR `warranty_end_date` IS NULL OR `warranty_end_date` >= `purchase_date`);

-- Date fields intentionally remain nullable for unknown or unrecorded dates.
-- Newly added computers default to the 'In Use' status.
