-- Migration: Fix Users table schema to align with Clean Architecture
-- Date: 2024-11-20
-- Description: Add FirstName/LastName columns, migrate data from FullName, make FacilityId nullable

-- Step 1: Add new columns
ALTER TABLE "Users" ADD COLUMN IF NOT EXISTS "FirstName" VARCHAR(100);
ALTER TABLE "Users" ADD COLUMN IF NOT EXISTS "LastName" VARCHAR(100);

-- Step 2: Migrate data from FullName to FirstName/LastName
-- Handle cases where FullName has one word (use as FirstName)
-- Handle cases where FullName has multiple words (first word = FirstName, rest = LastName)
UPDATE "Users" 
SET 
  "FirstName" = CASE 
    WHEN POSITION(' ' IN COALESCE("FullName", '')) > 0 
    THEN SPLIT_PART("FullName", ' ', 1)
    ELSE COALESCE("FullName", 'Unknown')
  END,
  "LastName" = CASE 
    WHEN POSITION(' ' IN COALESCE("FullName", '')) > 0 
    THEN SUBSTRING("FullName" FROM POSITION(' ' IN "FullName") + 1)
    ELSE ''
  END
WHERE "FirstName" IS NULL OR "LastName" IS NULL;

-- Step 3: Make FacilityId nullable (Clean Architecture principle - domain entities shouldn't have infrastructure concerns)
ALTER TABLE "Users" ALTER COLUMN "FacilityId" DROP NOT NULL;

-- Step 4: Drop FullName column (optional - comment out if you want to keep it for backward compatibility)
-- ALTER TABLE "Users" DROP COLUMN IF EXISTS "FullName";

-- Step 5: Verify migration
SELECT 
  "Id",
  "Username",
  "Email",
  "FirstName",
  "LastName",
  "FullName",
  "FacilityId",
  "IsActive"
FROM "Users"
LIMIT 5;

-- Output summary
SELECT 
  COUNT(*) as total_users,
  COUNT("FirstName") as users_with_firstname,
  COUNT("LastName") as users_with_lastname,
  COUNT("FacilityId") as users_with_facility
FROM "Users";
