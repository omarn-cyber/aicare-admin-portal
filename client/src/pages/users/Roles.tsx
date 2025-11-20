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
import { Plus, Pencil, Trash2, Shield } from "lucide-react";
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
import { Download } from "lucide-react";
import { useSorting } from "@/hooks/useSorting";
import SortableTableHead from "@/components/SortableTableHead";

interface Role {
  roleId: number;
  name: string;
  description: string;
}

export default function Roles() {
  const [data, setData] = useState<Role[]>([]);
  
  // Search
  const search = useSearch({
    data,
    searchFields: ['name', 'description'],
  });
  
  // Sorting
  const sorting = useSorting({ data: search.filteredData });
  
  // Pagination on sorted data
  const pagination = usePagination({ data: sorting.sortedData, initialPageSize: 10 });
  
  // Bulk selection
  const bulkSelect = useBulkSelect({
    data: pagination.paginatedData,
    getItemId: (item) => item.roleId,
  });
  
  // CSV Export
  const csvExport = useCSVExport({
    data: sorting.sortedData,
    filename: 'roles',
    columns: [
      { key: 'roleId', header: 'Role ID' },
      { key: 'name', header: 'Name' },
      { key: 'description', header: 'Description' },
    ],
  });
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingRole, setEditingRole] = useState<Role | null>(null);
  const [deletingRole, setDeletingRole] = useState<Role | null>(null);
  const [bulkDeleteDialogOpen, setBulkDeleteDialogOpen] = useState(false);
  const [formData, setFormData] = useState({
    name: "",
    description: ""
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.roles.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load roles:", error);
      toast.error("Failed to load roles");
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingRole(null);
    setFormData({
    name: "",
    description: ""
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: Role) => {
    setEditingRole(item);
    setFormData({
      name: item.name || "",
      description: item.description || ""
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: Role) => {
    setDeletingRole(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingRole) {
        await api.roles.update(editingRole.roleId, formData);
        toast.success("Role updated successfully");
      } else {
        await api.roles.create(formData);
        toast.success("Role created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving role:", error);
      toast.error("Failed to save role");
    }
  };

  const confirmDelete = async () => {
    if (!deletingRole) return;
    try {
      await api.roles.delete(deletingRole.roleId);
      toast.success("Role deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting role:", error);
      toast.error("Failed to delete role");
    }
  };

  const handleBulkDelete = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) => api.roles.delete(item.roleId))
      );
      toast.success(`${bulkSelect.selectedCount} roles deleted successfully`);
      setBulkDeleteDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deleting roles:", error);
      toast.error("Failed to delete roles");
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">Roles</h1>
            <p className="text-muted-foreground mt-1">
              Manage user roles and permissions
            </p>
          </div>
          <div className="flex gap-2">
            <Button variant="outline" onClick={csvExport.exportToCSV}>
              <Download className="h-4 w-4 mr-2" />
              Export CSV
            </Button>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add Role
            </Button>
          </div>
        </div>

        <div className="flex items-center gap-4">
          <SearchBar
            placeholder="Search roles by name or description..."
            onSearch={search.setSearchQuery}
          />
          {search.resultCount !== data.length && (
            <span className="text-sm text-muted-foreground">
              {search.resultCount} of {data.length} roles
            </span>
          )}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={Shield}
                title="No roles found"
                description="Get started by creating your first role"
                action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add Role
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
                      column="name"
                      label="Name"
                      sortColumn={sorting.sortColumn}
                      sortDirection={sorting.sortDirection}
                      onSort={sorting.handleSort}
                    />
                    <SortableTableHead
                      column="description"
                      label="Description"
                      sortColumn={sorting.sortColumn}
                      sortDirection={sorting.sortDirection}
                      onSort={sorting.handleSort}
                    />
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
                    <TableRow key={item.roleId}>
                      <TableCell>
                        <Checkbox
                          checked={bulkSelect.isSelected(item.roleId)}
                          onCheckedChange={() => bulkSelect.toggleSelect(item.roleId)}
                          aria-label={`Select ${item.name}`}
                        />
                      </TableCell>
                      <TableCell className="font-medium">{item.name || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.description || "—"}</TableCell>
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
              {editingRole ? "Edit Role" : "Create Role"}
            </DialogTitle>
            <DialogDescription>
              {editingRole
                ? "Update the role details below"
                : "Enter the details for the new role"}
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
            <div className="space-y-2">
              <Label htmlFor="name">Name *</Label>
              <Input
                id="name"
                type="text"
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                placeholder="Enter name"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="description">Description</Label>
              <Textarea
                id="description"
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                placeholder="Enter description"
                rows={3}
              />
            </div>
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setDialogOpen(false)}>
              Cancel
            </Button>
            <Button onClick={handleSubmit} disabled={!formData.name.trim()}>
              {editingRole ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete Role"
        description={`Are you sure you want to delete this role? This action cannot be undone.`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />

      <ConfirmDialog
        open={bulkDeleteDialogOpen}
        onOpenChange={setBulkDeleteDialogOpen}
        title="Delete Multiple Roles"
        description={`Are you sure you want to delete ${bulkSelect.selectedCount} roles? This action cannot be undone.`}
        onConfirm={handleBulkDelete}
        confirmText="Delete All"
        variant="destructive"
      />

      <BulkActionBar
        selectedCount={bulkSelect.selectedCount}
        onClearSelection={bulkSelect.clearSelection}
        onBulkDelete={() => setBulkDeleteDialogOpen(true)}
      />
    </DashboardLayout>
  );
}
