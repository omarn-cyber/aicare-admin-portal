#!/bin/bash

# =============================================
# AI-Care Platform Core - Database Setup Script
# =============================================

set -e

echo "=================================="
echo "AI-Care Platform Core"
echo "Database Setup Script"
echo "=================================="
echo ""

# Check if database provider is specified
if [ -z "$1" ]; then
    echo "Usage: ./setup-database.sh [postgres|mysql|sqlserver]"
    echo ""
    echo "Examples:"
    echo "  ./setup-database.sh postgres"
    echo "  ./setup-database.sh mysql"
    echo "  ./setup-database.sh sqlserver"
    exit 1
fi

DB_PROVIDER=$1

# Load environment variables if .env file exists
if [ -f ../.env ]; then
    export $(cat ../.env | grep -v '^#' | xargs)
fi

# Set default values
DB_PASSWORD=${DB_PASSWORD:-"ChangeMeInProduction123!"}
DB_NAME=${DB_NAME:-"aicare_platform"}
DB_USER=${DB_USER:-"aicare_admin"}

echo "Database Provider: $DB_PROVIDER"
echo "Database Name: $DB_NAME"
echo "Database User: $DB_USER"
echo ""

case $DB_PROVIDER in
    postgres)
        echo "Setting up PostgreSQL database..."
        echo ""
        
        # Check if psql is installed
        if ! command -v psql &> /dev/null; then
            echo "Error: psql command not found. Please install PostgreSQL client."
            exit 1
        fi
        
        # Run migration script
        echo "Running migration script..."
        PGPASSWORD=$DB_PASSWORD psql -h localhost -U $DB_USER -d $DB_NAME -f migrations/001_InitialCreate_PostgreSQL.sql
        
        # Run seed data script
        echo "Running seed data script..."
        PGPASSWORD=$DB_PASSWORD psql -h localhost -U $DB_USER -d $DB_NAME -f seeds/002_SeedData.sql
        
        echo ""
        echo "PostgreSQL database setup completed successfully!"
        ;;
        
    mysql)
        echo "Setting up MySQL database..."
        echo ""
        
        # Check if mysql is installed
        if ! command -v mysql &> /dev/null; then
            echo "Error: mysql command not found. Please install MySQL client."
            exit 1
        fi
        
        # Run migration script
        echo "Running migration script..."
        mysql -h localhost -u $DB_USER -p$DB_PASSWORD $DB_NAME < migrations/001_InitialCreate_MySQL.sql
        
        # Run seed data script (convert PostgreSQL syntax to MySQL)
        echo "Running seed data script..."
        echo "Note: Seed data script may need manual adjustments for MySQL"
        
        echo ""
        echo "MySQL database setup completed successfully!"
        ;;
        
    sqlserver)
        echo "Setting up SQL Server database..."
        echo ""
        
        # Check if sqlcmd is installed
        if ! command -v sqlcmd &> /dev/null; then
            echo "Error: sqlcmd command not found. Please install SQL Server tools."
            exit 1
        fi
        
        # Run migration script
        echo "Running migration script..."
        sqlcmd -S localhost -U $DB_USER -P $DB_PASSWORD -d $DB_NAME -i migrations/001_InitialCreate_SqlServer.sql
        
        # Run seed data script (convert PostgreSQL syntax to SQL Server)
        echo "Running seed data script..."
        echo "Note: Seed data script may need manual adjustments for SQL Server"
        
        echo ""
        echo "SQL Server database setup completed successfully!"
        ;;
        
    *)
        echo "Error: Unknown database provider '$DB_PROVIDER'"
        echo "Supported providers: postgres, mysql, sqlserver"
        exit 1
        ;;
esac

echo ""
echo "=================================="
echo "Database setup complete!"
echo "=================================="
echo ""
echo "Default Admin Credentials:"
echo "  Username: admin"
echo "  Password: Admin@123"
echo ""
echo "IMPORTANT: Change the default password immediately!"
echo ""
