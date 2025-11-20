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
import { Plus, Pencil, Trash2, FileText } from "lucide-react";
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

interface Prompt {
  promptId: string;
  name: string;
  description: string;
  language: string;
}

export default function Prompts() {
  const [data, setData] = useState<Prompt[]>([]);
    
  // Search and filter
  const search = useSearch({
    data,
    searchFields: ['name', 'description', 'language']
  });
  
  // Sorting
  const sorting = useSorting({ data: search.filteredData });
  
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingPrompt, setEditingPrompt] = useState<Prompt | null>(null);
  const [deletingPrompt, setDeletingPrompt] = useState<Prompt | null>(null);
  const [bulkDeleteDialogOpen, setBulkDeleteDialogOpen] = useState(false);
  const [selectedLanguages, setSelectedLanguages] = useState<string[]>([]);
  
  // Get unique languages from data
  const availableLanguages = Array.from(new Set(data.map(item => item.language).filter(Boolean)));
  
  // Apply language filter
  const languageFilteredData = selectedLanguages.length > 0
    ? sorting.sortedData.filter(item => selectedLanguages.includes(item.language))
    : sorting.sortedData;
  
  const clearAllFilters = () => {
    search.setSearchQuery("");
    setSelectedLanguages([]);
  };
  
  const hasActiveFilters = search.searchQuery || selectedLanguages.length > 0;
  
  // Pagination on language-filtered data
  const pagination = usePagination({ data: languageFilteredData, initialPageSize: 10 });
  
  // Bulk selection
  const bulkSelect = useBulkSelect({
    data: pagination.paginatedData,
    getItemId: (item) => item.promptId,
  });
  
  // CSV Export (export filtered data)
  const csvExport = useCSVExport({
    data: languageFilteredData,
    filename: 'prompts',
    columns: [
      { key: 'promptId', header: 'Prompt ID' },
      { key: 'name', header: 'Name' },
      { key: 'description', header: 'Description' },
      { key: 'language', header: 'Language' },
    ],
  });
  const [formData, setFormData] = useState({
    name: "",
    description: "",
    language: ""
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.prompts.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load prompts:", error);
      toast.error("Failed to load prompts");
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingPrompt(null);
    setFormData({
    name: "",
    description: "",
    language: ""
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: Prompt) => {
    setEditingPrompt(item);
    setFormData({
      name: item.name || "",
      description: item.description || "",
      language: item.language || ""
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: Prompt) => {
    setDeletingPrompt(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingPrompt) {
        await api.prompts.update(editingPrompt.promptId, formData);
        toast.success("Prompt updated successfully");
      } else {
        await api.prompts.create(formData);
        toast.success("Prompt created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving prompt:", error);
      toast.error("Failed to save prompt");
    }
  };

  const confirmDelete = async () => {
    if (!deletingPrompt) return;
    try {
      await api.prompts.delete(deletingPrompt.promptId);
      toast.success("Prompt deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting prompt:", error);
      toast.error("Failed to delete prompt");
    }
  };

  const handleBulkDelete = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) => api.prompts.delete(item.promptId))
      );
      toast.success(`${bulkSelect.selectedCount} prompts deleted successfully`);
      setBulkDeleteDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deleting prompts:", error);
      toast.error("Failed to delete prompts");
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">Prompts</h1>
            <p className="text-muted-foreground mt-1">
              Manage AI prompts in the ACE Registry
            </p>
          </div>
          <div className="flex gap-2">
            <Button variant="outline" onClick={csvExport.exportToCSV}>
              <Download className="h-4 w-4 mr-2" />
              Export CSV
            </Button>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add Prompt
            </Button>
          </div>
        </div>

        <div className="space-y-4">
          <div className="flex items-center gap-4 flex-wrap">
            <SearchBar
              placeholder="Search prompts by name, description, or language..."
              onSearch={search.setSearchQuery}
            />
            <MultiSelectFilter
              options={availableLanguages}
              selectedValues={selectedLanguages}
              onChange={setSelectedLanguages}
              placeholder="Filter by language"
              label="Languages"
            />
            <FilterPresets
              currentFilters={{ searchQuery: search.searchQuery, selectedLanguages }}
              onLoadPreset={(filters) => {
                search.setSearchQuery(filters.searchQuery || "");
                setSelectedLanguages(filters.selectedLanguages || []);
              }}
              storageKey="prompts-filter-presets"
            />
            {hasActiveFilters && (
              <Button variant="ghost" size="sm" onClick={clearAllFilters}>
                <X className="h-4 w-4 mr-2" />
                Clear All Filters
              </Button>
            )}
          </div>
          {languageFilteredData.length !== data.length && (
            <span className="text-sm text-muted-foreground">
              Showing {languageFilteredData.length} of {data.length} prompts
            </span>
          )}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={FileText}
                title="No prompts found"
                description="Get started by creating your first prompt"
                action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add Prompt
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
                    <SortableTableHead column="language" label="Language" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
                    <TableRow key={item.promptId}>
                      <TableCell><Checkbox checked={bulkSelect.isSelected(item.promptId)} onCheckedChange={() => bulkSelect.toggleSelect(item.promptId)} aria-label={`Select ${item.name}`} /></TableCell>
                      <TableCell className="font-medium">{item.name || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.description || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.language || "—"}</TableCell>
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
              {editingPrompt ? "Edit Prompt" : "Create Prompt"}
            </DialogTitle>
            <DialogDescription>
              {editingPrompt
                ? "Update the prompt details below"
                : "Enter the details for the new prompt"}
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
            <div className="space-y-2">
              <Label htmlFor="language">Language *</Label>
              <Input
                id="language"
                type="text"
                value={formData.language}
                onChange={(e) => setFormData({ ...formData, language: e.target.value })}
                placeholder="Enter language"
              />
            </div>
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setDialogOpen(false)}>
              Cancel
            </Button>
            <Button onClick={handleSubmit} disabled={!formData.name.trim()}>
              {editingPrompt ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete Prompt"
        description={`Are you sure you want to delete this prompt? This action cannot be undone.`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />

      <ConfirmDialog open={bulkDeleteDialogOpen} onOpenChange={setBulkDeleteDialogOpen} title="Delete Multiple Prompts" description={`Are you sure you want to delete ${bulkSelect.selectedCount} prompts? This action cannot be undone.`} onConfirm={handleBulkDelete} confirmText="Delete All" variant="destructive" />

      <BulkActionBar selectedCount={bulkSelect.selectedCount} onClearSelection={bulkSelect.clearSelection} onBulkDelete={() => setBulkDeleteDialogOpen(true)} />
    </DashboardLayout>
  );
}
