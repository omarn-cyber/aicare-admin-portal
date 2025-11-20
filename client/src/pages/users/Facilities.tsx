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
import { Plus, Pencil, Trash2, Building2 } from "lucide-react";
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

interface Facility {
  facilityId: number;
  name: string;
  location: string;
  contactEmail: string;
  isActive: boolean;
}

export default function Facilities() {
  const [data, setData] = useState<Facility[]>([]);
  
  // Search and filter
  const search = useSearch({
    data,
    searchFields: ['name', 'location', 'contactEmail'],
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
    getItemId: (item) => item.facilityId,
  });
  
  // CSV Export
  const csvExport = useCSVExport({
    data: sorting.sortedData,
    filename: 'facilities',
    columns: [
      { key: 'facilityId', header: 'Facility ID' },
      { key: 'name', header: 'Name' },
      { key: 'location', header: 'Location' },
      { key: 'contactEmail', header: 'Contact Email' },
      { key: 'isActive', header: 'Is Active' },
    ],
  });
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingFacility, setEditingFacility] = useState<Facility | null>(null);
  const [deletingFacility, setDeletingFacility] = useState<Facility | null>(null);
  const [bulkDeleteDialogOpen, setBulkDeleteDialogOpen] = useState(false);
  const [bulkActivateDialogOpen, setBulkActivateDialogOpen] = useState(false);
  const [bulkDeactivateDialogOpen, setBulkDeactivateDialogOpen] = useState(false);
  const [batchImportOpen, setBatchImportOpen] = useState(false);
  const [formData, setFormData] = useState({
    name: "",
    location: "",
    contactEmail: "",
    isActive: true
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.facilities.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load facilities:", error);
      toast.error("Failed to load facilities");
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingFacility(null);
    setFormData({
    name: "",
    location: "",
    contactEmail: "",
    isActive: true
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: Facility) => {
    setEditingFacility(item);
    setFormData({
      name: item.name || "",
      location: item.location || "",
      contactEmail: item.contactEmail || "",
      isActive: item.isActive
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: Facility) => {
    setDeletingFacility(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingFacility) {
        await api.facilities.update(editingFacility.facilityId, formData);
        toast.success("Facility updated successfully");
      } else {
        await api.facilities.create(formData);
        toast.success("Facility created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving facility:", error);
      toast.error("Failed to save facility");
    }
  };

  const confirmDelete = async () => {
    if (!deletingFacility) return;
    try {
      await api.facilities.delete(deletingFacility.facilityId);
      toast.success("Facility deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting facility:", error);
      toast.error("Failed to delete facility");
    }
  };

  const handleBulkDelete = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) => api.facilities.delete(item.facilityId))
      );
      toast.success(`${bulkSelect.selectedCount} facilities deleted successfully`);
      setBulkDeleteDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deleting facilities:", error);
      toast.error("Failed to delete facilities");
    }
  };

  const handleBulkActivate = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) =>
          api.facilities.update(item.facilityId, { ...item, isActive: true })
        )
      );
      toast.success(`${bulkSelect.selectedCount} facilities activated successfully`);
      setBulkActivateDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error activating facilities:", error);
      toast.error("Failed to activate facilities");
    }
  };

  const handleBatchImport = async (importedData: any[]) => {
    const results = { success: 0, failed: 0, errors: [] as any[] };
    
    for (let i = 0; i < importedData.length; i++) {
      try {
        await api.facilities.create(importedData[i]);
        results.success++;
      } catch (error: any) {
        results.failed++;
        results.errors.push({
          row: i + 2,
          field: "general",
          message: error.message || "Failed to create facility"
        });
      }
    }
    
    if (results.success > 0) {
      await loadData();
    }
    
    return results;
  };
  
  const confirmBulkDeactivate = async () => {    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) =>
          api.facilities.update(item.facilityId, { ...item, isActive: false })
        )
      );
      toast.success(`${bulkSelect.selectedCount} facilities deactivated successfully`);
      setBulkDeactivateDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deactivating facilities:", error);
      toast.error("Failed to deactivate facilities");
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">Facilities</h1>
            <p className="text-muted-foreground mt-1">
              Manage healthcare facilities in the system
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
              Add Facility
            </Button>
          </div>
        </div>

        <div className="flex items-center gap-4">
          <SearchBar
            placeholder="Search facilities by name, location, or email..."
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
              {search.resultCount} of {data.length} facilities
            </span>
          )}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={Building2}
                title="No facilities found"
                description="Get started by creating your first facility"
                action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add Facility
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
                      column="location"
                      label="Location"
                      sortColumn={sorting.sortColumn}
                      sortDirection={sorting.sortDirection}
                      onSort={sorting.handleSort}
                    />
                    <SortableTableHead
                      column="contactEmail"
                      label="Contact Email"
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
                    <TableRow key={item.facilityId}>
                      <TableCell>
                        <Checkbox
                          checked={bulkSelect.isSelected(item.facilityId)}
                          onCheckedChange={() => bulkSelect.toggleSelect(item.facilityId)}
                          aria-label={`Select ${item.name}`}
                        />
                      </TableCell>
                      <TableCell className="font-medium">{item.name || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.location || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.contactEmail || "—"}</TableCell>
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
              {editingFacility ? "Edit Facility" : "Create Facility"}
            </DialogTitle>
            <DialogDescription>
              {editingFacility
                ? "Update the facility details below"
                : "Enter the details for the new facility"}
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
              <Label htmlFor="location">Location</Label>
              <Input
                id="location"
                type="text"
                value={formData.location}
                onChange={(e) => setFormData({ ...formData, location: e.target.value })}
                placeholder="Enter location"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="contactEmail">Contact Email</Label>
              <Input
                id="contactEmail"
                type="email"
                value={formData.contactEmail}
                onChange={(e) => setFormData({ ...formData, contactEmail: e.target.value })}
                placeholder="Enter contact email"
              />
            </div>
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
            <Button onClick={handleSubmit} disabled={!formData.name.trim()}>
              {editingFacility ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete Facility"
        description={`Are you sure you want to delete this facility? This action cannot be undone.`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />

      <ConfirmDialog
        open={bulkDeleteDialogOpen}
        onOpenChange={setBulkDeleteDialogOpen}
        title="Delete Multiple Facilities"
        description={`Are you sure you want to delete ${bulkSelect.selectedCount} facilities? This action cannot be undone.`}
        onConfirm={handleBulkDelete}
        confirmText="Delete All"
        variant="destructive"
      />

      <ConfirmDialog
        open={bulkActivateDialogOpen}
        onOpenChange={setBulkActivateDialogOpen}
        title="Activate Multiple Facilities"
        description={`Are you sure you want to activate ${bulkSelect.selectedCount} facilities?`}
        onConfirm={handleBulkActivate}
        confirmText="Activate All"
      />

      <ConfirmDialog
        open={bulkDeactivateDialogOpen}
        onOpenChange={setBulkDeactivateDialogOpen}
        title="Deactivate Multiple Facilities"
        description={`Are you sure you want to deactivate ${bulkSelect.selectedCount} facilities?`}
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
            <DialogTitle>Batch Import Facilities</DialogTitle>
            <DialogDescription>
              Upload a CSV or Excel file to import multiple facilities at once
            </DialogDescription>
          </DialogHeader>
          <BatchImport
            entityType="Facility"
            requiredFields={["name", "location", "contactEmail"]}
            optionalFields={["isActive"]}
            onImport={handleBatchImport}
            sampleData={[
              { name: "City Hospital", location: "123 Main St", contactEmail: "info@cityhospital.com", isActive: true },
              { name: "County Clinic", location: "456 Oak Ave", contactEmail: "contact@countyclinic.com", isActive: true },
            ]}
          />
        </DialogContent>
      </Dialog>
    </DashboardLayout>
  );
}
