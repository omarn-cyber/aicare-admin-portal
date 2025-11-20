#!/usr/bin/env python3
"""
Fix type conversion errors in service implementation files
"""

import re
from pathlib import Path

services_path = Path("/home/ubuntu/aicare-admin-portal/backend/src/AICare.Application/Services/Implementations")

# Patterns to fix:
# entity.Property = dto.Property; (where dto.Property is nullable but entity.Property is not)
# We need to add ?? default value

patterns = [
    # For Guid? to Guid
    (r'(\w+)\.(\w+Id)\s*=\s*dto\.(\w+Id);', r'\1.\2 = dto.\3 ?? Guid.Empty;'),
    # For int? to int  
    (r'(\w+)\.(MaxTokens|UsedTokens|Duration|StatusCode)\s*=\s*dto\.(\w+);', r'\1.\2 = dto.\3 ?? 0;'),
    # For decimal? to decimal
    (r'(\w+)\.(Temperature)\s*=\s*dto\.(\w+);', r'\1.\2 = dto.\3 ?? 0.7m;'),
]

for service_file in services_path.glob("*.cs"):
    print(f"Processing {service_file.name}...")
    
    with open(service_file, 'r') as f:
        content = f.read()
    
    original_content = content
    
    for pattern, replacement in patterns:
        content = re.sub(pattern, replacement, content)
    
    if content != original_content:
        with open(service_file, 'w') as f:
            f.write(content)
        print(f"  ✓ Fixed {service_file.name}")
    else:
        print(f"  - No changes needed for {service_file.name}")

print("\n✅ Type conversion fixes applied")
