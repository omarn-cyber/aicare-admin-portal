# AI-Care Global Admin Portal - Implementation Guide

## Overview

This guide provides detailed instructions for implementing the remaining CRUD screens for the Global Admin Portal. The foundation is complete with dashboard, layout, navigation, and API client configured.

---

## Current Status

### ✅ Completed (Phases 1-3)
- Project setup with React + TypeScript + Tailwind CSS
- Professional healthcare admin design system
- Dashboard layout with responsive sidebar navigation
- Comprehensive dashboard with analytics
- API client configured for all endpoints (`client/src/lib/api.ts`)
- All page routes set up

### ⏳ Remaining (Phases 4-7)
- UIL Management screens (API Definitions & Integration Profiles)
- ACE Registry screens (Prompts, Tools, Workflows)
- Workflow Assignments screen
- User Management screens (Users, Facilities, Roles)
- Audit Logs screen

---

## Architecture & Patterns

### File Structure
```
client/src/
  components/
    DashboardLayout.tsx    # Main layout wrapper
    ui/                    # shadcn/ui components
  pages/
    Home.tsx              # Dashboard (completed)
    uil/                  # UIL Management pages
    ace/                  # ACE Registry pages
    users/                # User Management pages
    WorkflowAssignments.tsx
    AuditLogs.tsx
  lib/
    api.ts                # API client with all endpoints
    utils.ts              # Utility functions
```

### Common Patterns

**1. Page Structure**
```tsx
import DashboardLayout from "@/components/DashboardLayout";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { useEffect, useState } from "react";
import { api } from "@/lib/api";

export default function PageName() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.category.getAll();
      setData(response.data);
    } catch (error) {
      console.error('Error loading data:', error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">Page Title</h1>
            <p className="text-muted-foreground mt-1">Description</p>
          </div>
          <Button onClick={() => {/* open create dialog */}}>
            Create New
          </Button>
        </div>

        <Card>
          <CardContent className="p-6">
            {/* Table or content here */}
          </CardContent>
        </Card>
      </div>
    </DashboardLayout>
  );
}
```

**2. Data Table Pattern**
```tsx
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";

<Table>
  <TableHeader>
    <TableRow>
      <TableHead>Column 1</TableHead>
      <TableHead>Column 2</TableHead>
      <TableHead className="text-right">Actions</TableHead>
    </TableRow>
  </TableHeader>
  <TableBody>
    {data.map((item) => (
      <TableRow key={item.id}>
        <TableCell>{item.name}</TableCell>
        <TableCell>{item.description}</TableCell>
        <TableCell className="text-right">
          <Button variant="ghost" size="sm" onClick={() => handleEdit(item)}>
            Edit
          </Button>
          <Button variant="ghost" size="sm" onClick={() => handleDelete(item)}>
            Delete
          </Button>
        </TableCell>
      </TableRow>
    ))}
  </TableBody>
</Table>
```

**3. Create/Edit Dialog Pattern**
```tsx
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

const [dialogOpen, setDialogOpen] = useState(false);
const [formData, setFormData] = useState({ name: '', description: '' });

const handleSubmit = async () => {
  try {
    if (editingItem) {
      await api.category.update(editingItem.id, formData);
    } else {
      await api.category.create(formData);
    }
    setDialogOpen(false);
    loadData(); // Reload list
  } catch (error) {
    console.error('Error saving:', error);
  }
};

<Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
  <DialogContent>
    <DialogHeader>
      <DialogTitle>{editingItem ? 'Edit' : 'Create'} Item</DialogTitle>
      <DialogDescription>Enter the details below</DialogDescription>
    </DialogHeader>
    <div className="space-y-4 py-4">
      <div className="space-y-2">
        <Label htmlFor="name">Name</Label>
        <Input
          id="name"
          value={formData.name}
          onChange={(e) => setFormData({ ...formData, name: e.target.value })}
        />
      </div>
      <div className="space-y-2">
        <Label htmlFor="description">Description</Label>
        <Input
          id="description"
          value={formData.description}
          onChange={(e) => setFormData({ ...formData, description: e.target.value })}
        />
      </div>
    </div>
    <DialogFooter>
      <Button variant="outline" onClick={() => setDialogOpen(false)}>
        Cancel
      </Button>
      <Button onClick={handleSubmit}>
        {editingItem ? 'Update' : 'Create'}
      </Button>
    </DialogFooter>
  </DialogContent>
</Dialog>
```

