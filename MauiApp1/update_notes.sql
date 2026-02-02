-- SQL for Supabase SQL Editor
-- Complete database setup for مدونتي (My Notes App)

-- Drop existing table if you want to start fresh (CAREFUL: This deletes all data!)
-- DROP TABLE IF EXISTS public.notes CASCADE;

-- Create the notes table with all required columns
CREATE TABLE IF NOT EXISTS public.notes (
    id UUID DEFAULT gen_random_uuid() PRIMARY KEY,
    title TEXT NOT NULL,
    content TEXT DEFAULT '',
    link TEXT DEFAULT '',
    user_id UUID NOT NULL REFERENCES auth.users(id) ON DELETE CASCADE,
    is_favorite BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMPTZ DEFAULT NOW(),
    updated_at TIMESTAMPTZ DEFAULT NOW(),
    category TEXT DEFAULT 'General',
    tags TEXT DEFAULT '',
    image_path TEXT DEFAULT '',
    color TEXT DEFAULT '#1E1E1E'
);

-- Add updated_at column if it doesn't exist
ALTER TABLE notes 
ADD COLUMN IF NOT EXISTS updated_at TIMESTAMPTZ DEFAULT NOW();

-- Add category column if it doesn't exist  
ALTER TABLE notes
ADD COLUMN IF NOT EXISTS category TEXT DEFAULT 'General';

-- Add tags column if it doesn't exist
ALTER TABLE notes
ADD COLUMN IF NOT EXISTS tags TEXT DEFAULT '';

-- Add image_path column if it doesn't exist
ALTER TABLE notes
ADD COLUMN IF NOT EXISTS image_path TEXT DEFAULT '';

-- Add color column if it doesn't exist
ALTER TABLE notes
ADD COLUMN IF NOT EXISTS color TEXT DEFAULT '#1E1E1E';

-- Create indexes for better performance
CREATE INDEX IF NOT EXISTS idx_notes_category ON notes(category);
CREATE INDEX IF NOT EXISTS idx_notes_user_id ON notes(user_id);
CREATE INDEX IF NOT EXISTS idx_notes_favorite ON notes(is_favorite);

-- Update trigger to automatically update updated_at timestamp
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ language 'plpgsql';

-- Drop trigger if exists and recreate
DROP TRIGGER IF EXISTS update_notes_updated_at ON notes;

CREATE TRIGGER update_notes_updated_at
    BEFORE UPDATE ON notes
    FOR EACH ROW
    EXECUTE FUNCTION update_updated_at_column();

-- Update existing rows to have updated_at = created_at
UPDATE notes 
SET updated_at = created_at 
WHERE updated_at IS NULL;

-- Display the updated schema
SELECT column_name, data_type, column_default
FROM information_schema.columns
WHERE table_name = 'notes'
ORDER BY ordinal_position;
