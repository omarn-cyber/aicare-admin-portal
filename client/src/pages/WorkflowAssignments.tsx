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

interface WorkflowAssignment {
  assignmentId: string;
  isActive: boolean;
}

export default function WorkflowAssignments() {
  const [data, setData] = useState<WorkflowAssignment[]>([]);
    
  // Search and filter
  const search = useSearch({
    data,
    searchFields: ['assignmentId']
  });
  
  // Sorting
  const sorting = useSorting({ data: search.filteredData });
  
  // Pagination on sorted data
  const pagination = usePagination({ data: sorting.sortedData, initialPageSize: 10 });
  
  // Bulk selection
  const bulkSelect = useBulkSelect({
    data: pagination.paginatedData,
    getItemId: (item) => item.assignmentId,
  });
  
  // CSV Export
  const csvExport = useCSVExport({
    data: sorting.sortedData,
    filename: 'workflow_assignments',
    columns: [
      { key: 'assignmentId', header: 'Assignment ID' },
      { key: 'isActive', header: 'Is Active' },
    ],
  });
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingWorkflowAssignment, setEditingWorkflowAssignment] = useState<WorkflowAssignment | null>(null);
  const [deletingWorkflowAssignment, setDeletingWorkflowAssignment] = useState<WorkflowAssignment | null>(null);
  const [bulkDeleteDialogOpen, setBulkDeleteDialogOpen] = useState(false);
  const [bulkActivateDialogOpen, setBulkActivateDialogOpen] = useState(false);
  const [bulkDeactivateDialogOpen, setBulkDeactivateDialogOpen] = useState(false);
  const [formData, setFormData] = useState({
    isActive: true
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.workflowAssignments.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load workflowAssignments:", error);
      toast.error("Failed to load workflowAssignments");
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingWorkflowAssignment(null);
    setFormData({
    isActive: true
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: WorkflowAssignment) => {
    setEditingWorkflowAssignment(item);
    setFormData({
      isActive: item.isActive
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: WorkflowAssignment) => {
    setDeletingWorkflowAssignment(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingWorkflowAssignment) {
        await api.workflowAssignments.update(editingWorkflowAssignment.assignmentId, formData);
        toast.success("WorkflowAssignment updated successfully");
      } else {
        await api.workflowAssignments.create(formData);
        toast.success("WorkflowAssignment created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving workflowAssignment:", error);
      toast.error("Failed to save workflowAssignment");
    }
  };

  const confirmDelete = async () => {
    if (!deletingWorkflowAssignment) return;
    try {
      await api.workflowAssignments.delete(deletingWorkflowAssignment.assignmentId);
      toast.success("WorkflowAssignment deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting workflowAssignment:", error);
      toast.error("Failed to delete workflowAssignment");
    }
  };

  const handleBulkDelete = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) => api.workflowAssignments.delete(item.assignmentId))
      );
      toast.success(`${bulkSelect.selectedCount} workflow assignments deleted successfully`);
      setBulkDeleteDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deleting workflow assignments:", error);
      toast.error("Failed to delete workflow assignments");
    }
  };

  const handleBulkActivate = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) =>
          api.workflowAssignments.update(item.assignmentId, { ...item, isActive: true })
        )
      );
      toast.success(`${bulkSelect.selectedCount} workflow assignments activated successfully`);
      setBulkActivateDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error activating workflow assignments:", error);
      toast.error("Failed to activate workflow assignments");
    }
  };

  const handleBulkDeactivate = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) =>
          api.workflowAssignments.update(item.assignmentId, { ...item, isActive: false })
        )
      );
      toast.success(`${bulkSelect.selectedCount} workflow assignments deactivated successfully`);
      setBulkDeactivateDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deactivating workflow assignments:", error);
      toast.error("Failed to deactivate workflow assignments");
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">WorkflowAssignments</h1>
            <p className="text-muted-foreground mt-1">
              Manage workflow access assignments
            </p>
          </div>
          <div className="flex gap-2">
            <Button variant="outline" onClick={csvExport.exportToCSV}>
              <Download className="h-4 w-4 mr-2" />
              Export CSV
            </Button>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add WorkflowAssignment
            </Button>
          </div>
        </div>

        <div className="flex items-center gap-4">
          <SearchBar
            placeholder="Search assignments by workflow or user name..."
            onSearch={search.setSearchQuery}
          />
          {search.resultCount !== data.length && (
            <span className="text-sm text-muted-foreground">
              {search.resultCount} of {data.length} assignments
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
                title="No workflowAssignments found"
                description="Get started by creating your first workflowAssignment"
                action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add WorkflowAssignment
                  </Button>
                }
              />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead className="w-12"><Checkbox checked={bulkSelect.isAllSelected} onCheckedChange={bulkSelect.toggleSelectAll} aria-label="Select all" /></TableHead>
                    <SortableTableHead column="assignmentId" label="Assignment ID" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="isActive" label="Is Active" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
                    <TableRow key={item.assignmentId}>
                      <TableCell><Checkbox checked={bulkSelect.isSelected(item.assignmentId)} onCheckedChange={() => bulkSelect.toggleSelect(item.assignmentId)} aria-label={`Select ${item.assignmentId}`} /></TableCell>
                      <TableCell className="font-medium">{item.assignmentId || "—"}</TableCell>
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
              {editingWorkflowAssignment ? "Edit WorkflowAssignment" : "Create WorkflowAssignment"}
            </DialogTitle>
            <DialogDescription>
              {editingWorkflowAssignment
                ? "Update the workflowAssignment details below"
                : "Enter the details for the new workflowAssignment"}
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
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
            <Button onClick={handleSubmit} >
              {editingWorkflowAssignment ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete WorkflowAssignment"
        description={`Are you sure you want to delete this workflowAssignment? This action cannot be undone.`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />

      <ConfirmDialog open={bulkDeleteDialogOpen} onOpenChange={setBulkDeleteDialogOpen} title="Delete Multiple Workflow Assignments" description={`Are you sure you want to delete ${bulkSelect.selectedCount} workflow assignments? This action cannot be undone.`} onConfirm={handleBulkDelete} confirmText="Delete All" variant="destructive" />
      <ConfirmDialog open={bulkActivateDialogOpen} onOpenChange={setBulkActivateDialogOpen} title="Activate Multiple Workflow Assignments" description={`Are you sure you want to activate ${bulkSelect.selectedCount} workflow assignments?`} onConfirm={handleBulkActivate} confirmText="Activate All" />
      <ConfirmDialog open={bulkDeactivateDialogOpen} onOpenChange={setBulkDeactivateDialogOpen} title="Deactivate Multiple Workflow Assignments" description={`Are you sure you want to deactivate ${bulkSelect.selectedCount} workflow assignments?`} onConfirm={handleBulkDeactivate} confirmText="Deactivate All" />

      <BulkActionBar selectedCount={bulkSelect.selectedCount} onClearSelection={bulkSelect.clearSelection} onBulkDelete={() => setBulkDeleteDialogOpen(true)} onBulkActivate={() => setBulkActivateDialogOpen(true)} onBulkDeactivate={() => setBulkDeactivateDialogOpen(true)} />
    </DashboardLayout>
  );
}
