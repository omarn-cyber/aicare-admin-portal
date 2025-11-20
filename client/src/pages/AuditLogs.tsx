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
  
  // Pagination on filtered data
  const pagination = usePagination({ data: search.filteredData, initialPageSize: 10 });
  const [loading, setLoading] = useState(true);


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
          
        </div>

        <div className="flex items-center gap-4">
          <SearchBar
            placeholder="Search logs by action, entity, or user..."
            onSearch={search.setSearchQuery}
          />
          {search.resultCount !== data.length && (
            <span className="text-sm text-muted-foreground">
              {search.resultCount} of {data.length} logs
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
                    <TableHead>Timestamp</TableHead>
                    <TableHead>User Id</TableHead>
                    <TableHead>Action Type</TableHead>
                    <TableHead>Status</TableHead>
                    
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {pagination.paginatedData.map((item) => (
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

    </DashboardLayout>
  );
}