---

## Phase 4: UIL Management

### 4.1 API Definitions (`client/src/pages/uil/ApiDefinitions.tsx`)

**Features to Implement:**
- List all API definitions in a table
- Create/Edit dialog with fields:
  - Name (string)
  - Category (string)
  - Method (GET/POST/PUT/DELETE)
  - Base URL (string)
  - Path Template (string, e.g., `/api/patients/{patientId}`)
  - Auth Type (None/Bearer/APIKey/Basic)
- Delete confirmation dialog
- Search/filter by category

**API Endpoints:**
```typescript
api.apiDefinitions.getAll()
api.apiDefinitions.create(data)
api.apiDefinitions.update(id, data)
api.apiDefinitions.delete(id)
```

**Table Columns:**
- Name
- Category
- Method (badge with color)
- Base URL
- Auth Type
- Actions (Edit, Delete)

### 4.2 Integration Profiles (`client/src/pages/uil/IntegrationProfiles.tsx`)

**Features to Implement:**
- List all integration profiles
- Filter by facility
- Create/Edit dialog with fields:
  - Facility (dropdown)
  - Action Type (string, e.g., `save_clinical_note`)
  - API Definition (dropdown from API Definitions)
  - Is Active (checkbox)
- Delete confirmation

**API Endpoints:**
```typescript
api.integrationProfiles.getAll({ facilityId })
api.integrationProfiles.create(data)
api.integrationProfiles.update(id, data)
api.integrationProfiles.delete(id)
api.facilities.getAll() // For facility dropdown
```

---

## Phase 5: ACE Registry

### 5.1 Prompts (`client/src/pages/ace/Prompts.tsx`)

**Features to Implement:**
- List all prompt definitions
- Create/Edit dialog with fields:
  - Name (string)
  - Description (textarea)
  - Language (dropdown: English, Arabic, etc.)
  - Risk Level (Low/Medium/High)
  - Owner (string)
- Version management:
  - View versions for each prompt
  - Create new version dialog with:
    - Text Template (textarea with {variable} placeholders)
    - Variables (JSON editor or key-value pairs)
    - Status (Draft/InReview/Active/Archived)
    - Version Label (string)

**API Endpoints:**
```typescript
api.prompts.getAll()
api.prompts.create(data)
api.prompts.update(id, data)
api.prompts.delete(id)
api.prompts.getVersions(promptId)
api.prompts.createVersion(promptId, data)
```

**UI Enhancements:**
- Expandable rows to show versions
- Badge for risk level (color-coded)
- Active version indicator

### 5.2 Tools (`client/src/pages/ace/Tools.tsx`)

**Features to Implement:**
- List all tool definitions
- Create/Edit dialog with fields:
  - Name (string)
  - Description (textarea)
  - Input Schema (JSON editor)
  - Output Schema (JSON editor)
  - Safety Notes (textarea)

**API Endpoints:**
```typescript
api.tools.getAll()
api.tools.create(data)
api.tools.update(id, data)
api.tools.delete(id)
```

**UI Enhancements:**
- JSON schema preview
- Syntax highlighting for JSON

### 5.3 Workflows (`client/src/pages/ace/Workflows.tsx`)

**Features to Implement:**
- List all workflow definitions
- Create/Edit dialog with fields:
  - Code (string, unique identifier)
  - Name (string)
  - Description (textarea)
  - Examples (textarea, comma-separated)
  - Tags (multi-select or comma-separated)
  - Status (Draft/InReview/Active/Archived)
- Workflow Steps management:
  - Visual step editor (list view)
  - Create step dialog:
    - Step Type (PromptCall/ApiCall/Transform/Branch/Output)
    - Reference ID (PromptVersionId for PromptCall, actionType for ApiCall)
    - Input Mappings (JSON)
    - Output Mappings (JSON)
    - Order (number)

