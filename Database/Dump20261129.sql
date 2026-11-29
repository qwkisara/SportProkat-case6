CREATE DATABASE  IF NOT EXISTS `sportprokat` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `sportprokat`;
-- MySQL dump 10.13  Distrib 8.0.45, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: sportprokat
-- ------------------------------------------------------
-- Server version	8.0.45

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `audit_log`
--

DROP TABLE IF EXISTS `audit_log`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `audit_log` (
  `log_id` int NOT NULL AUTO_INCREMENT,
  `user_id` int DEFAULT NULL,
  `login` varchar(50) NOT NULL DEFAULT '',
  `event_type` enum('Вход','Выход') NOT NULL,
  `logged_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`log_id`),
  KEY `logged_at` (`logged_at`)
) ENGINE=InnoDB AUTO_INCREMENT=90 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `audit_log`
--

LOCK TABLES `audit_log` WRITE;
/*!40000 ALTER TABLE `audit_log` DISABLE KEYS */;
INSERT INTO `audit_log` VALUES (1,1028,'admin','Вход','2026-11-23 18:15:43'),(2,1001,'client_1001','Вход','2026-11-23 18:17:31'),(3,1001,'client_1001','Выход','2026-11-23 18:19:25'),(4,1001,'client_1001','Вход','2026-11-23 18:19:58'),(5,1001,'client_1001','Выход','2026-11-23 18:31:59'),(6,1028,'admin','Вход','2026-11-23 18:32:07'),(7,1028,'admin','Выход','2026-11-23 18:37:55'),(8,1001,'client_1001','Вход','2026-11-23 18:38:10'),(9,1001,'client_1001','Выход','2026-11-23 18:38:13'),(10,1027,'master_01','Вход','2026-11-23 18:40:15'),(11,1027,'master_01','Выход','2026-11-23 18:42:11'),(12,1028,'admin','Вход','2026-11-23 18:42:20'),(13,1028,'admin','Выход','2026-11-23 18:44:28'),(14,1027,'master_01','Вход','2026-11-23 18:48:45'),(15,1027,'master_01','Выход','2026-11-23 18:50:15'),(16,1028,'admin','Вход','2026-11-23 18:50:24'),(17,1028,'admin','Выход','2026-11-23 18:59:28'),(18,1028,'admin','Вход','2026-11-23 19:00:11'),(19,1028,'admin','Выход','2026-11-23 19:05:21'),(20,1028,'admin','Вход','2026-11-23 23:36:18'),(21,1028,'admin','Выход','2026-11-23 23:36:24'),(22,1028,'admin','Вход','2026-11-25 12:55:33'),(23,1028,'admin','Выход','2026-11-25 12:55:39'),(24,1001,'client_1001','Вход','2026-11-25 15:19:20'),(25,1001,'client_1001','Выход','2026-11-25 15:50:24'),(26,1001,'client_1001','Вход','2026-11-25 15:50:55'),(27,1001,'client_1001','Выход','2026-11-25 15:58:43'),(28,1001,'client_1001','Вход','2026-11-25 15:59:32'),(29,1001,'client_1001','Выход','2026-11-25 16:11:22'),(30,1001,'client_1001','Вход','2026-11-25 16:29:55'),(31,1001,'client_1001','Выход','2026-11-25 16:40:28'),(32,1026,'employee_1001','Вход','2026-11-25 16:40:36'),(33,1026,'employee_1001','Выход','2026-11-25 16:51:30'),(34,1026,'employee_1001','Вход','2026-11-25 16:52:10'),(35,1026,'employee_1001','Выход','2026-11-25 17:34:18'),(36,1027,'master_01','Вход','2026-11-25 17:34:30'),(37,1027,'master_01','Выход','2026-11-25 17:45:29'),(38,1001,'client_1001','Вход','2026-11-25 17:45:40'),(39,1001,'client_1001','Выход','2026-11-25 17:47:17'),(40,1028,'admin','Вход','2026-11-25 17:47:25'),(41,1028,'admin','Выход','2026-11-25 17:55:21'),(42,1028,'admin','Вход','2026-11-25 17:55:25'),(43,1028,'admin','Выход','2026-11-25 18:48:09'),(44,1028,'admin','Вход','2026-11-26 22:07:01'),(45,1028,'admin','Выход','2026-11-26 22:07:13'),(46,1001,'client_1001','Вход','2026-11-26 22:10:23'),(47,1001,'client_1001','Выход','2026-11-26 22:50:21'),(48,1028,'admin','Вход','2026-11-28 11:31:13'),(49,1028,'admin','Выход','2026-11-28 11:41:30'),(50,1001,'client_1001','Вход','2026-11-28 11:44:52'),(51,1001,'client_1001','Выход','2026-11-28 11:46:26'),(52,1026,'employee_1001','Вход','2026-11-28 11:46:51'),(53,1026,'employee_1001','Выход','2026-11-28 12:16:14'),(54,1026,'employee_1001','Вход','2026-11-28 12:31:38'),(55,1026,'employee_1001','Выход','2026-11-28 12:43:11'),(56,1028,'admin','Вход','2026-11-28 12:45:50'),(57,1028,'admin','Выход','2026-11-28 12:51:58'),(58,1001,'client_1001','Вход','2026-11-28 12:52:17'),(59,1001,'client_1001','Выход','2026-11-28 12:53:58'),(60,1026,'employee_1001','Вход','2026-11-28 12:54:19'),(61,1026,'employee_1001','Выход','2026-11-28 12:56:18'),(62,1001,'client_1001','Вход','2026-11-28 12:56:33'),(63,1001,'client_1001','Выход','2026-11-28 12:57:05'),(64,1026,'employee_1001','Вход','2026-11-28 12:57:43'),(65,1026,'employee_1001','Выход','2026-11-28 13:01:26'),(66,1028,'admin','Вход','2026-11-28 13:01:35'),(67,1028,'admin','Выход','2026-11-28 13:03:09'),(68,1027,'master_01','Вход','2026-11-28 13:04:01'),(69,1027,'master_01','Выход','2026-11-28 13:23:39'),(70,1027,'master_01','Вход','2026-11-28 13:31:08'),(71,1027,'master_01','Выход','2026-11-28 13:31:14'),(72,1028,'admin','Вход','2026-11-28 13:40:29'),(73,1028,'admin','Выход','2026-11-28 13:43:44'),(74,1034,'matycina','Вход','2026-11-28 13:44:09'),(75,1034,'matycina','Выход','2026-11-28 13:45:06'),(76,1026,'employee_1001','Вход','2026-11-28 13:45:20'),(77,1026,'employee_1001','Выход','2026-11-28 13:46:40'),(78,1034,'matycina','Вход','2026-11-28 13:46:56'),(79,1034,'matycina','Выход','2026-11-28 13:47:30'),(80,1026,'employee_1001','Вход','2026-11-28 13:47:43'),(81,1026,'employee_1001','Выход','2026-11-28 13:48:29'),(82,1034,'matycina','Вход','2026-11-28 13:48:43'),(83,1034,'matycina','Выход','2026-11-28 13:49:14'),(84,1026,'employee_1001','Вход','2026-11-28 13:50:38'),(85,1026,'employee_1001','Выход','2026-11-28 13:51:49'),(86,1027,'master_01','Вход','2026-11-28 13:52:04'),(87,1027,'master_01','Выход','2026-11-28 13:53:12'),(88,1028,'admin','Вход','2026-11-28 13:53:20'),(89,1028,'admin','Выход','2026-11-28 13:56:14');
/*!40000 ALTER TABLE `audit_log` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `set_audit_login` BEFORE INSERT ON `audit_log` FOR EACH ROW BEGIN
    SET NEW.login = SUBSTRING_INDEX(USER(), '@', 1);
    SET NEW.user_id = (SELECT user_id FROM users WHERE login = NEW.login AND is_active = 1);
    IF NEW.user_id IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Активный пользователь не найден';
    END IF;
    SET NEW.logged_at = CURRENT_TIMESTAMP;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `categories`
--

DROP TABLE IF EXISTS `categories`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categories` (
  `category_id` int NOT NULL AUTO_INCREMENT,
  `category_name` varchar(80) NOT NULL,
  PRIMARY KEY (`category_id`),
  UNIQUE KEY `category_name` (`category_name`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categories`
--

LOCK TABLES `categories` WRITE;
/*!40000 ALTER TABLE `categories` DISABLE KEYS */;
INSERT INTO `categories` VALUES (2,'Зимний инвентарь'),(1,'Летний инвентарь');
/*!40000 ALTER TABLE `categories` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `equipment`
--

DROP TABLE IF EXISTS `equipment`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `equipment` (
  `equipment_id` int NOT NULL AUTO_INCREMENT,
  `category_id` int NOT NULL,
  `inventory_number` varchar(30) NOT NULL,
  `equipment_name` varchar(120) NOT NULL,
  `technical_condition` enum('Исправен','Требует ремонта','На диагностике','В ремонте','На проверке после ремонта','Не подлежит ремонту','Списан') NOT NULL DEFAULT 'Исправен',
  `hourly_rate` decimal(10,2) DEFAULT NULL,
  `writeoff_date` date DEFAULT NULL,
  `writeoff_reason` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`equipment_id`),
  UNIQUE KEY `inventory_number` (`inventory_number`),
  KEY `category_id` (`category_id`),
  CONSTRAINT `equipment_ibfk_1` FOREIGN KEY (`category_id`) REFERENCES `categories` (`category_id`),
  CONSTRAINT `chk_equipment_hourly_rate` CHECK (((`hourly_rate` is null) or (`hourly_rate` > 0))),
  CONSTRAINT `chk_equipment_writeoff` CHECK ((((`technical_condition` = _utf8mb4'Списан') and (`writeoff_date` is not null) and (`writeoff_reason` is not null) and (char_length(trim(`writeoff_reason`)) > 0)) or ((`technical_condition` <> _utf8mb4'Списан') and (`writeoff_date` is null) and (`writeoff_reason` is null))))
) ENGINE=InnoDB AUTO_INCREMENT=1034 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `equipment`
--

LOCK TABLES `equipment` WRITE;
/*!40000 ALTER TABLE `equipment` DISABLE KEYS */;
INSERT INTO `equipment` VALUES (1001,1,'SP-001','Горный велосипед','Требует ремонта',110.00,NULL,NULL),(1002,1,'SP-002','Городской велосипед','Исправен',120.00,NULL,NULL),(1003,1,'SP-003','Детский велосипед','Исправен',130.00,NULL,NULL),(1004,1,'SP-004','Городской самокат','Исправен',140.00,NULL,NULL),(1005,1,'SP-005','Детский самокат','Исправен',150.00,NULL,NULL),(1006,1,'SP-006','Роликовые коньки','Исправен',160.00,NULL,NULL),(1007,1,'SP-007','Скейтборд','Исправен',170.00,NULL,NULL),(1008,1,'SP-008','Лонгборд','Исправен',180.00,NULL,NULL),(1009,1,'SP-009','Бадминтонный набор','Исправен',190.00,NULL,NULL),(1010,1,'SP-010','Теннисная ракетка','Исправен',200.00,NULL,NULL),(1011,1,'SP-011','Волейбольный мяч','Исправен',210.00,NULL,NULL),(1012,1,'SP-012','Футбольный мяч','Исправен',220.00,NULL,NULL),(1013,1,'SP-013','Баскетбольный мяч','Исправен',230.00,NULL,NULL),(1014,2,'SP-014','Беговые лыжи','Исправен',240.00,NULL,NULL),(1015,2,'SP-015','Горные лыжи','Исправен',250.00,NULL,NULL),(1016,2,'SP-016','Детские лыжи','Исправен',260.00,NULL,NULL),(1017,2,'SP-017','Фигурные коньки','Исправен',270.00,NULL,NULL),(1018,2,'SP-018','Хоккейные коньки','Исправен',280.00,NULL,NULL),(1019,2,'SP-019','Детские коньки','Исправен',290.00,NULL,NULL),(1020,2,'SP-020','Сноуборд','Исправен',300.00,NULL,NULL),(1021,2,'SP-021','Детский сноуборд','Исправен',310.00,NULL,NULL),(1022,2,'SP-022','Санки','Исправен',320.00,NULL,NULL),(1023,2,'SP-023','Тюбинг','Исправен',330.00,NULL,NULL),(1024,2,'SP-024','Снегокат','Исправен',340.00,NULL,NULL),(1025,2,'SP-025','Ледянка','Списан',350.00,'2026-11-23','Корпус повреждён, восстановление невозможно'),(1027,1,'SP-026','Баскетбольный мяч','Исправен',120.00,NULL,NULL),(1029,1,'SP-101','Волейбольный мяч','Исправен',150.00,NULL,NULL),(1030,1,'SP-102','Футбольный мяч','Исправен',100.00,NULL,NULL),(1031,1,'SP-103','Фрисби','Исправен',80.00,NULL,NULL),(1032,1,'SP-104','Футбольный мяч тренировочный','Исправен',100.00,NULL,NULL),(1033,2,'SP-105','Ватрушка','Исправен',150.00,NULL,NULL);
/*!40000 ALTER TABLE `equipment` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `check_equipment_writeoff` BEFORE UPDATE ON `equipment` FOR EACH ROW BEGIN
    IF NEW.technical_condition = 'Списан' AND OLD.technical_condition <> 'Списан' THEN
        IF OLD.technical_condition <> 'Не подлежит ремонту' THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Сначала нужно заключение о невозможности ремонта';
        END IF;
        IF EXISTS (SELECT 1 FROM rentals WHERE equipment_id = OLD.equipment_id AND status IN ('Ожидает предоплаты', 'Забронирована', 'Выдана') LIMIT 1 FOR UPDATE) THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Сначала обработайте действующие аренды';
        END IF;
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Temporary view structure for view `equipment_busy`
--

DROP TABLE IF EXISTS `equipment_busy`;
/*!50001 DROP VIEW IF EXISTS `equipment_busy`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `equipment_busy` AS SELECT 
 1 AS `equipment_id`,
 1 AS `starts_at`,
 1 AS `ends_at`,
 1 AS `status`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `my_contracts`
--

DROP TABLE IF EXISTS `my_contracts`;
/*!50001 DROP VIEW IF EXISTS `my_contracts`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `my_contracts` AS SELECT 
 1 AS `rental_id`,
 1 AS `contract_number`,
 1 AS `created_at`,
 1 AS `signed_at`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `my_payments`
--

DROP TABLE IF EXISTS `my_payments`;
/*!50001 DROP VIEW IF EXISTS `my_payments`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `my_payments` AS SELECT 
 1 AS `payment_id`,
 1 AS `rental_id`,
 1 AS `payment_type`,
 1 AS `amount`,
 1 AS `paid_at`,
 1 AS `status`,
 1 AS `request_key`,
 1 AS `processed_at`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `my_profile`
--

DROP TABLE IF EXISTS `my_profile`;
/*!50001 DROP VIEW IF EXISTS `my_profile`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `my_profile` AS SELECT 
 1 AS `user_id`,
 1 AS `login`,
 1 AS `last_name`,
 1 AS `first_name`,
 1 AS `patronymic`,
 1 AS `phone`,
 1 AS `email`,
 1 AS `role`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `my_receipts`
--

DROP TABLE IF EXISTS `my_receipts`;
/*!50001 DROP VIEW IF EXISTS `my_receipts`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `my_receipts` AS SELECT 
 1 AS `receipt_id`,
 1 AS `payment_id`,
 1 AS `receipt_number`,
 1 AS `issued_at`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `my_rentals`
--

DROP TABLE IF EXISTS `my_rentals`;
/*!50001 DROP VIEW IF EXISTS `my_rentals`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `my_rentals` AS SELECT 
 1 AS `rental_id`,
 1 AS `equipment_id`,
 1 AS `starts_at`,
 1 AS `ends_at`,
 1 AS `status`,
 1 AS `user_id`,
 1 AS `processed_by`,
 1 AS `hourly_rate`,
 1 AS `issued_at`,
 1 AS `returned_at`,
 1 AS `return_condition`,
 1 AS `damage_description`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `my_repairs`
--

DROP TABLE IF EXISTS `my_repairs`;
/*!50001 DROP VIEW IF EXISTS `my_repairs`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `my_repairs` AS SELECT 
 1 AS `repair_id`,
 1 AS `equipment_id`,
 1 AS `defect_description`,
 1 AS `reported_at`,
 1 AS `completed_at`,
 1 AS `user_id`,
 1 AS `diagnosis`,
 1 AS `result`,
 1 AS `started_at`,
 1 AS `checked_at`,
 1 AS `status`*/;
SET character_set_client = @saved_cs_client;

--
-- Table structure for table `payments`
--

DROP TABLE IF EXISTS `payments`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `payments` (
  `payment_id` int NOT NULL AUTO_INCREMENT,
  `rental_id` int NOT NULL,
  `payment_type` enum('Предоплата','Доплата','Полная оплата') NOT NULL,
  `amount` decimal(10,2) NOT NULL,
  `paid_at` datetime DEFAULT NULL,
  `status` enum('Ожидает','Оплачен','Отклонён') NOT NULL DEFAULT 'Ожидает',
  `request_key` varchar(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
  `processed_at` datetime DEFAULT NULL,
  PRIMARY KEY (`payment_id`),
  UNIQUE KEY `request_key` (`request_key`),
  KEY `idx_payments_rental_status` (`rental_id`,`status`),
  CONSTRAINT `payments_ibfk_1` FOREIGN KEY (`rental_id`) REFERENCES `rentals` (`rental_id`),
  CONSTRAINT `chk_payments_date` CHECK ((((`status` = _utf8mb4'Оплачен') and (`paid_at` is not null)) or ((`status` <> _utf8mb4'Оплачен') and (`paid_at` is null)))),
  CONSTRAINT `chk_payments_result` CHECK ((((`status` = _utf8mb4'Ожидает') and (`processed_at` is null)) or ((`status` <> _utf8mb4'Ожидает') and (`processed_at` is not null)))),
  CONSTRAINT `payments_chk_1` CHECK ((`amount` > 0))
) ENGINE=InnoDB AUTO_INCREMENT=1057 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `payments`
--

LOCK TABLES `payments` WRITE;
/*!40000 ALTER TABLE `payments` DISABLE KEYS */;
INSERT INTO `payments` VALUES (1001,1001,'Предоплата',220.00,'2026-06-08 10:00:00','Оплачен','legacy-payment-1001','2026-06-08 10:00:00'),(1002,1001,'Доплата',220.00,'2026-06-09 09:55:00','Оплачен','legacy-payment-1002','2026-06-09 09:55:00'),(1003,1002,'Предоплата',240.00,'2026-06-09 10:00:00','Оплачен','legacy-payment-1003','2026-06-09 10:00:00'),(1004,1002,'Доплата',240.00,'2026-06-10 09:55:00','Оплачен','legacy-payment-1004','2026-06-10 09:55:00'),(1005,1003,'Предоплата',260.00,'2026-06-10 10:00:00','Оплачен','legacy-payment-1005','2026-06-10 10:00:00'),(1006,1003,'Доплата',260.00,'2026-06-11 09:55:00','Оплачен','legacy-payment-1006','2026-06-11 09:55:00'),(1007,1004,'Предоплата',280.00,'2026-06-11 10:00:00','Оплачен','legacy-payment-1007','2026-06-11 10:00:00'),(1008,1004,'Доплата',280.00,'2026-06-12 09:55:00','Оплачен','legacy-payment-1008','2026-06-12 09:55:00'),(1009,1005,'Предоплата',300.00,'2026-06-12 10:00:00','Оплачен','legacy-payment-1009','2026-06-12 10:00:00'),(1010,1005,'Доплата',300.00,'2026-06-13 09:55:00','Оплачен','legacy-payment-1010','2026-06-13 09:55:00'),(1011,1006,'Предоплата',320.00,'2026-06-13 10:00:00','Оплачен','legacy-payment-1011','2026-06-13 10:00:00'),(1012,1006,'Доплата',320.00,'2026-06-14 09:55:00','Оплачен','legacy-payment-1012','2026-06-14 09:55:00'),(1013,1007,'Предоплата',340.00,'2026-06-14 10:00:00','Оплачен','legacy-payment-1013','2026-06-14 10:00:00'),(1014,1007,'Доплата',340.00,'2026-06-15 09:55:00','Оплачен','legacy-payment-1014','2026-06-15 09:55:00'),(1015,1008,'Предоплата',360.00,'2026-06-15 10:00:00','Оплачен','legacy-payment-1015','2026-06-15 10:00:00'),(1016,1008,'Доплата',360.00,'2026-06-16 09:55:00','Оплачен','legacy-payment-1016','2026-06-16 09:55:00'),(1017,1009,'Предоплата',380.00,'2026-06-16 10:00:00','Оплачен','legacy-payment-1017','2026-06-16 10:00:00'),(1018,1009,'Доплата',380.00,'2026-06-17 09:55:00','Оплачен','legacy-payment-1018','2026-06-17 09:55:00'),(1019,1010,'Предоплата',400.00,'2026-06-17 10:00:00','Оплачен','legacy-payment-1019','2026-06-17 10:00:00'),(1020,1010,'Доплата',400.00,'2026-06-18 09:55:00','Оплачен','legacy-payment-1020','2026-06-18 09:55:00'),(1021,1011,'Предоплата',420.00,'2026-06-18 10:00:00','Оплачен','legacy-payment-1021','2026-06-18 10:00:00'),(1022,1011,'Доплата',420.00,'2026-06-19 09:55:00','Оплачен','legacy-payment-1022','2026-06-19 09:55:00'),(1023,1012,'Предоплата',440.00,'2026-06-19 10:00:00','Оплачен','legacy-payment-1023','2026-06-19 10:00:00'),(1024,1012,'Доплата',440.00,'2026-06-20 09:55:00','Оплачен','legacy-payment-1024','2026-06-20 09:55:00'),(1025,1013,'Предоплата',460.00,'2026-06-20 10:00:00','Оплачен','legacy-payment-1025','2026-06-20 10:00:00'),(1026,1013,'Доплата',460.00,'2026-06-21 09:55:00','Оплачен','legacy-payment-1026','2026-06-21 09:55:00'),(1027,1014,'Предоплата',480.00,'2026-01-22 10:00:00','Оплачен','legacy-payment-1027','2026-01-22 10:00:00'),(1028,1014,'Доплата',480.00,'2026-01-23 09:55:00','Оплачен','legacy-payment-1028','2026-01-23 09:55:00'),(1029,1015,'Предоплата',500.00,'2026-01-23 10:00:00','Оплачен','legacy-payment-1029','2026-01-23 10:00:00'),(1030,1015,'Доплата',500.00,'2026-01-24 09:55:00','Оплачен','legacy-payment-1030','2026-01-24 09:55:00'),(1031,1016,'Предоплата',520.00,'2026-01-24 10:00:00','Оплачен','legacy-payment-1031','2026-01-24 10:00:00'),(1032,1016,'Доплата',520.00,'2026-01-25 09:55:00','Оплачен','legacy-payment-1032','2026-01-25 09:55:00'),(1033,1017,'Предоплата',540.00,'2026-01-25 10:00:00','Оплачен','legacy-payment-1033','2026-01-25 10:00:00'),(1034,1017,'Доплата',540.00,'2026-01-26 09:55:00','Оплачен','legacy-payment-1034','2026-01-26 09:55:00'),(1035,1018,'Предоплата',560.00,'2026-01-26 10:00:00','Оплачен','legacy-payment-1035','2026-01-26 10:00:00'),(1036,1018,'Доплата',560.00,'2026-01-27 09:55:00','Оплачен','legacy-payment-1036','2026-01-27 09:55:00'),(1037,1019,'Предоплата',580.00,'2026-01-27 10:00:00','Оплачен','legacy-payment-1037','2026-01-27 10:00:00'),(1038,1019,'Доплата',580.00,'2026-01-28 09:55:00','Оплачен','legacy-payment-1038','2026-01-28 09:55:00'),(1039,1020,'Предоплата',600.00,'2026-01-28 10:00:00','Оплачен','legacy-payment-1039','2026-01-28 10:00:00'),(1040,1020,'Доплата',600.00,'2026-01-29 09:55:00','Оплачен','legacy-payment-1040','2026-01-29 09:55:00'),(1041,1021,'Предоплата',620.00,'2026-01-29 10:00:00','Оплачен','legacy-payment-1041','2026-01-29 10:00:00'),(1042,1021,'Доплата',620.00,'2026-01-30 09:55:00','Оплачен','legacy-payment-1042','2026-01-30 09:55:00'),(1043,1022,'Предоплата',640.00,'2026-01-30 10:00:00','Оплачен','legacy-payment-1043','2026-01-30 10:00:00'),(1044,1022,'Доплата',640.00,'2026-01-31 09:55:00','Оплачен','legacy-payment-1044','2026-01-31 09:55:00'),(1045,1023,'Предоплата',660.00,'2026-01-31 10:00:00','Оплачен','legacy-payment-1045','2026-01-31 10:00:00'),(1046,1023,'Доплата',660.00,'2026-02-01 09:55:00','Оплачен','legacy-payment-1046','2026-02-01 09:55:00'),(1047,1024,'Предоплата',680.00,'2026-02-01 10:00:00','Оплачен','legacy-payment-1047','2026-02-01 10:00:00'),(1048,1024,'Доплата',680.00,'2026-02-02 09:55:00','Оплачен','legacy-payment-1048','2026-02-02 09:55:00'),(1049,1025,'Предоплата',700.00,'2026-02-02 10:00:00','Оплачен','legacy-payment-1049','2026-02-02 10:00:00'),(1050,1025,'Доплата',700.00,'2026-02-03 09:55:00','Оплачен','legacy-payment-1050','2026-02-03 09:55:00'),(1051,1028,'Предоплата',750.00,'2026-11-25 16:43:08','Оплачен','c9e0cdbe92df4d469a38a75f106c8806','2026-11-25 16:43:08'),(1052,1028,'Доплата',750.00,'2026-11-25 16:57:15','Оплачен','0513973f6ea44e22b74070db7d6f9fda','2026-11-25 16:57:15'),(1053,1030,'Предоплата',450.00,'2026-11-28 12:58:18','Оплачен','512d8723e5674e13a94b4d4c69d8063a','2026-11-28 12:58:18'),(1054,1029,'Предоплата',450.00,NULL,'Ожидает','d77e3645b3634ea49c0417679985b2b4',NULL),(1055,1032,'Предоплата',300.00,'2026-11-28 13:45:44','Оплачен','b922d3484f6a4f389b511b5c06103c95','2026-11-28 13:45:44'),(1056,1032,'Доплата',300.00,'2026-11-28 13:47:51','Оплачен','f79d6cc1993a4d309afcbff3cc0ee7e8','2026-11-28 13:47:51');
/*!40000 ALTER TABLE `payments` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `check_payment_insert` BEFORE INSERT ON `payments` FOR EACH ROW BEGIN
    DECLARE rental_cost DECIMAL(10,2);

    UPDATE rentals
    SET hourly_rate = hourly_rate
    WHERE rental_id = NEW.rental_id;

    IF NOT EXISTS (
        SELECT 1 FROM rentals
        WHERE rental_id = NEW.rental_id
        AND status IN (
            'Ожидает предоплаты',
            'Забронирована'
        )
    ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Оплата этой аренды недоступна';
    END IF;

    IF (
        SELECT role FROM users
        WHERE login = SUBSTRING_INDEX(USER(), '@', 1)
    ) = 'Клиент'
    AND NOT EXISTS (
        SELECT 1 FROM rentals r
        JOIN users u ON r.user_id = u.user_id
        WHERE r.rental_id = NEW.rental_id
        AND u.login = SUBSTRING_INDEX(USER(), '@', 1)
        AND u.is_active = 1
    ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Чужую аренду оплачивать нельзя';
    END IF;

    IF EXISTS (
        SELECT 1 FROM payments
        WHERE rental_id = NEW.rental_id
        AND status = 'Ожидает'
    ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Предыдущий платёж ещё обрабатывается';
    END IF;

    SELECT ROUND(
        CEILING(
            TIMESTAMPDIFF(SECOND, starts_at, ends_at) / 3600
        ) * hourly_rate, 2
    )
    INTO rental_cost
    FROM rentals
    WHERE rental_id = NEW.rental_id;

    IF NEW.payment_type = 'Предоплата' THEN

        IF EXISTS (
            SELECT 1 FROM payments
            WHERE rental_id = NEW.rental_id
            AND status = 'Оплачен'
        ) THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Предоплата уже внесена';
        END IF;

        SET NEW.amount = ROUND(rental_cost / 2, 2);

    ELSEIF NEW.payment_type = 'Полная оплата' THEN

        IF EXISTS (
            SELECT 1 FROM payments
            WHERE rental_id = NEW.rental_id
            AND status = 'Оплачен'
        ) THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Уже есть оплаченная часть аренды';
        END IF;

        SET NEW.amount = rental_cost;

    ELSE

        IF NOT EXISTS (
            SELECT 1 FROM payments
            WHERE rental_id = NEW.rental_id
            AND status = 'Оплачен'
            AND payment_type = 'Предоплата'
        ) THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Сначала внесите предоплату';
        END IF;

        SET NEW.amount = rental_cost - (
            SELECT COALESCE(SUM(amount), 0)
            FROM payments
            WHERE rental_id = NEW.rental_id
            AND status = 'Оплачен'
        );

    END IF;

    SET NEW.status = 'Ожидает';
    SET NEW.paid_at = NULL;
    SET NEW.processed_at = NULL;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `check_payment_update` BEFORE UPDATE ON `payments` FOR EACH ROW BEGIN
    UPDATE rentals
    SET hourly_rate = hourly_rate
    WHERE rental_id = OLD.rental_id;

    IF NEW.rental_id <> OLD.rental_id
       OR NEW.amount <> OLD.amount
       OR NEW.payment_type <> OLD.payment_type
       OR NEW.request_key <> OLD.request_key THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Реквизиты платежа менять нельзя';
    END IF;

    IF OLD.status <> 'Ожидает'
       AND NEW.status <> OLD.status THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Результат платежа уже зафиксирован';
    END IF;

    IF OLD.status = 'Ожидает'
       AND NEW.status IN ('Оплачен', 'Отклонён') THEN

        IF NEW.status = 'Оплачен'
           AND NOT EXISTS (
               SELECT 1 FROM rentals
               WHERE rental_id = OLD.rental_id
               AND status IN (
                   'Ожидает предоплаты',
                   'Забронирована'
               )
           ) THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Аренда не принимает оплату';
        END IF;

        SET NEW.processed_at = CURRENT_TIMESTAMP;

        IF NEW.status = 'Оплачен' THEN
            SET NEW.paid_at = CURRENT_TIMESTAMP;
        ELSE
            SET NEW.paid_at = NULL;
        END IF;
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `save_paid_payment` AFTER UPDATE ON `payments` FOR EACH ROW BEGIN
    IF OLD.status = 'Ожидает' AND NEW.status = 'Оплачен' THEN
        INSERT INTO receipts (payment_id) VALUES (NEW.payment_id);
        UPDATE rentals SET status = 'Забронирована' WHERE rental_id = NEW.rental_id;
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Temporary view structure for view `public_users`
--

DROP TABLE IF EXISTS `public_users`;
/*!50001 DROP VIEW IF EXISTS `public_users`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `public_users` AS SELECT 
 1 AS `user_id`,
 1 AS `last_name`,
 1 AS `first_name`,
 1 AS `patronymic`,
 1 AS `phone`,
 1 AS `role`,
 1 AS `is_active`*/;
SET character_set_client = @saved_cs_client;

--
-- Table structure for table `receipts`
--

DROP TABLE IF EXISTS `receipts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `receipts` (
  `receipt_id` int NOT NULL AUTO_INCREMENT,
  `payment_id` int NOT NULL,
  `receipt_number` varchar(50) NOT NULL DEFAULT '',
  `issued_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`receipt_id`),
  UNIQUE KEY `payment_id` (`payment_id`),
  UNIQUE KEY `receipt_number` (`receipt_number`),
  CONSTRAINT `receipts_ibfk_1` FOREIGN KEY (`payment_id`) REFERENCES `payments` (`payment_id`)
) ENGINE=InnoDB AUTO_INCREMENT=1056 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `receipts`
--

LOCK TABLES `receipts` WRITE;
/*!40000 ALTER TABLE `receipts` DISABLE KEYS */;
INSERT INTO `receipts` VALUES (1001,1001,'TEST-R-001-P','2026-06-08 10:00:00'),(1002,1002,'TEST-R-001-D','2026-06-09 09:55:00'),(1003,1003,'TEST-R-002-P','2026-06-09 10:00:00'),(1004,1004,'TEST-R-002-D','2026-06-10 09:55:00'),(1005,1005,'TEST-R-003-P','2026-06-10 10:00:00'),(1006,1006,'TEST-R-003-D','2026-06-11 09:55:00'),(1007,1007,'TEST-R-004-P','2026-06-11 10:00:00'),(1008,1008,'TEST-R-004-D','2026-06-12 09:55:00'),(1009,1009,'TEST-R-005-P','2026-06-12 10:00:00'),(1010,1010,'TEST-R-005-D','2026-06-13 09:55:00'),(1011,1011,'TEST-R-006-P','2026-06-13 10:00:00'),(1012,1012,'TEST-R-006-D','2026-06-14 09:55:00'),(1013,1013,'TEST-R-007-P','2026-06-14 10:00:00'),(1014,1014,'TEST-R-007-D','2026-06-15 09:55:00'),(1015,1015,'TEST-R-008-P','2026-06-15 10:00:00'),(1016,1016,'TEST-R-008-D','2026-06-16 09:55:00'),(1017,1017,'TEST-R-009-P','2026-06-16 10:00:00'),(1018,1018,'TEST-R-009-D','2026-06-17 09:55:00'),(1019,1019,'TEST-R-010-P','2026-06-17 10:00:00'),(1020,1020,'TEST-R-010-D','2026-06-18 09:55:00'),(1021,1021,'TEST-R-011-P','2026-06-18 10:00:00'),(1022,1022,'TEST-R-011-D','2026-06-19 09:55:00'),(1023,1023,'TEST-R-012-P','2026-06-19 10:00:00'),(1024,1024,'TEST-R-012-D','2026-06-20 09:55:00'),(1025,1025,'TEST-R-013-P','2026-06-20 10:00:00'),(1026,1026,'TEST-R-013-D','2026-06-21 09:55:00'),(1027,1027,'TEST-R-014-P','2026-01-22 10:00:00'),(1028,1028,'TEST-R-014-D','2026-01-23 09:55:00'),(1029,1029,'TEST-R-015-P','2026-01-23 10:00:00'),(1030,1030,'TEST-R-015-D','2026-01-24 09:55:00'),(1031,1031,'TEST-R-016-P','2026-01-24 10:00:00'),(1032,1032,'TEST-R-016-D','2026-01-25 09:55:00'),(1033,1033,'TEST-R-017-P','2026-01-25 10:00:00'),(1034,1034,'TEST-R-017-D','2026-01-26 09:55:00'),(1035,1035,'TEST-R-018-P','2026-01-26 10:00:00'),(1036,1036,'TEST-R-018-D','2026-01-27 09:55:00'),(1037,1037,'TEST-R-019-P','2026-01-27 10:00:00'),(1038,1038,'TEST-R-019-D','2026-01-28 09:55:00'),(1039,1039,'TEST-R-020-P','2026-01-28 10:00:00'),(1040,1040,'TEST-R-020-D','2026-01-29 09:55:00'),(1041,1041,'TEST-R-021-P','2026-01-29 10:00:00'),(1042,1042,'TEST-R-021-D','2026-01-30 09:55:00'),(1043,1043,'TEST-R-022-P','2026-01-30 10:00:00'),(1044,1044,'TEST-R-022-D','2026-01-31 09:55:00'),(1045,1045,'TEST-R-023-P','2026-01-31 10:00:00'),(1046,1046,'TEST-R-023-D','2026-02-01 09:55:00'),(1047,1047,'TEST-R-024-P','2026-02-01 10:00:00'),(1048,1048,'TEST-R-024-D','2026-02-02 09:55:00'),(1049,1049,'TEST-R-025-P','2026-02-02 10:00:00'),(1050,1050,'TEST-R-025-D','2026-02-03 09:55:00'),(1051,1051,'R-1051','2026-11-25 16:43:08'),(1052,1052,'R-1052','2026-11-25 16:57:15'),(1053,1053,'R-1053','2026-11-28 12:58:18'),(1054,1055,'R-1055','2026-11-28 13:45:44'),(1055,1056,'R-1056','2026-11-28 13:47:51');
/*!40000 ALTER TABLE `receipts` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `set_receipt_number` BEFORE INSERT ON `receipts` FOR EACH ROW SET NEW.receipt_number = CONCAT('R-', NEW.payment_id) */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `rental_contracts`
--

DROP TABLE IF EXISTS `rental_contracts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `rental_contracts` (
  `rental_id` int NOT NULL,
  `contract_number` varchar(30) NOT NULL DEFAULT '',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `signed_at` datetime DEFAULT NULL,
  PRIMARY KEY (`rental_id`),
  UNIQUE KEY `contract_number` (`contract_number`),
  CONSTRAINT `rental_contracts_ibfk_1` FOREIGN KEY (`rental_id`) REFERENCES `rentals` (`rental_id`),
  CONSTRAINT `rental_contracts_chk_1` CHECK ((`signed_at` >= `created_at`))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `rental_contracts`
--

LOCK TABLES `rental_contracts` WRITE;
/*!40000 ALTER TABLE `rental_contracts` DISABLE KEYS */;
INSERT INTO `rental_contracts` VALUES (1001,'TEST-D-001','2026-06-09 09:45:00','2026-06-09 09:50:00'),(1002,'TEST-D-002','2026-06-10 09:45:00','2026-06-10 09:50:00'),(1003,'TEST-D-003','2026-06-11 09:45:00','2026-06-11 09:50:00'),(1004,'TEST-D-004','2026-06-12 09:45:00','2026-06-12 09:50:00'),(1005,'TEST-D-005','2026-06-13 09:45:00','2026-06-13 09:50:00'),(1006,'TEST-D-006','2026-06-14 09:45:00','2026-06-14 09:50:00'),(1007,'TEST-D-007','2026-06-15 09:45:00','2026-06-15 09:50:00'),(1008,'TEST-D-008','2026-06-16 09:45:00','2026-06-16 09:50:00'),(1009,'TEST-D-009','2026-06-17 09:45:00','2026-06-17 09:50:00'),(1010,'TEST-D-010','2026-06-18 09:45:00','2026-06-18 09:50:00'),(1011,'TEST-D-011','2026-06-19 09:45:00','2026-06-19 09:50:00'),(1012,'TEST-D-012','2026-06-20 09:45:00','2026-06-20 09:50:00'),(1013,'TEST-D-013','2026-06-21 09:45:00','2026-06-21 09:50:00'),(1014,'TEST-D-014','2026-01-23 09:45:00','2026-01-23 09:50:00'),(1015,'TEST-D-015','2026-01-24 09:45:00','2026-01-24 09:50:00'),(1016,'TEST-D-016','2026-01-25 09:45:00','2026-01-25 09:50:00'),(1017,'TEST-D-017','2026-01-26 09:45:00','2026-01-26 09:50:00'),(1018,'TEST-D-018','2026-01-27 09:45:00','2026-01-27 09:50:00'),(1019,'TEST-D-019','2026-01-28 09:45:00','2026-01-28 09:50:00'),(1020,'TEST-D-020','2026-01-29 09:45:00','2026-01-29 09:50:00'),(1021,'TEST-D-021','2026-01-30 09:45:00','2026-01-30 09:50:00'),(1022,'TEST-D-022','2026-01-31 09:45:00','2026-01-31 09:50:00'),(1023,'TEST-D-023','2026-02-01 09:45:00','2026-02-01 09:50:00'),(1024,'TEST-D-024','2026-02-02 09:45:00','2026-02-02 09:50:00'),(1025,'TEST-D-025','2026-02-03 09:45:00','2026-02-03 09:50:00'),(1028,'D-1028','2026-11-25 16:45:35','2026-11-25 16:51:02'),(1030,'D-1030','2026-11-28 12:58:55','2026-11-28 12:59:27'),(1032,'D-1032','2026-11-28 13:46:09','2026-11-28 13:46:31');
/*!40000 ALTER TABLE `rental_contracts` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `set_contract_number` BEFORE INSERT ON `rental_contracts` FOR EACH ROW SET NEW.contract_number = CONCAT('D-', NEW.rental_id) */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `rentals`
--

DROP TABLE IF EXISTS `rentals`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `rentals` (
  `rental_id` int NOT NULL AUTO_INCREMENT,
  `equipment_id` int NOT NULL,
  `starts_at` datetime NOT NULL,
  `ends_at` datetime NOT NULL,
  `status` enum('Ожидает предоплаты','Забронирована','Выдана','Закрыта','Отменена') NOT NULL DEFAULT 'Ожидает предоплаты',
  `user_id` int NOT NULL,
  `processed_by` int DEFAULT NULL,
  `hourly_rate` decimal(10,2) NOT NULL,
  `issued_at` datetime DEFAULT NULL,
  `returned_at` datetime DEFAULT NULL,
  `return_condition` enum('Исправен','Повреждён') DEFAULT NULL,
  `damage_description` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`rental_id`),
  KEY `fk_rentals_user` (`user_id`),
  KEY `fk_rentals_processed_by` (`processed_by`),
  KEY `idx_rentals_equipment_period` (`equipment_id`,`status`,`starts_at`,`ends_at`),
  CONSTRAINT `fk_rentals_processed_by` FOREIGN KEY (`processed_by`) REFERENCES `users` (`user_id`),
  CONSTRAINT `fk_rentals_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `rentals_ibfk_2` FOREIGN KEY (`equipment_id`) REFERENCES `equipment` (`equipment_id`),
  CONSTRAINT `chk_rentals_damage` CHECK (((`return_condition` is null) or (`return_condition` = _utf8mb4'Исправен') or ((`damage_description` is not null) and (char_length(trim(`damage_description`)) > 0)))),
  CONSTRAINT `chk_rentals_hourly_rate` CHECK ((`hourly_rate` > 0)),
  CONSTRAINT `chk_rentals_return_dates` CHECK (((`returned_at` is null) or (`issued_at` is null) or (`returned_at` >= `issued_at`))),
  CONSTRAINT `rentals_chk_1` CHECK ((`ends_at` > `starts_at`))
) ENGINE=InnoDB AUTO_INCREMENT=1033 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `rentals`
--

LOCK TABLES `rentals` WRITE;
/*!40000 ALTER TABLE `rentals` DISABLE KEYS */;
INSERT INTO `rentals` VALUES (1001,1001,'2026-06-09 10:00:00','2026-06-09 14:00:00','Закрыта',1001,1026,110.00,NULL,NULL,NULL,NULL),(1002,1002,'2026-06-10 10:00:00','2026-06-10 14:00:00','Закрыта',1002,1026,120.00,NULL,NULL,NULL,NULL),(1003,1003,'2026-06-11 10:00:00','2026-06-11 14:00:00','Закрыта',1003,1026,130.00,NULL,NULL,NULL,NULL),(1004,1004,'2026-06-12 10:00:00','2026-06-12 14:00:00','Закрыта',1004,1026,140.00,NULL,NULL,NULL,NULL),(1005,1005,'2026-06-13 10:00:00','2026-06-13 14:00:00','Закрыта',1005,1026,150.00,NULL,NULL,NULL,NULL),(1006,1006,'2026-06-14 10:00:00','2026-06-14 14:00:00','Закрыта',1006,1026,160.00,NULL,NULL,NULL,NULL),(1007,1007,'2026-06-15 10:00:00','2026-06-15 14:00:00','Закрыта',1007,1026,170.00,NULL,NULL,NULL,NULL),(1008,1008,'2026-06-16 10:00:00','2026-06-16 14:00:00','Закрыта',1008,1026,180.00,NULL,NULL,NULL,NULL),(1009,1009,'2026-06-17 10:00:00','2026-06-17 14:00:00','Закрыта',1009,1026,190.00,NULL,NULL,NULL,NULL),(1010,1010,'2026-06-18 10:00:00','2026-06-18 14:00:00','Закрыта',1010,1026,200.00,NULL,NULL,NULL,NULL),(1011,1011,'2026-06-19 10:00:00','2026-06-19 14:00:00','Закрыта',1011,1026,210.00,NULL,NULL,NULL,NULL),(1012,1012,'2026-06-20 10:00:00','2026-06-20 14:00:00','Закрыта',1012,1026,220.00,NULL,NULL,NULL,NULL),(1013,1013,'2026-06-21 10:00:00','2026-06-21 14:00:00','Закрыта',1013,1026,230.00,NULL,NULL,NULL,NULL),(1014,1014,'2026-01-23 10:00:00','2026-01-23 14:00:00','Закрыта',1014,1026,240.00,NULL,NULL,NULL,NULL),(1015,1015,'2026-01-24 10:00:00','2026-01-24 14:00:00','Закрыта',1015,1026,250.00,NULL,NULL,NULL,NULL),(1016,1016,'2026-01-25 10:00:00','2026-01-25 14:00:00','Закрыта',1016,1026,260.00,NULL,NULL,NULL,NULL),(1017,1017,'2026-01-26 10:00:00','2026-01-26 14:00:00','Закрыта',1017,1026,270.00,NULL,NULL,NULL,NULL),(1018,1018,'2026-01-27 10:00:00','2026-01-27 14:00:00','Закрыта',1018,1026,280.00,NULL,NULL,NULL,NULL),(1019,1019,'2026-01-28 10:00:00','2026-01-28 14:00:00','Закрыта',1019,1026,290.00,NULL,NULL,NULL,NULL),(1020,1020,'2026-01-29 10:00:00','2026-01-29 14:00:00','Закрыта',1020,1026,300.00,NULL,NULL,NULL,NULL),(1021,1021,'2026-01-30 10:00:00','2026-01-30 14:00:00','Закрыта',1021,1026,310.00,NULL,NULL,NULL,NULL),(1022,1022,'2026-01-31 10:00:00','2026-01-31 14:00:00','Закрыта',1022,1026,320.00,NULL,NULL,NULL,NULL),(1023,1023,'2026-02-01 10:00:00','2026-02-01 14:00:00','Закрыта',1023,1026,330.00,NULL,NULL,NULL,NULL),(1024,1024,'2026-02-02 10:00:00','2026-02-02 14:00:00','Закрыта',1024,1026,340.00,NULL,NULL,NULL,NULL),(1025,1025,'2026-02-03 10:00:00','2026-02-03 14:00:00','Закрыта',1025,1026,350.00,NULL,NULL,NULL,NULL),(1026,1003,'2026-11-25 18:25:35','2026-11-25 21:25:35','Отменена',1001,NULL,130.00,NULL,NULL,NULL,NULL),(1027,1010,'2026-11-27 18:33:36','2026-11-27 20:33:36','Отменена',1001,NULL,200.00,NULL,NULL,NULL,NULL),(1028,1015,'2026-11-25 15:55:58','2026-11-25 21:55:58','Закрыта',1001,1026,250.00,'2026-11-25 16:58:54','2026-11-25 17:27:20','Повреждён','Повреждено крепление горных лыж'),(1029,1005,'2026-11-25 16:37:54','2026-11-25 22:37:54','Ожидает предоплаты',1001,NULL,150.00,NULL,NULL,NULL,NULL),(1030,1029,'2026-11-28 11:55:15','2026-11-28 17:55:15','Забронирована',1001,NULL,150.00,NULL,NULL,NULL,NULL),(1031,1030,'2026-11-28 13:10:32','2026-11-28 19:10:32','Ожидает предоплаты',1001,NULL,100.00,NULL,NULL,NULL,NULL),(1032,1032,'2026-11-28 13:55:25','2026-11-28 19:55:25','Закрыта',1034,1026,100.00,'2026-11-28 13:48:06','2026-11-28 13:48:22','Исправен',NULL);
/*!40000 ALTER TABLE `rentals` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `check_rental_start` BEFORE INSERT ON `rentals` FOR EACH ROW BEGIN
    IF NEW.starts_at < CURRENT_TIMESTAMP THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Начало аренды не может быть в прошлом';
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `check_rental_insert` BEFORE INSERT ON `rentals` FOR EACH ROW BEGIN
    UPDATE equipment
    SET hourly_rate = hourly_rate
    WHERE equipment_id = NEW.equipment_id;

    IF NOT EXISTS (
        SELECT 1 FROM equipment
        WHERE equipment_id = NEW.equipment_id
        AND technical_condition = 'Исправен'
        AND hourly_rate > 0
    ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Инвентарь неисправен или тариф не задан';
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM users
        WHERE user_id = NEW.user_id
        AND role = 'Клиент'
        AND is_active = 1
    ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Активный клиент не найден';
    END IF;

    IF NEW.ends_at <= NEW.starts_at
       OR NEW.ends_at <= CURRENT_TIMESTAMP THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Некорректный период аренды';
    END IF;

    IF EXISTS (
        SELECT 1 FROM rentals
        WHERE equipment_id = NEW.equipment_id
        AND status IN (
            'Ожидает предоплаты',
            'Забронирована',
            'Выдана'
        )
        AND (
            (starts_at < NEW.ends_at
             AND ends_at > NEW.starts_at)
            OR
            (status = 'Выдана'
             AND ends_at <= CURRENT_TIMESTAMP)
        )
    ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Инвентарь занят на выбранный период';
    END IF;

    SET NEW.hourly_rate = (
        SELECT hourly_rate FROM equipment
        WHERE equipment_id = NEW.equipment_id
    );

    SET NEW.status = 'Ожидает предоплаты';
    SET NEW.issued_at = NULL;
    SET NEW.returned_at = NULL;
    SET NEW.return_condition = NULL;
    SET NEW.damage_description = NULL;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `check_rental_update` BEFORE UPDATE ON `rentals` FOR EACH ROW BEGIN
    DECLARE rental_cost DECIMAL(10,2);

    SET rental_cost = ROUND(
        CEILING(
            TIMESTAMPDIFF(
                SECOND, NEW.starts_at, NEW.ends_at
            ) / 3600
        ) * NEW.hourly_rate, 2
    );

    IF (
        SELECT role FROM users
        WHERE login = SUBSTRING_INDEX(USER(), '@', 1)
    ) = 'Клиент'
    AND NEW.status <> OLD.status THEN

        IF NEW.status <> 'Отменена'
        OR OLD.status NOT IN (
            'Ожидает предоплаты',
            'Забронирована'
        ) THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Клиент может только отменить бронирование до выдачи';
        END IF;
    END IF;

    IF NEW.status <> OLD.status THEN
        IF NOT (
            (OLD.status = 'Ожидает предоплаты'
             AND NEW.status IN (
                 'Забронирована', 'Выдана', 'Отменена'
             ))
            OR
            (OLD.status = 'Забронирована'
             AND NEW.status IN ('Выдана', 'Отменена'))
            OR
            (OLD.status = 'Выдана'
             AND NEW.status = 'Закрыта')
        ) THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Недопустимое изменение статуса аренды';
        END IF;
    END IF;

    IF NEW.status = 'Отменена'
       AND OLD.status <> 'Отменена'
       AND EXISTS (
           SELECT 1 FROM payments
           WHERE rental_id = OLD.rental_id
           AND status = 'Ожидает'
       ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Сначала завершите обработку платежа';
    END IF;

    IF NEW.status = 'Забронирована'
       AND OLD.status <> 'Забронирована'
       AND (
           SELECT COALESCE(SUM(amount), 0)
           FROM payments
           WHERE rental_id = OLD.rental_id
           AND status = 'Оплачен'
       ) < ROUND(rental_cost / 2, 2) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Для бронирования нужна предоплата 50 процентов';
    END IF;

    IF NEW.status = 'Выдана'
       AND OLD.status <> 'Выдана' THEN

        UPDATE equipment
        SET hourly_rate = hourly_rate
        WHERE equipment_id = NEW.equipment_id;

        IF NOT EXISTS (
            SELECT 1 FROM rental_contracts
            WHERE rental_id = OLD.rental_id
            AND signed_at IS NOT NULL
        ) THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Договор не подписан';
        END IF;

        IF (
            SELECT COALESCE(SUM(amount), 0)
            FROM payments
            WHERE rental_id = OLD.rental_id
            AND status = 'Оплачен'
        ) <> rental_cost THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Аренда не оплачена полностью';
        END IF;

        IF (
            SELECT technical_condition
            FROM equipment
            WHERE equipment_id = NEW.equipment_id
        ) <> 'Исправен' THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Неисправный инвентарь выдавать нельзя';
        END IF;

        IF NEW.ends_at <= CURRENT_TIMESTAMP THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Плановый срок аренды закончился';
        END IF;

        IF EXISTS (
            SELECT 1 FROM rentals
            WHERE equipment_id = NEW.equipment_id
            AND status = 'Выдана'
            AND rental_id <> OLD.rental_id
        ) THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Инвентарь уже выдан';
        END IF;

        SET NEW.issued_at = CURRENT_TIMESTAMP;

        SET NEW.processed_by = (
            SELECT user_id FROM users
            WHERE login = SUBSTRING_INDEX(USER(), '@', 1)
        );
    END IF;

    IF NEW.status = 'Закрыта'
       AND OLD.status = 'Выдана' THEN

        IF NEW.return_condition IS NULL THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Укажите состояние возврата';
        END IF;

        SET NEW.returned_at = CURRENT_TIMESTAMP;
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `save_damaged_return` AFTER UPDATE ON `rentals` FOR EACH ROW BEGIN
    IF OLD.status = 'Выдана' AND NEW.status = 'Закрыта' AND NEW.return_condition = 'Повреждён' THEN
        UPDATE equipment SET technical_condition = 'Требует ремонта' WHERE equipment_id = NEW.equipment_id;
        INSERT INTO repairs (equipment_id, defect_description) VALUES (NEW.equipment_id, NEW.damage_description);
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `repairs`
--

DROP TABLE IF EXISTS `repairs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `repairs` (
  `repair_id` int NOT NULL AUTO_INCREMENT,
  `equipment_id` int NOT NULL,
  `defect_description` varchar(255) NOT NULL,
  `reported_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `completed_at` datetime DEFAULT NULL,
  `user_id` int DEFAULT NULL,
  `diagnosis` varchar(255) DEFAULT NULL,
  `result` varchar(255) DEFAULT NULL,
  `started_at` datetime DEFAULT NULL,
  `checked_at` datetime DEFAULT NULL,
  `status` enum('Требует ремонта','На диагностике','В ремонте','На проверке после ремонта','Завершён','Ремонт невозможен') NOT NULL DEFAULT 'Требует ремонта',
  PRIMARY KEY (`repair_id`),
  KEY `equipment_id` (`equipment_id`),
  KEY `idx_repairs_user_status` (`user_id`,`status`),
  CONSTRAINT `fk_repairs_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `repairs_ibfk_1` FOREIGN KEY (`equipment_id`) REFERENCES `equipment` (`equipment_id`),
  CONSTRAINT `chk_repairs_checked` CHECK (((`checked_at` is null) or ((`completed_at` is not null) and (`checked_at` >= `completed_at`)))),
  CONSTRAINT `chk_repairs_finished` CHECK (((`started_at` is null) or (`completed_at` is null) or (`completed_at` >= `started_at`))),
  CONSTRAINT `chk_repairs_started` CHECK (((`started_at` is null) or (`started_at` >= `reported_at`))),
  CONSTRAINT `repairs_chk_1` CHECK ((`completed_at` >= `reported_at`))
) ENGINE=InnoDB AUTO_INCREMENT=1029 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `repairs`
--

LOCK TABLES `repairs` WRITE;
/*!40000 ALTER TABLE `repairs` DISABLE KEYS */;
INSERT INTO `repairs` VALUES (1001,1023,'Порвался ремень тюбинга','2026-11-04 10:00:00','2026-11-05 12:00:00',1027,NULL,NULL,NULL,NULL,'Завершён'),(1002,1024,'Повреждено рулевое крепление','2026-11-10 11:00:00','2026-11-28 13:07:42',1027,'Ослабло крепление руля','Крепление руля затянуто. Проверка показала, что руль перестал болтаться','2026-11-28 13:07:35','2026-11-28 13:07:46','Завершён'),(1003,1025,'Трещина в ручке ледянки','2026-11-12 14:00:00',NULL,1027,'Корпус повреждён, восстановление невозможно','Списание',NULL,NULL,'Ремонт невозможен'),(1004,1001,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1005,1002,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1006,1003,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1007,1004,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1008,1005,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1009,1006,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1010,1007,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1011,1008,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1012,1009,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1013,1010,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1014,1011,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1015,1012,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1016,1013,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1017,1014,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1018,1015,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1019,1016,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1020,1017,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1021,1018,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1022,1019,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1023,1020,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1024,1021,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1025,1022,'Учебная проверка крепления','2026-10-01 09:00:00','2026-10-02 12:00:00',1027,'Износ крепления','Крепление заменено, проверка пройдена','2026-10-01 10:00:00','2026-10-02 13:00:00','Завершён'),(1026,1015,'Повреждено крепление горных лыж','2026-11-25 17:27:20','2026-11-25 17:39:22',1027,'Повреждено крепление горных лыж, требуется замена','Крепление заменено, проверка пройдена, инвентарь исправен','2026-11-25 17:39:06','2026-11-25 17:41:33','Завершён'),(1027,1001,'сдутое колесо','2026-11-28 13:02:23',NULL,NULL,NULL,NULL,NULL,NULL,'Требует ремонта'),(1028,1024,'руль болтается','2026-11-28 13:51:29','2026-11-28 13:53:02',1027,'Ослабло крепление руля','Крепление руля затянуто','2026-11-28 13:52:57','2026-11-28 13:53:06','Завершён');
/*!40000 ALTER TABLE `repairs` ENABLE KEYS */;
UNLOCK TABLES;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `check_repair_insert` BEFORE INSERT ON `repairs` FOR EACH ROW BEGIN
    UPDATE equipment SET hourly_rate = hourly_rate WHERE equipment_id = NEW.equipment_id;
    IF (SELECT technical_condition FROM equipment WHERE equipment_id = NEW.equipment_id) = 'Списан' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Инвентарь уже списан';
    END IF;
    IF EXISTS (SELECT 1 FROM repairs WHERE equipment_id = NEW.equipment_id AND status NOT IN ('Завершён','Ремонт невозможен')) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Незавершённая заявка на ремонт уже существует';
    END IF;
    IF EXISTS (SELECT 1 FROM rentals WHERE equipment_id = NEW.equipment_id AND status = 'Выдана') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Сначала оформите возврат выданного инвентаря';
    END IF;
    IF NEW.defect_description IS NULL OR TRIM(NEW.defect_description) = '' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Укажите неисправность';
    END IF;
    IF NEW.user_id IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM users WHERE user_id = NEW.user_id AND role = 'Мастер по ремонту' AND is_active = 1
    ) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Активный мастер не найден';
    END IF;
    SET NEW.status = 'Требует ремонта';
    SET NEW.reported_at = CURRENT_TIMESTAMP;
    SET NEW.started_at = NULL;
    SET NEW.completed_at = NULL;
    SET NEW.checked_at = NULL;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `mark_repair_equipment` AFTER INSERT ON `repairs` FOR EACH ROW BEGIN
    UPDATE equipment SET technical_condition = 'Требует ремонта' WHERE equipment_id = NEW.equipment_id;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `check_repair_update` BEFORE UPDATE ON `repairs` FOR EACH ROW BEGIN
    IF NEW.user_id IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM users WHERE user_id = NEW.user_id AND role = 'Мастер по ремонту' AND is_active = 1
    ) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Назначить можно только активного мастера';
    END IF;
    IF NEW.status <> OLD.status THEN
        IF NOT (
            (OLD.status = 'Требует ремонта' AND NEW.status = 'На диагностике')
            OR (OLD.status = 'На диагностике' AND NEW.status IN ('В ремонте', 'Ремонт невозможен'))
            OR (OLD.status = 'В ремонте' AND NEW.status = 'На проверке после ремонта')
            OR (OLD.status = 'На проверке после ремонта' AND NEW.status IN ('Завершён', 'На диагностике'))
        ) THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Недопустимый этап ремонта';
        END IF;
        IF NEW.user_id IS NULL THEN SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Сначала назначьте мастера'; END IF;
        IF NEW.status = 'В ремонте' THEN
            IF NEW.diagnosis IS NULL OR TRIM(NEW.diagnosis) = '' THEN SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Запишите диагностику'; END IF;
            SET NEW.started_at = COALESCE(OLD.started_at, CURRENT_TIMESTAMP);
        END IF;
        IF NEW.status = 'На проверке после ремонта' THEN SET NEW.completed_at = CURRENT_TIMESTAMP; END IF;
        IF NEW.status = 'На диагностике' THEN SET NEW.completed_at = NULL; SET NEW.checked_at = NULL; END IF;
        IF NEW.status IN ('Завершён', 'Ремонт невозможен') AND (NEW.result IS NULL OR TRIM(NEW.result) = '') THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Запишите результат ремонта';
        END IF;
        IF NEW.status = 'Завершён' THEN SET NEW.checked_at = CURRENT_TIMESTAMP; END IF;
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8mb4 */ ;
/*!50003 SET character_set_results = utf8mb4 */ ;
/*!50003 SET collation_connection  = utf8mb4_0900_ai_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
/*!50003 CREATE*/ /*!50017 DEFINER=`root`@`localhost`*/ /*!50003 TRIGGER `save_repair_state` AFTER UPDATE ON `repairs` FOR EACH ROW BEGIN
    IF NEW.status <> OLD.status THEN
        IF NEW.status = 'Завершён' THEN
            UPDATE equipment SET technical_condition = 'Исправен' WHERE equipment_id = NEW.equipment_id;
        ELSEIF NEW.status = 'Ремонт невозможен' THEN
            UPDATE equipment SET technical_condition = 'Не подлежит ремонту' WHERE equipment_id = NEW.equipment_id;
        ELSE
            UPDATE equipment SET technical_condition = NEW.status WHERE equipment_id = NEW.equipment_id;
        END IF;
    END IF;
END */;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `last_name` varchar(60) NOT NULL,
  `first_name` varchar(60) NOT NULL,
  `patronymic` varchar(60) DEFAULT NULL,
  `phone` varchar(25) DEFAULT NULL,
  `login` varchar(50) NOT NULL,
  `pwd_hash` varchar(64) DEFAULT NULL,
  `salt` varchar(64) DEFAULT NULL,
  `role` enum('Клиент','Сотрудник пункта проката','Мастер по ремонту','Администратор') NOT NULL DEFAULT 'Клиент',
  `is_active` tinyint(1) NOT NULL DEFAULT '0',
  `email` varchar(2048) DEFAULT NULL,
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `login` (`login`),
  CONSTRAINT `users_chk_1` CHECK ((char_length(trim(`login`)) >= 3)),
  CONSTRAINT `users_chk_2` CHECK ((`is_active` in (0,1))),
  CONSTRAINT `users_chk_3` CHECK (((`role` <> _utf8mb4'Клиент') or (`phone` is not null))),
  CONSTRAINT `users_chk_4` CHECK ((((`pwd_hash` is null) and (`salt` is null) and (`is_active` = 0)) or ((`pwd_hash` is not null) and (`salt` is not null) and (char_length(`pwd_hash`) = 64) and (char_length(`salt`) = 64))))
) ENGINE=InnoDB AUTO_INCREMENT=1035 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1001,'Иванов','Алексей',NULL,'+7 (000) 000-00-01','client_1001','8949828e98ee775621ea89b141fdbe70a15e0b94145b70ddad146adda633aa30','D90C720BCAD382754C3D5895855AE167CCCF4F61CD29AA3DFC2E1814E6AB68FE','Клиент',1,'SPC1:aHNscnpscEd0aHBzNXl8'),(1002,'Петров','Иван',NULL,'+70000000002','client_1002','21d51b03a021167895c964b33289875d02bdb97ce20ddf4372cb7054c3d9a986','BD704152FB1053507A165C79FA398C33BA40B2E776C8F1323309DF496CDDCDF5','Клиент',1,NULL),(1003,'Сидоров','Павел',NULL,'+70000000003','client_1003','55de92e497da18b519b74a8b39f79928a8fbf5ac8cd3aebd7493deda931067f2','31F996CFC3053C7536936FAF7AA3B17337A420AD7DAB39859BFD4DC57AD24231','Клиент',1,NULL),(1004,'Смирнов','Сергей',NULL,'+70000000004','client_1004','e83e431e81dc0dd83d6d0e5cc524030e89c8089609add642edc2fa574118075c','2973FC93E84B8E74B6238FA8834B09EB59BEDEFC87945E1F318D334B65517DE6','Клиент',1,NULL),(1005,'Кузнецов','Олег',NULL,'+70000000005','client_1005','fa98698be0eaf800d4e172480822e5bdd892880ffd6a488ee7a2fe75d334858e','DA2DF20FC26B956D369427E0F9306AE75465777EFFD224658F514D3FD78CBA4D','Клиент',1,NULL),(1006,'Соколов','Артём',NULL,'+70000000006','client_1006','cdd16189fedda368918661956f5f5fa250cbe63766b9a1f5ae642d288ceb3c0b','882B43FE0AF21E50C17AB1723CC491C1607A1FD2E03021929731E989C09D2729','Клиент',1,NULL),(1007,'Попов','Дмитрий',NULL,'+70000000007','client_1007','4e5168222cc29739e03e1f4badd3d3fec1ffafce29b83191ecd417b23eba7c92','5F842BCAD623D007263CA98287E40FF33D5720C17C9E44B754D73D063C28DBF6','Клиент',1,NULL),(1008,'Лебедев','Илья',NULL,'+70000000008','client_1008','b98ec55b7f94a4aae7e53e05545ea27717990b9e9e0ae388c7e3b28e94c1e3d0','844CE25BDE274EF046F89315D182E99433ABFE9116390722863B1ED03C60693E','Клиент',1,NULL),(1009,'Козлов','Денис',NULL,'+70000000009','client_1009','e0f8b05205f6d3e0b9ff87d84ab59f67224ed4bc08f7664c1f383d91e48c3e81','B2457FCCC112EC8973CD8C87A368C92184B7043C9DDECC140C48492D5BE705A1','Клиент',1,NULL),(1010,'Новиков','Роман',NULL,'+70000000010','client_1010','e7097397c9062656b940f90c9f1beed1dab493dfa00835dbd99b9fbb2103eb25','51624EBCEA6261CF9C32077F6B6292A65593D17849D2CB98BDA443E3760F7428','Клиент',1,NULL),(1011,'Морозов','Никита',NULL,'+70000000011','client_1011','d775d6ae97d34794f88b340cebb950bfb7a64e9d6c122f8e387f66bfa7d932ff','3159B4391A94DE5E32102FDBF93661D9CB9B3F47CE44B26F9868E626AD8EFAB5','Клиент',1,NULL),(1012,'Волков','Антон',NULL,'+70000000012','client_1012','a929ce707e6fab6370f40fc893568aac9ddba6f7a6b30412861231a60c008016','2F844D7BAF0611B05C2F7255CD4FD437D77A32E325EDC152A84805A4EBF28DB1','Клиент',1,NULL),(1013,'Егоров','Кирилл',NULL,'+70000000013','client_1013','4943c1d3721430d19ca83317af444ca092e617cd6952918032a1e3e2b9a6abcf','9749E4F3D67218BB4968A2544636E61DE68F391F909ACECF04A9C66CE5CB7F2E','Клиент',1,NULL),(1014,'Павлов','Максим',NULL,'+70000000014','client_1014','4cfb828866ce7dee18767fb0aa56be0e9fded8073fa1d78042b250dd36fc101e','63729AC8A9E8B1DD8547FADB0B1CB2FD2DBE21BCCBDE82AB9BC360E217EECCDF','Клиент',1,NULL),(1015,'Семёнов','Андрей',NULL,'+70000000015','client_1015','c4caf2f98db9e08049b29e1d897b86a5d0a22dfe2f0277addfbb82a439b67b9f','7E4F7ABCF8D8B423BC16BB9126FC2099EB5DF39A4A46C5D18A69E19BF77C0524','Клиент',1,NULL),(1016,'Голубев','Михаил',NULL,'+70000000016','client_1016','61fb3149a3ae0344f3f78e6e08e9d62097c4cf3795bcb79da212c3fc51483f12','691A2333D01A49698491EC7D1B8F30743590D815115FD23AFE907D18C0AE07C4','Клиент',1,NULL),(1017,'Виноградов','Пётр',NULL,'+70000000017','client_1017','d94efb0f6e46ba2f345012f5dd595dc1d2f3747239485a815815ec4bc37d413f','940C8D65E9D3985AB0FE7E9083BBAEC9494027B56B6733D847695B8FF27A2F20','Клиент',1,NULL),(1018,'Богданов','Глеб',NULL,'+70000000018','client_1018','8354f38c02ca45e80d3b2b788278aa3d5d3b509e86a68034567e8405a07af43c','AEB41E0E24C026DFEB849A67DADA679E9F860B59DCA13CA56771A4DC45739B02','Клиент',1,NULL),(1019,'Воробьёв','Егор',NULL,'+70000000019','client_1019','450c196b47f35cf1f0fa22f7ed17f47eab14584a251635bb354b9af297e42607','B30030DB89FA92F75304493F13FEDC17A5FB51D3DA94F2944E70B1F1985D730B','Клиент',1,NULL),(1020,'Фёдоров','Арсений',NULL,'+70000000020','client_1020','2bd4a47d1f6016338071958b29507a29d45bbdc84532e230cb24f310e2712d83','EA390FC8194617C2923F11614178C72E85A5928EB6891D2E9D7A73938D7572CD','Клиент',1,NULL),(1021,'Михайлов','Юрий',NULL,'+70000000021','client_1021','ab497d7414e841b7ffe0d43f6bd8852f1bcdeebc5db95379ecf1710c4e7c275a','7346C5EBCD95CD5942D79077F9FAE98265E132CFEA50D6163A21E72A42C2C1F9','Клиент',1,NULL),(1022,'Беляев','Виктор',NULL,'+70000000022','client_1022','00c3b26b0d072eb15e22c2cd218256b3a33d5b2a81b54c4ba7cdf582f31e8a0f','01C58C76ADF104BA7995933500884D026E519EE7ED450A3087ACD765C2625CD8','Клиент',1,NULL),(1023,'Тарасов','Владимир',NULL,'+70000000023','client_1023','79bedecd656cc75764572e84778cff02b8b6c1938a4acf9640039566a8f66942','C49DE9CA97411E209707DE0266B366F0F88CF01B9F9707AE2F6653DC67FB2A78','Клиент',1,NULL),(1024,'Белов','Владислав',NULL,'+70000000024','client_1024','f1027ec625ee6b41397e1c5e409f03fce5209a8923f7e42268e4eb607a7c6b04','8A156637614B4EED35E6F976EF164E1769BC11587276D29E0DE8F59B0B83E1C6','Клиент',1,NULL),(1025,'Комаров','Степан',NULL,'+70000000025','client_1025','1bf3787a5d5e7c23f8a7ef943da9315f96a257fee54665b25ff6431aaabf584c','6BC30EC6A6FD38C3D61C4F75187AAAEA61C6131C130434F7167FCD356FFA42F4','Клиент',1,NULL),(1026,'Орлова','Марина',NULL,NULL,'employee_1001','0ade234a58308a3d4bd3e37cd977d4ebdcab99e47803b16077a7dd4b88d0ee28','EC3258758F65B15E4353AFE756FD558867ECC9FFF25B104E0E5DEDABF95CBDEC','Сотрудник пункта проката',1,NULL),(1027,'Зайцев','Павел',NULL,'+7 (900) 123-32-12','master_01','6463e9784078f1e0cdc2843eb1d1e687d7452e1fbfd38eb9fc4f43072a0f28b7','B27A7C6C53147E7846D477F620E21AF9AA2843C16F5DB068A3D1FB7247DD6963','Мастер по ремонту',1,'SPC1:dGh6e2x5NYFocHpsfUd0aHBzNXl8'),(1028,'Крылова','Анна',NULL,NULL,'admin','21a07df2cc15740256456a250749aea9b5a350b6d4eae5952b94d990a01c7e42','A04326B2BB2EDE1A755481BB0F54D179F5CDE019DBC6D3803B0D36AF4911CBE4','Администратор',1,NULL),(1030,'Абашкина','Анна','','+7 (900) 123-45-67','client1','F832A82E38D00ECB351889DACCEEF556D412446A8446524DA6E170F1827ACFD6','313D2F3476C834F73C06F6D8CB69E53433474B1BB9E4DEC6BFC1ED68724C23B8','Клиент',1,'anna.test@gmail.co'),(1031,'Соколова','Мария','Андреевна','+7 (900) 123-45-67','sokolova_ma','43631C961A3B00586E143D9FA17967C0EB485A4336BB42887009162FCF507828','290DA49858401253AC3AF8AB18F1D6DF7BC659F77804C992D74A68BC3E462C45','Клиент',0,'SPC1:enZydnN2fWg1dGh5cGhHdGhwczV5fA=='),(1032,'Орлов','Дмитрий','Сергеевич','+7 (900) 234-56-78','orlov_ds','91BBF479312580FCF98D2314197F70BB9F90356187EB7623BC83902FCD639FE4','6A785C9FDF4728AF882C81CDD6DF88505EA07248F2FF59309C538DAB0BACF8D8','Клиент',1,'SPC1:dnlzdn01a3Rwe3mAR3RocHM1eXw='),(1033,'Лебедева','Виктория','Максимовна','+7 (900) 000-26-43','lebedeva_vi','24ADACA436FB2FB2EC11E2D40B00ED5AB142B34481DB232C9875D57076DB132A','45A87A20B18E613C7A05A199C96A92DB2B7A507544C24E9F43068DB856BF4CC7','Клиент',1,'SPC1:c2xpbGtsfWhHdGhwczV5fA=='),(1034,'Матыцина','Диана','Алексеевна','+7 (900) 232-31-34','matycina','F37653BE8FE499B370F5A6A8438047BDE5639194E4E2E303A18E1F46164E68B4','58E60F811EA3B60C871A36C5917BD2638ABA29C8A53E7EC285FDB71D96890A50','Клиент',1,'SPC1:dGh7gGpwdWhHdGhwczV5fA==');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'sportprokat'
--

--
-- Dumping routines for database 'sportprokat'
--

--
-- Final view structure for view `equipment_busy`
--

/*!50001 DROP VIEW IF EXISTS `equipment_busy`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `equipment_busy` AS select `rentals`.`equipment_id` AS `equipment_id`,`rentals`.`starts_at` AS `starts_at`,`rentals`.`ends_at` AS `ends_at`,`rentals`.`status` AS `status` from `rentals` where (`rentals`.`status` in ('Ожидает предоплаты','Забронирована','Выдана')) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `my_contracts`
--

/*!50001 DROP VIEW IF EXISTS `my_contracts`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `my_contracts` AS select `c`.`rental_id` AS `rental_id`,`c`.`contract_number` AS `contract_number`,`c`.`created_at` AS `created_at`,`c`.`signed_at` AS `signed_at` from ((`rental_contracts` `c` join `rentals` `r` on((`c`.`rental_id` = `r`.`rental_id`))) join `users` `u` on((`r`.`user_id` = `u`.`user_id`))) where ((`u`.`login` = substring_index(user(),'@',1)) and (`u`.`is_active` = 1)) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `my_payments`
--

/*!50001 DROP VIEW IF EXISTS `my_payments`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `my_payments` AS select `p`.`payment_id` AS `payment_id`,`p`.`rental_id` AS `rental_id`,`p`.`payment_type` AS `payment_type`,`p`.`amount` AS `amount`,`p`.`paid_at` AS `paid_at`,`p`.`status` AS `status`,`p`.`request_key` AS `request_key`,`p`.`processed_at` AS `processed_at` from ((`payments` `p` join `rentals` `r` on((`p`.`rental_id` = `r`.`rental_id`))) join `users` `u` on((`r`.`user_id` = `u`.`user_id`))) where ((`u`.`login` = substring_index(user(),'@',1)) and (`u`.`is_active` = 1)) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `my_profile`
--

/*!50001 DROP VIEW IF EXISTS `my_profile`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `my_profile` AS select `users`.`user_id` AS `user_id`,`users`.`login` AS `login`,`users`.`last_name` AS `last_name`,`users`.`first_name` AS `first_name`,`users`.`patronymic` AS `patronymic`,`users`.`phone` AS `phone`,`users`.`email` AS `email`,`users`.`role` AS `role` from `users` where ((`users`.`login` = substring_index(user(),'@',1)) and (`users`.`is_active` = 1)) */
/*!50002 WITH CASCADED CHECK OPTION */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `my_receipts`
--

/*!50001 DROP VIEW IF EXISTS `my_receipts`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `my_receipts` AS select `c`.`receipt_id` AS `receipt_id`,`c`.`payment_id` AS `payment_id`,`c`.`receipt_number` AS `receipt_number`,`c`.`issued_at` AS `issued_at` from (((`receipts` `c` join `payments` `p` on((`c`.`payment_id` = `p`.`payment_id`))) join `rentals` `r` on((`p`.`rental_id` = `r`.`rental_id`))) join `users` `u` on((`r`.`user_id` = `u`.`user_id`))) where ((`u`.`login` = substring_index(user(),'@',1)) and (`u`.`is_active` = 1)) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `my_rentals`
--

/*!50001 DROP VIEW IF EXISTS `my_rentals`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=MERGE */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `my_rentals` AS select `rentals`.`rental_id` AS `rental_id`,`rentals`.`equipment_id` AS `equipment_id`,`rentals`.`starts_at` AS `starts_at`,`rentals`.`ends_at` AS `ends_at`,`rentals`.`status` AS `status`,`rentals`.`user_id` AS `user_id`,`rentals`.`processed_by` AS `processed_by`,`rentals`.`hourly_rate` AS `hourly_rate`,`rentals`.`issued_at` AS `issued_at`,`rentals`.`returned_at` AS `returned_at`,`rentals`.`return_condition` AS `return_condition`,`rentals`.`damage_description` AS `damage_description` from `rentals` where (`rentals`.`user_id` = (select `users`.`user_id` from `users` where ((`users`.`login` = substring_index(user(),'@',1)) and (`users`.`is_active` = 1)))) */
/*!50002 WITH CASCADED CHECK OPTION */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `my_repairs`
--

/*!50001 DROP VIEW IF EXISTS `my_repairs`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `my_repairs` AS select `repairs`.`repair_id` AS `repair_id`,`repairs`.`equipment_id` AS `equipment_id`,`repairs`.`defect_description` AS `defect_description`,`repairs`.`reported_at` AS `reported_at`,`repairs`.`completed_at` AS `completed_at`,`repairs`.`user_id` AS `user_id`,`repairs`.`diagnosis` AS `diagnosis`,`repairs`.`result` AS `result`,`repairs`.`started_at` AS `started_at`,`repairs`.`checked_at` AS `checked_at`,`repairs`.`status` AS `status` from `repairs` where (`repairs`.`user_id` = (select `users`.`user_id` from `users` where ((`users`.`login` = substring_index(user(),'@',1)) and (`users`.`role` = 'Мастер по ремонту') and (`users`.`is_active` = 1)))) */
/*!50002 WITH CASCADED CHECK OPTION */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `public_users`
--

/*!50001 DROP VIEW IF EXISTS `public_users`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `public_users` AS select `users`.`user_id` AS `user_id`,`users`.`last_name` AS `last_name`,`users`.`first_name` AS `first_name`,`users`.`patronymic` AS `patronymic`,`users`.`phone` AS `phone`,`users`.`role` AS `role`,`users`.`is_active` AS `is_active` from `users` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-29 17:07:54
