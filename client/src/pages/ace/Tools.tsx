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
import { Plus, Pencil, Trash2, Wrench } from "lucide-react";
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

interface Tool {
  toolId: string;
  name: string;
  description: string;
}

export default function Tools() {
  const [data, setData] = useState<Tool[]>([]);
    
  // Search and filter
  const search = useSearch({
    data,
    searchFields: ['name', 'description']
  });
  
  // Sorting
  const sorting = useSorting({ data: search.filteredData });
  
  // Pagination on sorted data
  const pagination = usePagination({ data: sorting.sortedData, initialPageSize: 10 });
  
  // Bulk selection
  const bulkSelect = useBulkSelect({
    data: pagination.paginatedData,
    getItemId: (item) => item.toolId,
  });
  
  // CSV Export
  const csvExport = useCSVExport({
    data: sorting.sortedData,
    filename: 'tools',
    columns: [
      { key: 'toolId', header: 'Tool ID' },
      { key: 'name', header: 'Name' },
      { key: 'description', header: 'Description' },
    ],
  });
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingTool, setEditingTool] = useState<Tool | null>(null);
  const [deletingTool, setDeletingTool] = useState<Tool | null>(null);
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
      const response = await api.tools.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load tools:", error);
      toast.error("Failed to load tools");
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingTool(null);
    setFormData({
    name: "",
    description: ""
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: Tool) => {
    setEditingTool(item);
    setFormData({
      name: item.name || "",
      description: item.description || ""
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: Tool) => {
    setDeletingTool(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingTool) {
        await api.tools.update(editingTool.toolId, formData);
        toast.success("Tool updated successfully");
      } else {
        await api.tools.create(formData);
        toast.success("Tool created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving tool:", error);
      toast.error("Failed to save tool");
    }
  };

  const confirmDelete = async () => {
    if (!deletingTool) return;
    try {
      await api.tools.delete(deletingTool.toolId);
      toast.success("Tool deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting tool:", error);
      toast.error("Failed to delete tool");
    }
  };

  const handleBulkDelete = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) => api.tools.delete(item.toolId))
      );
      toast.success(`${bulkSelect.selectedCount} tools deleted successfully`);
      setBulkDeleteDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deleting tools:", error);
      toast.error("Failed to delete tools");
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">Tools</h1>
            <p className="text-muted-foreground mt-1">
              Manage reusable tools in the ACE Registry
            </p>
          </div>
          <div className="flex gap-2">
            <Button variant="outline" onClick={csvExport.exportToCSV}>
              <Download className="h-4 w-4 mr-2" />
              Export CSV
            </Button>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add Tool
            </Button>
          </div>
        </div>

        <div className="flex items-center gap-4">
          <SearchBar
            placeholder="Search tools by name or description..."
            onSearch={search.setSearchQuery}
          />
          {search.resultCount !== data.length && (
            <span className="text-sm text-muted-foreground">
              {search.resultCount} of {data.length} tools
            </span>
          )}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={Wrench}
                title="No tools found"
                description="Get started by creating your first tool"
                action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add Tool
                  </Button>
                }
              />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead className="w-12"><Checkbox checked={bulkSelect.isAllSelected} onCheckedChange={bulkSelect.toggleSelectAll} aria-label="Select all" /></TableHead>
                    <SortableTableHead column="name" label="Name" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="description" label="Description" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
                    <TableRow key={item.toolId}>
                      <TableCell><Checkbox checked={bulkSelect.isSelected(item.toolId)} onCheckedChange={() => bulkSelect.toggleSelect(item.toolId)} aria-label={`Select ${item.name}`} /></TableCell>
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
              {editingTool ? "Edit Tool" : "Create Tool"}
            </DialogTitle>
            <DialogDescription>
              {editingTool
                ? "Update the tool details below"
                : "Enter the details for the new tool"}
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
              {editingTool ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete Tool"
        description={`Are you sure you want to delete this tool? This action cannot be undone.`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />

      <ConfirmDialog open={bulkDeleteDialogOpen} onOpenChange={setBulkDeleteDialogOpen} title="Delete Multiple Tools" description={`Are you sure you want to delete ${bulkSelect.selectedCount} tools? This action cannot be undone.`} onConfirm={handleBulkDelete} confirmText="Delete All" variant="destructive" />

      <BulkActionBar selectedCount={bulkSelect.selectedCount} onClearSelection={bulkSelect.clearSelection} onBulkDelete={() => setBulkDeleteDialogOpen(true)} />
    </DashboardLayout>
  );
}
