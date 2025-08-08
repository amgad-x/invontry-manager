# Inventory Management System

## Overview

The Inventory Management System is a Windows Forms application designed for efficient inventory tracking using barcode scanners. This system allows users to scan items, categorize them, track prices, and maintain a comprehensive inventory database.

## System Requirements

### Hardware Requirements

- Windows PC (Windows 7 or later)
- USB Barcode Scanner (compatible with keyboard emulation)
- Minimum 4GB RAM
- 100MB available disk space

### Software Requirements

- .NET Framework 4.8 or later
- MySQL Server 8.0 or later
- MySQL Connector/NET 8.0
- Visual Studio 2022 or later (for development)

## Installation Guide

### 1. Database Setup

1. Install MySQL Server 8.0 from the official website
2. Open MySQL Command Line Client or MySQL Workbench
3. Execute the following SQL commands to create the database and required tables:

```sql
-- Create the database
CREATE DATABASE inventoryManagerDB;
USE inventoryManagerDB;

-- Create device categories table
CREATE TABLE device_categories (
    id INT PRIMARY KEY AUTO_INCREMENT,
    category_name VARCHAR(100) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create scanned items table
CREATE TABLE scanned_items (
    id INT PRIMARY KEY AUTO_INCREMENT,
    barcode VARCHAR(100) NOT NULL,
    category_id INT,
    price DECIMAL(10,2),
    scan_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (category_id) REFERENCES device_categories(id)
);

-- Insert some sample categories
INSERT INTO device_categories (category_name) VALUES
    ('Electronics'),
    ('Books'),
    ('Office Supplies');

```

### 2. Application Setup

1. Clone the repository or extract the application files to your desired location
2. Open the solution file (`InventoryManagement.sln`) in Visual Studio
3. Install required NuGet packages:
    - MySql.Data
    - System.Windows.Forms
    - Any additional dependencies listed in the packages.config file
4. Update the database connection string in `ScanPage.cs`:
    
    ```csharp
    private string connectionString = "server=localhost;uid=YOUR_USERNAME;pwd=YOUR_PASSWORD;database=inventoryManagerDB";
    
    ```
    
5. Build the solution in Visual Studio
6. Run the application

## Using the Application

### Initial Setup

1. Launch the application
2. Verify that the "Choose the Category" dropdown is populated with categories
3. Connect your USB barcode scanner
4. Test the scanner by scanning any barcode

### Daily Operations

1. **Adding New Items**
    - Select the appropriate category from the dropdown
    - Enter the price in the "Set the Price" field
    - Scan the barcode or manually enter it in the "Start Scanning" field
    - The item will be automatically added to the database
2. **Updating Existing Items**
    - Select the item from the data grid
    - Modify the category or price as needed
    - Click the "Update" button to save changes
3. **Deleting Items**
    - Select the item from the data grid
    - Click the "Delete" button
    - Confirm the deletion when prompted

### Best Practices

1. **Barcode Scanning**
    - Hold the scanner 6-8 inches from the barcode
    - Ensure the scanning surface is well-lit
    - Verify the scanned data appears correctly in the input field
2. **Data Management**
    - Regularly verify scanned items for accuracy
    - Back up the database periodically
    - Monitor the session count for inventory tracking
3. **Troubleshooting**
    - If the scanner isn't working, check USB connection
    - For database errors, verify your connection string
    - Clear input fields using the reset function if needed

## Database Maintenance

### Regular Maintenance Tasks

1. **Backup Database**
    
    ```sql
    mysqldump -u root -p inventoryManagerDB > backup.sql
    
    ```
    
2. **Optimize Tables**
    
    ```sql
    OPTIMIZE TABLE scanned_items;
    OPTIMIZE TABLE device_categories;
    
    ```
    
3. **Check Database Status**
    
    ```sql
    SHOW TABLE STATUS FROM inventoryManagerDB;
    
    ```
    

## Security Considerations

1. **Database Security**
    - Use a strong password for MySQL
    - Regularly update the MySQL server
    - Limit database user permissions
2. **Application Security**
    - Keep the .NET Framework updated
    - Secure the connection string
    - Regular system updates

## Support and Troubleshooting

### Common Issues

1. **Database Connection Errors**
    - Verify MySQL service is running
    - Check connection string parameters
    - Confirm network connectivity
2. **Scanner Issues**
    - Verify USB connection
    - Check scanner driver installation
    - Test scanner on another application

### Getting Help

For technical support or feature requests:

- Consult the technical documentation for detailed information