import { Button } from "@/components/ui/button";
import { Trash2, CheckCircle, XCircle, X } from "lucide-react";

interface BulkActionBarProps {
  selectedCount: number;
  onClearSelection: () => void;
  onBulkDelete?: () => void;
  onBulkActivate?: () => void;
  onBulkDeactivate?: () => void;
}

export default function BulkActionBar({
  selectedCount,
  onClearSelection,
  onBulkDelete,
  onBulkActivate,
  onBulkDeactivate,
}: BulkActionBarProps) {
  if (selectedCount === 0) return null;

  return (
    <div className="fixed bottom-6 left-1/2 transform -translate-x-1/2 z-50">
      <div className="bg-primary text-primary-foreground rounded-lg shadow-lg px-6 py-4 flex items-center gap-4">
        <span className="font-medium">
          {selectedCount} {selectedCount === 1 ? 'item' : 'items'} selected
        </span>
        
        <div className="flex items-center gap-2">
          {onBulkActivate && (
            <Button
              variant="secondary"
              size="sm"
              onClick={onBulkActivate}
              className="gap-2"
            >
              <CheckCircle className="h-4 w-4" />
              Activate
            </Button>
          )}
          
          {onBulkDeactivate && (
            <Button
              variant="secondary"
              size="sm"
              onClick={onBulkDeactivate}
              className="gap-2"
            >
              <XCircle className="h-4 w-4" />
              Deactivate
            </Button>
          )}
          
          {onBulkDelete && (
            <Button
              variant="destructive"
              size="sm"
              onClick={onBulkDelete}
              className="gap-2"
            >
              <Trash2 className="h-4 w-4" />
              Delete
            </Button>
          )}
        </div>

        <Button
          variant="ghost"
          size="sm"
          onClick={onClearSelection}
          className="ml-2"
        >
          <X className="h-4 w-4" />
        </Button>
      </div>
    </div>
  );
}
