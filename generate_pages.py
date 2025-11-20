#!/usr/bin/env python3
"""
Generate complete CRUD pages for the AI-Care Global Admin Portal
Following the established pattern from Facilities.tsx
"""

import os

# Page configurations
PAGES = {
    "Roles": {
        "path": "client/src/pages/users/Roles.tsx",
        "entity": "Role",
        "entityLower": "role",
        "entityPlural": "roles",
        "icon": "Shield",
        "fields": [
            {"name": "roleName", "label": "Role Name", "type": "text", "required": True},
            {"name": "description", "label": "Description", "type": "textarea", "required": False},
        ],
        "tableColumns": ["roleName", "description"],
        "idField": "roleId",
        "apiCategory": "roles",
    },
    "Users": {
        "path": "client/src/pages/users/Users.tsx",
        "entity": "User",
        "entityLower": "user",
        "entityPlural": "users",
        "icon": "Users",
        "fields": [
            {"name": "username", "label": "Username", "type": "text", "required": True},
            {"name": "email", "label": "Email", "type": "email", "required": True},
            {"name": "fullName", "label": "Full Name", "type": "text", "required": True},
        ],
        "tableColumns": ["username", "email", "fullName"],
        "idField": "userId",
        "apiCategory": "users",
    },
    "ApiDefinitions": {
        "path": "client/src/pages/uil/ApiDefinitions.tsx",
        "entity": "ApiDefinition",
        "entityLower": "apiDefinition",
        "entityPlural": "apiDefinitions",
        "icon": "Database",
        "fields": [
            {"name": "name", "label": "Name", "type": "text", "required": True},
            {"name": "category", "label": "Category", "type": "text", "required": True},
            {"name": "method", "label": "Method", "type": "select", "options": ["GET", "POST", "PUT", "DELETE"], "required": True},
            {"name": "baseUrl", "label": "Base URL", "type": "text", "required": True},
            {"name": "pathTemplate", "label": "Path Template", "type": "text", "required": True},
        ],
        "tableColumns": ["name", "category", "method", "baseUrl"],
        "idField": "apiId",
        "apiCategory": "apiDefinitions",
    },
    "IntegrationProfiles": {
        "path": "client/src/pages/uil/IntegrationProfiles.tsx",
        "entity": "IntegrationProfile",
        "entityLower": "integrationProfile",
        "entityPlural": "integrationProfiles",
        "icon": "Link",
        "fields": [
            {"name": "actionType", "label": "Action Type", "type": "text", "required": True},
            {"name": "isActive", "label": "Active", "type": "switch", "required": False},
        ],
        "tableColumns": ["actionType", "isActive"],
        "idField": "profileId",
        "apiCategory": "integrationProfiles",
    },
    "Prompts": {
        "path": "client/src/pages/ace/Prompts.tsx",
        "entity": "Prompt",
        "entityLower": "prompt",
        "entityPlural": "prompts",
        "icon": "FileText",
        "fields": [
            {"name": "name", "label": "Name", "type": "text", "required": True},
            {"name": "description", "label": "Description", "type": "textarea", "required": False},
            {"name": "language", "label": "Language", "type": "text", "required": True},
        ],
        "tableColumns": ["name", "description", "language"],
        "idField": "promptId",
        "apiCategory": "prompts",
    },
    "Tools": {
        "path": "client/src/pages/ace/Tools.tsx",
        "entity": "Tool",
        "entityLower": "tool",
        "entityPlural": "tools",
        "icon": "Wrench",
        "fields": [
            {"name": "name", "label": "Name", "type": "text", "required": True},
            {"name": "description", "label": "Description", "type": "textarea", "required": False},
        ],
        "tableColumns": ["name", "description"],
        "idField": "toolId",
        "apiCategory": "tools",
    },
    "Workflows": {
        "path": "client/src/pages/ace/Workflows.tsx",
        "entity": "Workflow",
        "entityLower": "workflow",
        "entityPlural": "workflows",
        "icon": "Workflow",
        "fields": [
            {"name": "code", "label": "Code", "type": "text", "required": True},
            {"name": "name", "label": "Name", "type": "text", "required": True},
            {"name": "description", "label": "Description", "type": "textarea", "required": False},
        ],
        "tableColumns": ["code", "name", "description"],
        "idField": "workflowId",
        "apiCategory": "workflows",
    },
    "WorkflowAssignments": {
        "path": "client/src/pages/WorkflowAssignments.tsx",
        "entity": "WorkflowAssignment",
        "entityLower": "workflowAssignment",
        "entityPlural": "workflowAssignments",
        "icon": "Shield",
        "fields": [
            {"name": "isActive", "label": "Active", "type": "switch", "required": False},
        ],
        "tableColumns": ["isActive"],
        "idField": "assignmentId",
        "apiCategory": "workflowAssignments",
    },
    "AuditLogs": {
        "path": "client/src/pages/AuditLogs.tsx",
        "entity": "AuditLog",
        "entityLower": "auditLog",
        "entityPlural": "auditLogs",
        "icon": "Activity",
        "fields": [],  # Read-only
        "tableColumns": ["timestamp", "userId", "actionType", "status"],
        "idField": "auditId",
        "apiCategory": "auditLogs",
        "readOnly": True,
    },
}

