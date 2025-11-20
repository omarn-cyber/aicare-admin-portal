import { useCallback } from 'react';

interface UseCSVExportProps<T> {
  data: T[];
  filename: string;
  columns: {
    key: keyof T;
    header: string;
  }[];
}

export function useCSVExport<T>({ data, filename, columns }: UseCSVExportProps<T>) {
  const escapeCSVValue = (value: any): string => {
    if (value === null || value === undefined) {
      return '';
    }
    
    const stringValue = String(value);
    
    // If the value contains comma, quote, or newline, wrap it in quotes and escape internal quotes
    if (stringValue.includes(',') || stringValue.includes('"') || stringValue.includes('\n')) {
      return `"${stringValue.replace(/"/g, '""')}"`;
    }
    
    return stringValue;
  };

  const exportToCSV = useCallback(() => {
    // Create CSV header
    const headers = columns.map(col => escapeCSVValue(col.header)).join(',');
    
    // Create CSV rows
    const rows = data.map(item => {
      return columns
        .map(col => escapeCSVValue(item[col.key]))
        .join(',');
    });
    
    // Combine header and rows
    const csvContent = [headers, ...rows].join('\n');
    
    // Create blob and download
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    const url = URL.createObjectURL(blob);
    
    const timestamp = new Date().toISOString().replace(/[:.]/g, '-').slice(0, -5);
    const filenameWithTimestamp = `${filename}_${timestamp}.csv`;
    
    link.setAttribute('href', url);
    link.setAttribute('download', filenameWithTimestamp);
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  }, [data, filename, columns]);

  return { exportToCSV };
}
