import { useState, useMemo } from 'react';

interface UseSearchProps<T> {
  data: T[];
  searchFields: (keyof T)[];
  filterFn?: (item: T, filters: Record<string, any>) => boolean;
}

interface UseSearchReturn<T> {
  searchQuery: string;
  setSearchQuery: (query: string) => void;
  filters: Record<string, any>;
  setFilter: (key: string, value: any) => void;
  filteredData: T[];
  resultCount: number;
}

export function useSearch<T>({
  data,
  searchFields,
  filterFn,
}: UseSearchProps<T>): UseSearchReturn<T> {
  const [searchQuery, setSearchQuery] = useState('');
  const [filters, setFilters] = useState<Record<string, any>>({});

  const filteredData = useMemo(() => {
    return data.filter((item) => {
      // Search filter
      const matchesSearch =
        !searchQuery ||
        searchFields.some((field) => {
          const value = item[field];
          if (value === null || value === undefined) return false;
          return String(value).toLowerCase().includes(searchQuery.toLowerCase());
        });

      // Custom filters
      const matchesFilters = filterFn ? filterFn(item, filters) : true;

      return matchesSearch && matchesFilters;
    });
  }, [data, searchQuery, searchFields, filters, filterFn]);

  const setFilter = (key: string, value: any) => {
    setFilters((prev) => ({
      ...prev,
      [key]: value,
    }));
  };

  return {
    searchQuery,
    setSearchQuery,
    filters,
    setFilter,
    filteredData,
    resultCount: filteredData.length,
  };
}