**API Endpoints:**
```typescript
api.workflows.getAll()
api.workflows.create(data)
api.workflows.update(id, data)
api.workflows.delete(id)
api.workflows.getSteps(workflowId)
api.workflows.createStep(workflowId, data)
```

**UI Enhancements:**
- Workflow graph visualization (optional, advanced)
- Step reordering (drag and drop or up/down buttons)
- Status badge

---

## Phase 6: Workflow Assignments

### 6.1 Workflow Assignments (`client/src/pages/WorkflowAssignments.tsx`)

**Features to Implement:**
- List all workflow assignments
- Filter by:
  - Workflow
  - Facility
  - Role
  - User
- Create/Edit dialog with fields:
  - Workflow (dropdown)
  - Assignment Level (radio: Facility/Role/User)
  - Facility (dropdown, required for Facility and Role levels)
  - Role (dropdown, shown only for Role level)
  - User (dropdown, shown only for User level)
  - Is Active (checkbox)
- Bulk assignment dialog:
  - Select workflow
  - Select multiple facilities
  - Assign to all

**API Endpoints:**
```typescript
api.workflowAssignments.getAll({ workflowId, facilityId, roleId, userId })
api.workflowAssignments.create(data)
api.workflowAssignments.update(id, data)
api.workflowAssignments.delete(id)
api.workflowAssignments.bulkAssignToFacilities({ workflowId, facilityIds })
api.workflows.getAll() // For workflow dropdown
api.facilities.getAll() // For facility dropdown
api.roles.getAll() // For role dropdown
api.users.getAll() // For user dropdown
```

**UI Enhancements:**
- Matrix view showing workflows vs facilities (optional, advanced)
- Assignment level badge
- Active/Inactive toggle

---

## Phase 7: User Management & Audit

### 7.1 Users (`client/src/pages/users/Users.tsx`)

**Features to Implement:**
- List all users
- Create/Edit dialog with fields:
  - Username (string)
  - Email (string)
  - Full Name (string)
  - Facility (dropdown)
  - Roles (multi-select)
  - Is Active (checkbox)
- Delete confirmation
- Search by username or email

**API Endpoints:**
```typescript
api.users.getAll()
api.users.create(data)
api.users.update(id, data)
api.users.delete(id)
api.facilities.getAll()
api.roles.getAll()
```

### 7.2 Facilities (`client/src/pages/users/Facilities.tsx`)

**Features to Implement:**
- List all facilities
- Create/Edit dialog with fields:
  - Name (string)
  - Address (textarea)
  - Contact Info (string)
  - Is Active (checkbox)
- Delete confirmation

**API Endpoints:**
```typescript
api.facilities.getAll()
api.facilities.create(data)
api.facilities.update(id, data)
api.facilities.delete(id)
```

### 7.3 Roles (`client/src/pages/users/Roles.tsx`)

**Features to Implement:**
- List all roles
- Create/Edit dialog with fields:
  - Role Name (string)
  - Description (textarea)
  - Permissions (multi-select checkboxes)
- Delete confirmation

**API Endpoints:**
```typescript
api.roles.getAll()
api.roles.create(data)
api.roles.update(id, data)
api.roles.delete(id)
```

### 7.4 Audit Logs (`client/src/pages/AuditLogs.tsx`)

**Features to Implement:**
- List all audit logs (read-only)
- Filter by:
  - Date range (date pickers)
  - User (dropdown)
  - Action Type (dropdown)
  - Entity Type (dropdown)
  - Status (Success/Failed)
- Search by entity ID
- Export to CSV (optional)

**API Endpoints:**
```typescript
api.auditLogs.getAll({ startDate, endDate, userId, actionType })
```

**Table Columns:**
- Timestamp
- User
- Action Type
- Entity Type
- Entity ID
- Status (badge)
- Details (expandable)

---

## Shared Components to Create

