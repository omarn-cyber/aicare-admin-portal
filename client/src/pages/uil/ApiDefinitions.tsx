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
import { Plus, Pencil, Trash2, Database } from "lucide-react";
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
import MultiSelectFilter from "@/components/MultiSelectFilter";
import FilterPresets from "@/components/FilterPresets";
import { X } from "lucide-react";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

interface ApiDefinition {
  apiId: string;
  name: string;
  category: string;
  method: string;
  baseUrl: string;
  pathTemplate: string;
}

export default function ApiDefinitions() {
  const [data, setData] = useState<ApiDefinition[]>([]);
  
  // Search
  const search = useSearch({
    data,
    searchFields: ['name', 'baseUrl', 'pathTemplate'],
  });
  
  // Sorting
  const sorting = useSorting({ data: search.filteredData });
  
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingApiDefinition, setEditingApiDefinition] = useState<ApiDefinition | null>(null);
  const [deletingApiDefinition, setDeletingApiDefinition] = useState<ApiDefinition | null>(null);
  const [bulkDeleteDialogOpen, setBulkDeleteDialogOpen] = useState(false);
  const [selectedMethods, setSelectedMethods] = useState<string[]>([]);
  
  // Available HTTP methods
  const availableMethods = ['GET', 'POST', 'PUT', 'DELETE', 'PATCH'];
  
  // Apply method filter
  const methodFilteredData = selectedMethods.length > 0
    ? sorting.sortedData.filter(item => selectedMethods.includes(item.method))
    : sorting.sortedData;
  
  const clearAllFilters = () => {
    search.setSearchQuery("");
    setSelectedMethods([]);
  };
  
  const hasActiveFilters = search.searchQuery || selectedMethods.length > 0;
  
  // Pagination on method-filtered data
  const pagination = usePagination({ data: methodFilteredData, initialPageSize: 10 });
  
  // Bulk selection
  const bulkSelect = useBulkSelect({
    data: pagination.paginatedData,
    getItemId: (item) => item.apiId,
  });
  
  // CSV Export (export filtered data)
  const csvExport = useCSVExport({
    data: methodFilteredData,
    filename: 'api_definitions',
    columns: [
      { key: 'apiId', header: 'API ID' },
      { key: 'name', header: 'Name' },
      { key: 'category', header: 'Category' },
      { key: 'method', header: 'Method' },
      { key: 'baseUrl', header: 'Base URL' },
      { key: 'pathTemplate', header: 'Path Template' },
    ],
  });
  const [formData, setFormData] = useState({
    name: "",
    category: "",
    method: "",
    baseUrl: "",
    pathTemplate: ""
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.apiDefinitions.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load apiDefinitions:", error);
      toast.error("Failed to load apiDefinitions");
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingApiDefinition(null);
    setFormData({
    name: "",
    category: "",
    method: "",
    baseUrl: "",
    pathTemplate: ""
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: ApiDefinition) => {
    setEditingApiDefinition(item);
    setFormData({
      name: item.name || "",
      category: item.category || "",
      method: item.method || "",
      baseUrl: item.baseUrl || "",
      pathTemplate: item.pathTemplate || ""
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: ApiDefinition) => {
    setDeletingApiDefinition(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingApiDefinition) {
        await api.apiDefinitions.update(editingApiDefinition.apiId, formData);
        toast.success("ApiDefinition updated successfully");
      } else {
        await api.apiDefinitions.create(formData);
        toast.success("ApiDefinition created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving apiDefinition:", error);
      toast.error("Failed to save apiDefinition");
    }
  };

  const confirmDelete = async () => {
    if (!deletingApiDefinition) return;
    try {
      await api.apiDefinitions.delete(deletingApiDefinition.apiId);
      toast.success("ApiDefinition deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting apiDefinition:", error);
      toast.error("Failed to delete apiDefinition");
    }
  };

  const handleBulkDelete = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) => api.apiDefinitions.delete(item.apiId))
      );
      toast.success(`${bulkSelect.selectedCount} API definitions deleted successfully`);
      setBulkDeleteDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deleting API definitions:", error);
      toast.error("Failed to delete API definitions");
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">ApiDefinitions</h1>
            <p className="text-muted-foreground mt-1">
              Manage API definitions for external integrations
            </p>
          </div>
          <div className="flex gap-2">
            <Button variant="outline" onClick={csvExport.exportToCSV}>
              <Download className="h-4 w-4 mr-2" />
              Export CSV
            </Button>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add ApiDefinition
            </Button>
          </div>
        </div>

        <div className="space-y-4">
          <div className="flex items-center gap-4 flex-wrap">
            <SearchBar
              placeholder="Search API definitions by name or endpoint..."
              onSearch={search.setSearchQuery}
            />
            <MultiSelectFilter
              options={availableMethods}
              selectedValues={selectedMethods}
              onChange={setSelectedMethods}
              placeholder="Filter by method"
              label="HTTP Methods"
            />
            <FilterPresets
              currentFilters={{ searchQuery: search.searchQuery, selectedMethods }}
              onLoadPreset={(filters) => {
                search.setSearchQuery(filters.searchQuery || "");
                setSelectedMethods(filters.selectedMethods || []);
              }}
              storageKey="api-definitions-filter-presets"
            />
            {hasActiveFilters && (
              <Button variant="ghost" size="sm" onClick={clearAllFilters}>
                <X className="h-4 w-4 mr-2" />
                Clear All Filters
              </Button>
            )}
          </div>
          {methodFilteredData.length !== data.length && (
            <span className="text-sm text-muted-foreground">
              Showing {methodFilteredData.length} of {data.length} definitions
            </span>
          )}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={Database}
                title="No apiDefinitions found"
                description="Get started by creating your first apiDefinition"
                action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add ApiDefinition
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
                    <SortableTableHead column="name" label="Name" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="category" label="Category" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="method" label="Method" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="baseUrl" label="Base URL" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="pathTemplate" label="Path Template" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
                    <TableRow key={item.apiId}>
                      <TableCell>
                        <Checkbox
                          checked={bulkSelect.isSelected(item.apiId)}
                          onCheckedChange={() => bulkSelect.toggleSelect(item.apiId)}
                          aria-label={`Select ${item.name}`}
                        />
                      </TableCell>
                      <TableCell className="font-medium">{item.name || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.category || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.method || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.baseUrl || "—"}</TableCell>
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
              {editingApiDefinition ? "Edit ApiDefinition" : "Create ApiDefinition"}
            </DialogTitle>
            <DialogDescription>
              {editingApiDefinition
                ? "Update the apiDefinition details below"
                : "Enter the details for the new apiDefinition"}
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
              <Label htmlFor="category">Category *</Label>
              <Input
                id="category"
                type="text"
                value={formData.category}
                onChange={(e) => setFormData({ ...formData, category: e.target.value })}
                placeholder="Enter category"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="method">Method *</Label>
              <select
                id="method"
                value={formData.method}
                onChange={(e) => setFormData({ ...formData, method: e.target.value })}
                className="flex h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm"
              >
                <option value="">Select method</option>
                <option value="GET">GET</option>
                <option value="POST">POST</option>
                <option value="PUT">PUT</option>
                <option value="DELETE">DELETE</option>
              </select>
            </div>
            <div className="space-y-2">
              <Label htmlFor="baseUrl">Base URL *</Label>
              <Input
                id="baseUrl"
                type="text"
                value={formData.baseUrl}
                onChange={(e) => setFormData({ ...formData, baseUrl: e.target.value })}
                placeholder="Enter base url"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="pathTemplate">Path Template</Label>
              <Input
                id="pathTemplate"
                type="text"
                value={formData.pathTemplate}
                onChange={(e) => setFormData({ ...formData, pathTemplate: e.target.value })}
                placeholder="Enter path template"
              />
            </div>
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setDialogOpen(false)}>
              Cancel
            </Button>
            <Button onClick={handleSubmit} disabled={!formData.name.trim()}>
              {editingApiDefinition ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete ApiDefinition"
        description={`Are you sure you want to delete this apiDefinition? This action cannot be undone.`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />

      <ConfirmDialog
        open={bulkDeleteDialogOpen}
        onOpenChange={setBulkDeleteDialogOpen}
        title="Delete Multiple API Definitions"
        description={`Are you sure you want to delete ${bulkSelect.selectedCount} API definitions? This action cannot be undone.`}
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