def generate_crud_page(config):
    """Generate a complete CRUD page based on configuration"""
    
    entity = config["entity"]
    entity_lower = config["entityLower"]
    entity_plural = config["entityPlural"]
    icon = config["icon"]
    fields = config["fields"]
    table_columns = config["tableColumns"]
    id_field = config["idField"]
    api_category = config["apiCategory"]
    read_only = config.get("readOnly", False)
    
    # Generate imports
    imports = f'''import DashboardLayout from "@/components/DashboardLayout";
import {{ Card, CardContent }} from "@/components/ui/card";
import {{ Button }} from "@/components/ui/button";
import {{
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
}} from "@/components/ui/table";
import {{ useEffect, useState }} from "react";
import {{ api }} from "@/lib/api";
import {{ Plus, Pencil, Trash2, {icon} }} from "lucide-react";
import {{ toast }} from "sonner";
import LoadingSkeleton from "@/components/LoadingSkeleton";
import EmptyState from "@/components/EmptyState";
import {{ Badge }} from "@/components/ui/badge";'''
    
    if not read_only:
        imports += '''
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { Switch } from "@/components/ui/switch";
import ConfirmDialog from "@/components/ConfirmDialog";'''
    
    # Generate interface
    interface_fields = "\n".join([
        f"  {field['name']}: {('boolean' if field['type'] == 'switch' else 'string')};"
        for field in fields
    ])
    
    interface = f'''
interface {entity} {{
  {id_field}: {'string' if id_field.endswith('Id') and id_field != 'userId' and id_field != 'roleId' and id_field != 'facilityId' else 'number'};
{interface_fields}
}}'''
    
    # Generate state
    state = f'''  const [data, setData] = useState<{entity}[]>([]);
  const [loading, setLoading] = useState(true);'''
    
    if not read_only:
        state += f'''
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editing{entity}, setEditing{entity}] = useState<{entity} | null>(null);
  const [deleting{entity}, setDeleting{entity}] = useState<{entity} | null>(null);'''
        
        # Generate form data
        form_fields = ",\n    ".join([
            f"{field['name']}: \"\""  if field['type'] != 'switch' else f"{field['name']}: true"
            for field in fields
        ])
        state += f'''
  const [formData, setFormData] = useState({{
    {form_fields}
  }});'''
    
    # Generate load function
    load_fn = f'''  const loadData = async () => {{
    try {{
      const response = await api.{api_category}.getAll();
      setData(response.data);
    }} catch (error) {{
      console.error("Failed to load {entity_plural}:", error);
      toast.error("Failed to load {entity_plural}");
    }} finally {{
      setLoading(false);
    }}
  }};'''
    
    # Generate CRUD handlers (if not read-only)
    crud_handlers = ""
    if not read_only:
        crud_handlers = f'''
  const handleCreate = () => {{
    setEditing{entity}(null);
    setFormData({{ {form_fields} }});
    setDialogOpen(true);
  }};

  const handleEdit = (item: {entity}) => {{
    setEditing{entity}(item);
    setFormData({{
      {",\n      ".join([f"{field['name']}: item.{field['name']} || \"\"" if field['type'] != 'switch' else f"{field['name']}: item.{field['name']}" for field in fields])}
    }});
    setDialogOpen(true);
  }};

  const handleDelete = (item: {entity}) => {{
    setDeleting{entity}(item);
    setDeleteDialogOpen(true);
  }};

  const handleSubmit = async () => {{
    try {{
      if (editing{entity}) {{
        await api.{api_category}.update(editing{entity}.{id_field}, formData);
        toast.success("{entity} updated successfully");
      }} else {{
        await api.{api_category}.create(formData);
        toast.success("{entity} created successfully");
      }}
      setDialogOpen(false);
      loadData();
    }} catch (error) {{
      console.error("Error saving {entity_lower}:", error);
      toast.error("Failed to save {entity_lower}");
    }}
  }};

  const confirmDelete = async () => {{
    if (!deleting{entity}) return;
    try {{
      await api.{api_category}.delete(deleting{entity}.{id_field});
      toast.success("{entity} deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    }} catch (error) {{
      console.error("Error deleting {entity_lower}:", error);
      toast.error("Failed to delete {entity_lower}");
    }}
  }};'''
    
    # Generate table rows
    table_cells = "\n                      ".join([
        f"<TableCell className=\"font-medium\">{{item.{col}}}</TableCell>"
        if col == table_columns[0]
        else f"<TableCell className=\"text-muted-foreground\">{{item.{col} || \"\u2014\"}}</TableCell>"
        for col in table_columns
    ])
    
    # Generate table headers
    table_headers = "\n                    ".join([
        f"<TableHead>{col.replace('_', ' ').title()}</TableHead>"
        for col in table_columns
    ])
    
    # Generate action buttons
    action_buttons = ""
    if not read_only:
        action_buttons = '''<TableCell className="text-right">
                        <Button
                          variant="ghost"
                          size="sm"
                          onClick={() => handleEdit(item)}
                        >
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button
                          variant="ghost"
                          size="sm"
                          onClick={() => handleDelete(item)}
                        >
                          <Trash2 className="h-4 w-4" />
                        </Button>
                      </TableCell>'''
    
    # Generate form fields
    form_fields_jsx = ""
    if not read_only:
        for field in fields:
            if field['type'] == 'text' or field['type'] == 'email':
                form_fields_jsx += f'''
            <div className="space-y-2">
              <Label htmlFor="{field['name']}">{field['label']}{' *' if field.get('required') else ''}</Label>
              <Input
                id="{field['name']}"
                type="{field['type']}"
                value={{formData.{field['name']}}}
                onChange={{(e) => setFormData({{ ...formData, {field['name']}: e.target.value }})}}
                placeholder="Enter {field['label'].lower()}"
              />
            </div>'''
            elif field['type'] == 'textarea':
                form_fields_jsx += f'''
            <div className="space-y-2">
              <Label htmlFor="{field['name']}">{field['label']}</Label>
              <Textarea
                id="{field['name']}"
                value={{formData.{field['name']}}}
                onChange={{(e) => setFormData({{ ...formData, {field['name']}: e.target.value }})}}
                placeholder="Enter {field['label'].lower()}"
                rows={{3}}
              />
            </div>'''
            elif field['type'] == 'switch':
                form_fields_jsx += f'''
            <div className="flex items-center space-x-2">
              <Switch
                id="{field['name']}"
                checked={{formData.{field['name']}}}
                onCheckedChange={{(checked) => setFormData({{ ...formData, {field['name']}: checked }})}}
              />
              <Label htmlFor="{field['name']}">{field['label']}</Label>
            </div>'''
            elif field['type'] == 'select':
                options = field.get('options', [])
                options_jsx = "\n                ".join([f'<option value="{opt}">{opt}</option>' for opt in options])
                form_fields_jsx += f'''
            <div className="space-y-2">
              <Label htmlFor="{field['name']}">{field['label']}{' *' if field.get('required') else ''}</Label>
              <select
                id="{field['name']}"
                value={{formData.{field['name']}}}
                onChange={{(e) => setFormData({{ ...formData, {field['name']}: e.target.value }})}}
                className="flex h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm"
              >
                <option value="">Select {field['label'].lower()}</option>
                {options_jsx}
              </select>
            </div>'''
    
    # Generate dialog
    dialog_jsx = ""
    if not read_only:
        first_required_field = next((f['name'] for f in fields if f.get('required')), 'name')
        dialog_jsx = f'''
      <Dialog open={{dialogOpen}} onOpenChange={{setDialogOpen}}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>
              {{editing{entity} ? "Edit {entity}" : "Create {entity}"}}
            </DialogTitle>
            <DialogDescription>
              {{editing{entity}
                ? "Update the {entity_lower} details below"
                : "Enter the details for the new {entity_lower}"}}
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">{form_fields_jsx}
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={{() => setDialogOpen(false)}}>
              Cancel
            </Button>
            <Button onClick={{handleSubmit}} disabled={{!formData.{first_required_field}.trim()}}>
              {{editing{entity} ? "Update" : "Create"}}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={{deleteDialogOpen}}
        onOpenChange={{setDeleteDialogOpen}}
        title="Delete {entity}"
        description={{`Are you sure you want to delete this {entity_lower}? This action cannot be undone.`}}
        onConfirm={{confirmDelete}}
        confirmText="Delete"
        variant="destructive"
      />'''
    
    # Assemble the complete component
    component = f'''{imports}

{interface}

export default function {entity.replace('Definition', 'Definitions').replace('Profile', 'Profiles').replace('Assignment', 'Assignments').replace('Log', 'Logs')}() {{
{state}

  useEffect(() => {{
    loadData();
  }}, []);

{load_fn}
{crud_handlers}

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">{entity.replace('Definition', 'Definitions').replace('Profile', 'Profiles').replace('Assignment', 'Assignments').replace('Log', 'Logs')}</h1>
            <p className="text-muted-foreground mt-1">
              Manage {entity_plural} in the system
            </p>
          </div>
          {'' if read_only else f'''<Button onClick={{handleCreate}}>
            <Plus className="h-4 w-4 mr-2" />
            Add {entity}
          </Button>'''}
        </div>

        <Card>
          <CardContent className="p-6">
            {{loading ? (
              <LoadingSkeleton rows={{5}} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={{{icon}}}
                title="No {entity_plural} found"
                description="{'View audit logs as they are generated' if read_only else f'Get started by creating your first {entity_lower}'}"
                {'' if read_only else f'''action={{
                  <Button onClick={{handleCreate}}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add {entity}
                  </Button>
                }}'''}
              />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    {table_headers}
                    {'' if read_only else '<TableHead className="text-right">Actions</TableHead>'}
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {{data.map((item) => (
                    <TableRow key={{item.{id_field}}}>
                      {table_cells}
                      {action_buttons}
                    </TableRow>
                  ))}}
                </TableBody>
              </Table>
            )}}
          </CardContent>
        </Card>
      </div>
{dialog_jsx}
    </DashboardLayout>
  );
}}
'''
    
    return component

# Generate all pages
for page_name, config in PAGES.items():
    print(f"Generating {page_name}...")
    code = generate_crud_page(config)
    
    # Write to file
    file_path = config["path"]
    os.makedirs(os.path.dirname(file_path), exist_ok=True)
    
    with open(file_path, 'w') as f:
        f.write(code)
    
    print(f"  ✓ Created {file_path}")

print("\n✅ All pages generated successfully!")
