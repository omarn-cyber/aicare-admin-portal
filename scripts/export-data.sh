#!/bin/bash

# ============================================================================
# AI-Care Platform - Database Export Script
# ============================================================================
# This script exports the current database to a SQL file for backup/migration
#
# Usage:
#   ./scripts/export-data.sh
#
# Output:
#   backups/aicare-platform-YYYYMMDD-HHMMSS.sql
# ============================================================================

# Configuration
DB_HOST="${DB_HOST:-localhost}"
DB_PORT="${DB_PORT:-5432}"
DB_NAME="${DB_NAME:-aicare_platform}"
DB_USER="${DB_USER:-aicare_user}"
DB_PASSWORD="${DB_PASSWORD:-aicare_secure_2024}"

# Create backups directory if it doesn't exist
BACKUP_DIR="$(dirname "$0")/../backups"
mkdir -p "$BACKUP_DIR"

# Generate timestamp for backup filename
TIMESTAMP=$(date +"%Y%m%d-%H%M%S")
BACKUP_FILE="$BACKUP_DIR/aicare-platform-$TIMESTAMP.sql"

echo "============================================================================"
echo "AI-Care Platform - Database Export"
echo "============================================================================"
echo "Database: $DB_NAME"
echo "Host: $DB_HOST:$DB_PORT"
echo "User: $DB_USER"
echo "Output: $BACKUP_FILE"
echo "============================================================================"

# Export database using pg_dump
export PGPASSWORD="$DB_PASSWORD"

pg_dump \
  -h "$DB_HOST" \
  -p "$DB_PORT" \
  -U "$DB_USER" \
  -d "$DB_NAME" \
  --no-owner \
  --no-acl \
  --clean \
  --if-exists \
  --verbose \
  > "$BACKUP_FILE" 2>&1

# Check if export was successful
if [ $? -eq 0 ]; then
    echo ""
    echo "✅ Database exported successfully!"
    echo "📄 Backup file: $BACKUP_FILE"
    echo "📊 File size: $(du -h "$BACKUP_FILE" | cut -f1)"
    echo ""
    echo "To import this backup:"
    echo "  ./scripts/import-data.sh $BACKUP_FILE"
else
    echo ""
    echo "❌ Database export failed!"
    echo "Check the error messages above for details."
    exit 1
fi

# Unset password
unset PGPASSWORD

echo "============================================================================"
