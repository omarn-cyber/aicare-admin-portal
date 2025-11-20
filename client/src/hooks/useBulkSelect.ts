import { useState, useMemo } from 'react';

interface UseBulkSelectProps<T> {
  data: T[];
  getItemId: (item: T) => string | number;
}

interface UseBulkSelectReturn<T> {
  selectedIds: Set<string | number>;
  isSelected: (id: string | number) => boolean;
  isAllSelected: boolean;
  isSomeSelected: boolean;
  toggleSelect: (id: string | number) => void;
  toggleSelectAll: () => void;
  clearSelection: () => void;
  selectedItems: T[];
  selectedCount: number;
}

export function useBulkSelect<T>({
  data,
  getItemId,
}: UseBulkSelectProps<T>): UseBulkSelectReturn<T> {
  const [selectedIds, setSelectedIds] = useState<Set<string | number>>(new Set());

  const allIds = useMemo(() => {
    return new Set(data.map(getItemId));
  }, [data, getItemId]);

  const isAllSelected = useMemo(() => {
    return data.length > 0 && selectedIds.size === data.length && 
           Array.from(allIds).every(id => selectedIds.has(id));
  }, [selectedIds, data.length, allIds]);

  const isSomeSelected = useMemo(() => {
    return selectedIds.size > 0 && !isAllSelected;
  }, [selectedIds.size, isAllSelected]);

  const toggleSelect = (id: string | number) => {
    setSelectedIds((prev) => {
      const next = new Set(prev);
      if (next.has(id)) {
        next.delete(id);
      } else {
        next.add(id);
      }
      return next;
    });
  };

  const toggleSelectAll = () => {
    if (isAllSelected) {
      setSelectedIds(new Set());
    } else {
      setSelectedIds(new Set(allIds));
    }
  };

  const clearSelection = () => {
    setSelectedIds(new Set());
  };

  const isSelected = (id: string | number) => {
    return selectedIds.has(id);
  };

  const selectedItems = useMemo(() => {
    return data.filter((item) => selectedIds.has(getItemId(item)));
  }, [data, selectedIds, getItemId]);

  return {
    selectedIds,
    isSelected,
    isAllSelected,
    isSomeSelected,
    toggleSelect,
    toggleSelectAll,
    clearSelection,
    selectedItems,
    selectedCount: selectedIds.size,
  };
}