### 1. Confirmation Dialog (`client/src/components/ConfirmDialog.tsx`)
```tsx
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";

interface ConfirmDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  title: string;
  description: string;
  onConfirm: () => void;
}

export default function ConfirmDialog({
  open,
  onOpenChange,
  title,
  description,
  onConfirm,
}: ConfirmDialogProps) {
  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>{title}</AlertDialogTitle>
          <AlertDialogDescription>{description}</AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel>Cancel</AlertDialogCancel>
          <AlertDialogAction onClick={onConfirm}>Confirm</AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
```

### 2. Loading Skeleton (`client/src/components/LoadingSkeleton.tsx`)
```tsx
export default function LoadingSkeleton({ rows = 5 }: { rows?: number }) {
  return (
    <div className="space-y-3">
      {[...Array(rows)].map((_, i) => (
        <div key={i} className="h-12 bg-muted rounded animate-pulse" />
      ))}
    </div>
  );
}
```

### 3. Empty State (`client/src/components/EmptyState.tsx`)
```tsx
import { FileQuestion } from "lucide-react";

interface EmptyStateProps {
  title: string;
  description: string;
  action?: React.ReactNode;
}

export default function EmptyState({ title, description, action }: EmptyStateProps) {
  return (
    <div className="flex flex-col items-center justify-center py-12 text-center">
      <FileQuestion className="h-12 w-12 text-muted-foreground mb-4" />
      <h3 className="text-lg font-semibold">{title}</h3>
      <p className="text-sm text-muted-foreground mt-1 max-w-sm">{description}</p>
      {action && <div className="mt-4">{action}</div>}
    </div>
  );
}
```

---

## Testing Strategy

### Manual Testing Checklist
For each CRUD screen:
- [ ] List view loads data correctly
- [ ] Create dialog opens and saves new items
- [ ] Edit dialog opens with existing data and updates correctly
- [ ] Delete confirmation works and removes items
- [ ] Loading states display properly
- [ ] Error handling shows user-friendly messages
- [ ] Responsive design works on mobile
- [ ] Navigation between screens works

### API Integration Testing
- Connect to the .NET backend running on `http://localhost:5000`
- Set `VITE_BACKEND_API_URL` environment variable if needed
- Test with real data from the backend
- Handle authentication tokens properly

---

## Environment Configuration

Create `.env` file in the project root:
```
VITE_BACKEND_API_URL=http://localhost:5000
```

---

## Deployment Considerations

### Production Build
```bash
pnpm build
```

### Environment Variables for Production
- Update `VITE_BACKEND_API_URL` to point to production backend
- Ensure CORS is configured on the backend for the frontend domain

### Security
- JWT tokens stored in localStorage (consider httpOnly cookies for production)
- All API calls include authentication headers
- Implement proper error handling for 401/403 responses

---

## Next Steps

1. **Implement Phase 4 (UIL Management)** - Start with API Definitions as it's the simplest CRUD
2. **Create shared components** - Build ConfirmDialog, LoadingSkeleton, EmptyState
3. **Implement Phase 5 (ACE Registry)** - More complex with version management
4. **Implement Phase 6 (Workflow Assignments)** - Requires multiple dropdowns
5. **Implement Phase 7 (User Management & Audit)** - Standard CRUD patterns
6. **Testing** - Manual testing of all features
7. **Polish** - Add loading states, error handling, empty states
8. **Documentation** - Update README with deployment instructions

---

## Estimated Time

- Phase 4 (UIL Management): 4-6 hours
- Phase 5 (ACE Registry): 8-10 hours (complex with versions)
- Phase 6 (Workflow Assignments): 4-6 hours
- Phase 7 (User Management & Audit): 6-8 hours
- Testing & Polish: 4-6 hours

**Total: 26-36 hours of development work**

---

## Support

For questions or issues:
- Review the existing Dashboard implementation in `client/src/pages/Home.tsx`
- Check the API client in `client/src/lib/api.ts` for endpoint usage
- Refer to shadcn/ui documentation for component usage: https://ui.shadcn.com/

---

**Good luck with the implementation!** The foundation is solid, and the patterns are consistent across all screens.
