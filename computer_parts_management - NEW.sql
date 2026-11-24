-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 24, 2026 at 11:02 PM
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
  `password` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `admin_tbl`
--

INSERT INTO `admin_tbl` (`admin_id`, `username`, `password`) VALUES
(1, 'admin', 'admin_1234'),
(2, 'admin2', 'admin_12');

-- --------------------------------------------------------

--
-- Table structure for table `inventory_ram`
--

CREATE TABLE `inventory_ram` (
  `ram_id` int(10) UNSIGNED NOT NULL,
  `inventory_id` int(10) UNSIGNED NOT NULL,
  `ram_row_no` tinyint(3) UNSIGNED NOT NULL CHECK (`ram_row_no` between 1 and 4),
  `description` varchar(255) DEFAULT NULL,
  `capacity_gb` int(10) UNSIGNED NOT NULL,
  `quantity` tinyint(3) UNSIGNED NOT NULL CHECK (`quantity` between 1 and 4)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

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

-- --------------------------------------------------------

--
-- Table structure for table `inventory_tbl`
--

CREATE TABLE `inventory_tbl` (
  `inventory_id` int(10) UNSIGNED NOT NULL,
  `lab_number` varchar(100) NOT NULL,
  `pc_number` int(10) UNSIGNED NOT NULL,
  `motherboard` varchar(255) NOT NULL,
  `cpu` varchar(255) NOT NULL,
  `gpu` varchar(255) NOT NULL,
  `psu` varchar(255) NOT NULL,
  `chassis` varchar(255) NOT NULL,
  `monitor` varchar(255) DEFAULT NULL,
  `keyboard` varchar(255) DEFAULT NULL,
  `mouse` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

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
  ADD UNIQUE KEY `uq_lab_pc_number` (`lab_number`,`pc_number`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `admin_tbl`
--
ALTER TABLE `admin_tbl`
  MODIFY `admin_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `inventory_ram`
--
ALTER TABLE `inventory_ram`
  MODIFY `ram_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `inventory_storage`
--
ALTER TABLE `inventory_storage`
  MODIFY `storage_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `inventory_tbl`
--
ALTER TABLE `inventory_tbl`
  MODIFY `inventory_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT;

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
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
