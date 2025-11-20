#!/usr/bin/env python3
"""
Generate EF Core entity configurations based on actual entity properties
"""

import os
import re
from pathlib import Path

# Entity definitions
ENTITIES = [
    "Facility", "User", "Role", "UserRoleAssignment",
    "ApiDefinition", "IntegrationProfile", "FieldMapping",
    "Prompt", "Tool", "Workflow", "WorkflowAssignment",
    "AuditLog", "IntegrationLog", "AIProvider", "AIQuota", "TokenUsageLog"
]

def parse_entity_properties(entity_path):
    """Parse entity file and extract properties"""
    with open(entity_path, 'r') as f:
        content = f.read()
    
    properties = []
    # Match property declarations
    pattern = r'public\s+(\w+\??)\s+(\w+)\s*{\s*get;\s*set;\s*}(?:\s*=\s*([^;]+);)?'
    matches = re.findall(pattern, content)
    
    for match in matches:
        prop_type, prop_name, default_value = match
        properties.append({
            'type': prop_type.strip(),
            'name': prop_name.strip(),
            'has_default': bool(default_value)
        })
    
    return properties

def generate_configuration(entity_name, properties):
    """Generate EF Core configuration class"""
    
    # Find primary key and external ID
    pk_prop = next((p for p in properties if p['name'] == 'Id'), None)
    external_id_prop = next((p for p in properties if p['name'].endswith('Id') and p['name'] != 'Id' and 'Guid' in p['type']), None)
    
    config = f"""using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class {entity_name}Configuration : IEntityTypeConfiguration<{entity_name}>
{{
    public void Configure(EntityTypeBuilder<{entity_name}> builder)
    {{
        builder.ToTable(\"{entity_name}s\");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();
"""
    
    # Add external ID unique index if exists
    if external_id_prop:
        config += f"""
        // External identifier
        builder.HasIndex(e => e.{external_id_prop['name']}).IsUnique();
        builder.Property(e => e.{external_id_prop['name']}).IsRequired();
"""
    
    # Configure other properties
    for prop in properties:
        if prop['name'] in ['Id', external_id_prop['name'] if external_id_prop else None]:
            continue
            
        prop_type = prop['type'].replace('?', '')
        is_nullable = '?' in prop['type']
        
        if prop_type == 'string':
            if is_nullable:
                config += f"\n        builder.Property(e => e.{prop['name']});"
            else:
                config += f"\n        builder.Property(e => e.{prop['name']}).IsRequired().HasMaxLength(500);"
        elif prop_type in ['DateTime', 'bool', 'int', 'long', 'decimal', 'Guid']:
            if is_nullable:
                config += f"\n        builder.Property(e => e.{prop['name']});"
            else:
                config += f"\n        builder.Property(e => e.{prop['name']}).IsRequired();"
        elif 'enum' in prop_type.lower() or prop_type in ['HttpMethod', 'AuthType', 'AuditActionType']:
            config += f"\n        builder.Property(e => e.{prop['name']}).IsRequired();"
    
    config += """
    }
}
"""
    
    return config

def main():
    # Paths
    domain_path = Path("/home/ubuntu/aicare-admin-portal/backend/src/AICare.Domain/Entities")
    config_path = Path("/home/ubuntu/aicare-admin-portal/backend/src/AICare.Infrastructure/Data/Configurations")
    config_path.mkdir(parents=True, exist_ok=True)
    
    for entity in ENTITIES:
        entity_file = domain_path / f"{entity}.cs"
        
        if not entity_file.exists():
            print(f"Warning: {entity_file} not found, skipping...")
            continue
        
        print(f"Generating configuration for {entity}...")
        
        # Parse entity
        properties = parse_entity_properties(entity_file)
        
        # Generate configuration
        config_content = generate_configuration(entity, properties)
        
        # Write configuration file
        config_file = config_path / f"{entity}Configuration.cs"
        with open(config_file, 'w') as f:
            f.write(config_content)
        
        print(f"  ✓ Created {config_file.name}")
    
    print(f"\n✅ Generated {len(ENTITIES)} configuration files")

if __name__ == "__main__":
    main()
