import { TableHead } from "@/components/ui/table";
import { ArrowUpDown, ArrowUp, ArrowDown } from "lucide-react";
import { cn } from "@/lib/utils";

interface SortableTableHeadProps<T> {
  column: keyof T;
  label: string;
  sortColumn: keyof T | null;
  sortDirection: 'asc' | 'desc' | null;
  onSort: (column: keyof T) => void;
  className?: string;
}

export default function SortableTableHead<T>({
  column,
  label,
  sortColumn,
  sortDirection,
  onSort,
  className,
}: SortableTableHeadProps<T>) {
  const isActive = sortColumn === column;

  return (
    <TableHead className={cn("cursor-pointer select-none", className)} onClick={() => onSort(column)}>
      <div className="flex items-center gap-2">
        <span>{label}</span>
        {isActive && sortDirection === 'asc' && (
          <ArrowUp className="h-4 w-4" />
        )}
        {isActive && sortDirection === 'desc' && (
          <ArrowDown className="h-4 w-4" />
        )}
        {!isActive && (
          <ArrowUpDown className="h-4 w-4 opacity-30" />
        )}
      </div>
    </TableHead>
  );
}
