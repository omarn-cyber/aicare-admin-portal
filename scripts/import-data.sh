#!/bin/bash

# ============================================================================
# AI-Care Platform - Database Import Script
# ============================================================================
# This script imports a SQL backup file into the database
#
# Usage:
#   ./scripts/import-data.sh <backup-file.sql>
#
# Example:
#   ./scripts/import-data.sh backups/aicare-platform-20231120-143000.sql
# ============================================================================

# Check if backup file is provided
if [ -z "$1" ]; then
    echo "❌ Error: No backup file specified"
    echo ""
    echo "Usage: ./scripts/import-data.sh <backup-file.sql>"
    echo ""
    echo "Example:"
    echo "  ./scripts/import-data.sh backups/aicare-platform-20231120-143000.sql"
    exit 1
fi

BACKUP_FILE="$1"

# Check if backup file exists
if [ ! -f "$BACKUP_FILE" ]; then
    echo "❌ Error: Backup file not found: $BACKUP_FILE"
    exit 1
fi

# Configuration
DB_HOST="${DB_HOST:-localhost}"
DB_PORT="${DB_PORT:-5432}"
DB_NAME="${DB_NAME:-aicare_platform}"
DB_USER="${DB_USER:-aicare_user}"
DB_PASSWORD="${DB_PASSWORD:-aicare_secure_2024}"

echo "============================================================================"
echo "AI-Care Platform - Database Import"
echo "============================================================================"
echo "Database: $DB_NAME"
echo "Host: $DB_HOST:$DB_PORT"
echo "User: $DB_USER"
echo "Backup file: $BACKUP_FILE"
echo "File size: $(du -h "$BACKUP_FILE" | cut -f1)"
echo "============================================================================"
echo ""
echo "⚠️  WARNING: This will REPLACE all existing data in the database!"
echo ""
read -p "Are you sure you want to continue? (yes/no): " confirm

if [ "$confirm" != "yes" ]; then
    echo "❌ Import cancelled."
    exit 0
fi

echo ""
echo "Importing database..."

# Import database using psql
export PGPASSWORD="$DB_PASSWORD"

psql \
  -h "$DB_HOST" \
  -p "$DB_PORT" \
  -U "$DB_USER" \
  -d "$DB_NAME" \
  -f "$BACKUP_FILE" \
  --quiet

# Check if import was successful
if [ $? -eq 0 ]; then
    echo ""
    echo "✅ Database imported successfully!"
    echo ""
    echo "You can now login with:"
    echo "  Email: admin@aicare.sa"
    echo "  Password: Admin@123"
else
    echo ""
    echo "❌ Database import failed!"
    echo "Check the error messages above for details."
    exit 1
fi

# Unset password
unset PGPASSWORD

echo "============================================================================"
