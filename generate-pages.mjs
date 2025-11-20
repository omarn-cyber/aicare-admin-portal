import fs from 'fs';
import path from 'path';

const pages = [
  {
    name: 'Facilities',
    path: 'client/src/pages/users/Facilities.tsx',
    entity: 'Facility',
    entityPlural: 'facilities',
    icon: 'Building2',
    idField: 'facilityId',
    apiEndpoint: 'facilities',
    fields: [
      { name: 'name', label: 'Name', type: 'text', required: true },
      { name: 'location', label: 'Location', type: 'text', required: false },
      { name: 'contactEmail', label: 'Contact Email', type: 'email', required: false },
      { name: 'isActive', label: 'Active', type: 'switch', required: false }
    ],
    tableColumns: ['name', 'location', 'contactEmail', 'isActive'],
    description: 'Manage healthcare facilities in the system'
  },
  {
    name: 'Roles',
    path: 'client/src/pages/users/Roles.tsx',
    entity: 'Role',
    entityPlural: 'roles',
    icon: 'Shield',
    idField: 'roleId',
    apiEndpoint: 'roles',
    fields: [
      { name: 'name', label: 'Name', type: 'text', required: true },
      { name: 'description', label: 'Description', type: 'textarea', required: false }
    ],
    tableColumns: ['name', 'description'],
    description: 'Manage user roles and permissions'
  },
  {
    name: 'Users',
    path: 'client/src/pages/users/Users.tsx',
    entity: 'User',
    entityPlural: 'users',
    icon: 'Users',
    idField: 'userId',
    apiEndpoint: 'users',
    fields: [
      { name: 'username', label: 'Username', type: 'text', required: true },
      { name: 'email', label: 'Email', type: 'email', required: true },
      { name: 'fullName', label: 'Full Name', type: 'text', required: true },
      { name: 'isActive', label: 'Active', type: 'switch', required: false }
    ],
    tableColumns: ['username', 'email', 'fullName', 'isActive'],
    description: 'Manage system users and their accounts'
  },
  {
    name: 'ApiDefinitions',
    path: 'client/src/pages/uil/ApiDefinitions.tsx',
    entity: 'ApiDefinition',
    entityPlural: 'apiDefinitions',
    icon: 'Database',
    idField: 'apiId',
    apiEndpoint: 'apiDefinitions',
    fields: [
      { name: 'name', label: 'Name', type: 'text', required: true },
      { name: 'category', label: 'Category', type: 'text', required: true },
      { name: 'method', label: 'Method', type: 'select', options: ['GET', 'POST', 'PUT', 'DELETE'], required: true },
      { name: 'baseUrl', label: 'Base URL', type: 'text', required: true },
      { name: 'pathTemplate', label: 'Path Template', type: 'text', required: false }
    ],
    tableColumns: ['name', 'category', 'method', 'baseUrl'],
    description: 'Manage API definitions for external integrations'
  },
  {
    name: 'IntegrationProfiles',
    path: 'client/src/pages/uil/IntegrationProfiles.tsx',
    entity: 'IntegrationProfile',
    entityPlural: 'integrationProfiles',
    icon: 'Link',
    idField: 'profileId',
    apiEndpoint: 'integrationProfiles',
    fields: [
      { name: 'actionType', label: 'Action Type', type: 'text', required: true },
      { name: 'dataType', label: 'Data Type', type: 'text', required: false },
      { name: 'isActive', label: 'Active', type: 'switch', required: false }
    ],
    tableColumns: ['actionType', 'dataType', 'isActive'],
    description: 'Manage facility-specific integration profiles'
  },
  {
    name: 'Prompts',
    path: 'client/src/pages/ace/Prompts.tsx',
    entity: 'Prompt',
    entityPlural: 'prompts',
    icon: 'FileText',
    idField: 'promptId',
    apiEndpoint: 'prompts',
    fields: [
      { name: 'name', label: 'Name', type: 'text', required: true },
      { name: 'description', label: 'Description', type: 'textarea', required: false },
      { name: 'language', label: 'Language', type: 'text', required: true }
    ],
    tableColumns: ['name', 'description', 'language'],
    description: 'Manage AI prompts in the ACE Registry'
  },
  {
    name: 'Tools',
    path: 'client/src/pages/ace/Tools.tsx',
    entity: 'Tool',
    entityPlural: 'tools',
    icon: 'Wrench',
    idField: 'toolId',
    apiEndpoint: 'tools',
    fields: [
      { name: 'name', label: 'Name', type: 'text', required: true },
      { name: 'description', label: 'Description', type: 'textarea', required: false }
    ],
    tableColumns: ['name', 'description'],
    description: 'Manage reusable tools in the ACE Registry'
  },
  {
    name: 'Workflows',
    path: 'client/src/pages/ace/Workflows.tsx',
    entity: 'Workflow',
    entityPlural: 'workflows',
    icon: 'Workflow',
    idField: 'workflowId',
    apiEndpoint: 'workflows',
    fields: [
      { name: 'code', label: 'Code', type: 'text', required: true },
      { name: 'name', label: 'Name', type: 'text', required: true },
      { name: 'description', label: 'Description', type: 'textarea', required: false }
    ],
    tableColumns: ['code', 'name', 'description'],
    description: 'Manage workflows in the ACE Registry'
  },
  {
    name: 'WorkflowAssignments',
    path: 'client/src/pages/WorkflowAssignments.tsx',
    entity: 'WorkflowAssignment',
    entityPlural: 'workflowAssignments',
    icon: 'Shield',
    idField: 'assignmentId',
    apiEndpoint: 'workflowAssignments',
    fields: [
      { name: 'isActive', label: 'Active', type: 'switch', required: false }
    ],
    tableColumns: ['isActive'],
    description: 'Manage workflow access assignments'
  },
  {
    name: 'AuditLogs',
    path: 'client/src/pages/AuditLogs.tsx',
    entity: 'AuditLog',
    entityPlural: 'auditLogs',
    icon: 'Activity',
    idField: 'auditId',
    apiEndpoint: 'auditLogs',
    fields: [],
    tableColumns: ['timestamp', 'userId', 'actionType', 'status'],
    description: 'View system audit logs',
    readOnly: true
  }
];

