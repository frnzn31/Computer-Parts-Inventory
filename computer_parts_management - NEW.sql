-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 03, 2026 at 02:35 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `computer_parts_management`
--

-- --------------------------------------------------------

--
-- Table structure for table `admin_tbl`
--

CREATE TABLE `admin_tbl` (
  `admin_id` int(11) NOT NULL,
  `username` varchar(100) NOT NULL,
  `first_name` varchar(100) DEFAULT NULL,
  `middle_name` varchar(100) DEFAULT NULL,
  `last_name` varchar(100) DEFAULT NULL,
  `password` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `admin_tbl`
--

INSERT INTO `admin_tbl` (`admin_id`, `username`, `first_name`, `middle_name`, `last_name`, `password`) VALUES
(1, 'admin', NULL, NULL, NULL, 'admin_1234'),
(2, 'admin2', NULL, NULL, NULL, 'admin_12'),
(3, '1', NULL, NULL, NULL, '2');

-- --------------------------------------------------------

--
-- Table structure for table `inventory_ram`
--

CREATE TABLE `inventory_ram` (
  `ram_id` int(10) UNSIGNED NOT NULL,
  `inventory_id` int(10) UNSIGNED NOT NULL,
  `ram_type` varchar(20) DEFAULT NULL,
  `ram_row_no` tinyint(3) UNSIGNED NOT NULL CHECK (`ram_row_no` between 1 and 4),
  `description` varchar(255) DEFAULT NULL,
  `capacity_gb` int(10) UNSIGNED NOT NULL,
  `quantity` tinyint(3) UNSIGNED NOT NULL CHECK (`quantity` between 1 and 4)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `inventory_ram`
--

INSERT INTO `inventory_ram` (`ram_id`, `inventory_id`, `ram_type`, `ram_row_no`, `description`, `capacity_gb`, `quantity`) VALUES
(6, 3, NULL, 1, 'asdasdasd', 500, 2),
(9, 4, NULL, 1, 'DDR4 3200 MHz', 8, 2),
(10, 5, NULL, 1, 'DDR4 3200 MHz', 8, 2),
(11, 6, NULL, 1, 'DDR4 3200 MHz', 8, 2),
(12, 7, NULL, 1, 'DDR4 3200 MHz', 8, 2),
(13, 8, NULL, 1, 'DDR4 3200 MHz', 8, 2),
(14, 9, NULL, 1, 'DDR4 3200 MHz', 8, 2),
(15, 10, NULL, 1, 'DDR4 3200 MHz', 8, 2),
(24, 12, NULL, 1, 'DDR4 3200 MHz', 16, 2),
(25, 13, NULL, 1, 'DDR4 3200 MHz', 16, 2),
(26, 14, NULL, 1, 'DDR4 3200 MHz', 16, 2),
(27, 15, NULL, 1, 'DDR4 3200 MHz', 16, 2),
(28, 16, NULL, 1, 'DDR4 3200 MHz', 16, 2),
(29, 17, NULL, 1, 'DDR4 3200 MHz', 16, 2),
(31, 18, NULL, 1, 'DDR5 5600 MHz', 16, 2),
(32, 19, NULL, 1, 'DDR5 5600 MHz', 16, 2),
(33, 20, NULL, 1, 'DDR5 5600 MHz', 16, 2),
(34, 1, NULL, 1, 'asdasdasdad', 250, 2),
(35, 1, NULL, 2, 'asdasdasdad', 500, 1),
(36, 2, NULL, 1, 'asdasdasd', 250, 2),
(39, 21, 'DDR2', 1, 'asfasff', 500, 2),
(40, 21, 'DDR2', 2, 'asdasd', 1024, 2),
(41, 22, 'DDR3', 1, 'asd', 8, 2),
(42, 22, 'DDR3', 2, 'asd', 4, 1);

-- --------------------------------------------------------

--
-- Table structure for table `inventory_storage`
--

CREATE TABLE `inventory_storage` (
  `storage_id` int(10) UNSIGNED NOT NULL,
  `inventory_id` int(10) UNSIGNED NOT NULL,
  `storage_row_no` tinyint(3) UNSIGNED NOT NULL CHECK (`storage_row_no` between 1 and 4),
  `drive_type` enum('SSD','HDD') NOT NULL,
  `description` varchar(255) DEFAULT NULL,
  `capacity_gb` int(10) UNSIGNED NOT NULL,
  `quantity` tinyint(3) UNSIGNED NOT NULL CHECK (`quantity` between 1 and 4)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `inventory_storage`
--

INSERT INTO `inventory_storage` (`storage_id`, `inventory_id`, `storage_row_no`, `drive_type`, `description`, `capacity_gb`, `quantity`) VALUES
(6, 3, 1, 'HDD', 'asdasdad', 200, 3),
(7, 3, 2, 'SSD', 'asdasdasd', 500, 3),
(10, 4, 1, 'SSD', 'NVMe SSD', 512, 1),
(11, 5, 1, 'SSD', 'NVMe SSD', 512, 1),
(12, 6, 1, 'SSD', 'NVMe SSD', 512, 1),
(13, 7, 1, 'SSD', 'NVMe SSD', 512, 1),
(14, 8, 1, 'SSD', 'NVMe SSD', 512, 1),
(15, 9, 1, 'SSD', 'NVMe SSD', 512, 1),
(16, 10, 1, 'SSD', 'NVMe SSD', 512, 1),
(17, 12, 1, 'SSD', 'NVMe SSD', 512, 1),
(18, 13, 1, 'SSD', 'NVMe SSD', 512, 1),
(19, 14, 1, 'SSD', 'NVMe SSD', 512, 1),
(20, 15, 1, 'SSD', 'NVMe SSD', 512, 1),
(21, 16, 1, 'SSD', 'NVMe SSD', 512, 1),
(22, 17, 1, 'SSD', 'NVMe SSD', 512, 1),
(23, 18, 1, 'SSD', 'NVMe SSD', 512, 1),
(24, 19, 1, 'SSD', 'NVMe SSD', 512, 1),
(25, 20, 1, 'SSD', 'NVMe SSD', 512, 1),
(26, 1, 1, 'SSD', 'asdasdadd', 500, 2),
(27, 1, 2, 'HDD', 'asdasdadad', 500, 1),
(28, 2, 1, 'SSD', 'asasdasd', 200, 1),
(30, 21, 1, 'SSD', 'asffssafsf', 1024, 2),
(31, 22, 1, 'SSD', 'asd', 256, 1),
(32, 22, 2, 'SSD', 'dsa', 128, 2);

-- --------------------------------------------------------

--
-- Table structure for table `inventory_tbl`
--

CREATE TABLE `inventory_tbl` (
  `inventory_id` int(10) UNSIGNED NOT NULL,
  `status` enum('In Use','Spare','Under Repair','Retired') NOT NULL DEFAULT 'In Use',
  `purchase_date` date DEFAULT NULL,
  `warranty_end_date` date DEFAULT NULL,
  `last_maintenance_date` date DEFAULT NULL,
  `laboratory_id` int(10) UNSIGNED NOT NULL,
  `pc_number` tinyint(3) UNSIGNED NOT NULL,
  `motherboard` varchar(255) NOT NULL,
  `cpu` varchar(255) NOT NULL,
  `gpu` varchar(255) NOT NULL,
  `psu` varchar(255) NOT NULL,
  `chassis` varchar(255) NOT NULL,
  `monitor` varchar(255) DEFAULT NULL,
  `keyboard` varchar(255) DEFAULT NULL,
  `mouse` varchar(255) DEFAULT NULL
) ;

--
-- Dumping data for table `inventory_tbl`
--

INSERT INTO `inventory_tbl` (`inventory_id`, `status`, `purchase_date`, `warranty_end_date`, `last_maintenance_date`, `laboratory_id`, `pc_number`, `motherboard`, `cpu`, `gpu`, `psu`, `chassis`, `monitor`, `keyboard`, `mouse`) VALUES
(1, 'Spare', NULL, '2026-12-03', '2026-12-03', 1, 1, 'ASDASDASD', 'asdasdasd', 'asdasdasd', 'asdasdads', 'asasdads', 'asdasdasd', 'asdasdas', 'asdasdasd'),
(2, 'Under Repair', NULL, NULL, '2026-12-03', 1, 2, 'asdasdasd', 'asdasdasd', 'asdasdasd', 'asdasdasd', 'asdasdasd', 'asdasdasd', 'adasdsad', 'asdasdasd'),
(3, 'In Use', NULL, NULL, NULL, 2, 1, 'asdasdsad', 'asdasdasd', 'asdasdasd', 'asdasdasd', 'asdasdasd', 'asdasdad', 'asdasda', 'asasdasd'),
(4, 'In Use', NULL, NULL, NULL, 1, 4, 'ASUS TUF B660M-PLUS', 'Intel Core i5-12400F', 'NVIDIA RTX 3060', '750W 80+ Gold', 'Mid Tower', 'ASUS VA24E', 'Redragon K552', 'Logitech G102'),
(5, 'In Use', NULL, NULL, NULL, 1, 5, 'MSI MAG B760 TOMAHAWK', 'Intel Core i7-13700', 'NVIDIA RTX 4060', '750W 80+ Gold', 'Mid Tower', 'AOC 24G2', 'Logitech G213', 'Logitech G502'),
(6, 'In Use', NULL, NULL, NULL, 1, 6, 'Gigabyte B550M DS3H', 'AMD Ryzen 5 5600G', 'Radeon Vega 7', '550W 80+ Bronze', 'Micro-ATX Tower', 'Dell P2422H', 'Logitech K120', 'Logitech B100'),
(7, 'In Use', NULL, NULL, NULL, 1, 7, 'ASUS PRIME B550M-A', 'AMD Ryzen 5 5600', 'NVIDIA RTX 3060', '650W 80+ Bronze', 'Mid Tower', 'Dell P2422H', 'Logitech K120', 'Logitech B100'),
(8, 'In Use', NULL, NULL, NULL, 1, 8, 'MSI B550M PRO-VDH', 'AMD Ryzen 7 5700X', 'NVIDIA RTX 4060', '750W 80+ Gold', 'Mid Tower', 'AOC 24G2', 'Redragon K552', 'Logitech G102'),
(9, 'In Use', NULL, NULL, NULL, 1, 9, 'ASRock B660M Pro RS', 'Intel Core i5-12500', 'Intel UHD 770', '550W 80+ Bronze', 'Micro-ATX Tower', 'ASUS VA24E', 'Logitech K120', 'Logitech B100'),
(10, 'Retired', NULL, NULL, NULL, 1, 10, 'ASUS PRIME H610M-K', 'Intel Core i3-12100', 'Intel UHD 730', '500W 80+ Bronze', 'Micro-ATX Tower', 'Dell P2422H', 'Logitech K120', 'Logitech B100'),
(12, 'In Use', NULL, NULL, NULL, 2, 2, 'Gigabyte B760 DS3H', 'Intel Core i7-12700', 'NVIDIA RTX 3060 Ti', '750W 80+ Gold', 'Mid Tower', 'ASUS VA24E', 'Redragon K552', 'Logitech G102'),
(13, 'In Use', NULL, NULL, NULL, 2, 3, 'ASUS TUF B760M-PLUS', 'Intel Core i5-14400', 'NVIDIA RTX 4060', '750W 80+ Gold', 'Mid Tower', 'Dell P2422H', 'Logitech K120', 'Logitech B100'),
(14, 'In Use', NULL, NULL, NULL, 2, 4, 'MSI MAG B660M MORTAR', 'Intel Core i5-12600K', 'NVIDIA RTX 3060', '750W 80+ Gold', 'Mid Tower', 'AOC 24G2', 'Redragon K552', 'Logitech G102'),
(15, 'In Use', NULL, NULL, NULL, 2, 5, 'ASRock B550 Steel Legend', 'AMD Ryzen 5 5600X', 'AMD Radeon RX 6600', '650W 80+ Bronze', 'Mid Tower', 'AOC 24G2', 'Logitech G213', 'Logitech G502'),
(16, 'In Use', NULL, NULL, NULL, 2, 6, 'ASUS ROG STRIX B550-F', 'AMD Ryzen 7 5800X', 'NVIDIA RTX 4070', '850W 80+ Gold', 'Mid Tower', 'ASUS VA24E', 'Logitech G213', 'Logitech G502'),
(17, 'In Use', NULL, NULL, NULL, 2, 7, 'Gigabyte X570 AORUS ELITE', 'AMD Ryzen 7 5700G', 'Radeon Vega 8', '650W 80+ Bronze', 'Mid Tower', 'Dell P2422H', 'Logitech K120', 'Logitech B100'),
(18, 'In Use', NULL, NULL, NULL, 2, 8, 'MSI PRO B650M-A WIFI', 'AMD Ryzen 5 7600', 'AMD Radeon RX 7600', '750W 80+ Gold', 'Mid Tower', 'AOC 24G2', 'Redragon K552', 'Logitech G102'),
(19, 'In Use', NULL, NULL, NULL, 2, 9, 'ASUS PRIME B650-PLUS', 'AMD Ryzen 7 7700', 'NVIDIA RTX 4070', '850W 80+ Gold', 'Mid Tower', 'ASUS VA24E', 'Logitech G213', 'Logitech G502'),
(20, 'In Use', NULL, NULL, NULL, 2, 10, 'ASRock A620M-HDV/M.2', 'AMD Ryzen 5 7500F', 'NVIDIA RTX 4060', '650W 80+ Bronze', 'Micro-ATX Tower', 'Dell P2422H', 'Logitech K120', 'Logitech B100'),
(21, 'In Use', NULL, NULL, NULL, 1, 3, 'afafasf', 'safasfasf', 'dasdasd', 'asdsad', 'asdasd', 'asdasd', 'asdasdasd', 'asdasdd'),
(22, 'Spare', NULL, '2026-12-03', NULL, 1, 11, 'asdasd', 'asdasdasds', 'asdsd', 'sad', 'sda', 'as', 'das', 'das');

-- --------------------------------------------------------

--
-- Table structure for table `laboratory_tbl`
--

CREATE TABLE `laboratory_tbl` (
  `laboratory_id` int(10) UNSIGNED NOT NULL,
  `lab_number` smallint(5) UNSIGNED NOT NULL
) ;

--
-- Dumping data for table `laboratory_tbl`
--

INSERT INTO `laboratory_tbl` (`laboratory_id`, `lab_number`) VALUES
(1, 1),
(2, 2),
(3, 3),
(8, 4);

--
-- Indexes for dumped tables
--

--
-- Indexes for table `admin_tbl`
--
ALTER TABLE `admin_tbl`
  ADD PRIMARY KEY (`admin_id`);

--
-- Indexes for table `inventory_ram`
--
ALTER TABLE `inventory_ram`
  ADD PRIMARY KEY (`ram_id`),
  ADD UNIQUE KEY `uq_ram_row` (`inventory_id`,`ram_row_no`);

--
-- Indexes for table `inventory_storage`
--
ALTER TABLE `inventory_storage`
  ADD PRIMARY KEY (`storage_id`),
  ADD UNIQUE KEY `uq_storage_row` (`inventory_id`,`storage_row_no`);

--
-- Indexes for table `inventory_tbl`
--
ALTER TABLE `inventory_tbl`
  ADD PRIMARY KEY (`inventory_id`),
  ADD UNIQUE KEY `uq_lab_pc_number` (`laboratory_id`,`pc_number`);

--
-- Indexes for table `laboratory_tbl`
--
ALTER TABLE `laboratory_tbl`
  ADD PRIMARY KEY (`laboratory_id`),
  ADD UNIQUE KEY `uq_laboratory_number` (`lab_number`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `admin_tbl`
--
ALTER TABLE `admin_tbl`
  MODIFY `admin_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `inventory_ram`
--
ALTER TABLE `inventory_ram`
  MODIFY `ram_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=43;

--
-- AUTO_INCREMENT for table `inventory_storage`
--
ALTER TABLE `inventory_storage`
  MODIFY `storage_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=33;

--
-- AUTO_INCREMENT for table `inventory_tbl`
--
ALTER TABLE `inventory_tbl`
  MODIFY `inventory_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `laboratory_tbl`
--
ALTER TABLE `laboratory_tbl`
  MODIFY `laboratory_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `inventory_ram`
--
ALTER TABLE `inventory_ram`
  ADD CONSTRAINT `inventory_ram_ibfk_1` FOREIGN KEY (`inventory_id`) REFERENCES `inventory_tbl` (`inventory_id`) ON DELETE CASCADE;

--
-- Constraints for table `inventory_storage`
--
ALTER TABLE `inventory_storage`
  ADD CONSTRAINT `inventory_storage_ibfk_1` FOREIGN KEY (`inventory_id`) REFERENCES `inventory_tbl` (`inventory_id`) ON DELETE CASCADE;

--
-- Constraints for table `inventory_tbl`
--
ALTER TABLE `inventory_tbl`
  ADD CONSTRAINT `fk_inventory_laboratory` FOREIGN KEY (`laboratory_id`) REFERENCES `laboratory_tbl` (`laboratory_id`) ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
