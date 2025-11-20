import { useState, useMemo } from 'react';

interface UseTableFilteringOptions<T> {
  data: T[];
  searchFields: (keyof T)[];
  filterFn?: (item: T, filters: Record<string, string>) => boolean;
}

export function useTableFiltering<T extends Record<string, any>>({
  data,
  searchFields,
  filterFn,
}: UseTableFilteringOptions<T>) {
  const [searchQuery, setSearchQuery] = useState('');
  const [filters, setFilters] = useState<Record<string, string>>({});

  const filteredData = useMemo(() => {
    return data.filter((item) => {
      // Search filter
      const matchesSearch =
        !searchQuery ||
        searchFields.some((field) =>
          item[field]?.toString().toLowerCase().includes(searchQuery.toLowerCase())
        );

      // Additional filters
      const matchesFilters = filterFn
        ? filterFn(item, filters)
        : Object.entries(filters).every(([key, value]) => {
            if (!value) return true;
            return item[key]?.toString().toLowerCase() === value.toLowerCase();
          });

      return matchesSearch && matchesFilters;
    });
  }, [data, searchQuery, filters, searchFields, filterFn]);

  const handleFilterChange = (key: string, value: string) => {
    setFilters((prev) => ({ ...prev, [key]: value }));
  };

  return {
    searchQuery,
    setSearchQuery,
    filters,
    setFilters,
    handleFilterChange,
    filteredData,
  };
}