function generatePage(config) {
  const { name, entity, entityPlural, icon, idField, apiEndpoint, fields, tableColumns, description, readOnly } = config;
  
  const entityLower = entity.charAt(0).toLowerCase() + entity.slice(1);
  const firstRequiredField = fields.find(f => f.required)?.name || 'name';
  
  // Generate interface
  const interfaceFields = fields.map(f => {
    const type = f.type === 'switch' ? 'boolean' : 'string';
    return `  ${f.name}: ${type};`;
  }).join('\n');
  
  // Generate form data initial state
  const formDataInit = fields.map(f => {
    const value = f.type === 'switch' ? 'true' : '""';
    return `    ${f.name}: ${value}`;
  }).join(',\n');
  
  // Generate form fields JSX
  const formFieldsJSX = fields.map(f => {
    if (f.type === 'text' || f.type === 'email') {
      return `            <div className="space-y-2">
              <Label htmlFor="${f.name}">${f.label}${f.required ? ' *' : ''}</Label>
              <Input
                id="${f.name}"
                type="${f.type}"
                value={formData.${f.name}}
                onChange={(e) => setFormData({ ...formData, ${f.name}: e.target.value })}
                placeholder="Enter ${f.label.toLowerCase()}"
              />
            </div>`;
    } else if (f.type === 'textarea') {
      return `            <div className="space-y-2">
              <Label htmlFor="${f.name}">${f.label}</Label>
              <Textarea
                id="${f.name}"
                value={formData.${f.name}}
                onChange={(e) => setFormData({ ...formData, ${f.name}: e.target.value })}
                placeholder="Enter ${f.label.toLowerCase()}"
                rows={3}
              />
            </div>`;
    } else if (f.type === 'switch') {
      return `            <div className="flex items-center space-x-2">
              <Switch
                id="${f.name}"
                checked={formData.${f.name}}
                onCheckedChange={(checked) => setFormData({ ...formData, ${f.name}: checked })}
              />
              <Label htmlFor="${f.name}">${f.label}</Label>
            </div>`;
    } else if (f.type === 'select') {
      const options = f.options.map(opt => `                <option value="${opt}">${opt}</option>`).join('\n');
      return `            <div className="space-y-2">
              <Label htmlFor="${f.name}">${f.label}${f.required ? ' *' : ''}</Label>
              <select
                id="${f.name}"
                value={formData.${f.name}}
                onChange={(e) => setFormData({ ...formData, ${f.name}: e.target.value })}
                className="flex h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm"
              >
                <option value="">Select ${f.label.toLowerCase()}</option>
${options}
              </select>
            </div>`;
    }
  }).join('\n');
  
  // Generate table headers
  const tableHeaders = tableColumns.map(col => 
    `                    <TableHead>${col.charAt(0).toUpperCase() + col.slice(1).replace(/([A-Z])/g, ' $1')}</TableHead>`
  ).join('\n');
  
  // Generate table cells
  const tableCells = tableColumns.map((col, idx) => {
    const className = idx === 0 ? 'font-medium' : 'text-muted-foreground';
    if (col === 'isActive') {
      return `                      <TableCell>
                        <Badge variant={item.${col} ? "default" : "secondary"}>
                          {item.${col} ? "Active" : "Inactive"}
                        </Badge>
                      </TableCell>`;
    }
    return `                      <TableCell className="${className}">{item.${col} || "\u2014"}</TableCell>`;
  }).join('\n');
  
  // Generate form data mapping for edit
  const formDataMapping = fields.map(f => {
    if (f.type === 'switch') {
      return `      ${f.name}: item.${f.name}`;
    }
    return `      ${f.name}: item.${f.name} || ""`;
  }).join(',\n');
  
  const template = `import DashboardLayout from "@/components/DashboardLayout";
import { Card, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
${readOnly ? '' : `import {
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
import ConfirmDialog from "@/components/ConfirmDialog";`}
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useEffect, useState } from "react";
import { api } from "@/lib/api";
import { Plus, Pencil, Trash2, ${icon} } from "lucide-react";
import { toast } from "sonner";
import LoadingSkeleton from "@/components/LoadingSkeleton";
import EmptyState from "@/components/EmptyState";
import { Badge } from "@/components/ui/badge";

interface ${entity} {
  ${idField}: number;
${interfaceFields}
}

export default function ${name}() {
  const [data, setData] = useState<${entity}[]>([]);
  const [loading, setLoading] = useState(true);
${readOnly ? '' : `  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editing${entity}, setEditing${entity}] = useState<${entity} | null>(null);
  const [deleting${entity}, setDeleting${entity}] = useState<${entity} | null>(null);
  const [formData, setFormData] = useState({
${formDataInit}
  });`}

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.${apiEndpoint}.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load ${entityPlural}:", error);
      toast.error("Failed to load ${entityPlural}");
    } finally {
      setLoading(false);
    }
  };
${readOnly ? '' : `
  const handleCreate = () => {
    setEditing${entity}(null);
    setFormData({
${formDataInit}
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: ${entity}) => {
    setEditing${entity}(item);
    setFormData({
${formDataMapping}
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: ${entity}) => {
    setDeleting${entity}(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editing${entity}) {
        await api.${apiEndpoint}.update(editing${entity}.${idField}, formData);
        toast.success("${entity} updated successfully");
      } else {
        await api.${apiEndpoint}.create(formData);
        toast.success("${entity} created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving ${entityLower}:", error);
      toast.error("Failed to save ${entityLower}");
    }
  };

  const confirmDelete = async () => {
    if (!deleting${entity}) return;
    try {
      await api.${apiEndpoint}.delete(deleting${entity}.${idField});
      toast.success("${entity} deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting ${entityLower}:", error);
      toast.error("Failed to delete ${entityLower}");
    }
  };`}

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">${name}</h1>
            <p className="text-muted-foreground mt-1">
              ${description}
            </p>
          </div>
          ${readOnly ? '' : `<Button onClick={handleCreate}>
            <Plus className="h-4 w-4 mr-2" />
            Add ${entity}
          </Button>`}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={${icon}}
                title="No ${entityPlural} found"
                description="${readOnly ? 'Audit logs will appear here as they are generated' : `Get started by creating your first ${entityLower}`}"
                ${readOnly ? '' : `action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add ${entity}
                  </Button>
                }`}
              />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
${tableHeaders}
                    ${readOnly ? '' : '<TableHead className="text-right">Actions</TableHead>'}
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {data.map((item) => (
                    <TableRow key={item.${idField}}>
${tableCells}
                      ${readOnly ? '' : `<TableCell className="text-right">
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
                      </TableCell>`}
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
          </CardContent>
        </Card>
      </div>
${readOnly ? '' : `
      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>
              {editing${entity} ? "Edit ${entity}" : "Create ${entity}"}
            </DialogTitle>
            <DialogDescription>
              {editing${entity}
                ? "Update the ${entityLower} details below"
                : "Enter the details for the new ${entityLower}"}
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
${formFieldsJSX}
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setDialogOpen(false)}>
              Cancel
            </Button>
            <Button onClick={handleSubmit} disabled={!formData.${firstRequiredField}${firstRequiredField.endsWith('Active') ? '' : '.trim()'}}>
              {editing${entity} ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete ${entity}"
        description={\`Are you sure you want to delete this ${entityLower}? This action cannot be undone.\`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />`}
    </DashboardLayout>
  );
}
`;
  
  return template;
}

// Generate all pages
pages.forEach(config => {
  const code = generatePage(config);
  const filePath = config.path;
  const dir = path.dirname(filePath);
  
  // Create directory if it doesn't exist
  if (!fs.existsSync(dir)) {
    fs.mkdirSync(dir, { recursive: true });
  }
  
  fs.writeFileSync(filePath, code);
  console.log(`✓ Generated ${config.name}`);
});

console.log('\n✅ All pages generated successfully!');
