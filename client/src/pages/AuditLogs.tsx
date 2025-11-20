import DashboardLayout from "@/components/DashboardLayout";
import { Card, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";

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
import { Plus, Pencil, Trash2, Activity } from "lucide-react";
import { toast } from "sonner";
import LoadingSkeleton from "@/components/LoadingSkeleton";
import EmptyState from "@/components/EmptyState";
import { Badge } from "@/components/ui/badge";
import { usePagination } from "@/hooks/usePagination";
import TablePagination from "@/components/TablePagination";
import { useSearch } from "@/hooks/useSearch";
import SearchBar from "@/components/SearchBar";
import { useCSVExport } from "@/hooks/useCSVExport";
import { Download, X } from "lucide-react";
import { useSorting } from "@/hooks/useSorting";
import SortableTableHead from "@/components/SortableTableHead";
import DateRangePicker from "@/components/DateRangePicker";
import FilterPresets from "@/components/FilterPresets";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

interface AuditLog {
  userId: string;
  actionType: string;
  entityType: string;
  entityId: string;
  timestamp: string;
  status: string;
  oldValue?: string;
  newValue?: string;
  auditId: string;

}

export default function AuditLogs() {
  const [data, setData] = useState<AuditLog[]>([]);
    
  // Search and filter
  const search = useSearch({
    data,
    searchFields: ['actionType', 'entityType', 'userId', 'entityId']
  });
  
  // Sorting
  const sorting = useSorting({ data: search.filteredData });
  
  const [loading, setLoading] = useState(true);
  
  // Date range filtering
  const [startDate, setStartDate] = useState<Date | null>(null);
  const [endDate, setEndDate] = useState<Date | null>(null);
  
  // Apply date range filter
  const dateFilteredData = sorting.sortedData.filter((item) => {
    if (!startDate && !endDate) return true;
    const itemDate = new Date(item.timestamp);
    if (startDate && itemDate < startDate) return false;
    if (endDate) {
      const endOfDay = new Date(endDate);
      endOfDay.setHours(23, 59, 59, 999);
      if (itemDate > endOfDay) return false;
    }
    return true;
  });
  
  const clearDateRange = () => {
    setStartDate(null);
    setEndDate(null);
  };
  
  const clearAllFilters = () => {
    search.setSearchQuery("");
    clearDateRange();
  };
  
  const hasActiveFilters = search.searchQuery || startDate || endDate;
  
  // Pagination on date-filtered data
  const paginationData = usePagination({ data: dateFilteredData, initialPageSize: 10 });
  
  // CSV Export (export filtered data)
  const csvExport = useCSVExport({
    data: dateFilteredData,
    filename: 'audit_logs',
    columns: [
      { key: 'auditId', header: 'Audit ID' },
      { key: 'actionType', header: 'Action Type' },
      { key: 'entityType', header: 'Entity Type' },
      { key: 'userId', header: 'User ID' },
      { key: 'entityId', header: 'Entity ID' },
      { key: 'timestamp', header: 'Timestamp' },
      { key: 'status', header: 'Status' },
    ],
  });


  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.auditLogs.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load auditLogs:", error);
      toast.error("Failed to load auditLogs");
    } finally {
      setLoading(false);
    }
  };


  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">AuditLogs</h1>
            <p className="text-muted-foreground mt-1">
              View system audit logs
            </p>
          </div>
          <Button variant="outline" onClick={csvExport.exportToCSV}>
            <Download className="h-4 w-4 mr-2" />
            Export CSV
          </Button>
        </div>

        <div className="space-y-4">
          <div className="flex items-center gap-4 flex-wrap">
            <SearchBar
              placeholder="Search logs by action, entity, or user..."
              onSearch={search.setSearchQuery}
            />
            <DateRangePicker
              startDate={startDate}
              endDate={endDate}
              onStartDateChange={setStartDate}
              onEndDateChange={setEndDate}
              onClear={clearDateRange}
              placeholder="Filter by date range"
            />
            <FilterPresets
              currentFilters={{ searchQuery: search.searchQuery, startDate, endDate }}
              onLoadPreset={(filters) => {
                search.setSearchQuery(filters.searchQuery || "");
                setStartDate(filters.startDate ? new Date(filters.startDate) : null);
                setEndDate(filters.endDate ? new Date(filters.endDate) : null);
              }}
              storageKey="auditlogs-filter-presets"
            />
            {hasActiveFilters && (
              <Button variant="ghost" size="sm" onClick={clearAllFilters}>
                <X className="h-4 w-4 mr-2" />
                Clear All Filters
              </Button>
            )}
          </div>
          {dateFilteredData.length !== data.length && (
            <span className="text-sm text-muted-foreground">
              Showing {dateFilteredData.length} of {data.length} logs
            </span>
          )}
        </div>

        <Card>
          <CardContent className="p-6">
            {loading ? (
              <LoadingSkeleton rows={5} />
            ) : data.length === 0 ? (
              <EmptyState
                icon={Activity}
                title="No auditLogs found"
                description="Audit logs will appear here as they are generated"
                
              />
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <SortableTableHead column="timestamp" label="Timestamp" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="userId" label="User ID" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="actionType" label="Action Type" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                    <SortableTableHead column="status" label="Status" sortColumn={sorting.sortColumn} sortDirection={sorting.sortDirection} onSort={sorting.handleSort} />
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {paginationData.paginatedData.map((item) => (
                    <TableRow key={item.auditId}>
                      <TableCell className="font-medium">{item.timestamp || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.userId || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.actionType || "—"}</TableCell>
                      <TableCell className="text-muted-foreground">{item.status || "—"}</TableCell>
                      
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
            {!loading && data.length > 0 && (
              <TablePagination
                currentPage={paginationData.currentPage}
                totalPages={paginationData.totalPages}
                pageSize={paginationData.pageSize}
                startIndex={paginationData.startIndex}
                endIndex={paginationData.endIndex}
                totalItems={paginationData.totalItems}
                onPageChange={paginationData.goToPage}
                onPageSizeChange={paginationData.setPageSize}
                onPrevious={paginationData.previousPage}
                onNext={paginationData.nextPage}
              />
            )}
          </CardContent>
        </Card>
      </div>

    </DashboardLayout>
  );
}
