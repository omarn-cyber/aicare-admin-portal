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
import { Plus, Pencil, Trash2, Link } from "lucide-react";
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

interface IntegrationProfile {
  profileId: string;
  actionType: string;
  dataType: string;
  isActive: boolean;
}

export default function IntegrationProfiles() {
  const [data, setData] = useState<IntegrationProfile[]>([]);
    
  // Search and filter
  const search = useSearch({
    data,
    searchFields: ['actionType', 'dataType']
  });
  
  // Sorting
  const sorting = useSorting({ data: search.filteredData });
  
  // Pagination on sorted data
  const pagination = usePagination({ data: sorting.sortedData, initialPageSize: 10 });
  
  // Bulk selection
  const bulkSelect = useBulkSelect({
    data: pagination.paginatedData,
    getItemId: (item) => item.profileId,
  });
  
  // CSV Export
  const csvExport = useCSVExport({
    data: sorting.sortedData,
    filename: 'integration_profiles',
    columns: [
      { key: 'profileId', header: 'Profile ID' },
      { key: 'actionType', header: 'Action Type' },
      { key: 'dataType', header: 'Data Type' },
      { key: 'isActive', header: 'Is Active' },
    ],
  });
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingIntegrationProfile, setEditingIntegrationProfile] = useState<IntegrationProfile | null>(null);
  const [deletingIntegrationProfile, setDeletingIntegrationProfile] = useState<IntegrationProfile | null>(null);
  const [bulkDeleteDialogOpen, setBulkDeleteDialogOpen] = useState(false);
  const [bulkActivateDialogOpen, setBulkActivateDialogOpen] = useState(false);
  const [bulkDeactivateDialogOpen, setBulkDeactivateDialogOpen] = useState(false);
  const [formData, setFormData] = useState({
    actionType: "",
    dataType: "",
    isActive: true
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.integrationProfiles.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load integrationProfiles:", error);
      toast.error("Failed to load integrationProfiles");
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingIntegrationProfile(null);
    setFormData({
    actionType: "",
    dataType: "",
    isActive: true
    });
    setDialogOpen(true);
  };

  const handleEdit = (item: IntegrationProfile) => {
    setEditingIntegrationProfile(item);
    setFormData({
      actionType: item.actionType || "",
      dataType: item.dataType || "",
      isActive: item.isActive
    });
    setDialogOpen(true);
  };

  const handleDelete = (item: IntegrationProfile) => {
    setDeletingIntegrationProfile(item);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      if (editingIntegrationProfile) {
        await api.integrationProfiles.update(editingIntegrationProfile.profileId, formData);
        toast.success("IntegrationProfile updated successfully");
      } else {
        await api.integrationProfiles.create(formData);
        toast.success("IntegrationProfile created successfully");
      }
      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error saving integrationProfile:", error);
      toast.error("Failed to save integrationProfile");
    }
  };

  const confirmDelete = async () => {
    if (!deletingIntegrationProfile) return;
    try {
      await api.integrationProfiles.delete(deletingIntegrationProfile.profileId);
      toast.success("IntegrationProfile deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Error deleting integrationProfile:", error);
      toast.error("Failed to delete integrationProfile");
    }
  };

  const handleBulkDelete = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) => api.integrationProfiles.delete(item.profileId))
      );
      toast.success(`${bulkSelect.selectedCount} integration profiles deleted successfully`);
      setBulkDeleteDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deleting integration profiles:", error);
      toast.error("Failed to delete integration profiles");
    }
  };

  const handleBulkActivate = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) =>
          api.integrationProfiles.update(item.profileId, { ...item, isActive: true })
        )
      );
      toast.success(`${bulkSelect.selectedCount} integration profiles activated successfully`);
      setBulkActivateDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error activating integration profiles:", error);
      toast.error("Failed to activate integration profiles");
    }
  };

  const handleBulkDeactivate = async () => {
    try {
      await Promise.all(
        bulkSelect.selectedItems.map((item) =>
          api.integrationProfiles.update(item.profileId, { ...item, isActive: false })
        )
      );
      toast.success(`${bulkSelect.selectedCount} integration profiles deactivated successfully`);
      setBulkDeactivateDialogOpen(false);
      bulkSelect.clearSelection();
      loadData();
    } catch (error) {
      console.error("Error deactivating integration profiles:", error);
      toast.error("Failed to deactivate integration profiles");
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">IntegrationProfiles</h1>
            <p className="text-muted-foreground mt-1">
              Manage facility-specific integration profiles
            </p>
          </div>
          <div className="flex gap-2">
            <Button variant="outline" onClick={csvExport.exportToCSV}>
              <Download className="h-4 w-4 mr-2" />
              Export CSV
            </Button>
            <Button onClick={handleCreate}>
              <Plus className="h-4 w-4 mr-2" />
              Add IntegrationProfile
            </Button>
          </div>
        </div>

        <div className="flex items-center gap-4">
          <SearchBar
            placeholder="Search integration profiles by name or description..."
            onSearch={search.setSearchQuery}
          />
          {search.resultCount !== data.length && (
            <span className="text-sm text-muted-foreground">
              {search.resultCount} of {data.length} profiles
            </span>
          )}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={Link}
                title="No integrationProfiles found"
                description="Get started by creating your first integrationProfile"
                action={
                  <Button onClick={handleCreate}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add IntegrationProfile
                  </Button>
                }
              />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead className="w-12">
                      <Checkbox checked={bulkSelect.isAllSelected} onCheckedChange={bulkSelect.toggleSelectAll} aria-label="Select all" />
                    </TableHead>
                    <SortableTableHead column="actionType" label="Action Type" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="dataType" label="Data Type" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="isActive" label="Is Active" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
                    <TableRow key={item.profileId}>
                      <TableCell>
                        <Checkbox checked={bulkSelect.isSelected(item.profileId)} onCheckedChange={() => bulkSelect.toggleSelect(item.profileId)} aria-label={`Select ${item.actionType}`} />
                      </TableCell>
                      <TableCell className="font-medium">{item.actionType || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.dataType || "—"}</TableCell>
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
              {editingIntegrationProfile ? "Edit IntegrationProfile" : "Create IntegrationProfile"}
            </DialogTitle>
            <DialogDescription>
              {editingIntegrationProfile
                ? "Update the integrationProfile details below"
                : "Enter the details for the new integrationProfile"}
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
            <div className="space-y-2">
              <Label htmlFor="actionType">Action Type *</Label>
              <Input
                id="actionType"
                type="text"
                value={formData.actionType}
                onChange={(e) => setFormData({ ...formData, actionType: e.target.value })}
                placeholder="Enter action type"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="dataType">Data Type</Label>
              <Input
                id="dataType"
                type="text"
                value={formData.dataType}
                onChange={(e) => setFormData({ ...formData, dataType: e.target.value })}
                placeholder="Enter data type"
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
            <Button onClick={handleSubmit} disabled={!formData.actionType.trim()}>
              {editingIntegrationProfile ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete IntegrationProfile"
        description={`Are you sure you want to delete this integrationProfile? This action cannot be undone.`}
        onConfirm={confirmDelete}
        confirmText="Delete"
        variant="destructive"
      />

      <ConfirmDialog open={bulkDeleteDialogOpen} onOpenChange={setBulkDeleteDialogOpen} title="Delete Multiple Integration Profiles" description={`Are you sure you want to delete ${bulkSelect.selectedCount} integration profiles? This action cannot be undone.`} onConfirm={handleBulkDelete} confirmText="Delete All" variant="destructive" />
      <ConfirmDialog open={bulkActivateDialogOpen} onOpenChange={setBulkActivateDialogOpen} title="Activate Multiple Integration Profiles" description={`Are you sure you want to activate ${bulkSelect.selectedCount} integration profiles?`} onConfirm={handleBulkActivate} confirmText="Activate All" />
      <ConfirmDialog open={bulkDeactivateDialogOpen} onOpenChange={setBulkDeactivateDialogOpen} title="Deactivate Multiple Integration Profiles" description={`Are you sure you want to deactivate ${bulkSelect.selectedCount} integration profiles?`} onConfirm={handleBulkDeactivate} confirmText="Deactivate All" />

      <BulkActionBar selectedCount={bulkSelect.selectedCount} onClearSelection={bulkSelect.clearSelection} onBulkDelete={() => setBulkDeleteDialogOpen(true)} onBulkActivate={() => setBulkActivateDialogOpen(true)} onBulkDeactivate={() => setBulkDeactivateDialogOpen(true)} />
    </DashboardLayout>
  );
}
