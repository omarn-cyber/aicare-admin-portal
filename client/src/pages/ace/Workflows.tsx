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
import { Plus, Pencil, Trash2, Workflow } from "lucide-react";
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
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

interface Workflow {
  workflowId: string;
  code: string;
  name: string;
  description: string;
}

export default function Workflows() {
  const [data, setData] = useState<Workflow[]>([]);
    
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
    getItemId: (item) => item.workflowId,
  });
  
  // CSV Export
  const csvExport = useCSVExport({
    data: sorting.sortedData,
    filename: 'workflows',
    columns: [
      { key: 'workflowId', header: 'Workflow ID' },
      { key: 'code', header: 'Code' },
      { key: 'name', header: 'Name' },
      { key: 'description', header: 'Description' },
    ],
  });
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingWorkflow, setEditingWorkflow] = useState<Workflow | null>(null);
  const [deletingWorkflow, setDeletingWorkflow] = useState<Workflow | null>(null);
  const [bulkDeleteDialogOpen, setBulkDeleteDialogOpen] = useState(false);
  const [formData, setFormData] = useState({
    code: "",
    name: "",
    description: ""
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.workflows.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load workflows:", error);
      toast.error("Failed to load workflows");
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingWorkflow(null);
    setFormData({
    code: "",
    name: "",
    description: ""
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: Workflow) => {
    setEditingWorkflow(item);
    setFormData({
      code: item.code || "",
      name: item.name || "",
      description: item.description || ""
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: Workflow) => {
    setDeletingWorkflow(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingWorkflow) {
        await api.workflows.update(editingWorkflow.workflowId, formData);
        toast.success("Workflow updated successfully");
      } else {
        await api.workflows.create(formData);
        toast.success("Workflow created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving workflow:", error);
      toast.error("Failed to save workflow");
    }
  };

  const confirmDelete = async () => {
    if (!deletingWorkflow) return;
    try {
      await api.workflows.delete(deletingWorkflow.workflowId);
      toast.success("Workflow deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting workflow:", error);
      toast.error("Failed to delete workflow");
    }
  };

  const handleBulkDelete = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) => api.workflows.delete(item.workflowId))
      );
      toast.success(`${bulkSelect.selectedCount} workflows deleted successfully`);
      setBulkDeleteDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deleting workflows:", error);
      toast.error("Failed to delete workflows");
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">Workflows</h1>
            <p className="text-muted-foreground mt-1">
              Manage workflows in the ACE Registry
            </p>
          </div>
          <div className="flex gap-2">
            <Button variant="outline" onClick={csvExport.exportToCSV}>
              <Download className="h-4 w-4 mr-2" />
              Export CSV
            </Button>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add Workflow
            </Button>
          </div>
        </div>

        <div className="flex items-center gap-4">
          <SearchBar
            placeholder="Search workflows by name or description..."
            onSearch={search.setSearchQuery}
          />
          {search.resultCount !== data.length && (
            <span className="text-sm text-muted-foreground">
              {search.resultCount} of {data.length} workflows
            </span>
          )}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={Workflow}
                title="No workflows found"
                description="Get started by creating your first workflow"
                action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add Workflow
                  </Button>
                }
              />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead className="w-12"><Checkbox checked={bulkSelect.isAllSelected} onCheckedChange={bulkSelect.toggleSelectAll} aria-label="Select all" /></TableHead>
                    <SortableTableHead column="code" label="Code" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="name" label="Name" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="description" label="Description" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
                    <TableRow key={item.workflowId}>
                      <TableCell><Checkbox checked={bulkSelect.isSelected(item.workflowId)} onCheckedChange={() => bulkSelect.toggleSelect(item.workflowId)} aria-label={`Select ${item.name}`} /></TableCell>
                      <TableCell className="font-medium">{item.code || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.name || "—"}</TableCell>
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
              {editingWorkflow ? "Edit Workflow" : "Create Workflow"}
            </DialogTitle>
            <DialogDescription>
              {editingWorkflow
                ? "Update the workflow details below"
                : "Enter the details for the new workflow"}
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
            <div className="space-y-2">
              <Label htmlFor="code">Code *</Label>
              <Input
                id="code"
                type="text"
                value={formData.code}
                onChange={(e) => setFormData({ ...formData, code: e.target.value })}
                placeholder="Enter code"
              />
            </div>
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
            <Button onClick={handleSubmit} disabled={!formData.code.trim()}>
              {editingWorkflow ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete Workflow"
        description={`Are you sure you want to delete this workflow? This action cannot be undone.`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />

      <ConfirmDialog open={bulkDeleteDialogOpen} onOpenChange={setBulkDeleteDialogOpen} title="Delete Multiple Workflows" description={`Are you sure you want to delete ${bulkSelect.selectedCount} workflows? This action cannot be undone.`} onConfirm={handleBulkDelete} confirmText="Delete All" variant="destructive" />

      <BulkActionBar selectedCount={bulkSelect.selectedCount} onClearSelection={bulkSelect.clearSelection} onBulkDelete={() => setBulkDeleteDialogOpen(true)} />
    </DashboardLayout>
  );
}
