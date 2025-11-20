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
  
  // Pagination on filtered data
  const pagination = usePagination({ data: search.filteredData, initialPageSize: 10 });
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingWorkflowAssignment, setEditingWorkflowAssignment] = useState<WorkflowAssignment | null>(null);
  const [deletingWorkflowAssignment, setDeletingWorkflowAssignment] = useState<WorkflowAssignment | null>(null);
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
          <Button onClick={handleCreate}>
            <Plus className="h-4 w-4 mr-2" />
            Add WorkflowAssignment
          </Button>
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
                    <TableHead>Is Active</TableHead>
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
                    <TableRow key={item.assignmentId}>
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
    </DashboardLayout>
  );
}
