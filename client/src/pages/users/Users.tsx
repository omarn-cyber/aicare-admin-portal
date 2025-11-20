import DashboardLayout from "@/components/DashboardLayout";
import { Card, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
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
import ConfirmDialog from "@/components/ConfirmDialog";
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
import { Plus, Pencil, Trash2, Users as UsersIcon } from "lucide-react";
import { toast } from "sonner";
import LoadingSkeleton from "@/components/LoadingSkeleton";
import EmptyState from "@/components/EmptyState";
import { Badge } from "@/components/ui/badge";
import { usePagination } from "@/hooks/usePagination";
import TablePagination from "@/components/TablePagination";
import { useSearch } from "@/hooks/useSearch";
import SearchBar from "@/components/SearchBar";
import { useBulkSelect } from "@/hooks/useBulkSelect";
import BulkActionBar from "@/components/BulkActionBar";
import { Checkbox } from "@/components/ui/checkbox";
import { useCSVExport } from "@/hooks/useCSVExport";
import { Download, Upload } from "lucide-react";
import BatchImport from "@/components/BatchImport";
import { useSorting } from "@/hooks/useSorting";
import SortableTableHead from "@/components/SortableTableHead";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

interface User {
  id: number;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
}

export default function Users() {
  const [data, setData] = useState<User[]>([]);
  
  // Search and filter
  const search = useSearch({
    data,
    searchFields: ['username', 'email', 'fullName'],
    filterFn: (item, filters) => {
      if (filters.status && filters.status !== 'all') {
        return filters.status === 'active' ? item.isActive : !item.isActive;
      }
      return true;
    },
  });
  
  // Sorting
  const sorting = useSorting({ data: search.filteredData });
  
  // Pagination on sorted data
  const pagination = usePagination({ data: sorting.sortedData, initialPageSize: 10 });
  
  // Bulk selection
  const bulkSelect = useBulkSelect({
    data: pagination.paginatedData,
    getItemId: (item) => item.id,
  });
  
  // CSV Export (export sorted data)
  const csvExport = useCSVExport({
    data: sorting.sortedData,
    filename: 'users',
    columns: [
      { key: 'id', header: 'User ID' },
      { key: 'username', header: 'Username' },
      { key: 'email', header: 'Email' },
      { key: 'fullName', header: 'Full Name' },
      { key: 'isActive', header: 'Is Active' },
    ],
  });
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingUser, setEditingUser] = useState<User | null>(null);
  const [deletingUser, setDeletingUser] = useState<User | null>(null);
  const [bulkDeleteDialogOpen, setBulkDeleteDialogOpen] = useState(false);
  const [bulkActivateDialogOpen, setBulkActivateDialogOpen] = useState(false);
  const [bulkDeactivateDialogOpen, setBulkDeactivateDialogOpen] = useState(false);
  const [batchImportOpen, setBatchImportOpen] = useState(false);
  const [formData, setFormData] = useState({
    username: "",
    email: "",
    firstName: "",
    lastName: "",
    password: "",
    isActive: true
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.users.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load users:", error);
      toast.error("Failed to load users");
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingUser(null);
    setFormData({
    username: "",
    email: "",
    firstName: "",
    lastName: "",
    password: "",
    isActive: true
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: User) => {
    setEditingUser(item);
    setFormData({
      username: item.username || "",
      email: item.email || "",
      firstName: item.firstName || "",
      lastName: item.lastName || "",
      password: "", // Don't send password on edit
      isActive: item.isActive
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: User) => {
    setDeletingUser(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingUser) {
        await api.users.update(editingUser.id, formData);
        toast.success("User updated successfully");
      } else {
        await api.users.create(formData);
        toast.success("User created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving user:", error);
      toast.error("Failed to save user");
    }
  };

  const confirmDelete = async () => {
    if (!deletingUser) return;
    try {
      await api.users.delete(deletingUser.id);
      toast.success("User deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting user:", error);
      toast.error("Failed to delete user");
    }
  };

  const handleBulkDelete = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) => api.users.delete(item.id))
      );
      toast.success(`${bulkSelect.selectedCount} users deleted successfully`);
      setBulkDeleteDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deleting users:", error);
      toast.error("Failed to delete users");
    }
  };

  const handleBulkActivate = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) =>
          api.users.update(item.id, { ...item, isActive: true })
        )
      );
      toast.success(`${bulkSelect.selectedCount} users activated successfully`);
      setBulkActivateDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error activating users:", error);
      toast.error("Failed to activate users");
    }
  };
  const handleBatchImport = async (importedData: any[]) => {
    const results = { success: 0, failed: 0, errors: [] as any[] };
    
    for (let i = 0; i < importedData.length; i++) {
      try {
        await api.users.create(importedData[i]);
        results.success++;
      } catch (error: any) {
        results.failed++;
        results.errors.push({
          row: i + 2,
          field: "general",
          message: error.message || "Failed to create user"
        });
      }
    }
    
    if (results.success > 0) {
      await loadData();
    }
    
    return results;
  };
  
  const confirmBulkDeactivate = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) =>
          api.users.update(item.id, { ...item, isActive: false })
        )
      );
      toast.success(`${bulkSelect.selectedCount} users deactivated successfully`);
      setBulkDeactivateDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deactivating users:", error);
      toast.error("Failed to deactivate users");
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">Users</h1>
            <p className="text-muted-foreground mt-1">
              Manage user accounts and permissions
            </p>
          </div>
          <div className="flex gap-2">
            <Button variant="outline" onClick={csvExport.exportToCSV}>
              <Download className="h-4 w-4 mr-2" />
              Export CSV
            </Button>
            <Button variant="outline" onClick={() => setBatchImportOpen(true)}>
              <Upload className="h-4 w-4 mr-2" />
              Batch Import
            </Button>
            <Button onClick={() => setDialogOpen(true)}>
              <Plus className="h-4 w-4 mr-2" />
              Add User
            </Button>
          </div>
        </div>

        <div className="flex items-center gap-4">
          <SearchBar
            placeholder="Search users by username, email, or name..."
            onSearch={search.setSearchQuery}
          />
          <Select
            value={search.filters.status || 'all'}
            onValueChange={(value) => search.setFilter('status', value)}
          >
            <SelectTrigger className="w-[180px]">
              <SelectValue placeholder="Filter by status" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">All Status</SelectItem>
              <SelectItem value="active">Active</SelectItem>
              <SelectItem value="inactive">Inactive</SelectItem>
            </SelectContent>
          </Select>
          {search.resultCount !== data.length && (
            <span className="text-sm text-muted-foreground">
              {search.resultCount} of {data.length} users
            </span>
          )}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={UsersIcon}
                title="No users found"
                description="Get started by creating your first user"
                action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add User
                  </Button>
                }
              />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead className="w-12">
                      <Checkbox
                        checked={bulkSelect.isAllSelected}
                        onCheckedChange={bulkSelect.toggleSelectAll}
                        aria-label="Select all"
                      />
                    </TableHead>
                    <SortableTableHead
                      column="username"
                      label="Username"
                      sortColumn={sorting.sortColumn}
                      sortDirection={sorting.sortDirection}
                      onSort={sorting.handleSort}
                    />
                    <SortableTableHead
                      column="email"
                      label="Email"
                      sortColumn={sorting.sortColumn}
                      sortDirection={sorting.sortDirection}
                      onSort={sorting.handleSort}
                    />
                    <SortableTableHead
                      column="fullName"
                      label="Full Name"
                      sortColumn={sorting.sortColumn}
                      sortDirection={sorting.sortDirection}
                      onSort={sorting.handleSort}
                    />
                    <SortableTableHead
                      column="isActive"
                      label="Is Active"
                      sortColumn={sorting.sortColumn}
                      sortDirection={sorting.sortDirection}
                      onSort={sorting.handleSort}
                    />
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
                    <TableRow key={item.id}>
                      <TableCell>
                        <Checkbox
                          checked={bulkSelect.isSelected(item.id)}
                          onCheckedChange={() => bulkSelect.toggleSelect(item.id)}
                          aria-label={`Select ${item.username}`}
                        />
                      </TableCell>
                      <TableCell className="font-medium">{item.username || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.email || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.fullName || "—"}</TableCell>
                      <TableCell>
                        <Badge variant={item.isActive ? "default" : "secondary"}>
                          {item.isActive ? "Active" : "Inactive"}
                        </Badge>
                      </TableCell>
                      <TableCell className="text-right">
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
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
            {!loading && data.length > 0 && (
              <TablePagination
                currentPage={pagination.currentPage}
                totalPages={pagination.totalPages}
                pageSize={pagination.pageSize}
                startIndex={pagination.startIndex}
                endIndex={pagination.endIndex}
                totalItems={pagination.totalItems}
                onPageChange={pagination.goToPage}
                onPageSizeChange={pagination.setPageSize}
                onPrevious={pagination.previousPage}
                onNext={pagination.nextPage}
              />
            )}
          </CardContent>
        </Card>
      </div>

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>
              {editingUser ? "Edit User" : "Create User"}
            </DialogTitle>
            <DialogDescription>
              {editingUser
                ? "Update the user details below"
                : "Enter the details for the new user"}
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
            <div className="space-y-2">
              <Label htmlFor="username">Username *</Label>
              <Input
                id="username"
                type="text"
                value={formData.username}
                onChange={(e) => setFormData({ ...formData, username: e.target.value })}
                placeholder="Enter username"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="email">Email *</Label>
              <Input
                id="email"
                type="email"
                value={formData.email}
                onChange={(e) => setFormData({ ...formData, email: e.target.value })}
                placeholder="Enter email"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="firstName">First Name *</Label>
              <Input
                id="firstName"
                type="text"
                value={formData.firstName}
                onChange={(e) => setFormData({ ...formData, firstName: e.target.value })}
                placeholder="Enter first name"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="lastName">Last Name *</Label>
              <Input
                id="lastName"
                type="text"
                value={formData.lastName}
                onChange={(e) => setFormData({ ...formData, lastName: e.target.value })}
                placeholder="Enter last name"
              />
            </div>
            {!editingUser && (
              <div className="space-y-2">
                <Label htmlFor="password">Password *</Label>
                <Input
                  id="password"
                  type="password"
                  value={formData.password}
                  onChange={(e) => setFormData({ ...formData, password: e.target.value })}
                  placeholder="Enter password"
                />
              </div>
            )}
            <div className="flex items-center space-x-2">
              <Switch
                id="isActive"
                checked={formData.isActive}
                onCheckedChange={(checked) => setFormData({ ...formData, isActive: checked })}
              />
              <Label htmlFor="isActive">Active</Label>
            </div>
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setDialogOpen(false)}>
              Cancel
            </Button>
            <Button onClick={handleSubmit} disabled={!formData.username.trim()}>
              {editingUser ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete User"
        description={`Are you sure you want to delete this user? This action cannot be undone.`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />

      <ConfirmDialog
        open={bulkDeleteDialogOpen}
        onOpenChange={setBulkDeleteDialogOpen}
        title="Delete Multiple Users"
        description={`Are you sure you want to delete ${bulkSelect.selectedCount} users? This action cannot be undone.`}
        onConfirm={handleBulkDelete}
        confirmText="Delete All"
        variant="destructive"
      />

      <ConfirmDialog
        open={bulkActivateDialogOpen}
        onOpenChange={setBulkActivateDialogOpen}
        title="Activate Multiple Users"
        description={`Are you sure you want to activate ${bulkSelect.selectedCount} users?`}
        onConfirm={handleBulkActivate}
        confirmText="Activate All"
      />

      <ConfirmDialog
        open={bulkDeactivateDialogOpen}
        onOpenChange={setBulkDeactivateDialogOpen}
        title="Deactivate Multiple Users"
        description={`Are you sure you want to deactivate ${bulkSelect.selectedCount} users?`}
        onConfirm={confirmBulkDeactivate}
        confirmText="Deactivate All"
      />

      <BulkActionBar
        selectedCount={bulkSelect.selectedCount}
        onClearSelection={bulkSelect.clearSelection}
        onBulkDelete={() => setBulkDeleteDialogOpen(true)}
        onBulkActivate={() => setBulkActivateDialogOpen(true)}
        onBulkDeactivate={() => setBulkDeactivateDialogOpen(true)}
      />
      
      <Dialog open={batchImportOpen} onOpenChange={setBatchImportOpen}>
        <DialogContent className="max-w-4xl max-h-[90vh] overflow-y-auto">
          <DialogHeader>
            <DialogTitle>Batch Import Users</DialogTitle>
            <DialogDescription>
              Upload a CSV or Excel file to import multiple users at once
            </DialogDescription>
          </DialogHeader>
          <BatchImport
            entityType="User"
            requiredFields={["username", "email", "firstName", "lastName", "password"]}
            optionalFields={["isActive"]}
            onImport={handleBatchImport}
            sampleData={[
              { username: "john.doe", email: "john@example.com", firstName: "John", lastName: "Doe", password: "Password123", isActive: true },
              { username: "jane.smith", email: "jane@example.com", firstName: "Jane", lastName: "Smith", password: "Password123", isActive: true },
            ]}
          />
        </DialogContent>
      </Dialog>
    </DashboardLayout>
  );
}
